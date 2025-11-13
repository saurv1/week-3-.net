using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("Enter a number (1-7):");
        int day = Convert.ToInt32(Console.ReadLine());

        if (day < 1 || day > 7)
        {
            Console.WriteLine("Invalid day number");
        }
        else
        {
            switch (day)
            {
                case 1:
                    Console.WriteLine("Sunday");
                    break;
                case 2:
                    Console.WriteLine("Monday");
                    break;
                case 3:
                    Console.WriteLine("Tuesday");
                    break;
                case 4:
                    Console.WriteLine("Wednesday");
                    break;
                case 5:
                    Console.WriteLine("Thursday");
                    break;
                case 6:
                    Console.WriteLine("Friday");
                    break;
                case 7:
                    Console.WriteLine("Saturday");
                    break;
            }
        }
    }
}