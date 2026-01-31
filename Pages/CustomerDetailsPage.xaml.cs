using Informatics.FinancingDepartmentClient.ViewModels;

namespace Informatics.FinancingDepartmentClient.Pages;

[QueryProperty(nameof(CustomerId), "customerId")]
public partial class CustomerDetailsPage : ContentPage
{
    //Readonly view model:
    private readonly CustomerDetailsViewModel _viewModel;

    //Public property for the customer id:
    public int CustomerId { get; set; }

    public CustomerDetailsPage(CustomerDetailsViewModel customerDetailsViewModel)
    {
        InitializeComponent();

        //Set view model and binding context:
        BindingContext = _viewModel = customerDetailsViewModel;
    }

    protected override async void OnNavigatedTo(NavigatedToEventArgs args)
    {
        base.OnNavigatedTo(args);

        //If customer Id is valid (above 0), load the customer:
        if (CustomerId > 0)
        {
            await LoadCustomerAsync(CustomerId);
        }
    }

    private async Task LoadCustomerAsync(int customerId)
    {
        if (_viewModel != null)
        {
            await _viewModel.LoadCustomerAsync(customerId);
        }
    }
}