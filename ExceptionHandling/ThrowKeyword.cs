// Throw: used to call exceptions manually


//create my own name exception: MyExceptionName : Exception
class MyException : Exception
{
    // make Message a property
    public string _Message
    {
        get => "Enter only positive numbers!";
    }
}
class ThrowKeyword
{
    // public static void Main(string[] args)
    // {
    //     int num;
    //     try
    //     {
    //         Console.WriteLine("Enter a number");
    //         num = Convert.ToInt32(Console.ReadLine());

    //         if (num < 0)
    //         {
    //             throw new MyException();
    //         }

    //         Console.WriteLine("Number is: " + num);
    //     }
    //     catch (MyException e)
    //     {
    //         Console.WriteLine(e._Message);
    //     }
    // }
}