using Informatics.FinancingDepartmentClient.ViewModels;
using Maui.NullableDateTimePicker;

namespace Informatics.FinancingDepartmentClient.Pages;

[QueryProperty(nameof(FinanceAgreementId), "financeAgreementId")]
public partial class FinanceAgreementDetailsPage : ContentPage
{
    private readonly FinanceAgreementDetailsViewModel _viewModel;

    public int FinanceAgreementId { get; set; }

    public FinanceAgreementDetailsPage(FinanceAgreementDetailsViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = _viewModel = viewModel;
    }

    protected override async void OnNavigatedTo(NavigatedToEventArgs args)
    {
        base.OnNavigatedTo(args);
        if (FinanceAgreementId > 0)
        {
            await LoadFinanceAgreementAsync(FinanceAgreementId);
        }
    }

    private async Task LoadFinanceAgreementAsync(int financeAgreementId)
    {
        if (_viewModel != null)
        {
            await _viewModel.LoadFinanceAgreementAsync(financeAgreementId);
        }
    }
}
