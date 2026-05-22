using System;
public class BankAccount
{
    private string accountNumber;
    private decimal balance;
    public BankAccount(string accountNumber, decimal initialBalance)
    {
        this.accountNumber = accountNumber;
        this.balance = initialBalance > 0 ? initialBalance : 0;
    }
    public string GetAccountNumber()
    {
        return accountNumber;
    }
    public decimal GetBalance()
    {
        return balance;
    }
    public void Deposit(decimal amount)
    {
        if (amount > 0)
        {
            balance += amount;
            Console.WriteLine($"Wpłacono: {amount:N2} PLN. Nowe saldo: {balance:N2} PLN.");
        }
        else
        {
            Console.WriteLine("Błąd: Kwota wpłaty musi być dodatnia.");
        }
    }
    public bool Withdraw(decimal amount)
    {
        if (amount <= 0)
        {
            Console.WriteLine("Błąd: Kwota wypłaty musi być dodatnia.");
            return false;
        }

        if (amount <= balance)
        {
            balance -= amount;
            Console.WriteLine($"Wypłacono: {amount:N2} PLN. Pozostałe saldo: {balance:N2} PLN.");
            return true;
        }
        else
        {
            Console.WriteLine("Błąd: Niewystarczające środki na koncie.");
            return false;
        }
    }
    public void ShowBalanceInCurrencies()
    {
        const decimal EUR_RATE = 4.35m;
        const decimal USD_RATE = 4.05m;

        decimal balanceEUR = balance / EUR_RATE;
        decimal balanceUSD = balance / USD_RATE;

        Console.WriteLine($"\nSaldo w różnych walutach dla konta {accountNumber}:");
        Console.WriteLine($"PLN: {balance:N2}");
        Console.WriteLine($"EUR: {balanceEUR:N2} (kurs {EUR_RATE})");
        Console.WriteLine($"USD: {balanceUSD:N2} (kurs {USD_RATE})");
    }
}

class Program
{
    static void Main(string[] args)
    {
        BankAccount myAccount = new BankAccount("PL11 1111 1111", 1000.00m);

        Console.WriteLine($"Konto: {myAccount.GetAccountNumber()}");
        Console.WriteLine($"Saldo początkowe: {myAccount.GetBalance():N2} PLN");
        myAccount.Deposit(500.50m);
        myAccount.Withdraw(200.00m);
        myAccount.Withdraw(2000.00m);
        myAccount.ShowBalanceInCurrencies();

        Console.WriteLine("\nNaciśnij dowolny klawisz, aby wyjść...");
        Console.ReadKey();
    }
}