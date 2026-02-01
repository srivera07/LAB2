/*
Name: Samuel Rivera
Course: CPS3330
Section: 01
Lab: Lab #2 – Console + Library
*/

using System;
using MyCreativeLibrary;

class Program
{
    static void Main()
    {
        var greeter = new CreativeGreeter();
        Console.WriteLine(greeter.GetGreeting("Samuel Rivera"));
        
        Console.WriteLine("Multiply 6 x 7 = " + greeter.MultiplyNumbers(6, 7));
    }
}
