using Informatics.FinancingDepartmentClient.ViewModels;

namespace Informatics.FinancingDepartmentClient.Pages;

public partial class StartPage : ContentPage
{
	public StartPage(StartViewModel startViewModel)
	{
		InitializeComponent();
        BindingContext = startViewModel;
    }
}