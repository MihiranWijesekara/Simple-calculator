using System;

namespace myApplication
{
    public class Program
    {

        static void Main(string[] args)
        {
            char operation;
            int num1, num2;

            Console.Write("Input number 1: ");
            num1 = Convert.ToInt32(Console.ReadLine());

            Console.Write("Input number 2: ");
            num2 = Convert.ToInt32(Console.ReadLine());

            Console.Write("Enter an operation (+, -, *, /): ");
            operation = Convert.ToChar(Console.ReadLine());

            switch (operation)
            {
                case '+':
                    Console.WriteLine("Answer is: " + (num1 + num2));
                    break;
                case '-':
                    Console.WriteLine("Answer is: " + (num1 - num2));
                    break;
                case '*':
                    Console.WriteLine("Answer is: " + (num1 * num2));
                    break;
                case '/':
                    if (num2 != 0)
                    {
                        Console.WriteLine("Answer is: " + (num1 / num2));
                    }
                    else
                    {
                        Console.WriteLine("Error: Division by zero is not allowed.");
                    }
                    break;
                default:
                    Console.WriteLine("Error: Invalid operation.");
                    break;
            }
        }
    }
}