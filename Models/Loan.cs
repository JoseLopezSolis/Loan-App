using SQLite;

namespace LoanTracker.Models;

public class Loan
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }

    [MaxLength(200)]
    public string BorrowerName { get; set; } = string.Empty;

    [MaxLength(50)]
    public string? Phone { get; set; }

    [MaxLength(100)]
    public string? Email { get; set; }

    public decimal Amount { get; set; }

    public decimal InterestRate { get; set; }

    public DateTime StartDate { get; set; } = DateTime.Today;

    public DateTime? NextDueDate { get; set; }

    [MaxLength(20)]
    public string PaymentFrequency { get; set; } = "Monthly";

    [MaxLength(1000)]
    public string? Notes { get; set; }

    public decimal TotalPaid { get; set; }

    public bool PaidOff { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.Now;

    // Computed properties (not stored in DB)
    [Ignore]
    public decimal TotalOwed => Amount + (Amount * InterestRate / 100m);

    [Ignore]
    public decimal RemainingBalance => Math.Max(0, TotalOwed - TotalPaid);

    [Ignore]
    public double ProgressPercent => TotalOwed > 0 ? (double)(TotalPaid / TotalOwed) * 100.0 : 0;

    [Ignore]
    public LoanStatus Status
    {
        get
        {
            if (PaidOff || RemainingBalance <= 0) return LoanStatus.Paid;
            if (NextDueDate.HasValue)
            {
                var daysUntilDue = (NextDueDate.Value.Date - DateTime.Today).Days;
                if (daysUntilDue < 0) return LoanStatus.Overdue;
                if (daysUntilDue <= 3) return LoanStatus.DueSoon;
            }
            return LoanStatus.Active;
        }
    }

    [Ignore]
    public int? DaysUntilDue => NextDueDate.HasValue
        ? (int?)(NextDueDate.Value.Date - DateTime.Today).Days
        : null;

    [Ignore]
    public string DueText
    {
        get
        {
            if (Status == LoanStatus.Paid) return "Fully paid";
            if (!NextDueDate.HasValue) return "No due date set";
            var days = DaysUntilDue!.Value;
            if (days < 0) return $"{Math.Abs(days)} days overdue";
            if (days == 0) return "Due today!";
            if (days <= 7) return $"Due in {days} day{(days > 1 ? "s" : "")}";
            return $"Due {NextDueDate.Value:MMM d, yyyy}";
        }
    }

    [Ignore]
    public string StatusColorHex => Status switch
    {
        LoanStatus.Paid => "#4CAF50",
        LoanStatus.Overdue => "#F44336",
        LoanStatus.DueSoon => "#FF9800",
        _ => "#2196F3"
    };

    [Ignore]
    public Color StatusColor => Color.FromArgb(StatusColorHex);
}

public enum LoanStatus
{
    Active,
    DueSoon,
    Overdue,
    Paid
}
