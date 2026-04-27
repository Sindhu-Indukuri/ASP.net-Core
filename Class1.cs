using System;

public class Patterns 
{
	static void main(string[] args)
	{
        Console.WriteLine("enter Number n: ");
        int n = int.Parse(Console.ReadLine());
        for(int i=1;i<=n;i++)
        {
            Console.Write($"{i} ");
            int x = i;
            if (i % 2 == 0)
                Console.WriteLine("even ");
            else
                Console.WriteLine("Odd ");
            bool isPrime = true;
            if (x <= 1)
                isPrime = false;
            else
            { 
                for (int j = 2; j <= sqrt(x); j++)
                {
                    if (x % j == 0)
                    {
                        isPrime = false;
                        break;
                    }
                }
                if (isPrime)
                    Console.WriteLine($"{x} is prime");
                else
                    Console.WriteLine($"{x} is not prime");
            }
    }
}
