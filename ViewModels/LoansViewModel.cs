using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using LoanTracker.Models;
using LoanTracker.Services;

namespace LoanTracker.ViewModels;

public partial class LoansViewModel : ObservableObject
{
    private readonly DatabaseService _db;

    [ObservableProperty]
    private ObservableCollection<Loan> loans = new();

    [ObservableProperty]
    private string searchQuery = string.Empty;

    [ObservableProperty]
    private string selectedFilter = "All";

    [ObservableProperty]
    private decimal totalOutstanding;

    [ObservableProperty]
    private decimal totalCollected;

    [ObservableProperty]
    private int overdueCount;

    [ObservableProperty]
    private int dueThisWeekCount;

    [ObservableProperty]
    private int activeCount;

    [ObservableProperty]
    private bool isRefreshing;

    [ObservableProperty]
    private bool isEmpty;

    private List<Loan> _allLoans = new();

    public string[] Filters { get; } = { "All", "Overdue", "Due Soon", "Active", "Paid" };

    public LoansViewModel(DatabaseService db)
    {
        _db = db;
    }

    [RelayCommand]
    public async Task LoadDataAsync()
    {
        try
        {
            _allLoans = await _db.GetAllLoansAsync();
            var stats = await _db.GetStatsAsync();

            TotalOutstanding = stats.TotalOutstanding;
            TotalCollected = stats.TotalCollected;
            OverdueCount = stats.OverdueCount;
            DueThisWeekCount = stats.DueThisWeekCount;
            ActiveCount = stats.ActiveCount;

            ApplyFilters();
        }
        finally
        {
            IsRefreshing = false;
        }
    }

    [RelayCommand]
    private async Task GoToAddLoan()
    {
        await Shell.Current.GoToAsync(nameof(Views.LoanFormPage));
    }

    [RelayCommand]
    private async Task GoToLoanDetail(Loan loan)
    {
        if (loan is null) return;
        await Shell.Current.GoToAsync($"{nameof(Views.LoanDetailPage)}?loanId={loan.Id}");
    }

    partial void OnSearchQueryChanged(string value) => ApplyFilters();
    partial void OnSelectedFilterChanged(string value) => ApplyFilters();

    private void ApplyFilters()
    {
        var filtered = _allLoans.AsEnumerable();

        // Search
        if (!string.IsNullOrWhiteSpace(SearchQuery))
        {
            var q = SearchQuery.ToLowerInvariant();
            filtered = filtered.Where(l =>
                l.BorrowerName.ToLowerInvariant().Contains(q) ||
                (l.Phone?.Contains(q) ?? false) ||
                (l.Email?.ToLowerInvariant().Contains(q) ?? false));
        }

        // Filter
        filtered = SelectedFilter switch
        {
            "Overdue" => filtered.Where(l => l.Status == LoanStatus.Overdue),
            "Due Soon" => filtered.Where(l => l.Status == LoanStatus.DueSoon),
            "Active" => filtered.Where(l => l.Status == LoanStatus.Active),
            "Paid" => filtered.Where(l => l.Status == LoanStatus.Paid),
            _ => filtered
        };

        // Sort: overdue first, then due soon, active, paid
        filtered = filtered.OrderBy(l => l.Status switch
        {
            LoanStatus.Overdue => 0,
            LoanStatus.DueSoon => 1,
            LoanStatus.Active => 2,
            LoanStatus.Paid => 3,
            _ => 4
        }).ThenBy(l => l.DaysUntilDue ?? int.MaxValue);

        Loans = new ObservableCollection<Loan>(filtered);
        IsEmpty = Loans.Count == 0 && _allLoans.Count == 0;
    }
}
