using System;
using System.Collections;

namespace Microsoft.AnalysisServices.AdomdClient;

public sealed class MiningStructureCollection : ICollection, IEnumerable
{
	public struct Enumerator : IEnumerator
	{
		private MiningStructuresEnumerator enumer;

		public MiningStructure Current => enumer.Current;

		object IEnumerator.Current => Current;

		internal Enumerator(MiningStructureCollection miningStructures)
		{
			enumer = new MiningStructuresEnumerator(miningStructures.CollectionInternal);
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

	private MiningStructureCollectionInternal miningStructureCollectionInternal;

	public MiningStructure this[int index] => miningStructureCollectionInternal[index];

	public MiningStructure this[string index] => miningStructureCollectionInternal[index];

	public bool IsSynchronized => false;

	public object SyncRoot => miningStructureCollectionInternal.SyncRoot;

	public int Count => miningStructureCollectionInternal.Count;

	internal MiningStructureCollectionInternal CollectionInternal => miningStructureCollectionInternal;

	internal MiningStructureCollection(AdomdConnection connection)
	{
		miningStructureCollectionInternal = new MiningStructureCollectionInternal(connection);
	}

	public MiningStructure Find(string index)
	{
		return miningStructureCollectionInternal.Find(index);
	}

	public void CopyTo(MiningStructure[] array, int index)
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
