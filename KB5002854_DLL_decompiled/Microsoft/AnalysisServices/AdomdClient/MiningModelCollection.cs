using System;
using System.Collections;

namespace Microsoft.AnalysisServices.AdomdClient;

public sealed class MiningModelCollection : ICollection, IEnumerable
{
	public struct Enumerator : IEnumerator
	{
		private MiningModelsEnumerator enumer;

		public MiningModel Current => enumer.Current;

		object IEnumerator.Current => Current;

		internal Enumerator(MiningModelCollection miningModels)
		{
			enumer = new MiningModelsEnumerator(miningModels.CollectionInternal);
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

	private MiningModelCollectionInternal miningModelCollectionInternal;

	public MiningModel this[int index] => miningModelCollectionInternal[index];

	public MiningModel this[string index] => miningModelCollectionInternal[index];

	public bool IsSynchronized => false;

	public object SyncRoot => miningModelCollectionInternal.SyncRoot;

	public int Count => miningModelCollectionInternal.Count;

	internal MiningModelCollectionInternal CollectionInternal => miningModelCollectionInternal;

	internal MiningModelCollection(AdomdConnection connection)
	{
		miningModelCollectionInternal = new MiningModelCollectionInternal(connection);
	}

	internal MiningModelCollection(MiningStructure structure)
	{
		miningModelCollectionInternal = new MiningModelCollectionInternal(structure);
	}

	public MiningModel Find(string index)
	{
		return miningModelCollectionInternal.Find(index);
	}

	public void CopyTo(MiningModel[] array, int index)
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
