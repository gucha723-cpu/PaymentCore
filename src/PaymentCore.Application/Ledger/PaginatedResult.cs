namespace PaymentCore.Application.Ledger;

public record PaginatedResult(List<LedgerEntryResponse> Items, int Page, int PageSize, bool HasMore);