using Microsoft.EntityFrameworkCore;
using PaymentCore.Application.Accounts;
using PaymentCore.Application.Ledger;
using PaymentCore.Application.Transfers;
using PaymentCore.Domain.Entities;
using PaymentCore.Domain.Entities.Enums;
using PaymentCore.Infrastructure.Persistence;

namespace PaymentCore.IntegrationTests;

[Collection("Database")]
public class LedgerServiceTests
{
    private readonly DbContextOptions<AppDbContext> _options;
    public LedgerServiceTests()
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
    public async Task GetHistoryAsync_Transfer_ReturnsBothEntriesAndCounterparties()
    {
        await InitializeDatabaseAsync();

        await using var db = new AppDbContext(_options);

        var user1 = new User("Иван", "Иванов", $"ivan{Guid.NewGuid()}@test.local");
        var user2 = new User("Пётр", "Петров", $"petr{Guid.NewGuid()}@test.local");

        var from = new Account(user1.Id, "RUB");
        var to = new Account(user2.Id, "RUB");

        from.Deposit(1000);

        db.Users.Add(user1);
        db.Users.Add(user2);
        db.Accounts.Add(from);
        db.Accounts.Add(to);
        await db.SaveChangesAsync();

        var transferService = new TransferService(db);
        var transferRequest = new TransferRequest(from.Id, to.Id, 600);

        await transferService.TransferAsync(transferRequest);

        await using var newDb = new AppDbContext(_options);

        var ledgerService = new LedgerService(newDb);

        var actualFrom = await newDb.Accounts.FindAsync(from.Id);
        Assert.NotNull(actualFrom);

        var actualTo = await newDb.Accounts.FindAsync(to.Id);
        Assert.NotNull(actualTo);

        var ledgerFrom = await ledgerService.GetHistoryAsync(actualFrom.Id);
        var ledgerTo = await ledgerService.GetHistoryAsync(actualTo.Id);

        Assert.Single(ledgerFrom.Items);
        Assert.Single(ledgerTo.Items);

        Assert.Equal(-600, ledgerFrom.Items[0].Amount);
        Assert.Equal(600, ledgerTo.Items[0].Amount);

        Assert.Equal("Пётр П", ledgerFrom.Items[0].CounterpartyName);
        Assert.Equal("Иван И", ledgerTo.Items[0].CounterpartyName);

    }

    [Fact]
    public async Task GetHistoryAsync_Deposit_ReturnsEntryWithoutCounterparty()
    {
        await InitializeDatabaseAsync();

        await using var db = new AppDbContext(_options);

        var user = new User("Алексей", "Алексеев", $"aleksey{Guid.NewGuid()}@test.local");
        var account = new Account(user.Id, "RUB");

        var service = new AccountService(db);
        var request = new DepositRequest(1000);

        db.Users.Add(user);
        db.Accounts.Add(account);
        await db.SaveChangesAsync();

        await service.DepositAsync(account.Id, request);

        await using var newDb = new AppDbContext(_options);

        var actualAccount = await newDb.Accounts.FindAsync(account.Id);
        Assert.NotNull(actualAccount);

        Assert.Equal(1000, actualAccount.Balance);

        var ledger = new LedgerService(newDb);

        var actualLedger = await ledger.GetHistoryAsync(actualAccount.Id);
        Assert.NotNull(actualLedger);

        Assert.Single(actualLedger.Items);

        Assert.Equal(LedgerEntryType.Deposit, actualLedger.Items[0].LedgerEntryType);

        Assert.Null(actualLedger.Items[0].CounterpartyName);

        
    }

    [Fact]
    public async Task GetHistoryAsync_EmptyHistory_ReturnsEmptyList()
    {
        await InitializeDatabaseAsync();

        await using var db = new AppDbContext(_options);

        var user = new User("Александр", "Александров", $"sasha{Guid.NewGuid()}@test.local");
        var account = new Account(user.Id, "RUB");

        db.Users.Add(user);
        db.Accounts.Add(account);
        await db.SaveChangesAsync();

        var service = new LedgerService(db);
        var ledger = await service.GetHistoryAsync(account.Id);

        Assert.Empty(ledger.Items);
    }

    [Fact]
    public async Task GetHistoryAsync_FirstPage_Returns50Entries()
    {
        await InitializeDatabaseAsync();

        await using var db = new AppDbContext(_options);

        var user = new User("Сергей", "Сергеев", $"sergey{Guid.NewGuid()}@test.local");
        var account = new Account(user.Id, "RUB");

        db.Users.Add(user);
        db.Accounts.Add(account);
        await db.SaveChangesAsync();

        List<LedgerEntry> ledgerEntries = new List<LedgerEntry>();

        for(int i = 0; i < 70; i++)
        {
            var entry = new LedgerEntry(account.Id, 100, LedgerEntryType.Deposit, null);
            ledgerEntries.Add(entry);
        }
        db.LedgerEntries.AddRange(ledgerEntries);
        await db.SaveChangesAsync();

        await using var newDb = new AppDbContext(_options);

        var newService = new LedgerService(newDb);
        var newLedger = await newService.GetHistoryAsync(account.Id);

        Assert.Equal(50, newLedger.Items.Count);
        Assert.Equal(1, newLedger.Page);
        Assert.Equal(50, newLedger.PageSize);
        Assert.True(newLedger.HasMore);

    }

    [Fact]
    public async Task GetHistoryAsync_SecondPage_ReturnsRemaining20Entries()
    {
        await InitializeDatabaseAsync();

        await using var db = new AppDbContext(_options);

        var user = new User("Артем","Артемов", $"artem{Guid.NewGuid()}@test.local");
        var account = new Account(user.Id, "RUB");

        db.Users.Add(user);
        db.Accounts.Add(account);
        await db.SaveChangesAsync();

        List<LedgerEntry> ledgerEntries = new List<LedgerEntry>();

        for(int i = 0; i < 70; i++)
        {
            var entry = new LedgerEntry(account.Id, 100, LedgerEntryType.Deposit, null);
            ledgerEntries.Add(entry);
        }

        db.LedgerEntries.AddRange(ledgerEntries);
        await db.SaveChangesAsync();

        await using var newDb = new AppDbContext(_options);

        var service = new LedgerService(newDb);
        var ledger = await service.GetHistoryAsync(account.Id, 2, 50);

        Assert.Equal(20, ledger.Items.Count);
        Assert.Equal(2, ledger.Page);
        Assert.Equal(50, ledger.PageSize);
        Assert.False(ledger.HasMore);

    }

    [Fact]
    public async Task GetHistoryAsync_NegativePage_ReturnsFirstPage()
    {
        await InitializeDatabaseAsync();

        await using var db = new AppDbContext(_options);

        var user = new User("Даниил", "Даниилов", $"danil{Guid.NewGuid()}@test.local");
        var account = new Account(user.Id, "RUB");

        db.Users.Add(user);
        db.Accounts.Add(account);
        await db.SaveChangesAsync();

        List<LedgerEntry> ledgerEntries = new List<LedgerEntry>();

        for(int i = 0; i < 70; i++)
        {
            var entry = new LedgerEntry(account.Id, 100, LedgerEntryType.Deposit, null);
            ledgerEntries.Add(entry);
        }

        db.LedgerEntries.AddRange(ledgerEntries);
        await db.SaveChangesAsync();

        await using var newDb = new AppDbContext(_options);

        var service = new LedgerService(newDb);
        var ledger = await service.GetHistoryAsync(account.Id, -1, 50);

        Assert.Equal(50, ledger.Items.Count);
        Assert.Equal(1, ledger.Page);
        Assert.Equal(50, ledger.PageSize);
        Assert.True(ledger.HasMore);
    }

    [Fact]
    public async Task GetHistoryAsync_NegativePageSize_ReturnsDefaultPageSize()
    {
        await InitializeDatabaseAsync();

        await using var db = new AppDbContext(_options);

        var user = new User("Даниил", "Даниилов", $"danil{Guid.NewGuid()}@test.local");
        var account = new Account(user.Id, "RUB");

        db.Users.Add(user);
        db.Accounts.Add(account);
        await db.SaveChangesAsync();

        List<LedgerEntry> ledgerEntries = new List<LedgerEntry>();

        for(int i = 0; i < 70; i++)
        {
            var entry = new LedgerEntry(account.Id, 100, LedgerEntryType.Deposit, null);
            ledgerEntries.Add(entry);
        }

        db.LedgerEntries.AddRange(ledgerEntries);
        await db.SaveChangesAsync();

        await using var newDb = new AppDbContext(_options);

        var service = new LedgerService(newDb);
        var ledger = await service.GetHistoryAsync(account.Id, 1, -1);

        Assert.Equal(50, ledger.Items.Count);
        Assert.Equal(1, ledger.Page);
        Assert.Equal(50, ledger.PageSize);
        Assert.True(ledger.HasMore);
    }

    [Fact]
    public async Task GetHistoryAsync_ExceedingPageSize_ReturnsMaxPageSize()
    {
        await InitializeDatabaseAsync();

        await using var db = new AppDbContext(_options);

        var user = new User("Даниил", "Даниилов", $"danil{Guid.NewGuid()}@test.local");
        var account = new Account(user.Id, "RUB");

        db.Users.Add(user);
        db.Accounts.Add(account);
        await db.SaveChangesAsync();

        List<LedgerEntry> ledgerEntries = new List<LedgerEntry>();

        for(int i = 0; i < 150; i++)
        {
            var entry = new LedgerEntry(account.Id, 100, LedgerEntryType.Deposit, null);
            ledgerEntries.Add(entry);
        }

        db.LedgerEntries.AddRange(ledgerEntries);
        await db.SaveChangesAsync();

        await using var newDb = new AppDbContext(_options);

        var service = new LedgerService(newDb);
        var ledger = await service.GetHistoryAsync(account.Id, 1, 150);

        Assert.Equal(100, ledger.Items.Count);
        Assert.Equal(1, ledger.Page);
        Assert.Equal(100, ledger.PageSize);
        Assert.True(ledger.HasMore);
    }

    [Fact]
    public async Task GetHistoryAsync_NonexistentPage_ReturnsEmptyList()
    {
        await InitializeDatabaseAsync();

        await using var db = new AppDbContext(_options);

        var user = new User("Владимир", "Владимиров", $"vladimir{Guid.NewGuid()}@test.local");
        var account = new Account(user.Id, "RUB");

        db.Users.Add(user);
        db.Accounts.Add(account);
        await db.SaveChangesAsync();

        List<LedgerEntry> ledgerEntries = new List<LedgerEntry>();

        for(int i = 0; i < 70; i++)
        {
            var entry = new LedgerEntry(account.Id, 100, LedgerEntryType.Deposit, null);
            ledgerEntries.Add(entry);
        }

        db.LedgerEntries.AddRange(ledgerEntries);
        await db.SaveChangesAsync();

        await using var newDb = new AppDbContext(_options);

        var service = new LedgerService(newDb);
        var ledger = await service.GetHistoryAsync(account.Id, 3, 50);

        Assert.Empty(ledger.Items);
        Assert.Equal(3, ledger.Page);
        Assert.Equal(50, ledger.PageSize);
        Assert.False(ledger.HasMore);
    }

}