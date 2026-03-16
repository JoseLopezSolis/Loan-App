using SQLite;

namespace LoanTracker.Models;

public class Payment
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }

    [Indexed]
    public int LoanId { get; set; }

    public decimal Amount { get; set; }

    [MaxLength(500)]
    public string? Note { get; set; }

    public DateTime Date { get; set; } = DateTime.Today;

    public DateTime CreatedAt { get; set; } = DateTime.Now;
}
