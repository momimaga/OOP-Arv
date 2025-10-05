using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP_Arv
{
    public class Bulldog : Dog
    {
        public bool Snores { get; set; } = true;

        public Bulldog(string name = "Bulldog", int age = 4, string color = "White", double weight = 25.0, string habitat = "Home")
            : base(name, age, color, weight, habitat)
        {
            Breed = "Bulldog";
        }

        public override void MakeSound()
        {
            Console.WriteLine($"{Name} grunts and barks!");
        }

        public void Snore()
        {
            Console.WriteLine($"{Name} is snoring loudly!");
        }
    }
}
