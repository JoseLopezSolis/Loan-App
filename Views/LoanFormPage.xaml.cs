using LoanTracker.ViewModels;

namespace LoanTracker.Views;

public partial class LoanFormPage : ContentPage
{
    public LoanFormPage(LoanFormViewModel vm)
    {
        InitializeComponent();
        BindingContext = vm;
    }
}
