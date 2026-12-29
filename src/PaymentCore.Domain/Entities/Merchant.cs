namespace PaymentCore.Domain.Entities;

public class Merchant : BaseEntity
{
    public string Name{get; private set;} = null!;
    public string? Email{get; private set;}

    private Merchant(){}

    public Merchant(string name, string? email = null)
    {
        if (string.IsNullOrWhiteSpace(name))
        throw new ArgumentException("Заполните название", nameof(name));

        if (!string.IsNullOrWhiteSpace(email) && !email.Contains('@'))
        throw new ArgumentException("Введите корректный email", nameof(email));

        Name = name;
        Email = email;
    }
}