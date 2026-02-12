using System;
namespace MyFinalProject
{
	public class Figure : Cell
	{
        private int _amount;

        public Figure(int i, int j, int amount)
           : base(i, j)
        {
            _amount = amount;
        }

        public Figure() : base(0, 0)
        {
            _amount = 0;
        }

        public override void PrintOpen()
        {
            Console.Write($"{_amount}");
        }
    }
}

