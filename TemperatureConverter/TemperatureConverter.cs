using System;
using System.Globalization;

class TemperatureConverter
{
    // TODO: replace with your full name
    const string StudentName = "Your Full Name";

    static void Main()
    {
        string runAgain;

        do
        {
            Console.WriteLine("Student: " + StudentName);
            Console.WriteLine("Program: Temperature Converter");
            Console.WriteLine();

            // Step 3: choose conversion type
            Console.WriteLine("Select a conversion type:");
            Console.WriteLine("1. Celsius to Fahrenheit");
            Console.WriteLine("2. Fahrenheit to Celsius");
            Console.WriteLine("3. Celsius to Kelvin");

            int choice;
            while (true)
            {
                Console.Write("Enter your choice (1-3): ");
                string input = Console.ReadLine();
                if (int.TryParse(input, out choice) && choice >= 1 && choice <= 3)
                    break;
                Console.WriteLine("Invalid choice. Please enter 1, 2, or 3.");
            }

            // Step 4: input temperature
            double temperature;
            while (true)
            {
                Console.Write("Enter the temperature value: ");
                string input = Console.ReadLine();
                if (double.TryParse(input, NumberStyles.Float, CultureInfo.InvariantCulture, out temperature))
                    break;
                Console.WriteLine("Invalid number. Please try again.");
            }

            // Step 5: convert
            double convertedTemp;
            string targetUnit;

            switch (choice)
            {
                case 1:
                    convertedTemp = temperature * 9 / 5 + 32;
                    targetUnit = "Fahrenheit";
                    break;
                case 2:
                    convertedTemp = (temperature - 32) * 5 / 9;
                    targetUnit = "Celsius";
                    break;
                default:
                    convertedTemp = temperature + 273.15;
                    targetUnit = "Kelvin";
                    break;
            }

            // Step 6: display result to 2 decimal places
            Console.WriteLine($"Temperature in {targetUnit}: {convertedTemp.ToString("F2", CultureInfo.InvariantCulture)}");
            Console.WriteLine();

            // Step 7: run again?
            while (true)
            {
                Console.Write("Run again? (y/n): ");
                runAgain = (Console.ReadLine() ?? "").Trim().ToLower();
                if (runAgain == "y" || runAgain == "n")
                    break;
                Console.WriteLine("Please enter 'y' or 'n'.");
            }

            Console.WriteLine();

        } while (runAgain == "y");
    }
}
