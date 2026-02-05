using System;

namespace PrL13
{
	public class Fruit
	{
        private string _name;
        private string _color;

		
        public string Name
		{
			get
			{
				return _name;
			}
			set
			{
				_name = value;
			}
		}

        public string Color
        {
            get
            {
                return _color;
            }
            set
            {
                _color = value;
            }
        }

        public Fruit(string name, string color)
        {
            _name = name;
            _color = color;
        }

        public virtual void Input()
        {
            Console.WriteLine("Name:");
            Name = Console.ReadLine();
            Console.WriteLine("Color:");
            Color = Console.ReadLine();

        }

        public virtual void Print()
        {
            Console.WriteLine(this);
        
        }

        public override string ToString()
        {
            return $"Name: {_name}, Color:{_color}";
        }

    }
}

