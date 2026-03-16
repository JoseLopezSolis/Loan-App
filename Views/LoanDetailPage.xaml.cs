using LoanTracker.ViewModels;

namespace LoanTracker.Views;

public partial class LoanDetailPage : ContentPage
{
    private readonly LoanDetailViewModel _vm;

    public LoanDetailPage(LoanDetailViewModel vm)
    {
        InitializeComponent();
        BindingContext = _vm = vm;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await _vm.LoadAsync();
    }
}
