using System;
using System.Collections.Generic;
using System.Text;

namespace ZooApp
{
    class Elephant : Animal
    {
        public Elephant (string name)
        {
            Name = name;
        }

        public override void MakeSound()
        {
            Console.WriteLine($"{Name}: Trumpets");
        }
    }
}
