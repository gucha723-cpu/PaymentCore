using PaymentCore.Domain.Exceptions;
namespace PaymentCore.Domain.Entities;
public abstract class BaseAccount : BaseEntity
{
    public string Currency{get; private set;} = string.Empty;
    public decimal Balance{get;private set;}
    public int Version{get;private set;}

    protected BaseAccount(){}

    public BaseAccount(string currency)
    {
        if(string.IsNullOrWhiteSpace(currency) || currency.Length != 3 || !char.IsLetter(currency[0]) || !char.IsLetter(currency[1]) || !char.IsLetter(currency[2]))
        throw new ArgumentException("Валюта: код из 3 букв, например RUB", nameof(currency));

        Currency = currency.ToUpperInvariant();
    }

    public void Deposit(decimal amount)
    {
        if (amount <= 0)
        throw new ArgumentException("Сумма должна быть положительной", nameof(amount));

        Balance += amount;
        Version++;
        Touch();
    }

    public void Withdraw(decimal amount)
    {
        if (amount <= 0)
        throw new ArgumentException("Сумма должна быть положительной", nameof(amount));
        
        if (Balance < amount)
        throw new InsufficientFundsException();

        Balance -= amount;
        Version++;
        Touch();
    }
}