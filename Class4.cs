using System;
class EmployeeSalary
{
    static void Main()
    {
        Console.WriteLine("Enter employee type (Full-time / Part-time / Contract):");
        string type = Console.ReadLine();
        Console.WriteLine("Enter base salary:");
        double baseSalary = double.Parse(Console.ReadLine());
        double bonus = 0;
        switch (type.ToLower())
        {
            case "full-time":
                bonus = baseSalary * 0.20;
                break;

            case "part-time":
                bonus = baseSalary * 0.10;
                break;

            case "contract":
                bonus = 0;
                break;

            default:
                Console.WriteLine("Invalid employee type");
                return;
        }

        double salaryWithBonus = baseSalary + bonus;

        double tax;
        if (salaryWithBonus > 50000)
        {
            tax = salaryWithBonus * 0.20;
        }
        else
        {
            tax = salaryWithBonus * 0.10;
        }
        double finalSalary = salaryWithBonus - tax;
        Console.WriteLine($"Final salary after bonus and tax is: {finalSalary}");
    }
}