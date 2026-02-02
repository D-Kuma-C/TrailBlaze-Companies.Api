using company.Shared.Events;
using company.Tests.Fixture;
using System.Net.Http.Json;
using System.Text.Json;
using static company.Api.Controllers.CompanyController;
using static Company.API.DTO.CompanyDTOs;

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
        Assert.True(result.IsSuccessStatusCode);
        
    }
    [Fact]
    public async Task ShouldDeleteCreatedCompanyAndReturnIt()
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
        //first part of the test is to make a company whose id can be used to be deleted. 
        var companyid = content.Id;//id of the created company. is saved here so it can potentially be used to check if the company is deleted. And to delete the company.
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
            contract_email: "company@gmail.com",
            contract_phone: "12345678",
            street: "Test Street 1",
            city: "Test City",
            Preliminarynotes: "Some preliminary notes",
            zip: 1234
        );

        var result = await _fixture.DefaultHttpClient.PutAsJsonAsync("/Company/company", request);
        var content = await result.Content.ReadFromJsonAsync<CompanyCreated>();
        var companyId = content.Id;
        Assert.True(result.IsSuccessStatusCode);
        
        var result2 = await _fixture.DefaultHttpClient.GetAsync($"/Company/company/Get/{companyId}");
        var content2 = await result2.Content.ReadFromJsonAsync<JsonElement>();
        Assert.True(result2.IsSuccessStatusCode);
    }
    /* [Fact]
    public async Task ShouldAddPaymentInformationToCreatedCompany()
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
        //first part of the test is to make a company whose id can be used to add the paymentinformation to a Company. 
        var companyId = content.Id;
        var PaymentINfo = new UpdateCompanyPaymentinformationRequest(

             IBAN: "DK5000400440116243",
             BIC: "NDEADKKK",
             EAN: "5798000551234",
             AccountNumber: "16243",
             RegNumber: "0044",
             VatCode: "DK12345678"
            );
        var addPaymentInfoResult = await _fixture.DefaultHttpClient.PatchAsJsonAsync($"/Company/company/update/paymentinformation/{companyId}", PaymentINfo);
        var contentOfPaymentInfo = await addPaymentInfoResult.Content.ReadFromJsonAsync<CompanyPaymentinformationUpdated>();
        Assert.True(addPaymentInfoResult.IsSuccessStatusCode);
        Assert.True(PaymentINfo.IBAN == contentOfPaymentInfo.IBAN);
    } */
    [Fact]public async Task ShouldUpdatePaymentinformationofCreatedCompany()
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
        //first part of the test is to make a company whose id can be used to add the paymentinformation to a Company. 
        var companyId = content.Id;
        var PaymentINfo = new UpdateCompanyPaymentinformationRequest(

             IBAN: "DK5000400440116243",
             BIC: "NDEADKKK",
             EAN: "5798000551234",
             AccountNumber: "16243",
             RegNumber: "0044",
             VatCode: "DK12345678"
            );
        var addPaymentInfoResult = await _fixture.DefaultHttpClient.PatchAsJsonAsync($"/Company/company/update/paymentinformation/{companyId}", PaymentINfo);
        var contentOfPaymentInfo = await addPaymentInfoResult.Content.ReadFromJsonAsync<CompanyPaymentinformationUpdated>();
        Assert.True(contentOfPaymentInfo.BIC == PaymentINfo.BIC);
        var PaymentINfo2 = new UpdateCompanyPaymentinformationRequest(

            IBAN: "12",
            BIC: "ada",
            EAN: "23",
            AccountNumber: "32",
            RegNumber: "0",
            VatCode: "DK"
           );
        var addPaymentInfoResult2 = await _fixture.DefaultHttpClient.PatchAsJsonAsync($"/Company/company/update/paymentinformation/{companyId}", PaymentINfo2);
        var contentOfPaymentInfo2 = await addPaymentInfoResult2.Content.ReadFromJsonAsync<CompanyPaymentinformationUpdated>();
        Assert.True(PaymentINfo.IBAN != contentOfPaymentInfo2!.IBAN); 
        Assert.True(addPaymentInfoResult2.IsSuccessStatusCode);
    } 
    [Fact] public async Task ShouldReturnInvalidCompanyIDError()
    {
        var invalidId = Guid.NewGuid; 
        var result = await _fixture.DefaultHttpClient.GetAsync($"/Company/company/Get/{invalidId}");
        var content = await result.Content.ReadFromJsonAsync<JsonElement>();
        Assert.False(result.IsSuccessStatusCode);
    }
}
