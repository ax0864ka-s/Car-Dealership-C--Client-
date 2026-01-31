using Informatics.FinancingDepartmentClient.ViewModels;
using System.Diagnostics;
using System.Threading.Tasks;

namespace Informatics.FinancingDepartmentClient.Pages;

public partial class FinanceAgreementPage : ContentPage
{
	public FinanceAgreementPage(FinanceAgreementViewModel financeAgreementViewModel)
    {
        InitializeComponent();
        BindingContext = financeAgreementViewModel;
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        (BindingContext as FinanceAgreementViewModel)?.RefreshCommand.Execute(null);
    }
}