using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;

namespace Microsoft.OData;

internal class ReadOnlyEnumerable : IEnumerable
{
	private readonly IEnumerable sourceEnumerable;

	internal ReadOnlyEnumerable(IEnumerable sourceEnumerable)
	{
		this.sourceEnumerable = sourceEnumerable;
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return sourceEnumerable.GetEnumerator();
	}
}
internal sealed class ReadOnlyEnumerable<T> : ReadOnlyEnumerable, IEnumerable<T>, IEnumerable
{
	private readonly IList<T> sourceList;

	private static readonly SimpleLazy<ReadOnlyEnumerable<T>> EmptyInstance = new SimpleLazy<ReadOnlyEnumerable<T>>(() => new ReadOnlyEnumerable<T>(new ReadOnlyCollection<T>(new List<T>(0))), isThreadSafe: true);

	internal ReadOnlyEnumerable()
		: this((IList<T>)new List<T>())
	{
	}

	internal ReadOnlyEnumerable(IList<T> sourceList)
		: base(sourceList)
	{
		this.sourceList = sourceList;
	}

	IEnumerator<T> IEnumerable<T>.GetEnumerator()
	{
		return sourceList.GetEnumerator();
	}

	internal static ReadOnlyEnumerable<T> Empty()
	{
		return EmptyInstance.Value;
	}

	internal void AddToSourceList(T itemToAdd)
	{
		sourceList.Add(itemToAdd);
	}
}
