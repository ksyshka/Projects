using System;
using System.Collections.Generic;
namespace PrL13
{
	public struct FruitComparerByName:IComparer<Fruit>
	{
        public int Compare(Fruit? x, Fruit? y)
        {
            return x.Name.CompareTo(y.Name);
        }
    }
}

