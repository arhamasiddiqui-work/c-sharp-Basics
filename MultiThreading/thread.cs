// thread: collection of lightweight/subProcess within a process.

// MultiThreading: running multiple task at same time  e.g: In OS we have multiple process running at same time, Main() function in C# is also a thread

// states of thread: Init State(create thread), Runnable State(start thread), Waiting State(using sleep() in thread), Dead/End State(process finished)

// types of thread: single thread(execute single task), multi thread(execute multiple task)

class SingleThreading
{
    internal void Display()
    {
        for (int i = 1; i <= 10; i++)
        {
            Console.WriteLine("Process" + i);
            Thread.Sleep(1000);  // sleep for 1 second
        }
    }
}

class MultiThreading
{
    internal void Display1()
    {
        for (int i = 1; i <= 10; i++)
        {
            Console.WriteLine("Process" + i);
            Thread.Sleep(1000);  // sleep for 1 second
        }
    }
    internal void Display2()
    {
        for (int i = 10; i <= 20; i++)
        {
            Console.WriteLine("Process" + i);
            Thread.Sleep(1000);  // sleep for 1 second
        }
    }
}


class ThreadExecution
{
    // public static void Main(string[] args)
    // {
    //     SingleThreading obj = new SingleThreading();

    //     // delegate or function pointer: ThreadStart.......
    //     // Making Thread enable: Thread.....
    //     ThreadStart th = new ThreadStart(obj.Display);
    //     Thread t = new Thread(th);
    //     t.Start();

    //     MultiThreading obj1 = new MultiThreading();
    //     // Making Thread delagate & enabling it
    //     ThreadStart th1 = new ThreadStart(obj1.Display1);
    //     Thread t1 = new Thread(th1);
    //     t1.Start();

    // // t1.Join() to make it synchronous, wait for current thread to finish
    //     t1.Join();  

    //     ThreadStart th2 = new ThreadStart(obj1.Display2);
    //     Thread t2 = new Thread(th2);
    //     t2.Start();
    // }
}