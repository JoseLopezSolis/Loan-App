using LoanTracker.Views;

namespace LoanTracker;

public partial class AppShell : Shell
{
    public AppShell()
    {
        InitializeComponent();

        Routing.RegisterRoute(nameof(LoanFormPage), typeof(LoanFormPage));
        Routing.RegisterRoute(nameof(LoanDetailPage), typeof(LoanDetailPage));
    }
}
