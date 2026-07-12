namespace OOPS;
// OOP (Object-Oriented Programming) is a programming paradigm (a way of thinking about designing and organizing programs)  that structures code using classes and objects, making it easier to manage, maintain, and reuse.

// Core concepts: Classes and Objects
// Main principles: Abstraction (hide unnecessary details),
//                  Encapsulation (protect data),
//                  Inheritance (code reuse),
//                  Polymorphism (one interface, many implementations:
//                                Overloading and Overriding)

class Employee
{
    private int id;
    private string name="";
    internal void Accept(int id, string name)
    {
        this.id = id;
        this.name = name;
    }
    internal void Display()
    {
        Console.WriteLine("Id: " + id + " Name: " + name);
    }
}
class OOPS
{
    //public static void Main(string[] args)
    // {
    //     // Create a Employee object:
    //     // Employee obj1 = new Employee();
    //     // obj1.Accept(1, "john");
    //     // obj1.Display();

    //     // Create an array to store 2 Employee objects
    //     Employee[] obj = new Employee[2];
    //     for (int i = 0; i < obj.Length; i++)
    //     {
    //         obj[i] = new Employee();

    //         Console.WriteLine("Enter id and name");
    //         int id = Convert.ToInt32(Console.ReadLine());
    //         string name =Console.ReadLine()??"";

    //         // Store user input in the current Employee object
    //         obj[i].Accept(id, name);

    //         // Display the current Employee object's details
    //         obj[i].Display();
    //     }

    // }
}