using System;
using System.Collections;

namespace Microsoft.AnalysisServices.AdomdClient;

public sealed class DimensionCollection : ICollection, IEnumerable
{
	public struct Enumerator : IEnumerator
	{
		private DimensionsEnumerator enumer;

		public Dimension Current => enumer.Current;

		object IEnumerator.Current => Current;

		internal Enumerator(DimensionCollection dimensions)
		{
			enumer = new DimensionsEnumerator(dimensions.CollectionInternal);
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

	private DimensionCollectionInternal dimensionCollectionInternal;

	public Dimension this[int index] => dimensionCollectionInternal[index];

	public Dimension this[string index] => dimensionCollectionInternal[index];

	public bool IsSynchronized => false;

	public object SyncRoot => dimensionCollectionInternal.SyncRoot;

	public int Count => dimensionCollectionInternal.Count;

	internal DimensionCollectionInternal CollectionInternal => dimensionCollectionInternal;

	internal DimensionCollection(AdomdConnection connection, CubeDef parentCube)
	{
		dimensionCollectionInternal = new DimensionCollectionInternal(connection, parentCube);
	}

	public Dimension Find(string index)
	{
		return dimensionCollectionInternal.Find(index);
	}

	public void CopyTo(Dimension[] array, int index)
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
