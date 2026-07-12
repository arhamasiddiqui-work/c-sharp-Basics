// Constructor: is a special method that is called when an object is created.
// type of constructor: default constructor, parameterized constructor, static constructor,

// Non-static / default constructor:
// class A
// {
//     A()  // nameblock of class embedded constructor
//     {  }
// }

// Parameterized constructor / non-static constructor: 
// class A
// {
//     A(int a, int b)
//     { }
// }

// static constructor: (will be called automatically)
// class A
// {
//     static A()
//     { }
// }

//copy/reference constructor:
// class A
// {
//     int a, b;
//     A()
//     {
//         a = 10; b = 10;
//     }
//     A(A obj)
//     {
//         this.a = obj.a;
//         this.b = obj.b;
//     }
// }

class ConstructorExample
{
    internal ConstructorExample()
    {
        Console.WriteLine("Default constructor");
    }

    internal ConstructorExample(int a, int b)
    {
        Console.WriteLine("Parameterized constructor");
    }

    static ConstructorExample()
    {
        // will be called automatically without creating object
        Console.WriteLine("Default/Static constructor");
    }
    
    // string x = "Hello";
    // ConstructorExample()
    // {
    //     Console.WriteLine(x.Length);
    // }
    // Console.WriteLine(x.Length); -> error if we do without constructor in class
}

class CopyConstructor
{
    int a, b;
    internal CopyConstructor()
    {
        a = 10; b = 10;
        Console.WriteLine("default constructor: " + a + b); // concatenation

    }
    internal CopyConstructor(int a, int b)
    {
        this.a = a;
        this.b = b;
        Console.WriteLine("Parameterized constructor: " + a * b); 
    }

    internal CopyConstructor(CopyConstructor reference)  // copy reference constructor
    {
        this.a = reference.a;
        this.b = reference.b;
        Console.WriteLine(" Copy constructor: " + a * b);
    }
}


class Constructors
{
    // public static void Main(string[] args)
    // {
    //     ConstructorExample Default = new ConstructorExample();
    //     ConstructorExample Param = new ConstructorExample(10, 10);

    //     CopyConstructor obj = new CopyConstructor();
    //     CopyConstructor obj1 = new CopyConstructor(10, 20);
    //     CopyConstructor obj2 = new CopyConstructor(obj);  // obj2 = obj

    // }
}