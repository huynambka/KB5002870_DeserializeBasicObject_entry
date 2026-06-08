using System.Collections;
using System.Collections.Generic;

namespace Microsoft.BusinessData.Infrastructure.Collections;

public interface IReadOnlyCollection<T> : IEnumerable<T>, IEnumerable
{
	int Count { get; }

	T this[int index] { get; }

	bool Contains(T item);

	void CopyTo(T[] array, int arrayIndex);
}
