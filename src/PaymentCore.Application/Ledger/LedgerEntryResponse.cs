using PaymentCore.Domain.Entities.Enums;

namespace PaymentCore.Application.Ledger;

public record LedgerEntryResponse(Guid Id, decimal Amount, LedgerEntryType LedgerEntryType, DateTime CreatedAt, string? Description, string? CounterpartyName);