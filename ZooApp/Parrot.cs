using System;
using System.Collections.Generic;
using System.Text;

namespace ZooApp
{
    class Parrot : Animal
    {
        public Parrot(string name)
        {
            Name = name;
        }
        public override void MakeSound()
        {
            Console.WriteLine($"{Name}: Squawks");
        }
    }
}
