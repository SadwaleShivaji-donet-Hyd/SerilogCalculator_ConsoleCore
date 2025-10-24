using System;
using Serilog;
using System.IO;

class Program
{
    static void Main(string[] args)
    {
        // Configure Serilog
        Log.Logger = new LoggerConfiguration()
     .WriteTo.Console()
     .WriteTo.File(
         path: "logs/calculator.log",
         rollingInterval: RollingInterval.Day,
         retainedFileCountLimit: 7,
         rollOnFileSizeLimit: true)
     .CreateLogger();
        Console.WriteLine("Current Directory: " + Environment.CurrentDirectory);



        Log.Information("Calculator application started.");
        Log.Information("Logging initialized. Log file path: logs/calculator.log");

        try
        {
            while (true)
            {
                Console.WriteLine("Enter the first number (or type 'exit' to quit):");
                string input1 = Console.ReadLine();
                if (input1?.Trim().ToLower() == "exit") break;

                if (!double.TryParse(input1, out double num1))
                {
                    Log.Warning("Invalid input for first number: {Input}", input1);
                    Console.WriteLine("Invalid number, please try again.");
                    continue;
                }

                Console.WriteLine("Enter the operator (+, -, *, /):");
                string op = Console.ReadLine();

                if (op != "+" && op != "-" && op != "*" && op != "/")
                {
                    Log.Warning("Invalid operator entered: {Operator}", op);
                    Console.WriteLine("Invalid operator, please try again.");
                    continue;
                }

                Console.WriteLine("Enter the second number:");
                string input2 = Console.ReadLine();

                if (!double.TryParse(input2, out double num2))
                {
                    Log.Warning("Invalid input for second number: {Input}", input2);
                    Console.WriteLine("Invalid number, please try again.");
                    continue;
                }

                Log.Information("Performing calculation: {Num1} {Op} {Num2}", num1, op, num2);

                double result;
                try
                {
                    result = op switch
                    {
                        "+" => num1 + num2,
                        "-" => num1 - num2,
                        "*" => num1 * num2,
                        "/" => num2 == 0 ? throw new DivideByZeroException() : num1 / num2,
                        _ => throw new InvalidOperationException("Unknown operator"),
                    };

                    Console.WriteLine($"Result: {result}");
                    Log.Information("Calculation result: {Result}", result);
                }
                catch (DivideByZeroException ex)
                {
                    Log.Error(ex, "Attempted to divide by zero.");
                    Console.WriteLine("Error: Cannot divide by zero.");
                }
            }
        }
        catch (Exception ex)
        {
            Log.Fatal(ex, "Unexpected error in calculator.");
        }
        finally
        {
            Log.Information("Calculator application ended.");
            Log.CloseAndFlush();
        }
    }
}
