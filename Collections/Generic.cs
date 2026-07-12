// Generic collection->specific data type (List, dictionary,hashset,Sortedlist, stack, queue).
// List-> store data in list only one type of data, contains add & remove methods to Add & Remove elements

// Dictionary-> store data using key,value pair, contains add & remove methods

//HashSet->  store data in list similar to list only one type of data, contains add & remove methods to Add & Remove elements

// SortedList:> store data using key,value pair, similar to hashtable but data is stored in ascending order on the basis of key e.g: alphabetical order

// Stack-> store data in LIFO(last in first out), contains Push & Pop methods to add & remove elements,  & Peek method(display the top element)

// Queue-> store data in FIFO(first in first out), contains enqueue & dequeue methods to add & remove elements,  & Peek method(display the first element)
class GenericCollections
{
    internal void Listfunc()
    {
        List<Object> list = new List<Object>();

        list.Add(1);
        list.Add(2);
        list.Add(3);
        list.Add("ABC");
        list.Add(true);

        list.Remove(2);

        Console.WriteLine("Using for loop");
        for (int i = 0; i < list.Count; i++)
        {
            Console.WriteLine(list[i]);
        }

        Console.WriteLine("Using foreach loop");
        foreach (Object i in list)
        {
            Console.WriteLine(i);
        }
    }

    internal void DictionaryFunc()
    {
        Dictionary<String, Object> dict = new Dictionary<String, Object>();
        dict.Add("id", 1);
        dict.Add("Name", "John");
        dict.Add("Age", 25);
        dict.Add("Email", "fWbZ9@example.com");

        dict.Remove("Email");

        foreach (KeyValuePair<String, Object> d in dict)
        {
            Console.WriteLine("Key is " + d.Key + " & Value is " + d.Value);
        }
    }

    internal void HashSetFunc()
    {
        HashSet<Object> set = new HashSet<Object>();

        set.Add(1);
        set.Add(2);
        set.Add(3);
        set.Add("ABC");
        set.Add(true);

        set.Add(2);   // Duplicate, won't be added

        set.Remove(3);

        foreach (Object i in set)
        {
            Console.WriteLine(i);
        }

    }

    internal void SortedListfunc()
    {
        SortedList<String, Object> list = new SortedList<string, object>();
        list.Add("id", 1);
        list.Add("Name", "John");
        list.Add("Age", 25);
        // using foreach(KeyValuePair<String,Object>)
        foreach (KeyValuePair<String, Object> s in list)
        {
            Console.WriteLine("Key is " + s.Key + " & Value is " + s.Value);
        }
    }

    internal void Stackfunc()
    {
        Stack<Object> stack = new Stack<Object>();
        stack.Push(1);
        stack.Push(2);
        stack.Push(3);
        stack.Push("ABC");
        Console.WriteLine(stack.Pop());  // will delete top element, LIFO
        Console.WriteLine(stack.Peek());  // will display the top element

    }

    internal void QueueFunc()
    {
        Queue<Object> queue = new Queue<Object>();
        queue.Enqueue(1);
        queue.Enqueue(2);
        queue.Enqueue(3);
        queue.Enqueue("ABC");
        Console.WriteLine(queue.Dequeue());  // will delete first element, FIFO
        Console.WriteLine(queue.Peek());  // will display the first element
    }

}