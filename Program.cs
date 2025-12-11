using System;

namespace Exercise2
{
    internal class Program
    {
        private static void Main(string[] args)
        {
            Console.Write("Input the number of the Fibonacci series you want: ");
            string input = Console.ReadLine();
            int number = 0;
            try
            {
                number = int.Parse(input);
            }
            catch (Exception)
            {
                Console.WriteLine("Invalid input. Input needs to be a number.");
            }
            finally
            {
                int result = getFibonacciNumber(number);
                Console.WriteLine($"The Fibonacci number at position {number} is {result}");

            }
        }

        public static int getFibonacciNumber(int number)
        {
            if (number < 2)
            {
                return number;
            }
            else
            {
                return getFibonacciNumber(number - 1) + getFibonacciNumber(number - 2);
            }
        }
    }
}