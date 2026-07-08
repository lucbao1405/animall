using System;

namespace animall
{
    public abstract class Animal
    {
        protected string Weight { get; set; }
        protected string Height { get; set; }

        protected Animal(string weight, string height)
        {
            Weight = weight;
            Height = height;
        }

        public abstract void PrintInfo();
    }

    public class Dog : Animal
    {
        private string Name { get; set; }

        public Dog(string weight, string height, string name)
            : base(weight, height)
        {
            Name = name;
        }

        public override void PrintInfo()
        {
            Console.WriteLine("Weight : {0}\nHeight: {1}\nName: {2}", Weight, Height, Name);
        }
    }
}