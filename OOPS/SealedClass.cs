// sealed class: it can't be inherited, used for security
sealed class SealedClass1
{
    void func1()
    {
        Console.WriteLine("In SealedClass1");
    }
}

// class SealedClass2 : SealedClass1   // it can't be inherited due to sealed class
// {
//     void func2()
//     {
//         Console.WriteLine("In SealedClass2");
//     }
// }
