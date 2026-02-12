using System;
using System.Collections.Generic;
using System.Text;

namespace ZooApp
{
    class Lion : Animal
    {
        public Lion(string name)
        {
            Name = name;
        }

        public override void MakeSound()
        {
            Console.WriteLine($"{Name}: Roars");
        }
        public override void Eat()
        {
            Console.WriteLine($"{Name} Is eating meat");
            base.Eat();
        }
    }
}
