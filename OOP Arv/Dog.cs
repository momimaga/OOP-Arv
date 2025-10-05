using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP_Arv
{
    public class Dog : Animal
    {
        public string Breed { get; set; } = "Unknown";

        public Dog(string name = "Dog", int age = 3, string color = "Brown", double weight = 20.0, string habitat = "Home")
            : base(name, age, color, weight, habitat)
        {
        }

        public override void MakeSound()
        {
            Console.WriteLine($"{Name} barks!");
        }

        public void Fetch()
        {
            Console.WriteLine($"{Name} fetches the ball!");
        }
    }
}
