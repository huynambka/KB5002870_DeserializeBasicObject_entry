using System;
using System.Collections;

namespace Microsoft.AnalysisServices.AdomdClient;

public sealed class MiningParameterCollection : ICollection, IEnumerable
{
	public struct Enumerator : IEnumerator
	{
		private MiningParametersEnumerator enumer;

		public MiningParameter Current => enumer.Current;

		object IEnumerator.Current => Current;

		internal Enumerator(MiningParameterCollection miningParameters)
		{
			enumer = new MiningParametersEnumerator(miningParameters.CollectionInternal);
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

	private MiningParameterCollectionInternal miningParameterCollectionInternal;

	public MiningParameter this[int index] => miningParameterCollectionInternal[index];

	public bool IsSynchronized => false;

	public object SyncRoot => miningParameterCollectionInternal.SyncRoot;

	public int Count => miningParameterCollectionInternal.Count;

	internal MiningParameterCollectionInternal CollectionInternal => miningParameterCollectionInternal;

	internal MiningParameterCollection(string parameters)
	{
		miningParameterCollectionInternal = new MiningParameterCollectionInternal(parameters);
	}

	public MiningParameter Find(string name)
	{
		Enumerator enumerator = GetEnumerator();
		while (enumerator.MoveNext())
		{
			MiningParameter current = enumerator.Current;
			if (string.Compare(current.Name, name, StringComparison.Ordinal) == 0)
			{
				return current;
			}
		}
		return null;
	}

	public void CopyTo(MiningParameter[] array, int index)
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
