using System;
using System.Security.Cryptography;

namespace MyFinalProject
{
	public interface IGame
	{
        void CreateBomb();
        void FillCells();
        void Print();
        Cell GetCellByСoordinates(int row, int column);
        ResultOfOpen Open(int i, int j);
    }
}

