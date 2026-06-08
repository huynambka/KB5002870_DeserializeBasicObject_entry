using System;
using System.Collections;

namespace Microsoft.AnalysisServices.AdomdClient;

public sealed class MiningModelColumnCollection : ICollection, IEnumerable
{
	public struct Enumerator : IEnumerator
	{
		private MiningModelColumnsEnumerator enumer;

		public MiningModelColumn Current => enumer.Current;

		object IEnumerator.Current => Current;

		internal Enumerator(MiningModelColumnCollection miningModelColumns)
		{
			enumer = new MiningModelColumnsEnumerator(miningModelColumns.CollectionInternal);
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

	private MiningModelColumnCollectionInternal miningModelColumnCollectionInternal;

	public MiningModelColumn this[int index] => miningModelColumnCollectionInternal[index];

	public MiningModelColumn this[string index] => miningModelColumnCollectionInternal[index];

	public bool IsSynchronized => false;

	public object SyncRoot => miningModelColumnCollectionInternal.SyncRoot;

	public int Count => miningModelColumnCollectionInternal.Count;

	internal MiningModelColumnCollectionInternal CollectionInternal => miningModelColumnCollectionInternal;

	internal MiningModelColumnCollection(AdomdConnection connection, MiningModel parentModel)
	{
		miningModelColumnCollectionInternal = new MiningModelColumnCollectionInternal(connection, parentModel);
	}

	internal MiningModelColumnCollection(AdomdConnection connection, MiningModelColumn parentColumn)
	{
		miningModelColumnCollectionInternal = new MiningModelColumnCollectionInternal(connection, parentColumn);
	}

	public MiningModelColumn Find(string index)
	{
		return miningModelColumnCollectionInternal.Find(index);
	}

	public void CopyTo(MiningModelColumn[] array, int index)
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
