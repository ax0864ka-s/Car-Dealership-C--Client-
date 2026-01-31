using Informatics.FinancingDepartmentClient.Models;
using Informatics.FinancingDepartmentClient.Interfaces;
using Informatics.FinancingDepartmentClient.Pages;
using CommunityToolkit.Mvvm.Input;
using System.Collections.ObjectModel;

namespace Informatics.FinancingDepartmentClient.ViewModels;

public partial class CustomersViewModel : BaseViewModel
{
    //Private field for the service:
    private readonly ICustomerService _customerService;

    //Public collection of customers:
    public ObservableCollection<Customer> Customers { get; } = new();

    //Commands:
    public IAsyncRelayCommand RefreshCommand { get; }
    public IRelayCommand<int> OpenCustomerDetailsCommand { get; }
    public IRelayCommand OpenAddCustomerCommand { get; }

    //Constructor to inject the service:
    public CustomersViewModel(ICustomerService customerService)
    {
        _customerService = customerService;
        Title = "All Customers";

        RefreshCommand = new AsyncRelayCommand(LoadCustomersAsync);
        OpenCustomerDetailsCommand = new RelayCommand<int>(OpenCustomerDetails);

    }

    //Async method to load customers:
    private async Task LoadCustomersAsync()
    {
        //Try to load customers:
        try
        {
            var customers = await _customerService.GetCustomersAsync();

            Customers.Clear();
            foreach (var customer in customers)
            {
                Customers.Add(customer);
            }
        }
        catch (Exception)
        {
            //Handle the exception:
            await Application.Current.Windows[0].Page.DisplayAlert("Error", "Failed to load customers. Check your connection to the web server.", "OK");
        }
    }

    //Method to open the customer details page:
    private async void OpenCustomerDetails(int id)
    {
        await Shell.Current.GoToAsync($"{nameof(CustomerDetailsPage)}?customerId={id}");
    }
}
