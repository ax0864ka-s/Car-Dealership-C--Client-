using System.Text.Json.Serialization;

namespace Informatics.FinancingDepartmentClient.Models;

public record class Customer
{
    //Properties from the API:
    [JsonPropertyName("id")]
    public int Id { get; init; }

    [JsonPropertyName("number")]
    public string Number { get; init; }

    [JsonPropertyName("age")]
    public int Age { get; init; }

    [JsonPropertyName("debt")]
    public decimal? Debt { get; init; }

    [JsonPropertyName("name")]
    public string Name { get; init; }

    [JsonPropertyName("phoneNumber")]
    public string? PhoneNumber { get; init; }

    [JsonPropertyName("salary")]
    public decimal? Salary { get; init; }

    //Navigation Property (One Customer -> Many FinanceAgreements):
    [JsonPropertyName("financeAgreements")]
    public List<FinanceAgreement> FinanceAgreements { get; init; }

    //Default constructor:
    public Customer() {}

    //Required constructor:
    public Customer(string number, int age, string name)
    {
        Number = number;
        Age = age;
        Name = name;
    }

    //Full constructor:
    public Customer(string number, int age, decimal? debt, string name, string phoneNumber, decimal? salary)
    {
        Number = number;
        Age = age;
        Debt = debt;
        Name = name;
        PhoneNumber = phoneNumber;
        Salary = salary;
    }

}
