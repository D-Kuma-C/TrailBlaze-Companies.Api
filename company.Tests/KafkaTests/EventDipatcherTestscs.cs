using company.Shared.Events;
using company.Tests.Fixture;
using Confluent.Kafka;
using NetTopologySuite.Utilities;
using System;
using System.Collections.Generic;
using System.Net.Http.Json;
using System.Text;
using Testcontainers.Kafka;
using static company.API.DTO.CompanyDTOs;
using Assert = Xunit.Assert;

namespace company.Tests.KafkaTests
{
    public class EventDipatcherTestscs : IAsyncLifetime
    {
        private readonly KafkaContainer _kafka; 
        private ApiClassFixture _fixture;
        public async Task DisposeAsync()
        {
            await _kafka.DisposeAsync();
        }

        public async Task InitializeAsync()
        {
            await _kafka.StartAsync();
            _fixture = new ApiClassFixture();
        }
        [Fact]
        public async Task Should_Publish_Message_To_Kafka()
        {
            // Arrange
            var bootstrapServers = _kafka.GetBootstrapAddress();
            var request = new CompanyCreatedRequest(
           name: "Test Company",
           CVR: "12345678",
           Status: CompanyCreated.CompanyStatus.Interesseret,
           contact_name: "John Doe",
           contract_email: "company@gmail.com",
           contract_phone: "12345678",
           street: "Test Street 1",
           city: "Test City",
           Preliminarynotes: "Some preliminary notes",
           zip: 1234
       );

            var result = await _fixture.DefaultHttpClient.PutAsJsonAsync("/Company/company", request);


        }
    }
}

