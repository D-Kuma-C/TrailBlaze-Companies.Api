using company.Shared.Events;
using company.Tests.Fixture;
using System.Net.Http.Json;
using static company.Api.Controllers.CompanyController;

namespace company.Tests.ApiTests;

[Collection("integration")]
public class IntegrationTest : IDisposable
{
    private readonly ApiClassFixture _fixture;

    public IntegrationTest(ApiClassFixture fixture)
    {
        _fixture = fixture;
    }

    public void Dispose()
    {
        _fixture.Store.Advanced.Clean.DeleteAllEventDataAsync();
        _fixture.Store.Advanced.Clean.DeleteAllDocumentsAsync();
    }

    [Fact]
    public async Task ShouldCreateCompanyAndReturnIt()
    {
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
        var content = await result.Content.ReadFromJsonAsync<CompanyCreated>();
    }
    [Fact]
    public async Task ShouldDeleteCompanyAndReturnIt()
    {
        var deleteRequest = new DeleteCompanyRequest (
            Name: "Test Company",
            CVR: "12345678"
            );
        var result = await _fixture.DefaultHttpClient.PutAsJsonAsync("/Company/company", deleteRequest);
        var content = await result.Content.ReadFromJsonAsync<CompanyCreated>();

    }
            
}
