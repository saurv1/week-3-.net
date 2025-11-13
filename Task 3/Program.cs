using System;

namespace IfElseSwitchTask
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Enter your age: ");
            int age = Convert.ToInt32(Console.ReadLine());

            if (age < 13)
            {
                Console.WriteLine("Child");
            }
            else if (age >= 13 && age <= 19)
            {
                Console.WriteLine("Teenager");
            }
            else
            {
                Console.WriteLine("Adult");
            }

            switch (age)
            {
                case < 13:
                    Console.WriteLine("Using switch: Child");
                    break;
                case >= 13 and <= 19:
                    Console.WriteLine("Using switch: Teenager");
                    break;
                default:
                    Console.WriteLine("Using switch: Adult");
                    break;
            }

            Console.ReadLine();
        }
    }
}