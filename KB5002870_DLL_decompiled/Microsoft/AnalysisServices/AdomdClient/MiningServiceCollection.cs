using System;
using System.Collections;

namespace Microsoft.AnalysisServices.AdomdClient;

public sealed class MiningServiceCollection : ICollection, IEnumerable
{
	public struct Enumerator : IEnumerator
	{
		private MiningServicesEnumerator enumer;

		public MiningService Current => enumer.Current;

		object IEnumerator.Current => Current;

		internal Enumerator(MiningServiceCollection miningServices)
		{
			enumer = new MiningServicesEnumerator(miningServices.CollectionInternal);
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

	private MiningServiceCollectionInternal miningServiceCollectionInternal;

	public MiningService this[int index] => miningServiceCollectionInternal[index];

	public MiningService this[string index] => miningServiceCollectionInternal[index];

	public bool IsSynchronized => false;

	public object SyncRoot => miningServiceCollectionInternal.SyncRoot;

	public int Count => miningServiceCollectionInternal.Count;

	internal MiningServiceCollectionInternal CollectionInternal => miningServiceCollectionInternal;

	internal MiningServiceCollection(AdomdConnection connection)
	{
		miningServiceCollectionInternal = new MiningServiceCollectionInternal(connection);
	}

	public MiningService Find(string index)
	{
		return miningServiceCollectionInternal.Find(index);
	}

	public void CopyTo(MiningService[] array, int index)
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
