using System;
using System.Collections;

namespace Microsoft.AnalysisServices.AdomdClient;

public sealed class MiningContentNodeCollection : ICollection, IEnumerable
{
	public struct Enumerator : IEnumerator
	{
		private MiningContentNodesEnumerator enumer;

		public MiningContentNode Current => enumer.Current;

		object IEnumerator.Current => Current;

		internal Enumerator(MiningContentNodeCollection miningContentNodes)
		{
			enumer = new MiningContentNodesEnumerator(miningContentNodes.CollectionInternal);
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

	private MiningContentNodeCollectionInternal miningContentNodeCollectionInternal;

	public MiningContentNode this[int index] => miningContentNodeCollectionInternal[index];

	public MiningContentNode this[string index] => miningContentNodeCollectionInternal[index];

	public bool IsSynchronized => false;

	public object SyncRoot => miningContentNodeCollectionInternal.SyncRoot;

	public int Count => miningContentNodeCollectionInternal.Count;

	internal MiningContentNodeCollectionInternal CollectionInternal => miningContentNodeCollectionInternal;

	internal MiningContentNodeCollection(AdomdConnection connection, MiningModel parentMiningModel)
	{
		miningContentNodeCollectionInternal = new MiningContentNodeCollectionInternal(connection, parentMiningModel);
	}

	internal MiningContentNodeCollection(AdomdConnection connection, MiningModel parentMiningModel, string nodeUniqueName)
	{
		miningContentNodeCollectionInternal = new MiningContentNodeCollectionInternal(connection, parentMiningModel, nodeUniqueName);
	}

	internal MiningContentNodeCollection(AdomdConnection connection, MiningContentNode parentNode, MiningNodeTreeOpType operation)
	{
		miningContentNodeCollectionInternal = new MiningContentNodeCollectionInternal(connection, parentNode, operation);
	}

	public MiningContentNode Find(string index)
	{
		return miningContentNodeCollectionInternal.Find(index);
	}

	public void CopyTo(MiningContentNode[] array, int index)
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
