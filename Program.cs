using System;

class Program
{
    static void Main(string[] args)
    {
        // Instantiate an Employee object and initialize its properties.
        Employee employee = new Employee()
        {
            FirstName = "Sample",
            LastName = "Student"
        };

        // Call the SayName() method implemented in the Employee class.
        employee.SayName();

        // Keep the console window open until the user presses Enter.
        Console.WriteLine("\nPress Enter to exit.");
        Console.ReadLine();
    }
}
