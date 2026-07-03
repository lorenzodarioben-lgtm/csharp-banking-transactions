namespace Banking.Transactions;

public sealed class Account
{
    private decimal _balance;

    public Account(string name, decimal openingBalance = 0m)
    {
        Name = NormalizeName(name);
        if (openingBalance < 0m)
        {
            throw new ArgumentOutOfRangeException(nameof(openingBalance), "Opening balance cannot be negative.");
        }

        _balance = Money.Round(openingBalance);
    }

    public string Name { get; }

    public decimal Balance => _balance;

    public bool Deposit(decimal amount)
    {
        if (amount <= 0m)
        {
            return false;
        }

        _balance = Money.Round(_balance + amount);
        return true;
    }

    public bool Withdraw(decimal amount)
    {
        if (amount <= 0m || amount > _balance)
        {
            return false;
        }

        _balance = Money.Round(_balance - amount);
        return true;
    }

    public override string ToString() => $"{Name}: {Balance:C}";

    private static string NormalizeName(string name)
    {
        var normalized = (name ?? string.Empty).Trim();
        if (normalized.Length == 0)
        {
            throw new ArgumentException("Account name is required.", nameof(name));
        }

        return normalized;
    }
}
