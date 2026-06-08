using System;
using System.Collections;

namespace Microsoft.AnalysisServices.AdomdClient;

public sealed class LevelCollection : ICollection, IEnumerable
{
	public struct Enumerator : IEnumerator
	{
		private LevelsEnumerator enumer;

		public Level Current => enumer.Current;

		object IEnumerator.Current => Current;

		internal Enumerator(LevelCollection levels)
		{
			enumer = new LevelsEnumerator(levels.CollectionInternal);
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

	private LevelCollectionInternal levelCollectionInternal;

	public Level this[int index] => levelCollectionInternal[index];

	public Level this[string index] => levelCollectionInternal[index];

	public bool IsSynchronized => false;

	public object SyncRoot => levelCollectionInternal.SyncRoot;

	public int Count => levelCollectionInternal.Count;

	internal LevelCollectionInternal CollectionInternal => levelCollectionInternal;

	internal LevelCollection(AdomdConnection connection, Hierarchy parentHierarchy)
	{
		levelCollectionInternal = new LevelCollectionInternal(connection, parentHierarchy);
	}

	public Level Find(string index)
	{
		return levelCollectionInternal.Find(index);
	}

	public void CopyTo(Level[] array, int index)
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
