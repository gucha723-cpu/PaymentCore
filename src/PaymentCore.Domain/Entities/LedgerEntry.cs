using PaymentCore.Domain.Entities.Enums;

namespace PaymentCore.Domain.Entities;
public class LedgerEntry : BaseEntity
{
    public Guid BaseAccountId {get; private set;}
    public BaseAccount BaseAccount{get; private set;} = null!;
    public decimal Amount{get; private set;}
    public LedgerEntryType LedgerEntryType{get; private set;}
    public Guid? TransferId{get; private set;}
    public string Description{get; private set;} = string.Empty;

    private LedgerEntry(){}
    public LedgerEntry(Guid baseAccountId, decimal amount, LedgerEntryType ledgerEntryType, Guid? transferId, string? description = null)
    {
        if (baseAccountId == Guid.Empty)
        throw new ArgumentException("Счет обязателен", nameof(baseAccountId));

        if (amount == 0)
        throw new ArgumentException("Сумма проводки не может быть нулевой", nameof(amount));

        BaseAccountId = baseAccountId;
        Amount = amount;
        LedgerEntryType = ledgerEntryType;
        TransferId = transferId;
        Description = description ?? string.Empty;
    }
}