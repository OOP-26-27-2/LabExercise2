using System;

class PasswordChecker
{

    const string StudentName = "Alabanza, Timothy Beau D.";

    static void Main()
    {
        Console.WriteLine("Student: " + StudentName);
        Console.WriteLine("Program: Basic Password Checker");
        Console.WriteLine();

        // Step 3: preset password
        const string correctPassword = "CSharpRocks";
        const int maxAttempts = 3;

        bool accessGranted = false;

        for (int attempt = 1; attempt <= maxAttempts; attempt++)
        {
            // Step 4: ask for the password
            Console.Write("Enter the password: ");
            string input = Console.ReadLine();

            if (input == correctPassword)
            {
                // Step 5: correct password
                Console.WriteLine("Access granted!");
                accessGranted = true;
                break;
            }

            // Step 6: incorrect password
            int attemptsLeft = maxAttempts - attempt;
            Console.WriteLine($"Incorrect password. Attempts left: {attemptsLeft}");
        }

        // Step 7: all attempts used
        if (!accessGranted)
        {
            Console.WriteLine("Too many failed attempts. Access denied!");
        }
    }
}
