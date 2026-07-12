// Overriding: override the old method(virtual) to new method(override), create same namemethod with same param from base class to derived class
// Overhiding: parent method does not override child method if we create parent ref then child obj will hide, if we create child ref then parent obj will hide, 
// Overloading: Defining multiple functions with the same name but different parameter lists (number, type, or order of parameters).
class Bill
{
    virtual public int calcBill(int amount)
    {
        return amount;
    }
}
class Customer : Bill
{
    override public int calcBill(int amount)
    {
        return amount + amount * 15 / 100;
    }
}
class OverRideExample
{
    // public static void Main(string[] args)
    // {
    //     //Parent Reference & Child Object
    //     Bill obj = new Customer();
    //     Console.WriteLine(obj.calcBill(1500));
    // }
}