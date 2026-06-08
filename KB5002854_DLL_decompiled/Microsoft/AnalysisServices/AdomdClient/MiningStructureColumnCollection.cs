using System;
using System.Collections;

namespace Microsoft.AnalysisServices.AdomdClient;

public sealed class MiningStructureColumnCollection : ICollection, IEnumerable
{
	public struct Enumerator : IEnumerator
	{
		private MiningStructureColumnsEnumerator enumer;

		public MiningStructureColumn Current => enumer.Current;

		object IEnumerator.Current => Current;

		internal Enumerator(MiningStructureColumnCollection miningStructureColumns)
		{
			enumer = new MiningStructureColumnsEnumerator(miningStructureColumns.CollectionInternal);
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

	private MiningStructureColumnCollectionInternal miningStructureColumnCollectionInternal;

	public MiningStructureColumn this[int index] => miningStructureColumnCollectionInternal[index];

	public MiningStructureColumn this[string index] => miningStructureColumnCollectionInternal[index];

	public bool IsSynchronized => false;

	public object SyncRoot => miningStructureColumnCollectionInternal.SyncRoot;

	public int Count => miningStructureColumnCollectionInternal.Count;

	internal MiningStructureColumnCollectionInternal CollectionInternal => miningStructureColumnCollectionInternal;

	internal MiningStructureColumnCollection(AdomdConnection connection, MiningStructure parentStructure)
	{
		miningStructureColumnCollectionInternal = new MiningStructureColumnCollectionInternal(connection, parentStructure);
	}

	internal MiningStructureColumnCollection(AdomdConnection connection, MiningStructureColumn parentColumn)
	{
		miningStructureColumnCollectionInternal = new MiningStructureColumnCollectionInternal(connection, parentColumn);
	}

	public MiningStructureColumn Find(string index)
	{
		return miningStructureColumnCollectionInternal.Find(index);
	}

	public void CopyTo(MiningStructureColumn[] array, int index)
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
