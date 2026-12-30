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

    private const int MaxPageSize = 100;

    public async Task<PaginatedResult> GetHistoryAsync(Guid accountId, int page = 1, int pageSize = 50)
    {
        if (page <= 0)
        {
            page = 1;
        }
        if (pageSize <= 0)
        {
            pageSize = 50;
        }
        if (pageSize > MaxPageSize)
        {
            pageSize = MaxPageSize;
        }
        var history = await (from h in _db.LedgerEntries
         join account in _db.Accounts on h.BaseAccountId equals account.Id
          where h.BaseAccountId == accountId
           join user in _db.Users on account.UserId equals user.Id
            join otherEntry in _db.LedgerEntries.Where(e => e.TransferId != null) on h.TransferId equals otherEntry.TransferId into pairedEntries from otherEntry in pairedEntries.DefaultIfEmpty()
            where otherEntry == null || h.Id != otherEntry.Id
            join otherAccount in _db.Accounts on otherEntry.BaseAccountId equals otherAccount.Id into otherAccounts from otherAccount in otherAccounts.DefaultIfEmpty()
            join otherUser in _db.Users on otherAccount.UserId equals otherUser.Id into otherUsers from otherUser in otherUsers.DefaultIfEmpty()
            orderby h.CreatedAt descending
              select  new LedgerEntryResponse(h.Id, h.Amount, h.LedgerEntryType, h.CreatedAt, h.Description, otherUser == null ? null : otherUser.FirstName + " " + otherUser.LastName[0]))
              .Skip((page - 1) * pageSize)
              .Take(pageSize + 1)
              .ToListAsync();

              bool hasMore;
              if(history.Count > pageSize)
                {
                    hasMore = true;
                    history.RemoveAt(pageSize);
        }
        else
        {
            hasMore = false;
        }

        
        var paginatedResult = new PaginatedResult(history, page, pageSize, hasMore);
        
         return paginatedResult;
    }
}