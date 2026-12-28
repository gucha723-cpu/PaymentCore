namespace PaymentCore.Application.Statistics;

public interface IStatisticService
{
    Task<List<MonthlyExpense>> GetMonthlyExpensesAsync(Guid accountId, DateOnly startDate, DateOnly endDate);
}