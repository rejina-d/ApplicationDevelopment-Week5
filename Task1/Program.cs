using Task1;

class Program
{
    static void Main()
    {
        BankAccount b = new BankAccount("12345", 1000);
        Console.WriteLine(b.AccountNumber);

        b.Deposit(500);
        b.Withdraw(200);

        Console.WriteLine("Remaining: " + b.Balance);
    }
}
