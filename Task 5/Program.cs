using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("Enter a number N:");
        int n = Convert.ToInt32(Console.ReadLine());
        int sum = 0;

        int i = 1;
        while (i <= n)
        {
            sum += i;
            i++;
        }
        Console.WriteLine("Sum from 1 to N: " + sum);

        int[] numbers = { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12, 13, 14, 15 };
        int sumArray = 0;

        foreach (int number in numbers)
        {
            if (number % 4 == 0)
            {
                continue;
            }
            sumArray += number;
        }
        Console.WriteLine("Sum of array elements not multiples of 4: " + sumArray);
    }
}