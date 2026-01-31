using Informatics.FinancingDepartmentClient.ViewModels;

namespace Informatics.FinancingDepartmentClient.Pages;

public partial class CarPage : ContentPage
{
    public CarPage(CarViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        var viewModel = BindingContext as CarViewModel;
        viewModel?.RefreshCommand.Execute(null);
    }
}
