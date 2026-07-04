using System.Globalization;
using Banking.Transactions;

namespace Banking.ConsoleApp;

internal static class Program
{
    private static int Main(string[] args)
    {
        // Pin the culture so currency output is identical on any machine, regardless of the host locale.
        CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo("en-AU");
        RunDemo();
        return 0;
    }

    private static void RunDemo()
    {
        var bank = new Bank();
        var everyday = new Account("Everyday", 500m);
        var savings = new Account("Savings", 1200m);

        bank.AddAccount(everyday);
        bank.AddAccount(savings);

        Console.WriteLine("Banking transactions scripted demo");
        PrintAccounts(bank);

        Execute(bank, new DepositTransaction(everyday, 125.50m));
        Execute(bank, new WithdrawTransaction(everyday, 40m));
        var transfer = new TransferTransaction(everyday, savings, 150m);
        Execute(bank, transfer);
        Execute(bank, new WithdrawTransaction(everyday, 1000m));

        Console.WriteLine();
        Console.WriteLine("Rolling back the successful transfer...");
        bank.RollbackTransaction(transfer);

        PrintAccounts(bank);
        PrintLedger(bank);
    }

    private static void Execute(Bank bank, Transaction transaction)
    {
        try
        {
            bank.ExecuteTransaction(transaction);
            Console.WriteLine($"OK   {transaction.Describe()}");
        }
        catch (InvalidOperationException ex)
        {
            Console.WriteLine($"FAIL {transaction.Describe()} ({ex.Message})");
        }
    }

    private static void PrintAccounts(Bank bank)
    {
        Console.WriteLine();
        Console.WriteLine("Accounts");
        foreach (var account in bank.Accounts)
        {
            Console.WriteLine($"- {account.Name}: {account.Balance:C}");
        }
    }

    private static void PrintLedger(Bank bank)
    {
        Console.WriteLine();
        Console.WriteLine("Ledger");
        for (var i = 0; i < bank.Transactions.Count; i++)
        {
            Console.WriteLine($"{i + 1}. {bank.Transactions[i]}");
        }
    }
}
