namespace PaymentCore.Domain.Entities;

public class MerchantAccount : BaseAccount
{
    public Merchant Merchant{get;private set;} = null!;
    public Guid MerchantId{get;private set;}
    
    private MerchantAccount(){}
    public MerchantAccount(Guid merchantId, string currency) : base(currency)
    {
        if (merchantId == Guid.Empty)
        throw new ArgumentException("Мерчант обязателен", nameof(merchantId));

        MerchantId = merchantId;
    }
}