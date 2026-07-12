// Poly(many)morphism(forms): we will create same name-method with multiple forms
// types of PM: static(OverLoading), dynamic(Overriding)
 class OverLoading
{
     internal void Add(int a, int b)
    {
     Console.WriteLine(a+b);
    }
     internal void Add(int a, int b, int c)
    {
     Console.WriteLine(a+b+c);   
    }
}
class OverRiding1
{  // virtual : allows child class to override
    internal virtual void Add(int a, int b)
    {
     Console.WriteLine(a+b);
    }
}
class OverRiding2 : OverRiding1
{  // override: overrides the virtual method from the parent class
    internal override void Add(int a, int b)
    {
     Console.WriteLine(a+b+10);
    }
}

class Polymorphism
{
//  public static void Main(string[] args)
//     {
//         OverLoading obj= new OverLoading();
//         obj.Add(10,10);
//         obj.Add(10,10,10);     

//         OverRiding1 obj1=new OverRiding1();
//         obj1.Add(10,10);   // Output: 20

//         OverRiding2 obj2=new OverRiding2();
//         obj2.Add(10,10);   // Output due to overriding: 30
//     }
}