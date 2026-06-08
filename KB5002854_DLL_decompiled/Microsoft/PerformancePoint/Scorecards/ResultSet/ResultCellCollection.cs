using System;
using System.Collections;

namespace Microsoft.PerformancePoint.Scorecards.ResultSet;

public abstract class ResultCellCollection : ICollection, IEnumerable
{
	public abstract int Count { get; }

	public abstract ResultCell this[int index] { get; }

	public abstract ResultCell this[ICollection indexes] { get; }

	public abstract ResultCell this[int index1, int index2] { get; }

	public abstract ResultCell this[int[] indexes] { get; }

	public abstract bool IsSynchronized { get; }

	public abstract object SyncRoot { get; }

	public abstract void CopyTo(ResultCell[] array, int index);

	public abstract void CopyTo(Array array, int index);

	public abstract IEnumerator GetEnumerator();
}
