using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using LoanTracker.Models;
using LoanTracker.Services;

namespace LoanTracker.ViewModels;

[QueryProperty(nameof(LoanId), "loanId")]
public partial class LoanFormViewModel : ObservableObject
{
    private readonly DatabaseService _db;

    [ObservableProperty] private int loanId;
    [ObservableProperty] private string borrowerName = string.Empty;
    [ObservableProperty] private string? phone;
    [ObservableProperty] private string? email;
    [ObservableProperty] private string amount = string.Empty;
    [ObservableProperty] private string interestRate = "0";
    [ObservableProperty] private DateTime startDate = DateTime.Today;
    [ObservableProperty] private DateTime? nextDueDate;
    [ObservableProperty] private string paymentFrequency = "Monthly";
    [ObservableProperty] private string? notes;
    [ObservableProperty] private bool isEditing;
    [ObservableProperty] private string pageTitle = "New Loan";

    public string[] Frequencies { get; } = { "Weekly", "Bi-weekly", "Monthly", "Custom" };

    public LoanFormViewModel(DatabaseService db)
    {
        _db = db;
    }

    partial void OnLoanIdChanged(int value)
    {
        if (value > 0)
            _ = LoadLoanAsync(value);
    }

    private async Task LoadLoanAsync(int id)
    {
        var loan = await _db.GetLoanAsync(id);
        if (loan is null) return;

        IsEditing = true;
        PageTitle = "Edit Loan";
        BorrowerName = loan.BorrowerName;
        Phone = loan.Phone;
        Email = loan.Email;
        Amount = loan.Amount.ToString("F2");
        InterestRate = loan.InterestRate.ToString("F1");
        StartDate = loan.StartDate;
        NextDueDate = loan.NextDueDate;
        PaymentFrequency = loan.PaymentFrequency;
        Notes = loan.Notes;
    }

    [RelayCommand]
    private async Task SaveAsync()
    {
        if (string.IsNullOrWhiteSpace(BorrowerName) || !decimal.TryParse(Amount, out var amt))
        {
            await Shell.Current.DisplayAlert("Missing Info", "Please enter at least the borrower name and loan amount.", "OK");
            return;
        }

        decimal.TryParse(InterestRate, out var rate);

        Loan loan;
        if (IsEditing)
        {
            loan = await _db.GetLoanAsync(LoanId) ?? new Loan();
        }
        else
        {
            loan = new Loan();
        }

        loan.BorrowerName = BorrowerName.Trim();
        loan.Phone = Phone?.Trim();
        loan.Email = Email?.Trim();
        loan.Amount = amt;
        loan.InterestRate = rate;
        loan.StartDate = StartDate;
        loan.NextDueDate = NextDueDate;
        loan.PaymentFrequency = PaymentFrequency;
        loan.Notes = Notes?.Trim();

        await _db.SaveLoanAsync(loan);
        await Shell.Current.GoToAsync("..");
    }

    [RelayCommand]
    private async Task DeleteAsync()
    {
        if (!IsEditing) return;

        bool confirm = await Shell.Current.DisplayAlert(
            "Delete Loan",
            $"Are you sure you want to delete the loan for {BorrowerName}? This cannot be undone.",
            "Delete", "Cancel");

        if (!confirm) return;

        await _db.DeleteLoanAsync(LoanId);
        await Shell.Current.GoToAsync("../..");
    }

    [RelayCommand]
    private async Task CancelAsync()
    {
        await Shell.Current.GoToAsync("..");
    }
}
