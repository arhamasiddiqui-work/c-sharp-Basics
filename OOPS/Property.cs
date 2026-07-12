// Property  :  used to provide getter & setter to read and write data 
// used to implement encapsulation


class Property
{
    private int width;
    
    public int Width
    {
        get => width;
        set => width = value;
    }

}

class PrpertyExample
{
    // public static void Main(string[] args)
    // {
    //     Property obj = new Property();
    //     obj.Width = 10;     // call setter
    //     Console.WriteLine(obj.Width);   // call getter

    // }
}