using SQLite;
using LoanTracker.Models;

namespace LoanTracker.Services;

public class DatabaseService
{
    private SQLiteAsyncConnection? _db;
    private readonly string _dbPath;

    public DatabaseService()
    {
        _dbPath = Path.Combine(FileSystem.AppDataDirectory, "loantracker.db3");
    }

    private async Task<SQLiteAsyncConnection> GetConnectionAsync()
    {
        if (_db is not null)
            return _db;

        _db = new SQLiteAsyncConnection(_dbPath, SQLiteOpenFlags.ReadWrite | SQLiteOpenFlags.Create | SQLiteOpenFlags.SharedCache);
        await _db.CreateTableAsync<Loan>();
        await _db.CreateTableAsync<Payment>();
        return _db;
    }

    // ── Loans ──

    public async Task<List<Loan>> GetAllLoansAsync()
    {
        var db = await GetConnectionAsync();
        return await db.Table<Loan>().OrderByDescending(l => l.CreatedAt).ToListAsync();
    }

    public async Task<Loan?> GetLoanAsync(int id)
    {
        var db = await GetConnectionAsync();
        return await db.Table<Loan>().FirstOrDefaultAsync(l => l.Id == id);
    }

    public async Task<int> SaveLoanAsync(Loan loan)
    {
        var db = await GetConnectionAsync();
        if (loan.Id != 0)
        {
            await db.UpdateAsync(loan);
            return loan.Id;
        }
        else
        {
            await db.InsertAsync(loan);
            return loan.Id;
        }
    }

    public async Task DeleteLoanAsync(int id)
    {
        var db = await GetConnectionAsync();
        await db.DeleteAsync<Loan>(id);
        // Also delete all payments for this loan
        await db.ExecuteAsync("DELETE FROM Payment WHERE LoanId = ?", id);
    }

    // ── Payments ──

    public async Task<List<Payment>> GetPaymentsForLoanAsync(int loanId)
    {
        var db = await GetConnectionAsync();
        return await db.Table<Payment>()
            .Where(p => p.LoanId == loanId)
            .OrderByDescending(p => p.Date)
            .ToListAsync();
    }

    public async Task RecordPaymentAsync(Payment payment)
    {
        var db = await GetConnectionAsync();
        await db.InsertAsync(payment);

        // Update loan totals
        var loan = await GetLoanAsync(payment.LoanId);
        if (loan is not null)
        {
            loan.TotalPaid += payment.Amount;
            if (loan.TotalPaid >= loan.TotalOwed)
                loan.PaidOff = true;
            await db.UpdateAsync(loan);
        }
    }

    // ── Stats ──

    public async Task<DashboardStats> GetStatsAsync()
    {
        var loans = await GetAllLoansAsync();
        var stats = new DashboardStats();

        foreach (var loan in loans)
        {
            if (loan.Status != LoanStatus.Paid)
            {
                stats.TotalOutstanding += loan.RemainingBalance;
                stats.ActiveCount++;

                if (loan.Status == LoanStatus.Overdue)
                    stats.OverdueCount++;

                if (loan.DaysUntilDue.HasValue && loan.DaysUntilDue.Value >= 0 && loan.DaysUntilDue.Value <= 7)
                    stats.DueThisWeekCount++;
            }

            stats.TotalCollected += loan.TotalPaid;
        }

        return stats;
    }
}

public class DashboardStats
{
    public decimal TotalOutstanding { get; set; }
    public decimal TotalCollected { get; set; }
    public int ActiveCount { get; set; }
    public int OverdueCount { get; set; }
    public int DueThisWeekCount { get; set; }
}
