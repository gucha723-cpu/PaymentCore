namespace PaymentCore.Application.Ledger;

public interface ILedgerService
{
    Task<PaginatedResult> GetHistoryAsync(Guid accountId, int page = 1, int pageSize = 50);
}