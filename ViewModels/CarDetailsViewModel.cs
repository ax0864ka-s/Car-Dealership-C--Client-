using Informatics.FinancingDepartmentClient.Models;
using Informatics.FinancingDepartmentClient.Interfaces;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Diagnostics;

namespace Informatics.FinancingDepartmentClient.ViewModels;

public partial class CarDetailsViewModel : BaseViewModel
{
    // Private field for services:
    private readonly ICarService _carService;
    private readonly IFinanceAgreementService _financeAgreementService;

    // Private car property:
    [ObservableProperty]
    private Car car;

    // Private finance agreement property:
    [ObservableProperty]
    private FinanceAgreement financeAgreement;

    // Commands:
    public IAsyncRelayCommand SaveCarCommand { get; }
    public IAsyncRelayCommand DeleteCarCommand { get; }
    public IAsyncRelayCommand GoBackCommand { get; }
    public IRelayCommand EditCarCommand { get; }
    public IRelayCommand ViewCarCommand { get; }

    // Constructor to inject services:
    public CarDetailsViewModel(ICarService carService, IFinanceAgreementService financeAgreementService)
    {
        _carService = carService;
        _financeAgreementService = financeAgreementService;

        // Initialize commands:
        GoBackCommand = new AsyncRelayCommand(GoBackAsync);
    }

    // Async method to load car:
    public async Task LoadCarAsync(int id)
    {
        try
        {
            Car = await _carService.GetCarByIdAsync(id);

            if (Car == null)
            {
                await Application.Current.Windows[0].Page.DisplayAlert("Error", "Car not found. Please check your connection to the web server.", "OK");
                await Shell.Current.GoToAsync("..");
            }
            else if (Car.FinanceAgreementId != null)
            {
                FinanceAgreement = await _financeAgreementService.GetFinanceAgreementByIdAsync(Car.FinanceAgreementId.Value);
            }
            
        }
        catch (Exception)
        {
            await Application.Current.Windows[0].Page.DisplayAlert("Error", "Failed to load car. Please check your connection to the web server.", "OK");
        }
    }

    // Async method to go back:
    private async Task GoBackAsync()
    {
        // Navigate back to the cars page:
        await Shell.Current.GoToAsync("..");
    }
}
