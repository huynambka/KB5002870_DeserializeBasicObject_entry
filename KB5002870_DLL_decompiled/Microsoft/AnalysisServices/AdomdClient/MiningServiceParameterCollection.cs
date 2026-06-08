using System;
using System.Collections;

namespace Microsoft.AnalysisServices.AdomdClient;

public sealed class MiningServiceParameterCollection : ICollection, IEnumerable
{
	public struct Enumerator : IEnumerator
	{
		private MiningServiceParametersEnumerator enumer;

		public MiningServiceParameter Current => enumer.Current;

		object IEnumerator.Current => Current;

		internal Enumerator(MiningServiceParameterCollection miningServiceParameters)
		{
			enumer = new MiningServiceParametersEnumerator(miningServiceParameters.CollectionInternal);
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

	private MiningServiceParameterCollectionInternal miningServiceParameterCollectionInternal;

	public MiningServiceParameter this[int index] => miningServiceParameterCollectionInternal[index];

	public MiningServiceParameter this[string index] => miningServiceParameterCollectionInternal[index];

	public bool IsSynchronized => false;

	public object SyncRoot => miningServiceParameterCollectionInternal.SyncRoot;

	public int Count => miningServiceParameterCollectionInternal.Count;

	internal MiningServiceParameterCollectionInternal CollectionInternal => miningServiceParameterCollectionInternal;

	internal MiningServiceParameterCollection(AdomdConnection connection, MiningService parentService)
	{
		miningServiceParameterCollectionInternal = new MiningServiceParameterCollectionInternal(connection, parentService);
	}

	public MiningServiceParameter Find(string index)
	{
		return miningServiceParameterCollectionInternal.Find(index);
	}

	public void CopyTo(MiningServiceParameter[] array, int index)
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
