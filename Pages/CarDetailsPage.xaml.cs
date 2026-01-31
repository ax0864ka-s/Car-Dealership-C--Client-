using Informatics.FinancingDepartmentClient.ViewModels;

namespace Informatics.FinancingDepartmentClient.Pages;

[QueryProperty(nameof(CarId), "carId")]
public partial class CarDetailsPage : ContentPage
{
    private readonly CarDetailsViewModel _viewModel;

    public int CarId { get; set; }

    public CarDetailsPage(CarDetailsViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = _viewModel = viewModel;
    }

    protected override async void OnNavigatedTo(NavigatedToEventArgs args)
    {
        base.OnNavigatedTo(args);
        if (CarId > 0)
        {
            await LoadCarAsync(CarId);
        }
    }

    private async Task LoadCarAsync(int carId)
    {
        if (_viewModel != null)
        {
            await _viewModel.LoadCarAsync(carId);
        }
    }
}
