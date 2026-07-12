namespace AccessModifers;
// Access Modifiers:
// private: Can only be accessed within the same class.
// internal: Can be accessed anywhere within the same project not outside project.
// protected: Can only be accessed within the same class or by derived/child class outside the project.
// public: Can be accessed from anywhere

class AccessModifiers
{
    private void func1()
    {
        Console.WriteLine("In Private function");
    }
    internal void func2()
    {
        Console.WriteLine("In Internal function");
    }
    protected void func3()
    {
        Console.WriteLine("In Protected function");
    }
    protected internal void func4()
    {
        Console.WriteLine("In Protected Internal function");
    }
    public void func5()
    {
        Console.WriteLine("In Public function");
    }
}
class Example
{
    // public static void Main(string[] args)
    // {
    //     AccessModifiers obj= new AccessModifiers();
    //     obj.func1();       //-> error due to private
    //     obj.func2();
    //     obj.func3();       //-> error due to protected
    //     obj.func4();
    //     obj.func5();
    // }
}