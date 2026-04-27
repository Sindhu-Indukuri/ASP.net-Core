using System;

public class Bill
{
	 static double total_bill = 0.0;
	static double  applyGST(double total)
	{
		return total += (total * 0.18);
	}
	static void Main(string[] args)
	{ 
		Console.WriteLine("Enter number of items");
		int n = int.Parse(Console.ReadLine());
		for (int i = 0; i < n; i++)
		{
			Console.WriteLine("Enter input price");
			double price = double.Parse(Console.ReadLine());

			Console.WriteLine("Enter qunatity");
			int qnt = int.Parse(Console.ReadLine());

			total_bill += price * qnt;
		}
        if (total_bill >= 5000)
        {
            total_bill = total_bill - (total_bill * 0.2);
        }
        else if (total_bill >= 2000 && total_bill < 5000)
        {
            total_bill = total_bill - (total_bill * 0.1);
        }
        else
        {
            Console.Write("no discount applied");
        }
        total_bill = applyGST(total_bill);
        Console.WriteLine($"totalBill generated is {total_bill}");

    }
}
