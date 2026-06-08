using System;
using System.Collections;

namespace Microsoft.AnalysisServices.AdomdClient;

public sealed class CubeCollection : ICollection, IEnumerable
{
	public struct Enumerator : IEnumerator
	{
		private CubesEnumerator enumer;

		public CubeDef Current => enumer.Current;

		object IEnumerator.Current => Current;

		internal Enumerator(CubeCollection cubes)
		{
			enumer = new CubesEnumerator(cubes.CollectionInternal);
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

	private CubeCollectionInternal cubeCollectionInternal;

	public CubeDef this[int index] => cubeCollectionInternal[index];

	public CubeDef this[string index] => cubeCollectionInternal[index];

	public bool IsSynchronized => false;

	public object SyncRoot => cubeCollectionInternal.SyncRoot;

	public int Count => cubeCollectionInternal.Count;

	internal CubeCollectionInternal CollectionInternal => cubeCollectionInternal;

	internal CubeCollection(AdomdConnection connection)
	{
		cubeCollectionInternal = new CubeCollectionInternal(connection);
	}

	public CubeDef Find(string index)
	{
		return cubeCollectionInternal.Find(index);
	}

	public void CopyTo(CubeDef[] array, int index)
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
