using System;
using System.Collections;

namespace Microsoft.AnalysisServices.AdomdClient;

public sealed class KpiCollection : ICollection, IEnumerable
{
	public struct Enumerator : IEnumerator
	{
		private KpisEnumerator enumer;

		public Kpi Current => enumer.Current;

		object IEnumerator.Current => Current;

		internal Enumerator(KpiCollection kpis)
		{
			enumer = new KpisEnumerator(kpis.CollectionInternal);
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

	private KpiCollectionInternal kpiCollectionInternal;

	public Kpi this[int index] => kpiCollectionInternal[index];

	public Kpi this[string index] => kpiCollectionInternal[index];

	public bool IsSynchronized => false;

	public object SyncRoot => kpiCollectionInternal.SyncRoot;

	public int Count => kpiCollectionInternal.Count;

	internal KpiCollectionInternal CollectionInternal => kpiCollectionInternal;

	internal KpiCollection(AdomdConnection connection, CubeDef parentCube)
	{
		kpiCollectionInternal = new KpiCollectionInternal(connection, parentCube);
	}

	public Kpi Find(string index)
	{
		return kpiCollectionInternal.Find(index);
	}

	public void CopyTo(Kpi[] array, int index)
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
