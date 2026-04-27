using System;

public class Banking
{
    static double balance = 0.0;

    static void Deposit(int amount)
    {
        if (amount <= 0)
        {
            Console.WriteLine("Amount should be positive");
            return;
        }
        balance += amount;
        Console.WriteLine("Amount deposited successfully");
    }
    static void Withdraw(int amount)
    {
        if (amount <= 0)
        {
            Console.WriteLine("Invalid amount");
            return;
        }
        if (balance < amount)
        {
            Console.WriteLine("Insufficient balance");
            return;
        }
        balance -= amount;
        Console.WriteLine("Withdrawal successful");
    }
    static void CheckBalance()
    {
        Console.WriteLine($"Total balance is {balance}");
    }
    static void Main(string[] args)
    {
        int transactions = 0;
        int choice = 0;
        while(true)
        {
            if(transactions == 5)
            {
                Console.WriteLine("Max limit reached for your transactions");
                break;
            }
            Console.WriteLine("\n--- Banking Menu ---");
            Console.WriteLine("1. Check Balance");
            Console.WriteLine("2. Deposit");
            Console.WriteLine("3. Withdraw");
            Console.WriteLine("4. Exit");
            Console.Write("Enter your choice: ");
            choice = int.Parse(Console.ReadLine());
            switch (choice)
            {
                case 1:
                    CheckBalance();
                    transactions++;
                    break;
                case 2:
                    Console.Write("Enter amount to deposit: ");
                    int dep = int.Parse(Console.ReadLine());
                    Deposit(dep);
                    transactions++;
                    break;
                case 3:
                    Console.Write("Enter amount to withdraw: ");
                    int with = int.Parse(Console.ReadLine());
                    Withdraw(with);
                    transactions++;
                    break;
                case 4:
                    Console.WriteLine("Banking service exits");
                    return; 
                default:
                    Console.WriteLine("Invalid choice");
                    break;
            }
        }
    }
}