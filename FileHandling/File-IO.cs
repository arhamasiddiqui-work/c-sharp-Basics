// C# lang provide System.IO namespace to manage file operations.
// File Operations: create, write(overwrite), append(add), read, delete, 
// Always(m.imp) use try-catch block while doing file operations
using System.IO;
class FileOperations
{
    String path = "test.txt";
    internal void createFile()
    {
        try
        {
            // used to create file: File.exists/File.create
            if (File.Exists(path))
            {
                Console.WriteLine("File already exists");
            }
            else
            {
                File.Create(path);
                Console.WriteLine("File created");
            }
        }
        catch (Exception e)
        {
            Console.WriteLine(e.Message.ToString());
        }
    }

    // internal void writeInFileStreamWay()
    // {
    //     // used to write content on file: StreamWriter......(path)
    //     StreamWriter sw = new StreamWriter(path);
    //     sw.WriteLine("Working on writing content in file");
    //     sw.Close();
    // }

    internal void writeInFileEzWay()
    {
        // used to write content on file: File.WriteAllText(path, data)
        try
        {
            String? data;
            Console.WriteLine("Enter data to write in file:");
            data = Console.ReadLine();
            File.WriteAllText(path, data);
        }
        catch (Exception e)
        {
            Console.WriteLine(e.Message.ToString());
        }
    }

    // internal void addInFileStreamWay()
    // {
    //     //used to append content in file: StreamWriter......(path, true)
    //     StreamWriter sw = new StreamWriter(path, true);
    //     sw.WriteLine("Working on appending content in file");
    //     sw.Close();
    // }

    internal void addInFileEzWay()
    {
        //used to append content in file: File.AppendAllText(path, data)
        try
        {
            String? data;
            Console.WriteLine("Enter data to append in file:");
            data = Console.ReadLine();
            File.AppendAllText(path, data);
        }
        catch (Exception e)
        {
            Console.WriteLine(e.Message.ToString());
        }
    }

    // internal void readFileStreamWay()
    // {
    //     //used to read content in file: StreamReader......(path), sr.ReadToEnd()
    //     StreamReader sr = new StreamReader(path);
    //     Console.WriteLine(sr.ReadToEnd());
    //     sr.Close();
    // }

    internal void readFileEzway()
    {
        try
        {
            //used to read content in file: File.ReadAllText(path)
            Console.WriteLine(File.ReadAllText(path));
        }
        catch (Exception e)
        {
            Console.WriteLine(e.Message.ToString());
        }
    }

    internal void deleteFile()
    {
        try
        {
            //used to delete file:  File.Delete(path)
            File.Delete(path);
        }
        catch (Exception e)
        {
            Console.WriteLine(e.Message.ToString());
        }
    }


}
class FileOperationsExecution
{
    // public static void Main(string[] args)
    // {
    //     FileOperations obj = new FileOperations();
    //     obj.createFile();
    //     // obj.writeInFileStreamWay();
    //     obj.writeInFileEzWay();
    //     // obj.addInFileStreamWay();
    //     obj.addInFileEzWay();
    //     // obj.readFileStreamWay();
    //     obj.readFileEzway();
    //     obj.deleteFile();   
    // }
}