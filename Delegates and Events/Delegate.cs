// Delegate: it's called a function pointer means we can point to the address of function using a delegate to call the actual function, intermediate b/w function &obj,  realworld usecase: in event handling process

//Types: single-cast(1 delegate to 1 func), multi-cast(1 delegate to multiple func)

// if its a parameterized func then we need to create a delegate with params

class SingleCastDelegate
{
    internal void func1() //without params
    {
        Console.WriteLine("Welcome to C#");
    }
    public delegate void func1Handler();//without params

    internal void func2(int a, int b)  // with params
    {
        Console.WriteLine(a + b);
    }
    public delegate void func2Handler(int a, int b); //with params

}

class MultiCastDelegae
{
    internal void Add(int a, int b)
    {
        Console.WriteLine("Addition " + (a + b));
    }
    internal void Sub(int a, int b)
    {
        Console.WriteLine("Subtraction " + (a - b));
    }
    internal void Multi(int a, int b)
    {
        Console.WriteLine("Multiplication " + (a * b));
    }

    public delegate void funcHandler(int a, int b);
}


class DelegateExample
{
    // public static void Main(string[] args)
    // {
    //     SingleCastDelegate obj = new SingleCastDelegate();

    //     SingleCastDelegate.func1Handler delegate1 = new SingleCastDelegate.func1Handler(obj.func1);
    //     delegate1(); // calling func1() through delegate
    //     delegate1();

    //     SingleCastDelegate.func2Handler delegate2 = new SingleCastDelegate.func2Handler(obj.func2);
    //     delegate2(10, 10); // calling func2() through delegate
    //     delegate2(5, 5);


    //     MultiCastDelegae obj1 = new MultiCastDelegae();

    //     // from one delagate calling all the methods:
    //     MultiCastDelegae.funcHandler delegate3 = new MultiCastDelegae.funcHandler(obj1.Add);
    //     // connecting to delegates:
    //     delegate3 += obj1.Sub;
    //     delegate3 += obj1.Multi;
    //     delegate3(10, 10);
    // }
}