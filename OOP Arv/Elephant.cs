using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace OOP_Arv
{
    public class Elephant : Animal
    {
        public double TrunkLength { get; set; } = 2.0; // meter

        public Elephant(string name = "Elephant", int age = 10, string color = "Gray", double weight = 5000.0, string habitat = "Savannah")
            : base(name, age, color, weight, habitat)
        {
        }

        public override void MakeSound()
        {
            Console.WriteLine($"{Name} trumpets!");
        }

        public void SprayWater()
        {
            Console.WriteLine($"{Name} sprays water with its trunk!");
        }
    }
}
