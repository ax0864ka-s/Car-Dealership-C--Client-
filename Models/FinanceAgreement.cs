using System.Text.Json.Serialization;

namespace Informatics.FinancingDepartmentClient.Models;

public class FinanceAgreement
{
    //Properties from the API:
    [JsonPropertyName("id")]
    public int Id { get; init; }

    [JsonPropertyName("number")]
    public string FinancingNumber { get; init; }

    [JsonPropertyName("interestRate")]
    public decimal InterestRate { get; init; }

    [JsonPropertyName("lastPaymentDate")]
    public DateTime LastPaymentDate { get; init; }

    [JsonPropertyName("monthlyPaymentAmount")]
    public decimal MonthlyPaymentAmount { get; init; }

    [JsonPropertyName("totalPaymentAmount")]
    public decimal TotalPaymentAmount { get; init; }

    [JsonPropertyName("customer")]
    public int CustomerId { get; init; }

    [JsonIgnore]
    public Customer Customer { get; set; } //Add this property to map the customer after deserialization

    //Navigation Property (One FinanceAgreement -> Many Cars):
    [JsonPropertyName("cars")]
    public List<Car> Cars { get; init; }

    //Navigation Property (One FinanceAgreement -> Many Payments):
    [JsonPropertyName("payments")]
    public List<Payment> Payments { get; init; }

    //Default constructor:
    public FinanceAgreement() { }

    //Required constructor:
    public FinanceAgreement(string financingNumber, int customerId)
    {
        FinancingNumber = financingNumber;
        CustomerId = customerId;
    }

    //Full constructor:
    public FinanceAgreement(string financingNumber, decimal interestRate, DateTime lastPaymentDate, decimal monthlyPaymentAmount, decimal totalPaymentAmount, int customerId)
    {
        FinancingNumber = financingNumber;
        InterestRate = interestRate;
        LastPaymentDate = lastPaymentDate;
        MonthlyPaymentAmount = monthlyPaymentAmount;
        TotalPaymentAmount = totalPaymentAmount;
        CustomerId = customerId;
    }
}
