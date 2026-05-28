using System;

// The Employee class inherits from the abstract Person class.
// It must implement the SayName() method because Person declared it as abstract.
public class Employee : Person
{
    // Implement the SayName() method.
    // This method prints the employee's full name to the console.
    public override void SayName()
    {
        Console.WriteLine("Name: " + FirstName + " " + LastName);
    }
}
