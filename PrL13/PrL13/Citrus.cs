using System;
using System.Drawing;
using System.Xml.Linq;

namespace PrL13
{
	public class Citrus:Fruit
	{
        private int _vitaminC;

        public int VitaminC
        {
            get
            {
                return _vitaminC;
            }
            set
            {
                if (value < 0)
                {
                    Console.WriteLine("Cannot be negative.");

                    return;
                }

                _vitaminC = value;
            }
        }
        public Citrus(string name, string color, int vitaminC)
            : base(name, color)
        {
            _vitaminC = vitaminC;
        }



        public override void Input()
        {
            Console.WriteLine("Name:");
            Name = Console.ReadLine();
            Console.WriteLine("Color:");
            Color = Console.ReadLine();
            Console.WriteLine("Color:");
            Color = Console.ReadLine();
        }

        public override void Print()
        {
            Console.WriteLine(this);
        }


        public override string ToString()
        {
            return $"Name: {this.Name}, Color:{this.Color}, Vitamin C:{_vitaminC}";
        }
    }
}

