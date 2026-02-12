using System;
namespace MyFinalProject
{
	public abstract class Cell
	{
        protected int _i;    
        protected int _j;

        public Cell(int i, int j)
        {
            _i = i;
            _j = j;
        }

        public Cell() : this(0, 0)
        {
            
        }

        public int I
        {
            get
            {
                return _i;
            }
            set
            {
                if (value < 0)
                {
                    Console.WriteLine("Помилка");

                    return;
                }

                _i = value;
            }
        }

        public int J
        {
            get
            {
                return _j;
            }
            set
            {
                if (value < 0)
                {
                    Console.WriteLine("Помилка");

                    return;
                }

                _j = value;
            }
        }

        public abstract void PrintOpen();
        
    }
}

