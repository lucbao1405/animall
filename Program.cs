using System;
using animall;

namespace animall
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Dog dog = new Dog("36kg", "26", "doge");
            dog.PrintInfo();
        }
    }
}