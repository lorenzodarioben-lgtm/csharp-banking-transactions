namespace Banking.Transactions;

public sealed class WithdrawTransaction : Transaction
{
    public WithdrawTransaction(Account account, decimal amount)
        : base(amount)
    {
        Account = account ?? throw new ArgumentNullException(nameof(account));
    }

    public Account Account { get; }

    public override string Describe() => $"Withdraw {Amount:C} from {Account.Name}";

    protected override bool Apply() => Account.Withdraw(Amount);

    protected override bool Undo() => Account.Deposit(Amount);
}
