using System;
using System.Collections;
using System.Collections.Generic;

namespace Microsoft.Office.InfoPath.Server.Util;

internal sealed class ReadOnlyDictionary<K, V> : IDictionary<K, V>, ICollection<KeyValuePair<K, V>>, IEnumerable<KeyValuePair<K, V>>, IEnumerable, IDisposable
{
	private IDictionary<K, V> _baseDictionary;

	private ReadOnlyCollection<K> _keyCollection;

	private ReadOnlyCollection<V> _valueCollection;

	private string _readOnlyExceptionErrorMessage;

	V IDictionary<K, V>.this[K key]
	{
		get
		{
			IsOperationAllowed();
			return _baseDictionary[key];
		}
		set
		{
			GiveCannotModifyError();
		}
	}

	ICollection<K> IDictionary<K, V>.Keys
	{
		get
		{
			IsOperationAllowed();
			return _keyCollection;
		}
	}

	ICollection<V> IDictionary<K, V>.Values
	{
		get
		{
			IsOperationAllowed();
			return _valueCollection;
		}
	}

	int ICollection<KeyValuePair<K, V>>.Count
	{
		get
		{
			IsOperationAllowed();
			return _baseDictionary.Count;
		}
	}

	bool ICollection<KeyValuePair<K, V>>.IsReadOnly
	{
		get
		{
			IsOperationAllowed();
			return true;
		}
	}

	internal ReadOnlyDictionary(IDictionary<K, V> baseDictionary, string readOnlyExceptionErrorMessage)
	{
		_baseDictionary = baseDictionary;
		_keyCollection = new ReadOnlyCollection<K>(_baseDictionary.Keys);
		_valueCollection = new ReadOnlyCollection<V>(_baseDictionary.Values);
		_readOnlyExceptionErrorMessage = readOnlyExceptionErrorMessage;
	}

	internal void Disconnect()
	{
		_keyCollection.Disconnect();
		_valueCollection.Disconnect();
		_baseDictionary = null;
		_keyCollection = null;
		_valueCollection = null;
	}

	private void IsOperationAllowed()
	{
		if (_baseDictionary == null)
		{
			throw new InvalidOperationException(_readOnlyExceptionErrorMessage);
		}
	}

	private void GiveCannotModifyError()
	{
		IsOperationAllowed();
		throw new InvalidOperationException(_readOnlyExceptionErrorMessage);
	}

	void IDictionary<K, V>.Add(K key, V value)
	{
		GiveCannotModifyError();
	}

	bool IDictionary<K, V>.ContainsKey(K key)
	{
		IsOperationAllowed();
		return _baseDictionary.ContainsKey(key);
	}

	bool IDictionary<K, V>.TryGetValue(K key, out V value)
	{
		IsOperationAllowed();
		return _baseDictionary.TryGetValue(key, out value);
	}

	bool IDictionary<K, V>.Remove(K key)
	{
		GiveCannotModifyError();
		return false;
	}

	void ICollection<KeyValuePair<K, V>>.Add(KeyValuePair<K, V> item)
	{
		GiveCannotModifyError();
	}

	void ICollection<KeyValuePair<K, V>>.Clear()
	{
		GiveCannotModifyError();
	}

	bool ICollection<KeyValuePair<K, V>>.Contains(KeyValuePair<K, V> item)
	{
		IsOperationAllowed();
		return _baseDictionary.Contains(item);
	}

	void ICollection<KeyValuePair<K, V>>.CopyTo(KeyValuePair<K, V>[] array, int arrayIndex)
	{
		IsOperationAllowed();
		_baseDictionary.CopyTo(array, arrayIndex);
	}

	bool ICollection<KeyValuePair<K, V>>.Remove(KeyValuePair<K, V> item)
	{
		GiveCannotModifyError();
		return false;
	}

	IEnumerator<KeyValuePair<K, V>> IEnumerable<KeyValuePair<K, V>>.GetEnumerator()
	{
		IsOperationAllowed();
		return _baseDictionary.GetEnumerator();
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		IsOperationAllowed();
		return _baseDictionary.GetEnumerator();
	}

	public void Dispose()
	{
		Disconnect();
	}
}
