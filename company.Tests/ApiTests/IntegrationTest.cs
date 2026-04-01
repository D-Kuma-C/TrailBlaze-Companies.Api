using company.Shared.Events;
using company.Tests.Fixture;
using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using static company.API.DTO.CompanyDTOs;


namespace company.Tests.ApiTests;

[Collection("integration")]
public class IntegrationTest
{
    private readonly ApiClassFixture _fixture; 

    public IntegrationTest(ApiClassFixture fixture)
    {
        _fixture = fixture;
    }

   

    [Fact]
    public async Task ShouldCreateCompanyAndReturnIt()
    {
       
        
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
        var result = await _fixture.DefaultHttpClient.PutAsJsonAsync("/Company/company", request);
        var content = await result.Content.ReadFromJsonAsync<CompanyCreated>();
        Assert.True(result.IsSuccessStatusCode);
        await CleanupAsync();
    }

    [Fact]
    public async Task ShouldDeleteCreatedCompanyAndReturnIt()
    {
        await CleanupAsync();
        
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

        var result = await _fixture.DefaultHttpClient.PutAsJsonAsync("/Company/company", request);
        var content = await result.Content.ReadFromJsonAsync<CompanyCreated>();
        var companyid = content.Id;
        var deleteRequest = new DeleteCompanyRequest(
            Name: "Test Company",
            CVR: "12345678"
        );
        var result2 = await _fixture.DefaultHttpClient.DeleteAsync($"/Company/company/delete/{companyid}");
        var content2 = await result2.Content.ReadFromJsonAsync<CompanyDeleted>();
        Assert.True(result2.IsSuccessStatusCode);
    }

    [Fact]
    public async Task ShouldCreateCompanyAndGetit()
    {
        
        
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

        var result = await _fixture.DefaultHttpClient.PutAsJsonAsync("/Company/company", request);
        Assert.True(result.IsSuccessStatusCode, $"Failed to create company:");
        
        var content = await result.Content.ReadFromJsonAsync<CompanyCreated>();
        var companyId = content.Id;
        
        var result2 = await _fixture.DefaultHttpClient.GetAsync($"/Company/company/Get/{companyId}");
        var responseContent = await result2.Content.ReadAsStringAsync();
        Assert.True(result2.IsSuccessStatusCode, $"Failed to get company: {responseContent}");
        
        var content2 = await result2.Content.ReadFromJsonAsync<JsonElement>();
        Assert.NotNull(content2);
        await CleanupAsync();
    }

    [Fact]
    public async Task ShouldUpdatePaymentinformationofCreatedCompany()
    {
        await CleanupAsync();
        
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

        var result = await _fixture.DefaultHttpClient.PutAsJsonAsync("/Company/company", request);
        var content = await result.Content.ReadFromJsonAsync<CompanyCreated>();
       
        var PaymentINfo = new UpdateCompanyPaymentinformationRequest(
             IBAN: "DK5000400440116243",
             BIC: "NDEADKKK",
             EAN: "579800055123",
             AccountNumber: "16243",
             RegNumber: "0044",
             VatCode: "DK12345678"
        );
        var addPaymentInfoResult = await _fixture.DefaultHttpClient.PutAsJsonAsync($"/Company/company/update/paymentinformation/{content.Id}", PaymentINfo);
        var body = await addPaymentInfoResult.Content.ReadAsStringAsync();
        CompanyPaymentinformationUpdated? contentOfPaymentInfo = null;
        try
        {
            contentOfPaymentInfo = JsonSerializer.Deserialize<CompanyPaymentinformationUpdated>(body);
        }
        catch (Exception)
        {
            Console.WriteLine("Failed to deserialize payment info response. Raw response body:\n" + body);
            throw;
        }
        Assert.True(addPaymentInfoResult.IsSuccessStatusCode, "Payment update request failed. Response body: " + body);
        Assert.NotNull(contentOfPaymentInfo);

        var PaymentINfo2 = new UpdateCompanyPaymentinformationRequest(
            IBAN: "DK6000400440116243",
            BIC: "NDAADKKK",
            EAN: "579800055129",
            AccountNumber: "15243",
            RegNumber: "0043",
            VatCode: "DK"
        );
        var addPaymentInfoResult2 = await _fixture.DefaultHttpClient.PutAsJsonAsync($"/Company/company/update/paymentinformation/{content.Id}", PaymentINfo2);
        var body2 = await addPaymentInfoResult2.Content.ReadAsStringAsync();
        CompanyPaymentinformationUpdated? contentOfPaymentInfo2 = null;
        try
        {
            contentOfPaymentInfo2 = JsonSerializer.Deserialize<CompanyPaymentinformationUpdated>(body2);
        }
        catch (Exception)
        {
            Console.WriteLine("Failed to deserialize payment info response (second call). Raw response body:\n" + body2);
            throw;
        }
        Assert.True(addPaymentInfoResult2.IsSuccessStatusCode, "Second payment update failed. Response body: " + body2);
        Assert.NotNull(contentOfPaymentInfo2);
    }

    [Fact]
    public async Task ShouldReturnInvalidCompanyIDError()
    {
        await CleanupAsync();
        
        var invalidId = Guid.NewGuid(); 
        var result = await _fixture.DefaultHttpClient.GetAsync($"/Company/company/Get/{invalidId}");
        Assert.Equal(HttpStatusCode.NotFound, result.StatusCode);
    }
    private async Task CleanupAsync()
    {
        if (_fixture.Store == null)
            throw new Exception("Store was not initialized. Check fixture startup.");
        await _fixture.Store.Advanced.Clean.DeleteAllEventDataAsync();
        await _fixture.Store.Advanced.Clean.DeleteAllDocumentsAsync();
    }

    [Fact]
    public async Task ShouldUpdateCompanyGeneralInformation()
    {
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
        var result = await _fixture.DefaultHttpClient.PutAsJsonAsync("/Company/company", request);
        var content = await result.Content.ReadFromJsonAsync<CompanyCreated>();
    }
}
