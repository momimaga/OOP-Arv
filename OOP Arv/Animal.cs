using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP_Arv
{
    public class Animal
    {
        // Gemensamma egenskaper
        public string Name { get; set; }
        public int Age { get; set; }
        public string Color { get; set; }
        public double Weight { get; set; }
        public string Habitat { get; set; }

        // Konstruktor
        public Animal(string name = "Unknown", int age = 0, string color = "Unknown", double weight = 0.0, string habitat = "Unknown")
        {
            Name = name;
            Age = age;
            Color = color;
            Weight = weight;
            Habitat = habitat;
        }

        // Gemensamma metoder
        public virtual void Eat()
        {
            Console.WriteLine($"{Name} is eating.");
        }

        public virtual void Sleep()
        {
            Console.WriteLine($"{Name} is sleeping.");
        }

        public virtual void Move()
        {
            Console.WriteLine($"{Name} is moving.");
        }

        public virtual void MakeSound()
        {
            Console.WriteLine($"{Name} makes a sound.");
        }
    }
}
