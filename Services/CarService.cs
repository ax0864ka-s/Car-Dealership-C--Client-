using System.Text.Json;
using Informatics.FinancingDepartmentClient.Models;
using Informatics.FinancingDepartmentClient.Interfaces;
using Informatics.FinancingDepartmentClient.Converters;
using System.Text.Json.Serialization;

namespace Informatics.FinancingDepartmentClient.Services;

public class CarService : ICarService 
{
    //HttpClient to make requests to the API:
    private readonly HttpClient _httpClient;

    //Base URL of the API:
    private readonly string _baseUrl = "https://localhost:7214/api/";

    //Custom JsonSerializerOptions to handle DateTime format:
    private readonly JsonSerializerOptions _jsonSerializerOptions;

    public CarService()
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

    // Fetch all cars from the database
    public async Task<IEnumerable<Car>> GetAllCarsAsync()
    {
        try
        {
            var responseStream = await _httpClient.GetStreamAsync("cars");
            var cars = await JsonSerializer.DeserializeAsync<IEnumerable<Car>>(responseStream, _jsonSerializerOptions) ?? new List<Car>();
            return cars;
        }
        catch (Exception)
        {
            throw;
        }
    }

    // Get a car by its ID
    public async Task<Car?> GetCarByIdAsync(int id)
    {
        try
        {
            var responseStream = await _httpClient.GetStreamAsync($"cars/{id}");
            var car = await JsonSerializer.DeserializeAsync<Car>(responseStream, _jsonSerializerOptions);
            return car;
        }
        catch (Exception)
        {
            throw;
        }
    }
}
