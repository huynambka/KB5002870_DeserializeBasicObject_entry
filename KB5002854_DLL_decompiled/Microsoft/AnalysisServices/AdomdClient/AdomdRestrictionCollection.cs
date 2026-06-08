using System;
using System.Collections;

namespace Microsoft.AnalysisServices.AdomdClient;

public sealed class AdomdRestrictionCollection : MarshalByRefObject, IList, ICollection, IEnumerable
{
	public struct Enumerator : IEnumerator
	{
		private int currentIndex;

		private AdomdRestrictionCollection restrictions;

		public AdomdRestriction Current
		{
			get
			{
				try
				{
					return restrictions[currentIndex];
				}
				catch (ArgumentException)
				{
					throw new InvalidOperationException();
				}
			}
		}

		object IEnumerator.Current => Current;

		internal Enumerator(AdomdRestrictionCollection restrictions)
		{
			this.restrictions = restrictions;
			currentIndex = -1;
		}

		public bool MoveNext()
		{
			if (++currentIndex >= restrictions.Count)
			{
				return false;
			}
			return true;
		}

		public void Reset()
		{
			currentIndex = -1;
		}
	}

	private AdomdRestrictionCollectionInternal collectionInternal;

	public bool IsSynchronized => ((ICollection)collectionInternal).IsSynchronized;

	public object SyncRoot => ((ICollection)collectionInternal).SyncRoot;

	public int Count => collectionInternal.Count;

	public bool IsFixedSize => ((IList)collectionInternal).IsFixedSize;

	public bool IsReadOnly => ((IList)collectionInternal).IsReadOnly;

	public AdomdRestriction this[int index]
	{
		get
		{
			return (AdomdRestriction)collectionInternal[index];
		}
		set
		{
			collectionInternal[index] = value;
		}
	}

	object IList.this[int index]
	{
		get
		{
			return ((IList)collectionInternal)[index];
		}
		set
		{
			((IList)collectionInternal)[index] = value;
		}
	}

	internal AdomdRestrictionCollectionInternal InternalCollection => collectionInternal;

	public AdomdRestrictionCollection()
	{
		collectionInternal = new AdomdRestrictionCollectionInternal(this);
	}

	public AdomdRestriction Find(string propertyName)
	{
		return Find(propertyName, null);
	}

	public AdomdRestriction Find(string propertyName, string propertyNamespace)
	{
		XmlaPropertyKey key = new XmlaPropertyKey(propertyName, propertyNamespace);
		int num = collectionInternal.IndexOf(key);
		if (num != -1)
		{
			return this[num];
		}
		return null;
	}

	public void CopyTo(AdomdRestriction[] array, int index)
	{
		((ICollection)this).CopyTo((Array)array, index);
	}

	void ICollection.CopyTo(Array array, int index)
	{
		((ICollection)collectionInternal).CopyTo(array, index);
	}

	public Enumerator GetEnumerator()
	{
		return new Enumerator(this);
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return GetEnumerator();
	}

	public AdomdRestriction Add(AdomdRestriction value)
	{
		return (AdomdRestriction)collectionInternal.Add(value);
	}

	public AdomdRestriction Add(string propertyName, object value)
	{
		return (AdomdRestriction)collectionInternal.Add(new AdomdRestriction(propertyName, value));
	}

	public AdomdRestriction Add(string propertyName, string propertyNamespace, object value)
	{
		return (AdomdRestriction)collectionInternal.Add(new AdomdRestriction(propertyName, propertyNamespace, value));
	}

	int IList.Add(object value)
	{
		return ((IList)collectionInternal).Add(value);
	}

	public void Clear()
	{
		collectionInternal.Clear();
	}

	public bool Contains(AdomdRestriction value)
	{
		return collectionInternal.Contains(value);
	}

	bool IList.Contains(object value)
	{
		return ((IList)collectionInternal).Contains(value);
	}

	public int IndexOf(AdomdRestriction value)
	{
		return collectionInternal.IndexOf(value);
	}

	int IList.IndexOf(object value)
	{
		return ((IList)collectionInternal).IndexOf(value);
	}

	public void Insert(int index, AdomdRestriction value)
	{
		collectionInternal.Insert(index, value);
	}

	void IList.Insert(int index, object value)
	{
		((IList)collectionInternal).Insert(index, value);
	}

	public void Remove(AdomdRestriction value)
	{
		collectionInternal.Remove(value);
	}

	void IList.Remove(object value)
	{
		((IList)collectionInternal).Remove(value);
	}

	public void RemoveAt(int index)
	{
		collectionInternal.RemoveAt(index);
	}
}
