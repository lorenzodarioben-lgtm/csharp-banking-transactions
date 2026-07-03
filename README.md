# C# Banking Transactions

A compact C# banking domain model focused on transaction lifecycle correctness. The core library separates account balances, bank account lookup, transaction execution, and rollback behavior from the console demonstration.

## What it does

- Manages named bank accounts with case-insensitive lookup.
- Executes deposits, withdrawals, and transfers through transaction objects.
- Records attempted transactions in a bank ledger, including failed attempts.
- Keeps transaction state explicit: pending, succeeded, failed, or reversed.
- Supports rollback for successful deposits, withdrawals, and transfers.
- Prevents double execution, double rollback, duplicate accounts, invalid amounts, and partial transfer failures.

## Project layout

```text
src/Banking.Transactions        Core domain model
src/Banking.ConsoleApp          Scripted portfolio demo
tests/Banking.Transactions.Tests Dependency-free automated test runner
```

## Commands

```powershell
dotnet restore
dotnet build --configuration Release --no-restore
dotnet run --configuration Release --project tests/Banking.Transactions.Tests/Banking.Transactions.Tests.csproj --no-build
dotnet run --configuration Release --project src/Banking.ConsoleApp/Banking.ConsoleApp.csproj --no-build -- --demo
dotnet format --verify-no-changes --no-restore
```
