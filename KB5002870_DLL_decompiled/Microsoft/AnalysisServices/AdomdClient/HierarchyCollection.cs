using System;
using System.Collections;

namespace Microsoft.AnalysisServices.AdomdClient;

public sealed class HierarchyCollection : ICollection, IEnumerable
{
	public struct Enumerator : IEnumerator
	{
		private HierarchiesEnumerator enumer;

		public Hierarchy Current => enumer.Current;

		object IEnumerator.Current => Current;

		internal Enumerator(HierarchyCollection hierarchies)
		{
			enumer = new HierarchiesEnumerator(hierarchies.CollectionInternal);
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

	private HierarchyCollectionInternal hierarchyCollectionInternal;

	public Hierarchy this[int index] => hierarchyCollectionInternal[index];

	public Hierarchy this[string index] => hierarchyCollectionInternal[index];

	public bool IsSynchronized => false;

	public object SyncRoot => hierarchyCollectionInternal.SyncRoot;

	public int Count => hierarchyCollectionInternal.Count;

	internal HierarchyCollectionInternal CollectionInternal => hierarchyCollectionInternal;

	internal HierarchyCollection(AdomdConnection connection, Set axis, string cubeName)
	{
		hierarchyCollectionInternal = new HierarchyCollectionInternal(connection, axis, cubeName);
	}

	internal HierarchyCollection(AdomdConnection connection, Dimension parentDimension, bool isAttribute)
	{
		hierarchyCollectionInternal = new HierarchyCollectionInternal(connection, parentDimension, isAttribute);
	}

	public Hierarchy Find(string index)
	{
		return hierarchyCollectionInternal.Find(index);
	}

	public void CopyTo(Hierarchy[] array, int index)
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
