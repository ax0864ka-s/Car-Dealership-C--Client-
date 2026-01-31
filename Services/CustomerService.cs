using System.Text.Json;
using Informatics.FinancingDepartmentClient.Models;
using Informatics.FinancingDepartmentClient.Interfaces;
using Informatics.FinancingDepartmentClient.Converters;
using System.Text.Json.Serialization;

namespace Informatics.FinancingDepartmentClient.Services;

public class CustomerService : ICustomerService
{
    //HttpClient to make requests to the API:
    private readonly HttpClient _httpClient;

    //Base URL of the API:
    private readonly string _baseUrl = "https://localhost:7214/api/";

    //Custom JsonSerializerOptions to handle DateTime format:
    private readonly JsonSerializerOptions _jsonSerializerOptions;

    public CustomerService()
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

    //Method to get all customers:
    public async Task<IEnumerable<Customer>> GetCustomersAsync()
    {
        try
        {
            var responseStream = await _httpClient.GetStreamAsync("customers");
            var customers = await JsonSerializer.DeserializeAsync<IEnumerable<Customer>>(responseStream, _jsonSerializerOptions) ?? new List<Customer>();
            return customers;
        }
        catch (Exception)
        {
            throw;
        }
    }

    //Method to get a customer by id:
    public async Task<Customer?> GetCustomerByIdAsync(int id)
    {
        try
        {
            var responseStream = await _httpClient.GetStreamAsync($"customers/{id}");
            var customer = await JsonSerializer.DeserializeAsync<Customer>(responseStream, _jsonSerializerOptions);
            return customer;
        }
        catch (Exception)
        {
            throw;
        }
    }
}
