// Abstraction: Hides implementation details. Achieved using abstract classes and interfaces. Abstract classes can have both abstract and non-abstract methods. Interfaces contain only abstract methods. We cannot create objects of abstract classes but can create objects of interface.

abstract class AbstractParent
{
    internal int a, b, c;
    internal void Accept(int a, int b)
    {
        this.a = a;
        this.b = b;
    }
    // abstract method have no body, must be implemented in the child class.
    internal abstract void Func1();
    internal abstract void Func2();
}
class AbstractChild : AbstractParent
{
    // override: Implements the abstract method.
    internal override void Func1()
    {
        c = a + b;
        Console.WriteLine("Adding both number:" + c);
    }
    internal override void Func2()
    {
        c = a - b;
        Console.WriteLine("Subtracting both number:" + c);
    }

}

class AbstractExample
{
    // public static void Main(string[] args)
    // {
    //     // Parent reference, child object 
    //     AbstractParent obj = new AbstractChild();
    //     obj.Accept(10, 5);
    //     obj.Func1();
    //     obj.Func2();
    // }
}