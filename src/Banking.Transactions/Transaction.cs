namespace Banking.Transactions;

public abstract class Transaction
{
    protected Transaction(decimal amount)
    {
        if (amount <= 0m)
        {
            throw new ArgumentOutOfRangeException(nameof(amount), "Amount must be greater than zero.");
        }

        Amount = Money.Round(amount);
    }

    public Guid Id { get; } = Guid.NewGuid();

    public decimal Amount { get; }

    public TransactionStatus Status { get; private set; } = TransactionStatus.Pending;

    public DateTimeOffset? ExecutedAt { get; private set; }

    public DateTimeOffset? ReversedAt { get; private set; }

    public string? FailureReason { get; private set; }

    public bool Executed => ExecutedAt.HasValue;

    public bool Successful => Status is TransactionStatus.Succeeded or TransactionStatus.Reversed;

    public bool Reversed => Status == TransactionStatus.Reversed;

    public void Execute()
    {
        if (Executed)
        {
            throw new InvalidOperationException("This transaction has already been executed.");
        }

        ExecutedAt = DateTimeOffset.UtcNow;

        try
        {
            if (!Apply())
            {
                MarkFailed("Transaction could not be applied.");
                throw new InvalidOperationException(FailureReason);
            }

            Status = TransactionStatus.Succeeded;
            FailureReason = null;
        }
        catch (Exception ex) when (Status != TransactionStatus.Failed)
        {
            MarkFailed(ex.Message);
            throw;
        }
    }

    public void Rollback()
    {
        if (!Executed)
        {
            throw new InvalidOperationException("Cannot rollback a transaction that was never executed.");
        }

        if (Status == TransactionStatus.Failed)
        {
            throw new InvalidOperationException("Cannot rollback a failed transaction.");
        }

        if (Status == TransactionStatus.Reversed)
        {
            throw new InvalidOperationException("This transaction has already been rolled back.");
        }

        if (!Undo())
        {
            throw new InvalidOperationException("Rollback could not be applied safely.");
        }

        ReversedAt = DateTimeOffset.UtcNow;
        Status = TransactionStatus.Reversed;
    }

    public abstract string Describe();

    public override string ToString()
    {
        var status = FailureReason is null ? Status.ToString() : $"{Status}: {FailureReason}";
        return $"{Id:N} | {Describe()} | {status}";
    }

    protected abstract bool Apply();

    protected abstract bool Undo();

    private void MarkFailed(string reason)
    {
        Status = TransactionStatus.Failed;
        FailureReason = string.IsNullOrWhiteSpace(reason) ? "Transaction failed." : reason;
    }
}
