// See https://aka.ms/new-console-template for more information
public class Program
{
    public static void Main(string[] args)
    {
        //  Task 1: 
        Console.Write("Enter a number (N): ");
        int N = Convert.ToInt32(Console.ReadLine());

        int sum = 0;
        for (int i = 1; i <= N; i++)
        {
            sum += i;
        }

        Console.WriteLine("Sum from 1 to " + N + " is: " + sum);

        //  Task 2:
        int num = 1;
        Console.WriteLine("\nNumbers from 1 to 20 (skip multiples of 4, stop at 15):");

        while (num <= 20)
        {
            if (num % 4 == 0)
            {
                num++; // move to next number
                continue; // skip multiples of 4
            }

            if (num == 15)
            {
                break; // stop when number is 15
            }

            Console.WriteLine(num);
            num++;
        }

        //  Task 3: 
        int[] numbers = { 3, 6, 9, 12, 15 };
        int total = 0;

        foreach (int value in numbers)
        {
            total += value;
        }

        Console.WriteLine("\nSum of all elements in array: " + total);
    }
}