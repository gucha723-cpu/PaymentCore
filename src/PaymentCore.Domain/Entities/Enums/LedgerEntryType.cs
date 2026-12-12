namespace PaymentCore.Domain.Entities.Enums;

public enum LedgerEntryType
{
    Unknown = 0,
    Deposit = 1,
    Transfer = 2,
    Payment = 3,
    Refund = 4
}