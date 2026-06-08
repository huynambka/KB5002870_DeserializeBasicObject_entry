using System;
using System.Collections;
using System.Globalization;

namespace Microsoft.AnalysisServices.AdomdClient;

internal abstract class XmlaPropertyCollectionBase : IList, IDictionary, ICollection, IEnumerable
{
	private class HashHelper : IEqualityComparer, IComparer
	{
		internal HashHelper()
		{
		}

		bool IEqualityComparer.Equals(object x, object y)
		{
			return ((IComparer)this).Compare(x, y) == 0;
		}

		int IComparer.Compare(object x, object y)
		{
			IXmlaPropertyKey xmlaPropertyKey = (IXmlaPropertyKey)x;
			IXmlaPropertyKey xmlaPropertyKey2 = (IXmlaPropertyKey)y;
			int num = string.Compare(xmlaPropertyKey.Name, xmlaPropertyKey2.Name, StringComparison.Ordinal);
			if (num == 0)
			{
				num = string.Compare(xmlaPropertyKey.Name, xmlaPropertyKey2.Name, StringComparison.Ordinal);
			}
			return num;
		}

		int IEqualityComparer.GetHashCode(object obj)
		{
			IXmlaPropertyKey xmlaPropertyKey = (IXmlaPropertyKey)obj;
			string text = string.Format(CultureInfo.InvariantCulture, "{0}#{1}", (xmlaPropertyKey.Name != null) ? xmlaPropertyKey.Name.GetHashCode().ToString(CultureInfo.InvariantCulture) : string.Empty, (xmlaPropertyKey.Namespace != null) ? xmlaPropertyKey.Namespace.GetHashCode().ToString(CultureInfo.InvariantCulture) : string.Empty);
			return text.GetHashCode();
		}
	}

	private class XmlaPropertyDictionaryEnumerator : IDictionaryEnumerator, IEnumerator
	{
		private XmlaPropertyCollectionBase collection;

		private int current = -1;

		public DictionaryEntry Entry => new DictionaryEntry(((IDictionaryEnumerator)this).Key, ((IDictionaryEnumerator)this).Value);

		public IXmlaPropertyKey Key
		{
			get
			{
				try
				{
					return collection[current];
				}
				catch (ArgumentException)
				{
					throw new InvalidOperationException();
				}
			}
		}

		object IDictionaryEnumerator.Key => Key;

		public object Value
		{
			get
			{
				try
				{
					return collection[current].Value;
				}
				catch (ArgumentException)
				{
					throw new InvalidOperationException();
				}
			}
		}

		public DictionaryEntry Current => ((IDictionaryEnumerator)this).Entry;

		object IEnumerator.Current => Current;

		internal XmlaPropertyDictionaryEnumerator(XmlaPropertyCollectionBase collection)
		{
			this.collection = collection;
			current = -1;
		}

		public void Reset()
		{
			current = -1;
		}

		public bool MoveNext()
		{
			if (++current >= collection.Count)
			{
				return false;
			}
			return true;
		}
	}

	private Hashtable hashStore;

	private ArrayList items;

	protected abstract Type ItemType { get; }

	protected abstract object Parent { get; }

	public bool IsSynchronized => false;

	public object SyncRoot => items.SyncRoot;

	public int Count => items.Count;

	public bool IsFixedSize => false;

	public bool IsReadOnly => false;

	public IXmlaProperty this[int index]
	{
		get
		{
			RangeCheck(index);
			return (IXmlaProperty)items[index];
		}
		set
		{
			RangeCheck(index);
			Replace(index, value);
		}
	}

	public object this[IXmlaPropertyKey key]
	{
		get
		{
			int num = IndexOf(key);
			if (num == -1)
			{
				throw new ArgumentException(SR.Property_DoesNotExist, "key");
			}
			return this[num];
		}
		set
		{
			int num = IndexOf(key);
			if (num == -1)
			{
				Add(CreateBasePropertyObject(key, value));
			}
			else
			{
				((IXmlaProperty)items[num]).Value = value;
			}
		}
	}

	object IList.this[int index]
	{
		get
		{
			return this[index];
		}
		set
		{
			ValidateType(value);
			this[index] = (IXmlaProperty)value;
		}
	}

	public ICollection Keys => hashStore.Keys;

	public ICollection Values
	{
		get
		{
			object[] array = new object[Count];
			for (int i = 0; i < Count; i++)
			{
				array[i] = ((IXmlaProperty)items[i]).Value;
			}
			return array;
		}
	}

	object IDictionary.this[object key]
	{
		get
		{
			ValidateKeyType(key);
			return this[(IXmlaPropertyKey)key];
		}
		set
		{
			ValidateKeyType(key);
			this[(IXmlaPropertyKey)key] = value;
		}
	}

	internal XmlaPropertyCollectionBase()
	{
		HashHelper equalityComparer = new HashHelper();
		hashStore = new Hashtable(equalityComparer);
		items = new ArrayList();
	}

	protected abstract IXmlaProperty CreateBasePropertyObject(IXmlaPropertyKey key, object propertyValue);

	void ICollection.CopyTo(Array array, int index)
	{
		items.CopyTo(array, index);
	}

	public IXmlaProperty Add(IXmlaProperty value)
	{
		Validate(-1, value);
		value.Parent = Parent;
		int num = items.Add(value);
		hashStore[value] = num;
		return value;
	}

	int IList.Add(object value)
	{
		ValidateType(value);
		Add((IXmlaProperty)value);
		return Count - 1;
	}

	public void Clear()
	{
		int count = items.Count;
		for (int i = 0; i < count; i++)
		{
			((IXmlaProperty)items[i]).Parent = null;
		}
		items.Clear();
		hashStore.Clear();
	}

	public bool Contains(IXmlaProperty property)
	{
		return -1 != IndexOf(property);
	}

	public bool Contains(IXmlaPropertyKey key)
	{
		return -1 != IndexOf(key);
	}

	bool IList.Contains(object value)
	{
		ValidateType(value);
		return Contains((IXmlaProperty)value);
	}

	public int IndexOf(IXmlaProperty property)
	{
		return items.IndexOf(property);
	}

	public int IndexOf(IXmlaPropertyKey key)
	{
		int result = -1;
		if (hashStore.ContainsKey(key))
		{
			result = (int)hashStore[key];
		}
		return result;
	}

	int IList.IndexOf(object value)
	{
		ValidateType(value);
		return IndexOf((IXmlaProperty)value);
	}

	public void Insert(int index, IXmlaProperty value)
	{
		Validate(-1, value);
		value.Parent = Parent;
		items.Insert(index, value);
		hashStore[value] = index;
		for (int num = items.Count - 1; num > index; num--)
		{
			hashStore[(IXmlaProperty)items[num]] = num;
		}
	}

	void IList.Insert(int index, object value)
	{
		ValidateType(value);
		Insert(index, (IXmlaProperty)value);
	}

	public void Remove(IXmlaProperty value)
	{
		ValidateType(value);
		int num = IndexOf(value);
		if (-1 != num)
		{
			RemoveIndex(num);
			return;
		}
		throw new ArgumentException(SR.Property_DoesNotExist, "value");
	}

	public void Remove(IXmlaPropertyKey value)
	{
		int num = IndexOf(value);
		if (-1 != num)
		{
			RemoveIndex(num);
			return;
		}
		throw new ArgumentException(SR.Property_DoesNotExist, "value");
	}

	void IList.Remove(object value)
	{
		ValidateType(value);
		Remove((IXmlaProperty)value);
	}

	public void RemoveAt(int index)
	{
		RangeCheck(index);
		RemoveIndex(index);
	}

	void IDictionary.Add(object key, object value)
	{
		ValidateKeyType(key);
		this[(IXmlaPropertyKey)key] = value;
	}

	bool IDictionary.Contains(object key)
	{
		ValidateKeyType(key);
		return Contains((IXmlaPropertyKey)key);
	}

	void IDictionary.Remove(object key)
	{
		ValidateKeyType(key);
		Remove((IXmlaPropertyKey)key);
	}

	IDictionaryEnumerator IDictionary.GetEnumerator()
	{
		return new XmlaPropertyDictionaryEnumerator(this);
	}

	public IEnumerator GetEnumerator()
	{
		return items.GetEnumerator();
	}

	internal void ChangeName(IXmlaProperty property, string newName)
	{
		XmlaPropertyKey key = new XmlaPropertyKey(newName, property.Namespace);
		int num = RemoveKey(key, property);
		property.Name = newName;
		hashStore[property] = num;
	}

	internal void ChangeNamespace(IXmlaProperty property, string newNamespace)
	{
		XmlaPropertyKey key = new XmlaPropertyKey(property.Name, newNamespace);
		int num = RemoveKey(key, property);
		property.Namespace = newNamespace;
		hashStore[property] = num;
	}

	internal void Validate(int index, IXmlaProperty value)
	{
		if (value == null)
		{
			throw new ArgumentNullException("value");
		}
		if (value.Parent != null && Parent != value.Parent)
		{
			throw new ArgumentException(SR.Property_Parent_Mismatch, "value");
		}
		if (index != IndexOf(value))
		{
			throw new ArgumentException(SR.Property_Already_Exists, "value");
		}
		string name = value.Name;
		if (name.Length == 0)
		{
			throw new ArgumentException(SR.Connection_PropertyNameEmpty, "Name");
		}
	}

	private void RangeCheck(int index)
	{
		if (index < 0 || Count <= index)
		{
			throw new ArgumentOutOfRangeException("index");
		}
	}

	private void Replace(int index, IXmlaProperty newValue)
	{
		Validate(index, newValue);
		IXmlaProperty xmlaProperty = (IXmlaProperty)items[index];
		xmlaProperty.Parent = null;
		newValue.Parent = Parent;
		items[index] = newValue;
		hashStore.Remove(xmlaProperty);
		hashStore.Add(newValue, index);
	}

	private void ValidateType(object value)
	{
		if (value == null)
		{
			throw new ArgumentNullException("value");
		}
		if (!ItemType.IsInstanceOfType(value))
		{
			throw new ArgumentException(SR.Property_Value_Wrong_Type, "value");
		}
	}

	private void ValidateKeyType(object value)
	{
		if (value == null)
		{
			throw new ArgumentNullException("value");
		}
		if (!typeof(IXmlaPropertyKey).IsInstanceOfType(value))
		{
			throw new ArgumentException(SR.Property_Key_Wrong_Type, "value");
		}
	}

	private void RemoveIndex(int index)
	{
		IXmlaProperty xmlaProperty = (IXmlaProperty)items[index];
		xmlaProperty.Parent = null;
		items.RemoveAt(index);
		hashStore.Remove(xmlaProperty);
		for (int i = index; i < items.Count; i++)
		{
			hashStore[(IXmlaProperty)items[i]] = i;
		}
	}

	private int RemoveKey(XmlaPropertyKey key, IXmlaProperty property)
	{
		if (hashStore.ContainsKey(key))
		{
			throw new ArgumentException(SR.Property_Already_Exists, "key");
		}
		int result = IndexOf(property);
		hashStore.Remove(property);
		return result;
	}
}
