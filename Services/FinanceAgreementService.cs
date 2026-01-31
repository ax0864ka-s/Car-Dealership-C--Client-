using System.Text.Json;
using System.Text.Json.Serialization;
using Informatics.FinancingDepartmentClient.Models;
using Informatics.FinancingDepartmentClient.Interfaces;
using Informatics.FinancingDepartmentClient.Converters;

namespace Informatics.FinancingDepartmentClient.Services;

public class FinanceAgreementService : IFinanceAgreementService
{
    //HttpClient to make requests to the API:
    private readonly HttpClient _httpClient;

    //Base URL of the API:
    private readonly string _baseUrl = "https://localhost:7214/api/";

    //Custom JsonSerializerOptions to handle DateTime format:
    private readonly JsonSerializerOptions _jsonSerializerOptions;

    public FinanceAgreementService()
    {
        //Configure a handler that will always accept the server certificate,
        //this solution has been done due to issues with MacOS which we probably
        //won't have time or resources to debug and fix:
        var handler = new HttpClientHandler();
        handler.ServerCertificateCustomValidationCallback = (request, serverCert, chain, sslPolicyErrors) => true;

        _httpClient = new HttpClient(handler);
        _httpClient.BaseAddress = new Uri(_baseUrl);

        _jsonSerializerOptions = new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true,
            Converters = { new JsonStringEnumConverter(), new JsonDateTimeConverter() }
        };
    }

    //Method to get all finance agreements:
    public async Task<IEnumerable<FinanceAgreement>> GetFinanceAgreementsAsync()
    {
        try
        {
            var responseStream = await _httpClient.GetStreamAsync("financeagreements");
            var financeAgreements = await JsonSerializer.DeserializeAsync<IEnumerable<FinanceAgreement>>(responseStream, _jsonSerializerOptions) ?? new List<FinanceAgreement>();
            return financeAgreements;
        }
        catch (Exception)
        {
            throw;
        }
    }

    //Method to get a finance agreement by id:
    public async Task<FinanceAgreement?> GetFinanceAgreementByIdAsync(int id)
    {
        try
        {
            var responseStream = await _httpClient.GetStreamAsync($"financeagreements/{id}");
            var financeAgreement = await JsonSerializer.DeserializeAsync<FinanceAgreement>(responseStream, _jsonSerializerOptions);
            return financeAgreement;
        }
        catch (Exception)
        {
            throw;
        }
    }
}