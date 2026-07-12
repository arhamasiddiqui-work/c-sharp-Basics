//  NonGeneric collection->without any data type (ArrayList,Hashtable, SortedList stack, queue).

// ArrayList-> store data in list, contains add & remove methods to add & remove elements

//Hashtable-> store data using key,value pair, where key is the user define unique identity and value is the data, contains Add & Remove methods

// SortedList-> store data using key,value pair, similar to hashtable but data is stored in ascending order on the basis of key e.g: alphabetical order

// Stack-> store data in LIFO(last in first out), contains Push & Pop methods to add & remove elements,  & Peek method(display the top element)

// Queue-> store data in FIFO(first in first out), contains enqueue & dequeue methods to add & remove elements,  & Peek method(display the first element)
using System.Collections;
class NonGenericCollections
{
    internal void ArrayListfunc()
    {
        ArrayList list = new ArrayList();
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

    internal void HashTablefunc()
    {
        Hashtable table = new Hashtable();
        table.Add("id", 1);
        table.Add("Name", "John");
        table.Add("Age", 25);
        table.Add("Email", "fWbZ9@example.com");
        table.Remove("Email");

        //cant use indexer in hashtable so that's why we use foreach(DictionaryEntry)
        foreach (DictionaryEntry h in table)
        {
            Console.WriteLine("Key is " + h.Key + " & Value is " + h.Value);
        }
    }

    internal void SortedListfunc()
    {
        SortedList list = new SortedList();
        list.Add("id", 1);
        list.Add("Name", "John");
        list.Add("Age", 25);
        foreach (DictionaryEntry s in list)
        {
            Console.WriteLine("Key is " + s.Key + " & Value is " + s.Value);
        }
    }

    internal void Stackfunc()
    {
        Stack stack = new Stack();
        stack.Push(1);
        stack.Push(2);
        stack.Push(3);
        stack.Push("ABC");
        Console.WriteLine(stack.Pop());  // will delete top element, LIFO
        Console.WriteLine(stack.Peek());  // will display the top element

    }

    internal void QueueFunc()
    {
        Queue queue = new Queue();
        queue.Enqueue(1);
        queue.Enqueue(2);
        queue.Enqueue(3);
        queue.Enqueue("ABC");
        Console.WriteLine(queue.Dequeue());  // will delete first element, FIFO
        Console.WriteLine(queue.Peek());  // will display the first element
    }

}