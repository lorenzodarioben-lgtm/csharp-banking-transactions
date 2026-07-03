namespace Banking.Transactions;

public sealed class TransferTransaction : Transaction
{
    public TransferTransaction(Account fromAccount, Account toAccount, decimal amount)
        : base(amount)
    {
        FromAccount = fromAccount ?? throw new ArgumentNullException(nameof(fromAccount));
        ToAccount = toAccount ?? throw new ArgumentNullException(nameof(toAccount));

        if (ReferenceEquals(FromAccount, ToAccount))
        {
            throw new ArgumentException("Source and destination accounts must be different.");
        }
    }

    public Account FromAccount { get; }

    public Account ToAccount { get; }

    public override string Describe() => $"Transfer {Amount:C} from {FromAccount.Name} to {ToAccount.Name}";

    protected override bool Apply()
    {
        if (!FromAccount.Withdraw(Amount))
        {
            return false;
        }

        if (ToAccount.Deposit(Amount))
        {
            return true;
        }

        FromAccount.Deposit(Amount);
        return false;
    }

    protected override bool Undo()
    {
        if (ToAccount.Balance < Amount)
        {
            return false;
        }

        if (!ToAccount.Withdraw(Amount))
        {
            return false;
        }

        if (FromAccount.Deposit(Amount))
        {
            return true;
        }

        ToAccount.Deposit(Amount);
        return false;
    }
}
