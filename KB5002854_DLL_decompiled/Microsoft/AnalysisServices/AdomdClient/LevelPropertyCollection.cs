using System;
using System.Collections;

namespace Microsoft.AnalysisServices.AdomdClient;

public sealed class LevelPropertyCollection : ICollection, IEnumerable
{
	public struct Enumerator : IEnumerator
	{
		private LevelPropsEnumerator enumer;

		public LevelProperty Current => enumer.Current;

		object IEnumerator.Current => Current;

		internal Enumerator(LevelPropertyCollection props)
		{
			enumer = new LevelPropsEnumerator(props.levelPropertyCollectionInternal);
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

	private LevelPropertyCollectionInternal levelPropertyCollectionInternal;

	public LevelProperty this[int index] => levelPropertyCollectionInternal[index];

	public LevelProperty this[string index] => levelPropertyCollectionInternal[index];

	public bool IsSynchronized => false;

	public object SyncRoot => levelPropertyCollectionInternal.SyncRoot;

	public int Count => levelPropertyCollectionInternal.Count;

	internal LevelPropertyCollection(AdomdConnection connection, Level parentLevel)
	{
		levelPropertyCollectionInternal = new LevelPropertyCollectionInternal(connection, parentLevel);
	}

	public LevelProperty Find(string index)
	{
		return levelPropertyCollectionInternal.Find(index);
	}

	public void CopyTo(LevelProperty[] array, int index)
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
