using System;
using System.Collections;

namespace Microsoft.AnalysisServices.AdomdClient;

public sealed class AdomdPropertyCollection : MarshalByRefObject, IList, ICollection, IEnumerable
{
	public struct Enumerator : IEnumerator
	{
		private int currentIndex;

		private AdomdPropertyCollection properties;

		public AdomdProperty Current
		{
			get
			{
				try
				{
					return properties[currentIndex];
				}
				catch (ArgumentException)
				{
					throw new InvalidOperationException();
				}
			}
		}

		object IEnumerator.Current => Current;

		internal Enumerator(AdomdPropertyCollection properties)
		{
			this.properties = properties;
			currentIndex = -1;
		}

		public bool MoveNext()
		{
			if (++currentIndex >= properties.Count)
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

	private AdomdPropertyCollectionInternal collectionInternal;

	public bool IsSynchronized => ((ICollection)collectionInternal).IsSynchronized;

	public object SyncRoot => ((ICollection)collectionInternal).SyncRoot;

	public int Count => collectionInternal.Count;

	public bool IsFixedSize => ((IList)collectionInternal).IsFixedSize;

	public bool IsReadOnly => ((IList)collectionInternal).IsReadOnly;

	public AdomdProperty this[int index]
	{
		get
		{
			return (AdomdProperty)collectionInternal[index];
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

	internal AdomdPropertyCollectionInternal InternalCollection => collectionInternal;

	public AdomdPropertyCollection()
	{
		collectionInternal = new AdomdPropertyCollectionInternal(this);
	}

	public AdomdProperty Find(string propertyName)
	{
		return Find(propertyName, null);
	}

	public AdomdProperty Find(string propertyName, string propertyNamespace)
	{
		XmlaPropertyKey key = new XmlaPropertyKey(propertyName, propertyNamespace);
		int num = collectionInternal.IndexOf(key);
		if (num != -1)
		{
			return this[num];
		}
		return null;
	}

	public void CopyTo(AdomdProperty[] array, int index)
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

	public AdomdProperty Add(AdomdProperty value)
	{
		return (AdomdProperty)collectionInternal.Add(value);
	}

	public AdomdProperty Add(string propertyName, object value)
	{
		return (AdomdProperty)collectionInternal.Add(new AdomdProperty(propertyName, value));
	}

	public AdomdProperty Add(string propertyName, string propertyNamespace, object value)
	{
		return (AdomdProperty)collectionInternal.Add(new AdomdProperty(propertyName, propertyNamespace, value));
	}

	int IList.Add(object value)
	{
		return ((IList)collectionInternal).Add(value);
	}

	public void Clear()
	{
		collectionInternal.Clear();
	}

	public bool Contains(AdomdProperty value)
	{
		return collectionInternal.Contains(value);
	}

	bool IList.Contains(object value)
	{
		return ((IList)collectionInternal).Contains(value);
	}

	public int IndexOf(AdomdProperty value)
	{
		return collectionInternal.IndexOf(value);
	}

	int IList.IndexOf(object value)
	{
		return ((IList)collectionInternal).IndexOf(value);
	}

	public void Insert(int index, AdomdProperty value)
	{
		collectionInternal.Insert(index, value);
	}

	void IList.Insert(int index, object value)
	{
		((IList)collectionInternal).Insert(index, value);
	}

	public void Remove(AdomdProperty value)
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
