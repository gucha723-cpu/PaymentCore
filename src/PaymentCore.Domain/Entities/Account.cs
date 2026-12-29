namespace PaymentCore.Domain.Entities;

public class Account : BaseAccount
{
    
    public User User{get;private set;} = null!;
    public Guid UserId{get;private set;}
    

    private Account(){}
    public Account(Guid userId, string currency) : base(currency)
    {
        UserId = userId;
    }

   
}