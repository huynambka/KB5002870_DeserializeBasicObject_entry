using System.Collections;
using System.Collections.Generic;

namespace Cobalt.Base.Collections;

public interface IListEx<T> : IList<T>, ICollection<T>, IEnumerable<T>, IEnumerable
{
	void RemoveRange(int index, int count);

	void InsertRange(int index, IEnumerable<T> items);

	int BinarySearch(T element, Comparer<T> comparer, out int compares);
}
