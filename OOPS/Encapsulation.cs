// Encapsulation: hide data member of class and access it through methods or properties
class Encapsulation
{
    private int a;
    public void accessingThroughMethod()
    {
        Console.WriteLine(a);
    }
    public int accessingThroughProperty
    {
        get => a;
        set => a = value;
    }
}
class EncapsulationExample
{
    // public static void Main(string[] args)
    // {
    //     Encapsulation obj= new Encapsulation();
    //     obj.accessingThroughMethod();  // default value 0

    //     obj.accessingThroughProperty=10;  // setting value
    //     Console.WriteLine(obj.accessingThroughProperty); // getting value
    // }
}