using System;
using System.Collections;
using System.Data;

namespace Microsoft.AnalysisServices.AdomdClient;

public sealed class MiningDistributionCollection : ICollection, IEnumerable
{
	public struct Enumerator : IEnumerator
	{
		private MiningDistributionsEnumerator enumer;

		public MiningDistribution Current => enumer.Current;

		object IEnumerator.Current => Current;

		internal Enumerator(MiningDistributionCollection miningDistributions)
		{
			enumer = new MiningDistributionsEnumerator(miningDistributions.CollectionInternal);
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

	private MiningDistributionCollectionInternal miningDistributionCollectionInternal;

	public MiningDistribution this[int index] => miningDistributionCollectionInternal[index];

	public bool IsSynchronized => false;

	public object SyncRoot => miningDistributionCollectionInternal.SyncRoot;

	public int Count => miningDistributionCollectionInternal.Count;

	internal MiningDistributionCollectionInternal CollectionInternal => miningDistributionCollectionInternal;

	internal MiningDistributionCollection(AdomdConnection connection, MiningContentNode parentNode, DataRow[] rows)
	{
		miningDistributionCollectionInternal = new MiningDistributionCollectionInternal(connection, parentNode, rows);
	}

	public void CopyTo(MiningDistribution[] array, int index)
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
