
class Conditional
{
    static void If()
    {
        int num=10;
        if(num > 0)
        {
            Console.WriteLine("Number is positive");
        }
        if (num % 2 == 0)
        {
            Console.WriteLine("Number is even");
        }
    }
    static void IfElse()
    {
        int marks = 85;
        if (marks >= 50)
        {
            Console.WriteLine("Pass");
        }
        else
        {
            Console.WriteLine("Fail");
        }
    }
    static void ElseIf()
    {
        int marks=75;
        if (marks >= 80)
        {
            Console.WriteLine("Grade A");
        }
        else if(marks >= 60)
        {
            Console.WriteLine("Grade B");
        }
        else
        {
            Console.WriteLine("Grade C");
        }
    }
    void conditionInput()
    {
        Console.WriteLine("Enter your age:");
        int age = Convert.ToInt32(Console.ReadLine());
        if (age >= 18)
        {
            Console.WriteLine("You can vote");
        }
        else
        {
            Console.WriteLine("You cannot vote");
        }

    }
    void Nestedcondition()
    {
        int a = 10;
        int b = 20;
        int c = 15;

        if (a > b)
        {
            if (a > c)
            {
                Console.WriteLine("a is greater");
            }
            else
            {
                Console.WriteLine("c is greater");
            }
        }
        else
        {
            if (b > c)
            {
                Console.WriteLine("b is greater");
            }
            else
            {
                Console.WriteLine("c is greater");
            }
        }
    }

    // public static void Main(string[] args)
    // {
    //     If();
    //     IfElse();
    //     ElseIf();

    //     Conditional input= new Conditional();
    //     input.conditionInput();

    //     Conditional nested= new Conditional();
    //     nested.Nestedcondition();
    // }
}