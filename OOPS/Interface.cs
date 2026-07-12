// Interface: used for design patterns, collection of abstract methods (public by default), used for abstraction, used to achieve multiple inheritance (class can't inherit multiple classes), can't create object of interface, interface ref can store class object
interface Interface1
{
    void func1();
    void func2();
}
interface Interface2
{
    void func1();
    void func2();
    void func3();
}
class InterfaceImplement : Interface1, Interface2
{
    public void func1()
    {
        Console.WriteLine("In Interface1");
    }
    public void func2()
    {
        Console.WriteLine("In Interface1");
    }
    // same method name in both interfaces, explicit interface implementation
    void Interface2.func1()
    {
        Console.WriteLine("In Interface2");
    }
    void Interface2.func2()
    {
        Console.WriteLine("In Interface2");
    }
    void Interface2.func3()
    {
        Console.WriteLine("In Interface2");
    }
}

class InterfaceExample
{
    // public static void Main(string[] args)
    // {
    //     // interface ref & class object
    //     Interface1 obj1 = new InterfaceImplement();
    //     obj1.func1();
    //     obj1.func2();

    //     Interface2 obj2 = new InterfaceImplement();
    //     obj2.func1();
    //     obj2.func2();
    //     obj2.func3();
    // }
}