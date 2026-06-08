using System.Collections;
using System.Collections.Generic;

namespace Microsoft.OData.UriParser;

internal sealed class ReadOnlyEnumerableForUriParser<T> : IEnumerable<T>, IEnumerable
{
	private IEnumerable<T> sourceEnumerable;

	internal ReadOnlyEnumerableForUriParser(IEnumerable<T> sourceEnumerable)
	{
		this.sourceEnumerable = sourceEnumerable;
	}

	IEnumerator<T> IEnumerable<T>.GetEnumerator()
	{
		return sourceEnumerable.GetEnumerator();
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return sourceEnumerable.GetEnumerator();
	}
}
