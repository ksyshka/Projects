using System;
namespace MyFinalProject
{
	public class Empty : Cell
	{
        public Empty(int i, int j)
           : base(i, j)
        {
        }

        public Empty() : base(0, 0)
        {
        }

        public override void PrintOpen()
        {
            Console.Write(".");
        }

    }
}

