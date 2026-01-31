using Informatics.FinancingDepartmentClient.Models;
using Informatics.FinancingDepartmentClient.Interfaces;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace Informatics.FinancingDepartmentClient.ViewModels;

public partial class CustomerDetailsViewModel : BaseViewModel
{
    //Private field for service:
    private readonly ICustomerService _customerService;

    //Ccustomer property:
    [ObservableProperty]
    private Customer customer;

    //Commands:
    public IAsyncRelayCommand GoBackCommand { get; }

    //Constructor to inject services:
    public CustomerDetailsViewModel(ICustomerService customerService)
    {
        _customerService = customerService;

        //Commands:
        GoBackCommand = new AsyncRelayCommand(GoBackAsync);
    }

    //Async method to load customer:
    public async Task LoadCustomerAsync(int id)
    {
        //Try to load customer:
        try
        {
            //Load existing customer:
            Customer = await _customerService.GetCustomerByIdAsync(id);

            if (Customer == null)
            {
                await Application.Current.Windows[0].Page.DisplayAlert("Error", "Customer not found. Please check your connection to the web server.", "OK");
                await Shell.Current.GoToAsync("..");
            }
        }
        catch (Exception)
        {
            //Handle the exception:
            await Application.Current.Windows[0].Page.DisplayAlert("Error", "Failed to load customer. Please check your connection to the web server.", "OK");
        }
    }

    //Async method to go back:
    private async Task GoBackAsync()
    {
        //Navigate back to the customers page:
        await Shell.Current.GoToAsync("..");
    }
}
