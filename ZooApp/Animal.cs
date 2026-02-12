using System;
using System.Collections.Generic;
using System.Text;

namespace ZooApp
{
    abstract class Animal
    {
        public string Name;
        public abstract void MakeSound();
        public virtual void Eat()
        {
            Console.WriteLine($"{Name} is eating.");
        }
    }
}
