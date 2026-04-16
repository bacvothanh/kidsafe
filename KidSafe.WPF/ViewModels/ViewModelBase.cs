using CommunityToolkit.Mvvm.ComponentModel;

namespace KidSafe.WPF.ViewModels;

/// <summary>
/// Base view model with common functionality
/// </summary>
public abstract partial class ViewModelBase : ObservableObject
{
    [ObservableProperty]
    private bool _isBusy;

    [ObservableProperty]
    private string? _errorMessage;
}
