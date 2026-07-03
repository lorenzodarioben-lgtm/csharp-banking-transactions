using Banking.Transactions;

namespace Banking.Transactions.Tests;

internal static class Program
{
    private static int _passed;
    private static int _failed;

    private static int Main()
    {
        Run("account validation and rounding", AccountValidationAndRounding);
        Run("deposit executes and rolls back", DepositExecutesAndRollsBack);
        Run("withdrawal executes and rolls back", WithdrawalExecutesAndRollsBack);
        Run("failed withdrawal remains in ledger", FailedWithdrawalRemainsInLedger);
        Run("successful transfer can roll back", SuccessfulTransferCanRollBack);
        Run("failed transfer has no partial movement", FailedTransferHasNoPartialMovement);
        Run("transaction lifecycle guards", TransactionLifecycleGuards);
        Run("bank account lookup and duplicates", BankAccountLookupAndDuplicates);
        Run("bank transaction indexing", BankTransactionIndexing);
        Run("bank only rolls back ledger transactions", BankOnlyRollsBackLedgerTransactions);

        Console.WriteLine($"Passed: {_passed}; Failed: {_failed}");
        return _failed == 0 ? 0 : 1;
    }

    private static void AccountValidationAndRounding()
    {
        var account = new Account(" Everyday ", 10.005m);
        Equal("Everyday", account.Name);
        Equal(10.01m, account.Balance);
        True(account.Deposit(1.005m));
        Equal(11.02m, account.Balance);
        False(account.Deposit(0m));
        False(account.Withdraw(20m));
        Throws<ArgumentException>(() => new Account(" "));
        Throws<ArgumentOutOfRangeException>(() => new Account("Bad", -1m));
    }

    private static void DepositExecutesAndRollsBack()
    {
        var account = new Account("Everyday", 25m);
        var transaction = new DepositTransaction(account, 10m);

        transaction.Execute();
        Equal(TransactionStatus.Succeeded, transaction.Status);
        True(transaction.Successful);
        Equal(35m, account.Balance);

        transaction.Rollback();
        Equal(TransactionStatus.Reversed, transaction.Status);
        True(transaction.Reversed);
        Equal(25m, account.Balance);
    }

    private static void WithdrawalExecutesAndRollsBack()
    {
        var account = new Account("Everyday", 25m);
        var transaction = new WithdrawTransaction(account, 10m);

        transaction.Execute();
        Equal(15m, account.Balance);
        transaction.Rollback();
        Equal(25m, account.Balance);
        Equal(TransactionStatus.Reversed, transaction.Status);
    }

    private static void FailedWithdrawalRemainsInLedger()
    {
        var bank = new Bank();
        var account = new Account("Everyday", 20m);
        bank.AddAccount(account);
        var transaction = new WithdrawTransaction(account, 25m);

        Throws<InvalidOperationException>(() => bank.ExecuteTransaction(transaction));
        Equal(1, bank.TransactionCount);
        Same(transaction, bank.GetTransactionAt(1));
        Equal(TransactionStatus.Failed, transaction.Status);
        Equal(20m, account.Balance);
        Throws<InvalidOperationException>(() => bank.RollbackTransaction(transaction));
    }

    private static void SuccessfulTransferCanRollBack()
    {
        var from = new Account("Everyday", 100m);
        var to = new Account("Savings", 40m);
        var transaction = new TransferTransaction(from, to, 30m);

        transaction.Execute();
        Equal(70m, from.Balance);
        Equal(70m, to.Balance);
        transaction.Rollback();
        Equal(100m, from.Balance);
        Equal(40m, to.Balance);
        Equal(TransactionStatus.Reversed, transaction.Status);
    }

    private static void FailedTransferHasNoPartialMovement()
    {
        var from = new Account("Everyday", 20m);
        var to = new Account("Savings", 40m);
        var transaction = new TransferTransaction(from, to, 30m);

        Throws<InvalidOperationException>(transaction.Execute);
        Equal(TransactionStatus.Failed, transaction.Status);
        Equal(20m, from.Balance);
        Equal(40m, to.Balance);
    }

    private static void TransactionLifecycleGuards()
    {
        var account = new Account("Everyday", 50m);
        var transaction = new DepositTransaction(account, 5m);

        Throws<InvalidOperationException>(transaction.Rollback);
        transaction.Execute();
        Throws<InvalidOperationException>(transaction.Execute);
        transaction.Rollback();
        Throws<InvalidOperationException>(transaction.Rollback);
        Throws<ArgumentOutOfRangeException>(() => new DepositTransaction(account, 0m));
    }

    private static void BankAccountLookupAndDuplicates()
    {
        var bank = new Bank();
        var account = new Account("Everyday", 10m);
        bank.AddAccount(account);

        Same(account, bank.FindAccount(" everyday "));
        Same(account, bank.GetAccount("EVERYDAY"));
        Throws<InvalidOperationException>(() => bank.AddAccount(new Account("EVERYDAY", 1m)));
        Throws<KeyNotFoundException>(() => bank.GetAccount("Missing"));
    }

    private static void BankTransactionIndexing()
    {
        var bank = new Bank();
        var account = new Account("Everyday", 10m);
        bank.AddAccount(account);
        var first = new DepositTransaction(account, 5m);
        var second = new WithdrawTransaction(account, 3m);
        bank.ExecuteTransaction(first);
        bank.ExecuteTransaction(second);

        Equal(2, bank.TransactionCount);
        Same(first, bank.GetTransactionAt(1));
        Same(second, bank.GetTransactionAt(2));
        Throws<ArgumentOutOfRangeException>(() => bank.GetTransactionAt(0));
        Throws<ArgumentOutOfRangeException>(() => bank.GetTransactionAt(3));
    }

    private static void BankOnlyRollsBackLedgerTransactions()
    {
        var bank = new Bank();
        var account = new Account("Everyday", 10m);
        var transaction = new DepositTransaction(account, 5m);
        transaction.Execute();

        Throws<InvalidOperationException>(() => bank.RollbackTransaction(transaction));
    }

    private static void Run(string name, Action test)
    {
        try
        {
            test();
            _passed++;
            Console.WriteLine($"PASS {name}");
        }
        catch (Exception ex)
        {
            _failed++;
            Console.WriteLine($"FAIL {name}: {ex.Message}");
        }
    }

    private static void Equal<T>(T expected, T actual)
    {
        if (!EqualityComparer<T>.Default.Equals(expected, actual))
        {
            throw new InvalidOperationException($"Expected '{expected}', got '{actual}'.");
        }
    }

    private static void Same<T>(T? expected, T? actual)
        where T : class
    {
        if (!ReferenceEquals(expected, actual))
        {
            throw new InvalidOperationException("Expected the same object reference.");
        }
    }

    private static void True(bool value)
    {
        if (!value)
        {
            throw new InvalidOperationException("Expected true.");
        }
    }

    private static void False(bool value)
    {
        if (value)
        {
            throw new InvalidOperationException("Expected false.");
        }
    }

    private static void Throws<TException>(Action action)
        where TException : Exception
    {
        try
        {
            action();
        }
        catch (TException)
        {
            return;
        }

        throw new InvalidOperationException($"Expected {typeof(TException).Name}.");
    }
}
