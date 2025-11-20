using System;
using System.Collections.Generic;

abstract class Account
{
    public string AccountNumber { get; set; }
    public decimal Balance { get; protected set; }
    public List<string> Transactions { get; private set; } = new List<string>();

    public Account(string accountNumber, decimal initialBalance = 0)
    {
        AccountNumber = accountNumber;
        Balance = initialBalance;
        Transactions.Add($"Account {accountNumber} created with balance {initialBalance}");
    }

    public virtual void Deposit(decimal amount)
    {
        Balance += amount;
        Transactions.Add($"Deposited {amount}. Balance: {Balance}");
        Console.WriteLine($"Deposited {amount}. Balance: {Balance}");
    }

    public virtual void Withdraw(decimal amount)
    {
        if (amount > Balance)
        {
            Console.WriteLine("Insufficient funds!");
            Transactions.Add($"Failed withdrawal of {amount}. Balance: {Balance}");
        }
        else
        {
            Balance -= amount;
            Transactions.Add($"Withdrew {amount}. Balance: {Balance}");
            Console.WriteLine($"Withdrew {amount}. Balance: {Balance}");
        }
    }

    public void PrintTransactions()
    {
        Console.WriteLine($"Transaction history for {AccountNumber}:");
        foreach (var t in Transactions)
        {
            Console.WriteLine(" - " + t);
        }
    }
}

class SavingsAccount : Account
{
    public decimal InterestRate { get; set; }

    public SavingsAccount(string accountNumber, decimal initialBalance, decimal interestRate)
        : base(accountNumber, initialBalance)
    {
        InterestRate = interestRate;
    }

    public void AddInterest()
    {
        decimal interest = Balance * InterestRate;
        Balance += interest;
        Transactions.Add($"Interest added: {interest}. Balance: {Balance}");
        Console.WriteLine($"Interest added: {interest}. Balance: {Balance}");
    }
}

class CheckingAccount : Account
{
    public decimal OverdraftLimit { get; set; }

    public CheckingAccount(string accountNumber, decimal initialBalance, decimal overdraftLimit)
        : base(accountNumber, initialBalance)
    {
        OverdraftLimit = overdraftLimit;
    }

    public override void Withdraw(decimal amount)
    {
        if (amount > Balance + OverdraftLimit)
        {
            Console.WriteLine("Withdrawal exceeds overdraft limit!");
            Transactions.Add($"Failed withdrawal of {amount}. Balance: {Balance}");
        }
        else
        {
            Balance -= amount;
            Transactions.Add($"Withdrew {amount}. Balance: {Balance}");
            Console.WriteLine($"Withdrew {amount}. Balance: {Balance}");
        }
    }
}

class Customer
{
    public string Name { get; set; }
    public List<Account> Accounts { get; set; } = new List<Account>();

    public Customer(string name)
    {
        Name = name;
    }

    public void OpenAccount(Account account)
    {
        Accounts.Add(account);
        Console.WriteLine($"{Name} opened account {account.AccountNumber}");
    }

    public Account GetAccount(string accountNumber)
    {
        return Accounts.Find(a => a.AccountNumber == accountNumber);
    }

    public void ShowAllBalances()
    {
        Console.WriteLine($"\nBalances for {Name}:");
        foreach (var acc in Accounts)
        {
            string type = acc is SavingsAccount ? "Savings" : "Checking";
            Console.WriteLine($" - {acc.AccountNumber} ({type}): {acc.Balance}");
        }
    }

    public void Transfer(string fromAcc, string toAcc, decimal amount)
    {
        Account from = GetAccount(fromAcc);
        Account to = GetAccount(toAcc);

        if (from == null || to == null)
        {
            Console.WriteLine("One or both accounts not found!");
            return;
        }

        if (amount > from.Balance)
        {
            Console.WriteLine("Insufficient funds for transfer!");
            return;
        }

        from.Withdraw(amount);
        to.Deposit(amount);
        Console.WriteLine($"Transferred {amount} from {fromAcc} to {toAcc}");
    }
}

class Program
{
    static void Main()
    {
        Console.WriteLine("Welcome to the Banking System!");
        Console.Write("Enter your name: ");
        string name = Console.ReadLine();
        Customer customer = new Customer(name);

        while (true)
        {
            Console.WriteLine("\nChoose an option:");

            // Always available options
            Console.WriteLine("1. Open Savings Account");
            Console.WriteLine("2. Open Checking Account");

            // ✅ Show other options ONLY if the customer has at least one account
            if (customer.Accounts.Count > 0)
            {
                Console.WriteLine("3. Deposit");
                Console.WriteLine("4. Withdraw");
                Console.WriteLine("5. Add Interest (Savings only)");
                Console.WriteLine("6. Show Transactions");
                Console.WriteLine("7. Transfer Between Accounts");
                Console.WriteLine("8. Show Balance (Single Account)");
                Console.WriteLine("9. Show All Balances");
            }

            Console.WriteLine("0. Exit");

            string choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    Console.Write("Enter account number: ");
                    string saNum = Console.ReadLine();
                    customer.OpenAccount(new SavingsAccount(saNum, 0, 0.05m));
                    break;

                case "2":
                    Console.Write("Enter account number: ");
                    string caNum = Console.ReadLine();
                    customer.OpenAccount(new CheckingAccount(caNum, 0, 200));
                    break;

                case "3":
                    Console.Write("Enter account number: ");
                    string accNumD = Console.ReadLine();
                    Console.Write("Enter amount: ");
                    decimal dep = decimal.Parse(Console.ReadLine());
                    customer.GetAccount(accNumD)?.Deposit(dep);
                    break;

                case "4":
                    Console.Write("Enter account number: ");
                    string accNumW = Console.ReadLine();
                    Console.Write("Enter amount: ");
                    decimal wd = decimal.Parse(Console.ReadLine());
                    customer.GetAccount(accNumW)?.Withdraw(wd);
                    break;

                case "5":
                    Console.Write("Enter savings account number: ");
                    string accNumI = Console.ReadLine();
                    (customer.GetAccount(accNumI) as SavingsAccount)?.AddInterest();
                    break;

                case "6":
                    Console.Write("Enter account number: ");
                    string accNumT = Console.ReadLine();
                    customer.GetAccount(accNumT)?.PrintTransactions();
                    break;

                case "7":
                    Console.Write("Enter FROM account number: ");
                    string fromAcc = Console.ReadLine();
                    Console.Write("Enter TO account number: ");
                    string toAcc = Console.ReadLine();
                    Console.Write("Enter amount: ");
                    decimal amt = decimal.Parse(Console.ReadLine());
                    customer.Transfer(fromAcc, toAcc, amt);
                    break;

                case "8":
                    Console.Write("Enter account number: ");
                    string accNumB = Console.ReadLine();
                    Account acc = customer.GetAccount(accNumB);
                    if (acc != null)
                        Console.WriteLine($"Balance for {acc.AccountNumber}: {acc.Balance}");
                    else
                        Console.WriteLine("Account not found!");
                    break;

                case "9":
                    customer.ShowAllBalances();
                    break;

                case "0":
                    Console.WriteLine("Goodbye!");
                    return;

                default:
                    Console.WriteLine("Invalid choice!");
                    break;
            }
        }
    }
}
