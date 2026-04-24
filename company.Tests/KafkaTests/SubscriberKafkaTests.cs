using company.Infrastructure;
using company.Shared.Events;
using Shared.Backend.Models;
using Shared.Backend.Enums;
using company.Subscriber;
using company.Subscriber.Service;
using Confluent.Kafka;
using Confluent.Kafka.Admin;
using Dafda.Configuration;
using Dafda.Consuming;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using System.Text.Json;
using Testcontainers.Kafka;
using Testcontainers.PostgreSql;

namespace company.Tests.KafkaTests
{
    public class SubscriberKafkaTests : IAsyncLifetime
    {
        private readonly KafkaContainer _kafka;
        private readonly PostgreSqlContainer _postgres;
        private IHost _subscriberHost = null!;

        public SubscriberKafkaTests()
        {
#pragma warning disable CS0618
            _kafka = new KafkaBuilder().Build();
#pragma warning restore CS0618

#pragma warning disable CS0618
            _postgres = new PostgreSqlBuilder()
                .WithDatabase("company_db")
                .WithUsername("postgres")
                .WithPassword("postgres")
                .Build();
#pragma warning restore CS0618
        }

        public async Task InitializeAsync()
        {
            await Task.WhenAll(_kafka.StartAsync(), _postgres.StartAsync());

            // Run EF Core migrations so the skills table exists
            var dbOptions = new DbContextOptionsBuilder<CompanyDbContext>()
                .UseNpgsql(_postgres.GetConnectionString())
                .UseSnakeCaseNamingConvention()
                .Options;
            await using var tempContext = new CompanyDbContext(dbOptions);
            await tempContext.Database.MigrateAsync();

            // Pre-create the topic the subscriber listens on
            using var adminClient = new AdminClientBuilder(new AdminClientConfig
            {
                BootstrapServers = _kafka.GetBootstrapAddress()
            }).Build();
            await adminClient.CreateTopicsAsync([new TopicSpecification
            {
                Name = "student-dev",
                NumPartitions = 1,
                ReplicationFactor = 1
            }]);

            // Build a minimal host that mirrors the subscriber's consumer setup,
            // pointed at the test containers instead of real infrastructure
            _subscriberHost = Host.CreateDefaultBuilder()
                .ConfigureServices((_, services) =>
                {
                    services.AddDbContext<CompanyDbContext>(options =>
                        options.UseNpgsql(_postgres.GetConnectionString())
                               .UseSnakeCaseNamingConvention());

                    services.AddScoped<SkillService>();
                    services.AddScoped<SkillsHandler>();
                    services.AddSingleton<NoOpHandler>();

                    services.AddConsumer(options =>
                    {
                        options.WithBootstrapServers(_kafka.GetBootstrapAddress());
                        options.WithGroupId("subscriber-test-group");
                        options.WithConfiguration("auto.offset.reset", "earliest");
                        options.WithConfiguration("enable.auto.commit", "false");
                        options.RegisterMessageHandler<StudentSkillsReceived, SkillsHandler>(
                            "student-dev", "student_skills_recieved");
                        options.WithUnconfiguredMessageHandlingStrategy<UseNoOpHandler>();
                    });
                })
                .Build();

            await _subscriberHost.StartAsync();
        }

        public async Task DisposeAsync()
        {
            await _subscriberHost.StopAsync();
            _subscriberHost.Dispose();
            await Task.WhenAll(_kafka.DisposeAsync().AsTask(), _postgres.DisposeAsync().AsTask());
        }

        [Fact]
        public async Task Should_Save_Received_Student_Skills_To_Database()
        {
            // Arrange — produce a Dafda-envelope message to student-dev
            using var producer = new ProducerBuilder<string, string>(new ProducerConfig
            {
                BootstrapServers = _kafka.GetBootstrapAddress()
            }).Build();

            var envelope = new
            {
                messageId = Guid.NewGuid().ToString(),
                type = "student_skills_recieved",
                data = new
                {
                    Skills = new[]
                    {
                        new
                        {
                            SkillId = Guid.NewGuid(),
                            SkillName = "Python",
                            SkillGroup = (int)SkillGroup.Software
                        }
                    }
                }
            };

            await producer.ProduceAsync("student-dev", new Message<string, string>
            {
                Key = Guid.NewGuid().ToString(),
                Value = JsonSerializer.Serialize(envelope)
            });

            // Assert — poll DB until the skill appears (max 15 seconds)
            var dbOptions = new DbContextOptionsBuilder<CompanyDbContext>()
                .UseNpgsql(_postgres.GetConnectionString())
                .UseSnakeCaseNamingConvention()
                .Options;

            var deadline = DateTime.UtcNow.AddSeconds(15);
            Skill? savedSkill = null;
            while (DateTime.UtcNow < deadline)
            {
                await using var ctx = new CompanyDbContext(dbOptions);
                savedSkill = await ctx.Skills.FirstOrDefaultAsync(s => s.SkillName == "Python");
                if (savedSkill != null) break;
                await Task.Delay(500);
            }

            Assert.NotNull(savedSkill);
            Assert.Equal("Python", savedSkill!.SkillName);
            Assert.Equal(SkillGroup.Software, savedSkill.SkillGroup);
        }

        [Fact]
        public async Task Should_Not_Save_Duplicate_Skills_When_Same_Message_Received_Twice()
        {
            // Arrange — produce the same skill twice
            using var producer = new ProducerBuilder<string, string>(new ProducerConfig
            {
                BootstrapServers = _kafka.GetBootstrapAddress()
            }).Build();

            var skillId = Guid.NewGuid();
            var envelope = new
            {
                messageId = Guid.NewGuid().ToString(),
                type = "student_skills_recieved",
                data = new
                {
                    Skills = new[]
                    {
                        new
                        {
                            SkillId = skillId,
                            SkillName = "TypeScript",
                            SkillGroup = (int)SkillGroup.Software
                        }
                    }
                }
            };
            var json = JsonSerializer.Serialize(envelope);

            await producer.ProduceAsync("student-dev", new Message<string, string>
            {
                Key = Guid.NewGuid().ToString(),
                Value = json
            });
            await producer.ProduceAsync("student-dev", new Message<string, string>
            {
                Key = Guid.NewGuid().ToString(),
                Value = json
            });

            // Wait for both messages to be consumed
            var dbOptions = new DbContextOptionsBuilder<CompanyDbContext>()
                .UseNpgsql(_postgres.GetConnectionString())
                .UseSnakeCaseNamingConvention()
                .Options;

            var deadline = DateTime.UtcNow.AddSeconds(15);
            while (DateTime.UtcNow < deadline)
            {
                await using var ctx = new CompanyDbContext(dbOptions);
                if (await ctx.Skills.AnyAsync(s => s.SkillName == "TypeScript")) break;
                await Task.Delay(500);
            }

            // Give a moment for the second message to be processed too
            await Task.Delay(1000);

            await using var assertCtx = new CompanyDbContext(dbOptions);
            var count = await assertCtx.Skills.CountAsync(s => s.SkillName == "TypeScript");

            Assert.Equal(1, count);
        }
    }
}
