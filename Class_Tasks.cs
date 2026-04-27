using System;

public class Employee
{
    public int id;
    public string name;
    public double salary;

    public void DisplayDetails()
    {
        Console.WriteLine($"id: {id} name: {name} salary: {salary}");
    }
}

public class BankAccount
{
    public string acc_no;
    public double balance = 0.0;

    public void Deposit(double amount)
    {
        if (amount <= 0)
        {
            Console.WriteLine("Amount should be positive");
            return;
        }
        balance += amount;
        Console.WriteLine("Amount deposited successfully");
    }

    public void CheckBalance()
    {
        Console.WriteLine($"Total balance is {balance}");
    }
}

public class Class_Tasks
{
    static void Main(string[] args)
    {
        Employee emp = new Employee();
        emp.id = 1;
        emp.name = "Sindhu";
        emp.salary = 50000;

        emp.DisplayDetails();

        Console.WriteLine("Enter your bank account number:");
        string accno = Console.ReadLine();

        BankAccount acc = new BankAccount();
        acc.acc_no = accno;

        acc.Deposit(10000);
        acc.CheckBalance();
    }
}