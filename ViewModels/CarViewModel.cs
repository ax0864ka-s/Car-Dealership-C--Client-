using Informatics.FinancingDepartmentClient.Models;
using Informatics.FinancingDepartmentClient.Interfaces;
using Informatics.FinancingDepartmentClient.Pages;
using CommunityToolkit.Mvvm.Input;
using System.Collections.ObjectModel;


namespace Informatics.FinancingDepartmentClient.ViewModels;

public partial class CarViewModel : BaseViewModel
{
    // Private field for the service:
    private readonly ICarService _carService;

    // Public collection of cars:
    public ObservableCollection<Car> Cars { get; } = new();

    public CarViewModel(ICarService carService)
    {
        _carService = carService;
        Title = "Cars";
        RefreshCommand = new AsyncRelayCommand(LoadCarsAsync);
        OpenCarDetailsCommand = new RelayCommand<int>(OpenCarDetails);
    }

    // Commands:
    public IAsyncRelayCommand RefreshCommand { get; }
    public IRelayCommand<int> OpenCarDetailsCommand { get; }
    public IRelayCommand OpenAddCarCommand { get; }


    // Async method to load cars:
    private async Task LoadCarsAsync()
    {
        try
        {
            var cars = await _carService.GetAllCarsAsync();

            Cars.Clear();
            foreach (var car in cars)
            {
                Cars.Add(car);
            }
        }
        catch (Exception)
        {
            await Application.Current.Windows[0].Page.DisplayAlert("Error", "Failed to load cars. Check your connection to the web server.", "OK");
        }
    }

    private async void OpenCarDetails(int id)
    {
        await Shell.Current.GoToAsync($"{nameof(CarDetailsPage)}?carId={id}");
    }
}
