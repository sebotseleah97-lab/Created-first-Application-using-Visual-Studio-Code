using System;

namespace ApplicationForm
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("===== APPLICATION FORM =====\n");

            // Full Name
            Console.Write("Enter Full Name: ");
            string fullName = Console.ReadLine();

            // Email Address
            Console.Write("Enter Email Address: ");
            string email = Console.ReadLine();

            // Phone Number
            Console.Write("Enter Phone Number: ");
            string phone = Console.ReadLine();

            // Gender
            Console.Write("Enter Gender (Male/Female/Other): ");
            string gender = Console.ReadLine();

            // Position Applying For
            Console.Write("Enter Position Applying For: ");
            string position = Console.ReadLine();

            // Reason / Motivation
            Console.Write("Why should we hire you? ");
            string reason = Console.ReadLine();

            // Display Summary
            Console.WriteLine("\n===== APPLICATION SUBMITTED =====");
            Console.WriteLine($"Full Name: {fullName}");
            Console.WriteLine($"Email: {email}");
            Console.WriteLine($"Phone: {phone}");
            Console.WriteLine($"Gender: {gender}");
            Console.WriteLine($"Position: {position}");
            Console.WriteLine($"Reason: {reason}");

            Console.WriteLine("\nThank you for applying!");
        }
    }
}
