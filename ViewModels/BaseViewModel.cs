using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;

namespace Informatics.FinancingDepartmentClient.ViewModels;

/// <summary>
/// Base class for all view models.
/// It proveds a (`IsBusy`) property to indicate a loading state.
/// It also provides a (`Title`) property to set the title of the page.
/// </summary>


public partial class BaseViewModel : ObservableObject
{
    /// <summary>
    /// Indicates if a long-running operation is in progress.
    /// This prevents duplicate requests and can be used to show a loading indicator.
    /// </summary>
    [ObservableProperty]
    private bool isBusy;

    /// <summary>
    /// Title of the page. Can be used for UI binding.
    /// </summary>
    [ObservableProperty]
    private string title;
}
