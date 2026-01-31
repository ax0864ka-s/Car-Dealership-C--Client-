using CommunityToolkit.Mvvm.Input;

namespace Informatics.FinancingDepartmentClient.ViewModels;

public partial class StartViewModel : BaseViewModel
{
    //Commands:
    public IRelayCommand OpenCarsCommand { get; }
    public IRelayCommand OpenCustomersCommand { get; }
    public IRelayCommand OpenFinanceAgreementsCommand { get; }

    public StartViewModel()
    {
        OpenCarsCommand = new RelayCommand(OpenCars);
        OpenCustomersCommand = new RelayCommand(OpenCustomers);
        OpenFinanceAgreementsCommand = new RelayCommand(OpenFinanceAgreements);
    }

    private async void OpenCars()
    {
        //Navigate to Cars page:
        await Shell.Current.GoToAsync("//carspage");
    }

    private async void OpenCustomers()
    {
        //Navigate to Customers page:
        await Shell.Current.GoToAsync("//customerspage");
    }

    private async void OpenFinanceAgreements()
    {
        //Navigate to Finance Agreements page:
        await Shell.Current.GoToAsync("//financeagreementspage");
    }
}
