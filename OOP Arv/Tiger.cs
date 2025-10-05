using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP_Arv
{
    public class Tiger : Animal
    {
        public int StripeCount { get; set; } = 100;

        public Tiger(string name = "Tiger", int age = 5, string color = "Orange", double weight = 300.0, string habitat = "Jungle")
            : base(name, age, color, weight, habitat)
        {
        }

        public override void MakeSound()
        {
            Console.WriteLine($"{Name} roars!");
        }

        public void Hunt()
        {
            Console.WriteLine($"{Name} is hunting!");
        }
    }
}
