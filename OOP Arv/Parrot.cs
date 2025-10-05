using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP_Arv
{
    public class Parrot : Animal
    {
        public bool CanTalk { get; set; } = true;

        public Parrot(string name = "Parrot", int age = 2, string color = "Green", double weight = 1.0, string habitat = "Rainforest")
            : base(name, age, color, weight, habitat)
        {
        }

        public override void MakeSound()
        {
            Console.WriteLine($"{Name} squawks!");
        }

        public void Fly()
        {
            Console.WriteLine($"{Name} is flying!");
        }
    }
}
