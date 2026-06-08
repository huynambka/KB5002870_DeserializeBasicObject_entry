using System.Collections.Generic;

namespace Cobalt;

public class DescendingDefaultComparer<T> : IComparer<T>
{
	public int Compare(T x, T y)
	{
		return Comparer<T>.Default.Compare(y, x);
	}
}
