using System;
using System.Collections;

namespace Microsoft.AnalysisServices.AdomdClient;

public sealed class NamedSetCollection : ICollection, IEnumerable
{
	public struct Enumerator : IEnumerator
	{
		private NamedSetsEnumerator enumer;

		public NamedSet Current => enumer.Current;

		object IEnumerator.Current => Current;

		internal Enumerator(NamedSetCollection namedSets)
		{
			enumer = new NamedSetsEnumerator(namedSets.CollectionInternal);
		}

		public bool MoveNext()
		{
			return enumer.MoveNext();
		}

		public void Reset()
		{
			enumer.Reset();
		}
	}

	private NamedSetCollectionInternal namedSetCollectionInternal;

	public NamedSet this[int index] => namedSetCollectionInternal[index];

	public NamedSet this[string index] => namedSetCollectionInternal[index];

	public bool IsSynchronized => false;

	public object SyncRoot => namedSetCollectionInternal.SyncRoot;

	public int Count => namedSetCollectionInternal.Count;

	internal NamedSetCollectionInternal CollectionInternal => namedSetCollectionInternal;

	internal NamedSetCollection(AdomdConnection connection, CubeDef parentCube)
	{
		namedSetCollectionInternal = new NamedSetCollectionInternal(connection, parentCube);
	}

	public NamedSet Find(string index)
	{
		return namedSetCollectionInternal.Find(index);
	}

	public void CopyTo(NamedSet[] array, int index)
	{
		((ICollection)this).CopyTo((Array)array, index);
	}

	void ICollection.CopyTo(Array array, int index)
	{
		AdomdUtils.CheckCopyToParameters(array, index, Count);
		for (int i = 0; i < Count; i++)
		{
			array.SetValue(this[i], index + i);
		}
	}

	public Enumerator GetEnumerator()
	{
		return new Enumerator(this);
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return GetEnumerator();
	}
}
