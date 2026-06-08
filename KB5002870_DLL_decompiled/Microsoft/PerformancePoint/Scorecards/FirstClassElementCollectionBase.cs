using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;

namespace Microsoft.PerformancePoint.Scorecards;

[Serializable]
public abstract class FirstClassElementCollectionBase<ElementCollectionType, ElementType> : KeyedCollection<RepositoryLocation, ElementType>, ICloneable, IDiffable where ElementCollectionType : FirstClassElementCollectionBase<ElementCollectionType, ElementType>, new() where ElementType : FirstClassElement, IEquatable<ElementType>
{
	private class ElementEnumerable : IEnumerable<Element>, IEnumerable
	{
		private KeyedCollection<RepositoryLocation, ElementType> _list;

		public ElementEnumerable(KeyedCollection<RepositoryLocation, ElementType> _list)
		{
			this._list = _list;
		}

		public IEnumerator<Element> GetEnumerator()
		{
			for (int index = 0; index < _list.Count; index++)
			{
				yield return _list[index];
			}
		}

		IEnumerator IEnumerable.GetEnumerator()
		{
			return GetEnumerator();
		}
	}

	private class ComparerWrapper<T> : IComparer<T>
	{
		private IComparer _comparer;

		public ComparerWrapper(IComparer comparer)
		{
			_comparer = comparer;
		}

		public int Compare(T item1, T item2)
		{
			return _comparer.Compare(item1, item2);
		}
	}

	public new ElementType this[RepositoryLocation key]
	{
		get
		{
			ElementType result = null;
			if (Contains(key))
			{
				return base[key];
			}
			return result;
		}
		set
		{
			Add(value);
		}
	}

	public ElementType this[Guid key]
	{
		get
		{
			using (IEnumerator<ElementType> enumerator = GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					ElementType current = enumerator.Current;
					if (current.Guid == key)
					{
						return current;
					}
				}
			}
			return null;
		}
		set
		{
			Add(value);
		}
	}

	public IEnumerable<Element> GetElementEnumerable()
	{
		return new ElementEnumerable(this);
	}

	protected override RepositoryLocation GetKeyForItem(ElementType item)
	{
		return item.Location;
	}

	protected override void InsertItem(int index, ElementType item)
	{
		int num = index;
		if (Contains(item.Location))
		{
			int num2 = IndexOfLocation(item.Location);
			Remove(item.Location);
			if (num2 < index)
			{
				num--;
			}
		}
		base.InsertItem(num, item);
	}

	protected override void SetItem(int index, ElementType item)
	{
		ElementType val = base.Items[index];
		if (val.Location.Equals(item.Location))
		{
			base.SetItem(index, item);
		}
	}

	object ICloneable.Clone()
	{
		return Clone();
	}

	public virtual ElementCollectionType Clone()
	{
		ElementCollectionType result = new ElementCollectionType();
		foreach (ElementType item in base.Items)
		{
			ElementType current = item;
			result.Add((ElementType)current.Clone());
		}
		return result;
	}

	public int IndexOfLocation(RepositoryLocation location)
	{
		for (int i = 0; i < base.Items.Count; i++)
		{
			ElementType val = base.Items[i];
			if (val.Location == location)
			{
				return i;
			}
		}
		return -1;
	}

	public int IndexOfGuid(Guid guid)
	{
		for (int i = 0; i < base.Items.Count; i++)
		{
			ElementType val = base.Items[i];
			if (val.Guid == guid)
			{
				return i;
			}
		}
		return -1;
	}

	public bool Contains(Guid guid)
	{
		using (IEnumerator<ElementType> enumerator = GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				ElementType current = enumerator.Current;
				if (current.Guid == guid)
				{
					return true;
				}
			}
		}
		return false;
	}

	public ElementType IndexOfLocationSafe(RepositoryLocation location)
	{
		int num = IndexOfLocation(location);
		if (num >= 0)
		{
			return base[num];
		}
		return null;
	}

	public void Remove(Guid key)
	{
		ElementType val = this[key];
		if (val != null)
		{
			Remove(val);
		}
	}

	public int IndexOfName(string name)
	{
		for (int i = 0; i < base.Items.Count; i++)
		{
			ElementType val = base.Items[i];
			if (val.Name.Text == name)
			{
				return i;
			}
		}
		return -1;
	}

	public ElementType IndexOfNameSafe(string name)
	{
		int num = IndexOfName(name);
		if (num >= 0)
		{
			return base[num];
		}
		return null;
	}

	public void AddRange(ICollection<ElementType> collection)
	{
		foreach (ElementType item in collection)
		{
			Add(item);
		}
	}

	public void Sort()
	{
		((List<ElementType>)base.Items).Sort(new ComparerWrapper<ElementType>(new DefaultElementComparer()));
	}

	public void Sort(IComparer comparer)
	{
		((List<ElementType>)base.Items).Sort(new ComparerWrapper<ElementType>(comparer));
	}

	public void Validate()
	{
		foreach (ElementType item in base.Items)
		{
			ElementType current = item;
			if (current != null)
			{
				current.Validate();
				continue;
			}
			string msg = string.Format(CultureInfo.CurrentCulture, Helper.GetString("ErrorCode_InvalidObject", Helper.GetCurrentUICulture()), new object[1] { typeof(ElementType) });
			throw new BpmException(msg, ErrorCode.InvalidObject);
		}
	}

	public bool Exists(Predicate<ElementType> match)
	{
		if (match == null)
		{
			throw new ArgumentNullException("match");
		}
		bool result = false;
		for (int i = 0; i < base.Items.Count; i++)
		{
			if (match(base.Items[i]))
			{
				result = true;
				break;
			}
		}
		return result;
	}

	public void ForEach(Action<ElementType> action)
	{
		if (action == null)
		{
			throw new ArgumentNullException("action");
		}
		for (int i = 0; i < base.Items.Count; i++)
		{
			action(base.Items[i]);
		}
	}

	DiffCollection IDiffable.Diff(object oldValue)
	{
		if (!(oldValue is ElementCollectionType oldCollection))
		{
			throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, "Expecting object of type {0}", new object[1] { GetType().Name }), "oldValue");
		}
		return Diff(oldCollection);
	}

	public DiffCollection Diff(ElementCollectionType oldCollection)
	{
		DiffCollection diffCollection = new DiffCollection();
		Hashtable hashtable = new Hashtable();
		foreach (ElementType item in base.Items)
		{
			ElementType current = item;
			RepositoryLocation location = current.Location;
			ElementType val = oldCollection[location];
			if (val == null)
			{
				diffCollection.Add(new Diff(current.Name.Text, Helper.GetString("OldValueMissing", CultureInfo.CurrentCulture), current.Name.Text));
			}
			else
			{
				diffCollection.AddRange(current.Diff(val));
			}
			hashtable.Add(current.Location, current.Location);
		}
		foreach (ElementType item2 in oldCollection)
		{
			ElementType current2 = item2;
			if (hashtable[current2.Location] == null)
			{
				diffCollection.Add(new Diff(current2.Name.Text, current2.Name.Text, Helper.GetString("NewValueMissing", CultureInfo.CurrentCulture)));
			}
		}
		return diffCollection;
	}
}
