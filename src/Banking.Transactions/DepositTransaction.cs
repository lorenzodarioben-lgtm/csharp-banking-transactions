namespace Banking.Transactions;

public sealed class DepositTransaction : Transaction
{
    public DepositTransaction(Account account, decimal amount)
        : base(amount)
    {
        Account = account ?? throw new ArgumentNullException(nameof(account));
    }

    public Account Account { get; }

    public override string Describe() => $"Deposit {Amount:C} to {Account.Name}";

    protected override bool Apply() => Account.Deposit(Amount);

    protected override bool Undo() => Account.Withdraw(Amount);
}
