using Informatics.FinancingDepartmentClient.Interfaces;
using Informatics.FinancingDepartmentClient.Models;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace Informatics.FinancingDepartmentClient.ViewModels;

public partial class FinanceAgreementDetailsViewModel : BaseViewModel
{
    //Private field for services:
    private readonly IFinanceAgreementService _financeAgreementService;
    private readonly ICustomerService _customerService;

    //Finance agreement property:
    [ObservableProperty]
    private FinanceAgreement financeAgreement;

    //Customer property:
    [ObservableProperty]
    private Customer customer;

    public IAsyncRelayCommand GoBackCommand { get; }

    //Constructor to inject services:
    public FinanceAgreementDetailsViewModel(IFinanceAgreementService financeAgreementService, ICustomerService customerService)
    {
        _financeAgreementService = financeAgreementService;
        _customerService = customerService;

        //Initialize commands:
        GoBackCommand = new AsyncRelayCommand(GoBackAsync);
    }

    //Async method to load finance agreement:
    public async Task LoadFinanceAgreementAsync(int id)
    {
        //Try to load finance agreement:
        try
        {
            //Load existing finance agreement:
            FinanceAgreement = await _financeAgreementService.GetFinanceAgreementByIdAsync(id);

            if (FinanceAgreement == null)
            {
                await Application.Current.Windows[0].Page.DisplayAlert("Error", "Financing agreement not found. Please check your connection to the web server.", "OK");
                await Shell.Current.GoToAsync("..");
            }
            else
            {
                Customer = await _customerService.GetCustomerByIdAsync(FinanceAgreement.CustomerId);
            }
        }
        catch (Exception)
        {
            await Application.Current.Windows[0].Page.DisplayAlert("Error", "Failed to load financing agreement. Please check your connection to the web server.", "OK");
        }
    }

    //Async method to go back:
    private async Task GoBackAsync()
    {
        //Navigate back to the finance agreement page:
        await Shell.Current.GoToAsync("..");
    }
}
