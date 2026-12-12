namespace PaymentCore.Application.Ledger;

public interface ILedgerService
{
    Task<List<LedgerEntryResponse>> GetHistoryAsync(Guid accountId);
}