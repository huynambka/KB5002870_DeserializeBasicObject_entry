using System.Collections;
using System.Collections.Generic;

namespace Microsoft.SharePoint.Utilities;

internal interface IReadOnlyHashSet<T> : IEnumerable<T>, IEnumerable
{
	int Count { get; }

	bool Contains(T item);
}
