using Informatics.FinancingDepartmentClient.ViewModels;
using System.Diagnostics;
using System.Threading.Tasks;

namespace Informatics.FinancingDepartmentClient.Pages;

public partial class CustomersPage : ContentPage
{
	public CustomersPage(CustomersViewModel customersViewModel)
    {
        InitializeComponent();
        BindingContext = customersViewModel;
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        (BindingContext as CustomersViewModel)?.RefreshCommand.Execute(null);
    }
}