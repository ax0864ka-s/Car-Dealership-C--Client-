using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Text.Json.Serialization;

namespace Informatics.FinancingDepartmentClient.Models;

public record class Car
{
    //Properties from the API:
    [JsonPropertyName("id")]
    public int Id { get; init; }

    [JsonPropertyName("registrationNumber")]
    public string RegistrationNumber { get; init; }

    [JsonPropertyName("make")]
    public string? Make { get; init; }

    [JsonPropertyName("model")]
    public string? Model { get; init; }

    [JsonPropertyName("price")]
    public decimal? Price { get; init; }


    [JsonPropertyName("financeAgreement")]
    public int? FinanceAgreementId { get; init; }

    [JsonIgnore]
    public FinanceAgreement? FinanceAgreement { get; init; } //Add this property to map the customer after deserialization

    //Default constructor:
    public Car() { }

    //Required constructor:
    public Car(string registrationNumber)
    {
        RegistrationNumber = registrationNumber;
    }

    //Full constructor:
    public Car(string registrationNumber, string make, string model, decimal price, FinanceAgreement financeAgreement)
    {
        RegistrationNumber = registrationNumber;
        Make = make;
        Model = model;
        Price = price;
        FinanceAgreement = financeAgreement;
    }
}
