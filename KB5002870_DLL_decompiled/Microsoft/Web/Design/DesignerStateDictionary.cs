using System;
using System.Collections;
using System.Collections.Specialized;
using Microsoft.Web.Design.Interop;

namespace Microsoft.Web.Design;

internal class DesignerStateDictionary : IDictionary, ICollection, IEnumerable
{
	private HybridDictionary _dictionary;

	private IWebElement _element;

	object IDictionary.this[object key]
	{
		get
		{
			return _dictionary[key];
		}
		set
		{
			_dictionary[key] = value;
			if (key is string)
			{
				_element.OnSetDesignTimeAttribute((string)key, value);
			}
		}
	}

	bool IDictionary.IsFixedSize => _dictionary.IsFixedSize;

	bool IDictionary.IsReadOnly => _dictionary.IsReadOnly;

	ICollection IDictionary.Keys => _dictionary.Keys;

	ICollection IDictionary.Values => _dictionary.Values;

	int ICollection.Count => _dictionary.Count;

	bool ICollection.IsSynchronized => _dictionary.IsSynchronized;

	object ICollection.SyncRoot => _dictionary.SyncRoot;

	internal DesignerStateDictionary(IWebElement element)
	{
		_dictionary = new HybridDictionary();
		_element = element;
	}

	void IDictionary.Add(object key, object value)
	{
		_dictionary.Add(key, value);
		if (key is string)
		{
			_element.OnSetDesignTimeAttribute((string)key, value);
		}
	}

	void IDictionary.Clear()
	{
		foreach (object key in _dictionary.Keys)
		{
			if (key is string)
			{
				_element.OnSetDesignTimeAttribute((string)key, null);
			}
		}
		_dictionary.Clear();
	}

	bool IDictionary.Contains(object key)
	{
		return _dictionary.Contains(key);
	}

	IDictionaryEnumerator IDictionary.GetEnumerator()
	{
		return _dictionary.GetEnumerator();
	}

	void IDictionary.Remove(object key)
	{
		_dictionary.Remove(key);
		if (key is string)
		{
			_element.OnSetDesignTimeAttribute((string)key, null);
		}
	}

	void ICollection.CopyTo(Array array, int index)
	{
		_dictionary.CopyTo(array, index);
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return _dictionary.GetEnumerator();
	}
}
