using System;
using System.Collections;

namespace Microsoft.AnalysisServices.AdomdClient;

public sealed class MeasureCollection : ICollection, IEnumerable
{
	public struct Enumerator : IEnumerator
	{
		private MeasuresEnumerator enumer;

		public Measure Current => enumer.Current;

		object IEnumerator.Current => Current;

		internal Enumerator(MeasureCollection measures)
		{
			enumer = new MeasuresEnumerator(measures.CollectionInternal);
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

	private MeasureCollectionInternal measureCollectionInternal;

	public Measure this[int index] => measureCollectionInternal[index];

	public Measure this[string index] => measureCollectionInternal[index];

	public bool IsSynchronized => false;

	public object SyncRoot => measureCollectionInternal.SyncRoot;

	public int Count => measureCollectionInternal.Count;

	internal MeasureCollectionInternal CollectionInternal => measureCollectionInternal;

	internal MeasureCollection(AdomdConnection connection, CubeDef parentCube)
	{
		measureCollectionInternal = new MeasureCollectionInternal(connection, parentCube);
	}

	public Measure Find(string index)
	{
		return measureCollectionInternal.Find(index);
	}

	public void CopyTo(Measure[] array, int index)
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
