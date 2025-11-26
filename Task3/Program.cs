using System;

class Program
{
    static void Main(string[] args)
    {
        Printer p = new Printer();

        // Call all overloaded methods
        p.Print("Hello, world!");
        p.Print(123);
        p.Print("Repeated Message", 3);
    }
}
