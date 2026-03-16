using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using LoanTracker.Models;
using LoanTracker.Services;

namespace LoanTracker.ViewModels;

[QueryProperty(nameof(LoanId), "loanId")]
public partial class LoanDetailViewModel : ObservableObject
{
    private readonly DatabaseService _db;

    [ObservableProperty] private int loanId;
    [ObservableProperty] private Loan? loan;
    [ObservableProperty] private ObservableCollection<Payment> payments = new();
    [ObservableProperty] private string paymentAmount = string.Empty;
    [ObservableProperty] private string? paymentNote;
    [ObservableProperty] private bool canPay;

    public LoanDetailViewModel(DatabaseService db)
    {
        _db = db;
    }

    partial void OnLoanIdChanged(int value)
    {
        if (value > 0)
            _ = LoadAsync();
    }

    [RelayCommand]
    public async Task LoadAsync()
    {
        if (LoanId <= 0) return;

        Loan = await _db.GetLoanAsync(LoanId);
        var paymentList = await _db.GetPaymentsForLoanAsync(LoanId);
        Payments = new ObservableCollection<Payment>(paymentList);
        CanPay = Loan?.Status != LoanStatus.Paid;
    }

    [RelayCommand]
    private async Task RecordPaymentAsync()
    {
        if (Loan is null || !decimal.TryParse(PaymentAmount, out var amt) || amt <= 0)
        {
            await Shell.Current.DisplayAlert("Invalid", "Please enter a valid payment amount.", "OK");
            return;
        }

        var payment = new Payment
        {
            LoanId = LoanId,
            Amount = amt,
            Note = PaymentNote?.Trim(),
            Date = DateTime.Today
        };

        await _db.RecordPaymentAsync(payment);

        PaymentAmount = string.Empty;
        PaymentNote = null;

        await LoadAsync();
    }

    [RelayCommand]
    private async Task GoToEditAsync()
    {
        await Shell.Current.GoToAsync($"{nameof(Views.LoanFormPage)}?loanId={LoanId}");
    }

    [RelayCommand]
    private async Task GoBackAsync()
    {
        await Shell.Current.GoToAsync("..");
    }

    [RelayCommand]
    private async Task CallBorrowerAsync()
    {
        if (Loan?.Phone is null) return;
        try
        {
            PhoneDialer.Default.Open(Loan.Phone);
        }
        catch
        {
            await Shell.Current.DisplayAlert("Error", "Unable to make phone call on this device.", "OK");
        }
    }
}
