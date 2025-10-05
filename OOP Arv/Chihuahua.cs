using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP_Arv
{
    public class Chihuahua : Dog
    {
        public bool Shivers { get; set; } = true;

        public Chihuahua(string name = "Chihuahua", int age = 2, string color = "Tan", double weight = 3.0, string habitat = "Home")
            : base(name, age, color, weight, habitat)
        {
            Breed = "Chihuahua";
        }

        public override void MakeSound()
        {
            Console.WriteLine($"{Name} yaps in a high-pitched voice!");
        }

        public void Shake()
        {
            Console.WriteLine($"{Name} is shivering!");
        }
    }
}
