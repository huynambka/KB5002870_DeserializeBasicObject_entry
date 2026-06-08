using System;
using System.Collections;

namespace Microsoft.AnalysisServices.AdomdClient;

public sealed class MiningValueCollection : ICollection, IEnumerable
{
	public struct Enumerator : IEnumerator
	{
		private MiningValuesEnumerator enumer;

		public MiningValue Current => enumer.Current;

		object IEnumerator.Current => Current;

		internal Enumerator(MiningValueCollection MiningValues)
		{
			enumer = new MiningValuesEnumerator(MiningValues.CollectionInternal);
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

	private MiningValueCollectionInternal miningValueCollectionInternal;

	public MiningValue this[int index] => miningValueCollectionInternal[index];

	public bool IsSynchronized => false;

	public object SyncRoot => miningValueCollectionInternal.SyncRoot;

	public int Count => miningValueCollectionInternal.Count;

	internal MiningValueCollectionInternal CollectionInternal => miningValueCollectionInternal;

	internal MiningValueCollection()
	{
		miningValueCollectionInternal = new MiningValueCollectionInternal();
	}

	internal MiningValueCollection(MiningModelColumn column)
	{
		miningValueCollectionInternal = new MiningValueCollectionInternal(column);
	}

	public void CopyTo(MiningValue[] array, int index)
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
