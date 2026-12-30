using Microsoft.EntityFrameworkCore;
using PaymentCore.Domain.Entities;
using PaymentCore.Domain.Entities.Enums;
using PaymentCore.Infrastructure.Persistence;
using PaymentCore.Application.Statistics;

namespace PaymentCore.IntegrationTests;

[Collection("Database")]
public class StatisticServiceTests
{
    private readonly DbContextOptions<AppDbContext> _options;

    public StatisticServiceTests()
    {
        var connectionString = Environment.GetEnvironmentVariable("PAYMENTCORE_TEST_CONNECTION");

        var optionsBuilder = new DbContextOptionsBuilder<AppDbContext>();
        optionsBuilder.UseNpgsql(connectionString);

        _options = optionsBuilder.Options;
    }

    private async Task InitializeDatabaseAsync()
    {
        await using var db = new AppDbContext(_options);

        Console.WriteLine(db.Database.GetConnectionString());

        await db.Database.MigrateAsync();
    }

    [Fact]
    public async Task StatisticService_SuccessfulStatistic_ReturnsStatistic()
    {
        await InitializeDatabaseAsync();

        await using var db = new AppDbContext(_options);

        var user = new User("Алексей", "Алексеев", $"aleksey{Guid.NewGuid()}@test.local");
        var account = new Account(user.Id, "RUB");

        db.Users.Add(user);
        db.Accounts.Add(account);

        var septemberRecord = new LedgerEntry(account.Id, 100, LedgerEntryType.Payment, null, null);
        db.Entry(septemberRecord).Property(x => x.CreatedAt).CurrentValue = new DateTime(2026, 9, 2, 0, 0, 0, DateTimeKind.Utc);

        var octoberRecord = new LedgerEntry(account.Id, 100, LedgerEntryType.Payment, null, null);
        db.Entry(octoberRecord).Property(x => x.CreatedAt).CurrentValue = new DateTime(2026, 10, 1, 0, 0, 0, DateTimeKind.Utc);

        var novemberRecord = new LedgerEntry(account.Id, 100, LedgerEntryType.Payment, null, null);
        db.Entry(novemberRecord).Property(x => x.CreatedAt).CurrentValue = new DateTime(2026, 11, 1, 0, 0, 0, DateTimeKind.Utc);

        db.LedgerEntries.Add(septemberRecord);
        db.LedgerEntries.Add(octoberRecord);
        db.LedgerEntries.Add(novemberRecord);
        
        await db.SaveChangesAsync();

        await using var newDb = new AppDbContext(_options);

        var service = new StatisticService(newDb);
        var startDate = new DateOnly(2026,9,1);
        var endDate = new DateOnly(2026, 12, 31);
        var statistic = await service.GetMonthlyExpensesAsync(account.Id, startDate, endDate);

        Assert.Equal(4, statistic.Count);
        Assert.Equal(100, statistic[0].TotalAmount);
        Assert.Equal(100, statistic[1].TotalAmount);
        Assert.Equal(100, statistic[2].TotalAmount);
        Assert.Equal(0, statistic[3].TotalAmount);
        Assert.Equal(300, statistic.Sum(x => x.TotalAmount));
    }

    [Fact]
    public async Task StattisticService_EmptyStatistic_ReturnsEmptyStatistic()
    {
        await InitializeDatabaseAsync();

        await using var db = new AppDbContext(_options);

        var user = new User("Сергей", "Сергеев", $"sergey{Guid.NewGuid()}@test.local");
        var account = new Account(user.Id, "RUB");

        db.Users.Add(user);
        db.Accounts.Add(account);

        await db.SaveChangesAsync();

        await using var newDb = new AppDbContext(_options);

        var service = new StatisticService(newDb);
        var startDate = new DateOnly(2026, 9, 1);
        var endDate = new DateOnly(2026, 11, 1);
        var statistic = await service.GetMonthlyExpensesAsync(account.Id, startDate, endDate);

        Assert.Equal(3, statistic.Count);
        Assert.Equal(0, statistic.Sum(x => x.TotalAmount));
        Assert.Equal(0, statistic[0].TotalAmount);
        Assert.Equal(0, statistic[1].TotalAmount);
        Assert.Equal(0, statistic[2].TotalAmount);
    }

    [Fact]
    public async Task StatisticService_InvalidDateRange_ThrowsArgumentException()
    {
        await InitializeDatabaseAsync();

        await using var db = new AppDbContext(_options);

        var user = new User("Иван", "Иванов", $"ivan{Guid.NewGuid()}@test.local");
        var account = new Account(user.Id, "RUB");

        db.Users.Add(user);
        db.Accounts.Add(account);
        await db.SaveChangesAsync();

        await using var newDb = new AppDbContext(_options);

        var service = new StatisticService(newDb);
        var startDate = new DateOnly(2026, 12, 1);
        var endDate = new DateOnly(2026, 11, 1);
        
        await Assert.ThrowsAsync<ArgumentException>(async () => await service.GetMonthlyExpensesAsync(account.Id, startDate, endDate));

    }

    [Fact]
    public async Task StatisticService_TypeFiltering_ReturnsOnlyPayments()
    {
        await InitializeDatabaseAsync();

        await using var db = new AppDbContext(_options);

        var user = new User("Петр", "Петров", $"petr{Guid.NewGuid()}@test.local");
        var account = new Account(user.Id, "RUB");

        db.Users.Add(user);
        db.Accounts.Add(account);
        await db.SaveChangesAsync();

        var paymentRecord = new LedgerEntry(account.Id, 100, LedgerEntryType.Payment, null, null);
        db.Entry(paymentRecord).Property(x => x.CreatedAt).CurrentValue = new DateTime(2026, 9, 2, 0, 0, 0, DateTimeKind.Utc);
        var transferRecord = new LedgerEntry(account.Id, 200, LedgerEntryType.Transfer, null, null);
        db.Entry(transferRecord).Property(x => x.CreatedAt).CurrentValue = new DateTime(2026, 9, 2, 0, 0, 0, DateTimeKind.Utc);
        var refundRecord = new LedgerEntry(account.Id, 300, LedgerEntryType.Refund, null, null);
        db.Entry(refundRecord).Property(x => x.CreatedAt).CurrentValue = new DateTime(2026, 9, 2, 0, 0, 0, DateTimeKind.Utc);

        db.LedgerEntries.Add(paymentRecord);
        db.LedgerEntries.Add(transferRecord);
        db.LedgerEntries.Add(refundRecord);
        await db.SaveChangesAsync();

        await using var newDb = new AppDbContext(_options);

        var service = new StatisticService(newDb);
        var startDate = new DateOnly(2026, 1, 1);
        var endDate = new DateOnly(2026, 12, 31);
        var statistic = await service.GetMonthlyExpensesAsync(account.Id, startDate, endDate);
        
        Assert.Equal(12, statistic.Count);
        Assert.Equal(100, statistic.Sum(x => x.TotalAmount));
        Assert.Equal(100, statistic[8].TotalAmount);

    }
}