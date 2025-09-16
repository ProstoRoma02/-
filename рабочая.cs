using System;

namespace CalculatorApp
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== CALCULATOR ===");

            string choice = "y";

            while (choice.ToLower() == "y")
            {
                try
                {
                    int num1;
                    while (true)
                    {
                        Console.Write("Enter first number: ");
                        string input = Console.ReadLine();

                        if (string.IsNullOrWhiteSpace(input))
                        {
                            Console.WriteLine("Error: Empty input! Please enter a number.");
                            continue;
                        }

                        if (int.TryParse(input, out num1))
                        {
                            break;
                        }
                        else
                        {
                            Console.WriteLine("Error: Please enter a valid integer!");
                        }
                    }

                    int num2;
                    while (true)
                    {
                        Console.Write("Enter second number: ");
                        string input = Console.ReadLine();

                        if (string.IsNullOrWhiteSpace(input))
                        {
                            Console.WriteLine("Error: Empty input! Please enter a number.");
                            continue;
                        }

                        if (int.TryParse(input, out num2))
                        {
                            break;
                        }
                        else
                        {
                            Console.WriteLine("Error: Please enter a valid integer!");
                        }
                    }

                    string op;
                    while (true)
                    {
                        Console.Write("Choose operation (+, -, *, /): ");
                        op = Console.ReadLine();

                        if (string.IsNullOrWhiteSpace(op))
                        {
                            Console.WriteLine("Error: Empty input!");
                            continue;
                        }

                        if (op == "+" || op == "-" || op == "*" || op == "/")
                        {
                            break;
                        }
                        else
                        {
                            Console.WriteLine("Error: Please choose one of: +, -, *, /");
                        }
                    }

                    switch (op)
                    {
                        case "+":
                            try
                            {
                                int result = checked(num1 + num2);
                                Console.WriteLine($"Result: {num1} + {num2} = {result}");
                            }
                            catch (OverflowException)
                            {
                                Console.WriteLine("Error: Overflow! Result is too large.");
                            }
                            break;

                        case "-":
                            try
                            {
                                int result = checked(num1 - num2);
                                Console.WriteLine($"Result: {num1} - {num2} = {result}");
                            }
                            catch (OverflowException)
                            {
                                Console.WriteLine("Error: Overflow! Result is too small.");
                            }
                            break;

                        case "*":
                            try
                            {
                                int result = checked(num1 * num2);
                                Console.WriteLine($"Result: {num1} * {num2} = {result}");
                            }
                            catch (OverflowException)
                            {
                                Console.WriteLine("Error: Overflow! Result is too large.");
                            }
                            break;

                        case "/":
                            if (num2 == 0)
                            {
                                Console.WriteLine("Error: Division by zero is not allowed!");
                            }
                            else
                            {
                                try
                                {
                                    int result = num1 / num2;
                                    int remainder = num1 % num2;
                                    Console.WriteLine($"Result: {num1} / {num2} = {result}");
                                    if (remainder != 0)
                                    {
                                        Console.WriteLine($"Remainder: {remainder}");
                                    }
                                }
                                catch (OverflowException)
                                {
                                    Console.WriteLine("Error: Overflow during division!");
                                }
                            }
                            break;
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Unexpected error: {ex.Message}");
                }

                while (true)
                {
                    Console.Write("Continue? (y - yes, n - no): ");
                    choice = Console.ReadLine();

                    if (!string.IsNullOrWhiteSpace(choice) &&
                        (choice.ToLower() == "y" || choice.ToLower() == "n"))
                    {
                        break;
                    }
                    Console.WriteLine("Error: Please enter 'y' to continue or 'n' to exit");
                }
            }

            Console.WriteLine("Calculator closed. Goodbye!");
        }
    }
}
