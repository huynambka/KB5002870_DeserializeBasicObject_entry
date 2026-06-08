using System;
using System.Collections.Generic;

namespace Cobalt;

public class ReverseComparer<T> : IComparer<T> where T : IComparable
{
	public int Compare(T x, T y)
	{
		return checked(-1 * x.CompareTo(y));
	}
}
