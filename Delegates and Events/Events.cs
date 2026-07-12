// Event: perform an action when an event happens
// e.g in GUI: click a button -> click is the event
// Delegate is a part of an event & points to the method
// Event has 2 classes: Publisher (class that owns the event) & Subscriber (class that attaches a method to that event using += or -=)

// publisher: add & remove event
class EventDemo
{
    // create delegate
    public delegate void EventHandler();
    // create event with add & remove methods
    public event EventHandler MyEvent
    {
        add
        {
            Console.WriteLine("Event added");
        }
        remove
        {
            Console.WriteLine("Event removed");
        }
    }
}
class EventExecution
{
    // subscriber
    public void TestEvent()
    {
        EventDemo mytest = new EventDemo();
        mytest.MyEvent += mytest_MyEvent;  // Subscribe
        mytest.MyEvent -= mytest_MyEvent;  // Unsubscribe
    }
    private void mytest_MyEvent()
    {
        Console.WriteLine("Event Occured / fires / Invoked");
    }
    // public static void Main(string[] args)
    // {
    //     EventExecution obj = new EventExecution();
    //     obj.TestEvent();
    // }
}