namespace Inheritance;
// Inheritance: used for code reusability, inheriting features from parent class to child class
// loose coupling: always create parent class reference & child class object
// types of Inheritance: Single(base->derived), Multiple(base->derived->subderived), Hierarchical(base->derived1->derived2) 

//example 1: 
class A
{
    internal void Func1()
    {
        Console.WriteLine("In A");
    }
}
class B : A
{
    internal void Func2()
    {
        Console.WriteLine("In B");
    }
}
class C : B
{
    internal void Func3()
    {
        Console.WriteLine("In C");
    }
}

// example 2:
class Admin
{
    public int Id;
    public string Name = "";
    internal void DisplayAdmin()
    {
        Console.WriteLine("Id: " + Id + " Name: " + Name);
    }
}
class Manager : Admin
{
    public int Salary;
    internal void DisplayManager()
    {
        Console.WriteLine("Salary: " + Salary);
    }
}
class Employee : Manager
{
    public int Incentive;
    internal void DisplayEmployee()
    {
        Console.WriteLine("Bonus: " + Incentive);
    }
}

class Inheritance
{
    // public static void Main(string[] args)
    // {
    //     C obj = new C();
    //     obj.Func1();
    //     obj.Func2();
    //     obj.Func3();

        // Employee emp = new Employee();
        // emp.Id = 1;
        // emp.Name = "John";
        // emp.Salary = 10000;
        // emp.Incentive = 5000;

        // emp.DisplayAdmin();
        // emp.DisplayManager();
        // emp.DisplayEmployee();
    // }
}
