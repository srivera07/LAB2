/*
Name: Samuel Rivera
Course: CPS3330
Section: 01
Lab: Lab #2 – Creative Library
*/

using System;

namespace MyCreativeLibrary
{
    public class CreativeGreeter
    {
        public string GetGreeting(string name)
        {
            return $"Hello, {name}! Welcome to Samuel Rivera's Creative Library!";
        }

        public int MultiplyNumbers(int a, int b)
        {
            return a * b;
        }
    }
}
