namespace Banking.Transactions;

public sealed class Bank
{
    private readonly Dictionary<string, Account> _accounts = new(StringComparer.OrdinalIgnoreCase);
    private readonly List<Transaction> _transactions = [];

    public IEnumerable<Account> Accounts => _accounts.Values.OrderBy(static account => account.Name, StringComparer.OrdinalIgnoreCase);

    public IReadOnlyList<Transaction> Transactions => _transactions;

    public int AccountCount => _accounts.Count;

    public int TransactionCount => _transactions.Count;

    public void AddAccount(Account account)
    {
        ArgumentNullException.ThrowIfNull(account);

        if (_accounts.ContainsKey(account.Name))
        {
            throw new InvalidOperationException($"An account named '{account.Name}' already exists.");
        }

        _accounts.Add(account.Name, account);
    }

    public Account? FindAccount(string name)
    {
        var key = NormalizeLookup(name);
        return key is not null && _accounts.TryGetValue(key, out var account) ? account : null;
    }

    public Account GetAccount(string name)
    {
        return FindAccount(name) ?? throw new KeyNotFoundException($"No account named '{name}' exists.");
    }

    public void ExecuteTransaction(Transaction transaction)
    {
        ArgumentNullException.ThrowIfNull(transaction);

        if (_transactions.Contains(transaction))
        {
            throw new InvalidOperationException("This transaction is already in the ledger.");
        }

        _transactions.Add(transaction);
        transaction.Execute();
    }

    public void RollbackTransaction(Transaction transaction)
    {
        ArgumentNullException.ThrowIfNull(transaction);

        if (!_transactions.Contains(transaction))
        {
            throw new InvalidOperationException("Only ledger transactions can be rolled back by the bank.");
        }

        transaction.Rollback();
    }

    public Transaction GetTransactionAt(int oneBasedIndex)
    {
        var index = oneBasedIndex - 1;
        if (index < 0 || index >= _transactions.Count)
        {
            throw new ArgumentOutOfRangeException(nameof(oneBasedIndex), "Transaction index is outside the ledger.");
        }

        return _transactions[index];
    }

    private static string? NormalizeLookup(string name)
    {
        var normalized = (name ?? string.Empty).Trim();
        return normalized.Length == 0 ? null : normalized;
    }
}
