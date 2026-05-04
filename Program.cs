using System;

class Program
{
    // Step 1: Delegate
    delegate double Converter(double value);

    // Step 2: Methods
    static double CelsiusToFahrenheit(double c)
    {
        return (c * 9 / 5) + 32;
    }

    static double FahrenheitToCelsius(double f)
    {
        return (f - 32) * 5 / 9;
    }

    static void Main()
    {
        // Step 3: User input
        Console.Write("Enter temperature: ");
        double temp = Convert.ToDouble(Console.ReadLine());

        Console.WriteLine("Choose conversion:");
        Console.WriteLine("1 → Celsius to Fahrenheit");
        Console.WriteLine("2 → Fahrenheit to Celsius");

        int choice = Convert.ToInt32(Console.ReadLine());

        Converter convert;

        // Assign method to delegate
        if (choice == 1)
        {
            convert = CelsiusToFahrenheit;
        }
        else if (choice == 2)
        {
            convert = FahrenheitToCelsius;
        }
        else
        {
            Console.WriteLine("Invalid choice.");
            return;
        }

        // Perform conversion using delegate
        double result = convert(temp);

        // Display result
        Console.WriteLine("Converted temperature: " + result);
    }
}