#nullable enable

using System;
using System.Threading;
using System.IO;
using System.Windows; 

class Program
{
    
    static void RunGui()
    {
        var app = new GUI.App(); 
        app.InitializeComponent();
        app.Run(); 
    }

    static void RunConsole()
    {
        Console.Clear();
        
        var calc = new Calc.Calculator();
        Console.WriteLine("Console mode. Type /help for a list of commands.");
        
        while (true)
        {
            Console.Write("> ");
            string? input = Console.ReadLine()?.Trim();

            if (string.IsNullOrEmpty(input)) continue;

            if (input == "/exit") break; 

            if (input == "/help")
            {
                ShowHelp();
                continue;
            }
            
            if (input.StartsWith("/savehistory ", StringComparison.OrdinalIgnoreCase))
            {
                try
                {
                    string path = input.Substring("/savehistory ".Length).Trim();
                    if (string.IsNullOrEmpty(path))
                    {
                        Console.WriteLine("Error: Please specify a path for history (e.g., /savehistory C:\\log.txt)");
                    }
                    else
                    {
                        calc.SaveHistory(path);
                        Console.WriteLine($"History saved successfully to: {path}");
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error saving history: {ex.Message}");
                }
                continue;
            }

            try { 
                Console.WriteLine(calc.Process(input).ToString()); 
            }
            catch(Exception ex){ 
                Console.WriteLine("Error: "+ex.Message); 
            }
        }
    }

    static void ShowHelp()
    {
        Console.WriteLine("\n--- Console Calculator Commands ---");
        Console.WriteLine("Expressions:");
        Console.WriteLine("  Enter any mathematical expression (e.g., 2+3*4, (1+2)^3)");
        Console.WriteLine("Operators:");
        Console.WriteLine("  + (add), - (subtract), * (multiply), / (divide), ^ (exponent)");
        Console.WriteLine("Functions:");
        Console.WriteLine("  sin(x), cos(x), tan(x), sqrt(x), abs(x), log(x)");
        Console.WriteLine("Variables:");
        Console.WriteLine("  Assign a variable: x = 10 + 5. Use the variable in expressions: x * 2");
        Console.WriteLine("Commands:");
        Console.WriteLine("  /exit           - Exit the console mode.");
        Console.WriteLine("  /help           - Display this help message.");
        Console.WriteLine("  /savehistory <path> - Saves the calculation history to a file (e.g., /savehistory C:\\log.txt)");
        Console.WriteLine("-----------------------------------");
    }

    [STAThread]
    static void Main(string[] args)
    {
        if (args.Length > 0 && args[0] == "gui")
        {
            
            RunGui();
            return;
        }

        while (true)
        {
            Console.Clear();
            
            Console.WriteLine("\n--- Calculator: The Definitive Edition ---");
            Console.WriteLine("1. Console Mode");
            Console.WriteLine("2. GUI Mode (WPF)");
            Console.WriteLine("/exit. Exit Application"); 
            Console.WriteLine("---------------------------------");
            
            Console.Write("Enter choice (1, 2, or /exit): ");
            string? choice = Console.ReadLine()?.Trim();

            if (choice == "1")
            {
                RunConsole();
            }
            else if (choice == "2")
            {
                
                RunGui();
                
                break; 
            }
            else if (string.Equals(choice, "/exit", StringComparison.OrdinalIgnoreCase))
            {
                Console.WriteLine("Exiting application.");
                break; 
            }
            else
            {
                Console.WriteLine("Invalid choice. Please enter 1, 2, or /exit.");
            }
        }
    }
}