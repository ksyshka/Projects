using System;
namespace MyFinalProject
{
	public class Bomb : Cell
	{
        private int _numberOfBomb;

        public Bomb(int i, int j, int numberOfBomb)
           : base(i, j)
        {
            _numberOfBomb = numberOfBomb;
        }
       
        public Bomb() : base(0, 0)
        {
            _numberOfBomb = 1;
        }

        public override void PrintOpen()
        {
            Console.Write("☼");
        }

    }
}

