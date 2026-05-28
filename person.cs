using System;

// This abstract class represents a person with a first and last name.
// 'abstract' means this class cannot be instantiated directly.
public abstract class Person
{
    // Property to store the person's first name.
    public string FirstName { get; set; }

    // Property to store the person's last name.
    public string LastName { get; set; }

    // Abstract method declaration.
    // It must be implemented by any class that inherits from Person.
    public abstract void SayName();
}
