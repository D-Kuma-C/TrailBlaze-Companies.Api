using company.Infrastructure;
using company.Shared.Events;
using company.Shared.Models;
using company.Tests.Fixture;
using Confluent.Kafka;
using Confluent.Kafka.Admin;
using Microsoft.Extensions.DependencyInjection;
using System.Net.Http.Json;
using Testcontainers.Kafka;
using Testcontainers.PostgreSql;
using static company.API.DTO.CompanyDTOs;
using Assert = Xunit.Assert;

namespace company.Tests.KafkaTests
{
    [Collection("integration")]
    public class EventDispatcherTests : IAsyncLifetime
    {
        private readonly ApiClassFixture _fixture;

        public EventDispatcherTests(ApiClassFixture fixture)
        {
            _fixture = fixture;
        }

        // Remove _kafka field and _postgres field - the fixture handles the DB
        private readonly KafkaContainer _kafka = new KafkaBuilder().Build();

        public async Task InitializeAsync()
        {
            await _kafka.StartAsync();

            using var adminClient = new AdminClientBuilder(new AdminClientConfig
            {
                BootstrapServers = _kafka.GetBootstrapAddress()
            }).Build();

            await adminClient.CreateTopicsAsync([new TopicSpecification
        {
            Name = "company-dev",
            NumPartitions = 1,
            ReplicationFactor = 1
        }]);
        }

        public async Task DisposeAsync()
        {
            await _kafka.DisposeAsync();
        }

        [Fact]
        public async Task Should_Publish_SkillsUpdated_To_Kafka_When_New_Requirements_Set()
        {
            // Arrange
            using var consumer = new ConsumerBuilder<string, string>(new ConsumerConfig
            {
                BootstrapServers = _kafka.GetBootstrapAddress(),
                GroupId = "test-req-consumer-group",
                AutoOffsetReset = AutoOffsetReset.Earliest
            }).Build();
            consumer.Subscribe("company-dev");

            // Create a company so we have a valid ID to update requirements on
            var createRequest = new CompanyCreatedRequest(
                name: "Req Test Company",
                CVR: "87654321",
                Status: CompanyCreated.CompanyStatus.Interesseret,
                contact_name: "Jane Doe",
                contact_email: "req@test.com",
                contact_phone: "87654321",
                street: "Req Street 1",
                city: "Req City",
                Preliminarynotes: "req notes",
                zip: 5678
            );
            var createResponse = await _fixture.DefaultHttpClient.PutAsJsonAsync("/Company/company", createRequest);
            createResponse.EnsureSuccessStatusCode();
            var created = await createResponse.Content.ReadFromJsonAsync<CompanyCreated>();

            // Drain the CompanyCreated outbox message so only the SkillsUpdated one remains
            var outboxRepo = _fixture.Scope.ServiceProvider.GetRequiredService<IOutboxRepository>();
            using var drainProducer = new ProducerBuilder<string, string>(new ProducerConfig
            {
                BootstrapServers = _kafka.GetBootstrapAddress()
            }).Build();
            foreach (var msg in await outboxRepo.GetUndispatchedItems())
            {
                await drainProducer.ProduceAsync("company-dev", new Message<string, string>
                {
                    Key = msg.Id.ToString(),
                    Value = msg.Data
                });
                msg.Dispatched = true;
                await outboxRepo.SaveChangesAsync();
            }

            // Act — update requirements with a unique skill name to avoid collisions with shared DB state
            var uniqueSkillName = $"C#-{Guid.NewGuid():N}";
            var requirementsRequest = new UpdateRequirementsRequest(
                Skills: [new SkillsUpdatedRequest(uniqueSkillName, Skill.SkillGroups.Software)],
                Personality: "Analytical",
                work_style: "Remote"
            );
            var reqResponse = await _fixture.DefaultHttpClient.PutAsJsonAsync(
                $"/Company/company/update/requirements/{created!.Id}", requirementsRequest);
            reqResponse.EnsureSuccessStatusCode();

            // Dispatch the SkillsUpdated outbox message to the test Kafka
            using var producer = new ProducerBuilder<string, string>(new ProducerConfig
            {
                BootstrapServers = _kafka.GetBootstrapAddress()
            }).Build();
            foreach (var msg in await outboxRepo.GetUndispatchedItems())
            {
                await producer.ProduceAsync("company-dev", new Message<string, string>
                {
                    Key = msg.Id.ToString(),
                    Value = msg.Data
                });
                msg.Dispatched = true;
                await outboxRepo.SaveChangesAsync();
            }

            // Assert — drain messages until we find the SkillsUpdated one (CompanyCreated
            // is also on the topic at an earlier offset and will be consumed first)
            var deadline = DateTime.UtcNow.AddSeconds(15);
            ConsumeResult<string, string>? skillsMessage = null;
            while (DateTime.UtcNow < deadline)
            {
                var result = consumer.Consume(TimeSpan.FromSeconds(2));
                if (result?.Message.Value.Contains(uniqueSkillName) == true)
                {
                    skillsMessage = result;
                    break;
                }
            }

            Assert.NotNull(skillsMessage);
            Assert.Contains(uniqueSkillName, skillsMessage!.Message.Value);
        }

        [Fact]
        public async Task Should_Publish_CompanyCreated_To_Kafka()
        {
            // Arrange — subscribe before the API call so no messages are missed
            using var consumer = new ConsumerBuilder<string, string>(new ConsumerConfig
            {
                BootstrapServers = _kafka.GetBootstrapAddress(),
                GroupId = "test-consumer-group",
                AutoOffsetReset = AutoOffsetReset.Earliest
            }).Build();
            consumer.Subscribe("company-dev");

            var request = new CompanyCreatedRequest(
                name: "Test Company",
                CVR: "12345678",
                Status: CompanyCreated.CompanyStatus.Interesseret,
                contact_name: "John Doe",
                contact_email: "company@gmail.com",
                contact_phone: "12345678",
                street: "Test Street 1",
                city: "Test City",
                Preliminarynotes: "Some preliminary notes",
                zip: 1234
            );

            // Act 1 — call the API; this writes a CompanyCreated OutboxMessage to the DB
            var response = await _fixture.DefaultHttpClient.PutAsJsonAsync("/Company/company", request);
            response.EnsureSuccessStatusCode();

            // Act 2 — manually publish outbox messages to the test Kafka
            //          (this replaces what PollingDispatcher does in production)
            var outboxRepo = _fixture.Scope.ServiceProvider.GetRequiredService<IOutboxRepository>();
            using var producer = new ProducerBuilder<string, string>(new ProducerConfig
            {
                BootstrapServers = _kafka.GetBootstrapAddress()
            }).Build();

            var pendingMessages = await outboxRepo.GetUndispatchedItems();
            foreach (var msg in pendingMessages)
            {
                // OutboxMessage.Data is the JSON-serialised event (System.Text.Json / camelCase)
                await producer.ProduceAsync("company-dev", new Message<string, string>
                {
                    Key = msg.Id.ToString(),
                    Value = msg.Data
                });
                msg.Dispatched = true;
                await outboxRepo.SaveChangesAsync();
            }

            // Assert — message arrives on "company-dev" within 15 seconds
            var kafkaMessage = consumer.Consume(TimeSpan.FromSeconds(15));

            Assert.NotNull(kafkaMessage);
            Assert.Contains("Test Company", kafkaMessage.Message.Value);
        }
    }
}
