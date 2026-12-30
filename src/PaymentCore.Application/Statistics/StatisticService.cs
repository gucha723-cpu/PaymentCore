using PaymentCore.Application.Abstractions;
using PaymentCore.Domain.Entities.Enums;
using Microsoft.EntityFrameworkCore;
namespace PaymentCore.Application.Statistics;

public class StatisticService : IStatisticService
{
    private readonly IAppDbContext _db;

    public StatisticService(IAppDbContext db)
    {
        _db = db;
    }

    public async Task<List<MonthlyExpense>> GetMonthlyExpensesAsync(Guid accountId, DateOnly startDate, DateOnly endDate)
    {

        if(startDate > endDate)
        {
            throw new ArgumentException("Некорректная дата.");
        }
        
        var account = await _db.Accounts.FindAsync(accountId);
        if(account == null)
        {
            throw new KeyNotFoundException("Счет не найден");
        }

        var expenses = await _db.LedgerEntries.Where(e => e.BaseAccountId == accountId &&  e.LedgerEntryType == LedgerEntryType.Payment && e.CreatedAt >= startDate.ToDateTime(TimeOnly.MinValue, DateTimeKind.Utc) && e.CreatedAt < endDate.AddDays(1).ToDateTime(TimeOnly.MinValue, DateTimeKind.Utc))
        .GroupBy(x => new {x.CreatedAt.Year, x.CreatedAt.Month})
        .Select(g => new MonthlyExpense(g.Key.Year, g.Key.Month, g.Sum(x => x.Amount))).ToListAsync();
        DateOnly currentDate = new DateOnly(startDate.Year, startDate.Month, 1);

        
       List<MonthlyExpense> monthlyExpenses = new List<MonthlyExpense>();

       while(currentDate <= endDate)
        {
            monthlyExpenses.Add(new MonthlyExpense(currentDate.Year, currentDate.Month, 0));
            currentDate = currentDate.AddMonths(1);
            
        }

        foreach (var expense in expenses)
        {
            
            var index = monthlyExpenses.FindIndex(i => i.Year == expense.Year && i.Month == expense.Month);

            if(index == -1)
            {
                throw new Exception("Не удалось найти запись");
            }

            var newMonthlyExpenses = new MonthlyExpense(monthlyExpenses[index].Year, monthlyExpenses[index].Month, expense.TotalAmount);


            monthlyExpenses[index] = newMonthlyExpenses;
        }

        return monthlyExpenses;

    }
}