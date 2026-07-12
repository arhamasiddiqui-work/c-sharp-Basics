namespace VariableOperations;
class Operation {
    int a;
    int b;
    int c;

// internal: accessible only within the same project, access modifier
 //taking input from user: Console.ReadLine();
    internal void Input()
    {
        Console.WriteLine("Enter first number");
        a = Convert.ToInt16(Console.ReadLine());

        Console.WriteLine("Enter second number");
        b = Convert.ToInt16(Console.ReadLine());
    }
    internal void Add()
    {
        c = a + b;
        Console.WriteLine("Adding both number:" + c);
    }
    internal void Sub()
    {
        c = a - b;
        Console.WriteLine("Subtracting both numbers:" + c);
    }
}

class Normalmethods
{
    int a=10;
    int b=10;
    int c;

// internal: accessible only within the same project, access modifier
    internal void Add()
    {
        c = a + b;  //instance
        Console.WriteLine("Adding both number:" + c);
    }
    internal void Sub()
    {
        c = a - b;  //instance
        Console.WriteLine("Subtracting both numbers:" + c);
    }
    internal static void StaticFunc()
        {
           int a =10;   // static
           Console.WriteLine("Static method: " +a);  
        }
    
}