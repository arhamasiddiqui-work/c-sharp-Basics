// Unary operators: pre/post increment (++) and decrement (--)
namespace Operators;
class Unary
{
    static void Operator()
    {  // Pre-increment: increments the value before it is used
        int a = 10;
        int b = ++a;     // pre increment
        Console.WriteLine("a=" + a);   //11
        Console.WriteLine("b=" + b);   //11


        // Post-increment:  uses the current value, then increments it
        int x = 10;
        int y = x++;    // post increment
        Console.WriteLine("x=" + x);     //11
        Console.WriteLine("y=" + y);     //10

        //Pre-decrement: decrements the value before it is used
        int c = 10;
        int d = --c;  //  pre decrement
        Console.WriteLine("c=" + c);   //9
        Console.WriteLine("d=" + d);   //9

        //Post-decrement:  uses the current value, then decrements it
        int e = 10;
        int f = e--;    // post decrement
        Console.WriteLine("e=" + e);     //9
        Console.WriteLine("f=" + f);     //10


        //Unary minus: changes the sign to negative
        int g = 10;
        Console.WriteLine(-g);    //-10
    }
    // public static void Main(string[] args)
    // {
    //     Operator();
    // }
}


// Binary operators: 
// Arithmetic operators: +, -, *, /, %
// Assignment operators: =, +=, -=, *=, /=, %=
// Conditional/Relational operators: ==, !=, >, <, >=, <=
// Logical operators: &&, ||, !


// Ternary operators: (condition) ? True : False;
class Ternary
{
    static void Operator()
    {
        int num = 10;
        string result = num % 2 == 0 ? "Even" : "Odd";
        Console.WriteLine(result);
    }
    // public static void Main(string[] args)
    // {
    //     Operator();
    // }
}
