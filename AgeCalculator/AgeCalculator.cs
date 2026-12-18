using System;

class AgeCalculator
{

    const string StudentName = "Alabanza, Timothy Beau D.";

    static void Main()
    {
        string runAgain;

        do
        {
            Console.WriteLine("Student: " + StudentName);
            Console.WriteLine("Program: Age Calculator");
            Console.WriteLine();

            // Step 4: get the current year
            int currentYear = DateTime.Now.Year;

            // Step 3: input birth year
            int birthYear;
            while (true)
            {
                Console.Write("Enter your birth year: ");
                string input = Console.ReadLine();
                if (int.TryParse(input, out birthYear) && birthYear > 0 && birthYear <= currentYear)
                    break;
                Console.WriteLine($"Invalid year. Enter a year between 1 and {currentYear}.");
            }

            // Step 5: calculate age
            int age = currentYear - birthYear;

            // Step 6: display age
            Console.WriteLine($"You are {age} years old.");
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
