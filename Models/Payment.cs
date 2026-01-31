using System.Text.Json.Serialization;

namespace Informatics.FinancingDepartmentClient.Models;

public class Payment
{
    //Properties from the API:
    [JsonPropertyName("id")]
    public int Id { get; init; }

    [JsonPropertyName("date")]
    public DateTime Date { get; init; }

    [JsonPropertyName("amount")]
    public decimal Amount { get; init; }

    [JsonPropertyName("financeAgreement")]
    public int FinanceAgreementId { get; init; }

    [JsonIgnore]
    public FinanceAgreement FinanceAgreement { get; init; }

    //Default constructor:
    public Payment() { }

    //Required constructor:
    public Payment(DateTime date, decimal amount, FinanceAgreement financeAgreement)
    {
        Date = date;
        Amount = amount;
        FinanceAgreement = financeAgreement;
    }

    //Full constructor:
    public Payment(int id, DateTime date, decimal amount, FinanceAgreement financeAgreement)
    {
        Id = id;
        Date = date;
        Amount = amount;
        FinanceAgreement = financeAgreement;
    }
}
