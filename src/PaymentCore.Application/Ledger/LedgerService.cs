using Microsoft.EntityFrameworkCore;
using PaymentCore.Application.Abstractions;

namespace PaymentCore.Application.Ledger;

public class LedgerService : ILedgerService
{
    private readonly IAppDbContext _db;

    public LedgerService(IAppDbContext db)
    {
        _db = db;
    }

    public async Task<List<LedgerEntryResponse>> GetHistoryAsync(Guid accountId)
    {
        var history = await (from h in _db.LedgerEntries
         join account in _db.Accounts on h.AccountId equals account.Id
          where h.AccountId == accountId
           join user in _db.Users on account.UserId equals user.Id
            join otherEntry in _db.LedgerEntries.Where(e => e.TransferId != null) on h.TransferId equals otherEntry.TransferId into pairedEntries from otherEntry in pairedEntries.DefaultIfEmpty()
            where otherEntry == null || h.Id != otherEntry.Id
            join otherAccount in _db.Accounts on otherEntry.AccountId equals otherAccount.Id into otherAccounts from otherAccount in otherAccounts.DefaultIfEmpty()
            join otherUser in _db.Users on otherAccount.UserId equals otherUser.Id into otherUsers from otherUser in otherUsers.DefaultIfEmpty()
            orderby h.CreatedAt descending
              select  new LedgerEntryResponse(h.Id, h.Amount, h.LedgerEntryType, h.CreatedAt, h.Description, otherUser == null ? null : otherUser.FirstName + " " + otherUser.LastName[0])).ToListAsync();
        
        
        
         return history;
    }
}