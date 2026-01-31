using CommunityToolkit.Mvvm.Input;
using System.Collections.ObjectModel;
using Informatics.FinancingDepartmentClient.Pages;
using Informatics.FinancingDepartmentClient.Models;
using Informatics.FinancingDepartmentClient.Interfaces;

namespace Informatics.FinancingDepartmentClient.ViewModels;

public partial class FinanceAgreementViewModel : BaseViewModel
{
    //Private field for the service:
    private readonly IFinanceAgreementService _financeAgreementService;

    //Public collection of finance agreements:
    public ObservableCollection<FinanceAgreement> FinanceAgreements { get; } = new();

    //Commands:
    public IAsyncRelayCommand RefreshCommand { get; }
    public IRelayCommand<int> OpenFinanceAgreementDetailsCommand { get; }
    public IRelayCommand OpenAddFinanceAgreementCommand { get; }

    //Constructor to inject the services:
    public FinanceAgreementViewModel(IFinanceAgreementService financeAgreementService)
    {
        _financeAgreementService = financeAgreementService;
        
        Title = "All Finance Agreements";

        RefreshCommand = new AsyncRelayCommand(LoadFinanceAgreementsAsync);
        OpenFinanceAgreementDetailsCommand = new RelayCommand<int>(OpenFinanceAgreementDetails);
    }

    //Async method to load finance agreements:
    private async Task LoadFinanceAgreementsAsync()
    {

        //Try to load finance agreements:
        try
        {
            var financeAgreements = await _financeAgreementService.GetFinanceAgreementsAsync();

            FinanceAgreements.Clear();
            foreach (var financeAgreement in financeAgreements)
            {
                FinanceAgreements.Add(financeAgreement);
            }
        }
        catch (Exception)
        {
            await Application.Current.Windows[0].Page.DisplayAlert("Error", "Failed to load finance agreements. Check your connection to the web server.", "OK");
        }
    }

    //Method to open the finance agreement details page:
    private async void OpenFinanceAgreementDetails(int id)
    {
        await Shell.Current.GoToAsync($"{nameof(FinanceAgreementDetailsPage)}?financeAgreementId={id}");
    }
}