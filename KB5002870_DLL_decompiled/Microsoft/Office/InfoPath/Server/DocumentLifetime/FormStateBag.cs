using System;
using System.Collections;
using System.Collections.Specialized;
using System.Runtime.Serialization;
using Microsoft.Office.InfoPath.Server.SolutionLifetime;
using Microsoft.Office.InfoPath.Server.Util;

namespace Microsoft.Office.InfoPath.Server.DocumentLifetime;

internal sealed class FormStateBag : IDictionary, ICollection, IEnumerable
{
	private HybridDictionary _formBag;

	private Solution _solution;

	internal HybridDictionary State => _formBag;

	object IDictionary.this[object key]
	{
		get
		{
			EnsureSerializableType(key);
			return _formBag[key];
		}
		set
		{
			EnsureSerializableType(key);
			EnsureSerializableType(value);
			if (_formBag.Contains(key))
			{
				_formBag[key] = value;
			}
			else
			{
				_formBag.Add(key, value);
			}
		}
	}

	bool IDictionary.IsFixedSize => false;

	bool IDictionary.IsReadOnly => false;

	ICollection IDictionary.Keys => _formBag.Keys;

	ICollection IDictionary.Values => _formBag.Values;

	int ICollection.Count => _formBag.Count;

	object ICollection.SyncRoot => this;

	bool ICollection.IsSynchronized => false;

	internal FormStateBag(HybridDictionary bag, Solution solution)
	{
		if (bag == null)
		{
			_formBag = new HybridDictionary(caseInsensitive: false);
		}
		else
		{
			_formBag = bag;
		}
		_solution = solution;
	}

	void IDictionary.Add(object key, object value)
	{
		EnsureSerializableType(key);
		EnsureSerializableType(value);
		_formBag.Add(key, value);
	}

	void IDictionary.Clear()
	{
		_formBag.Clear();
	}

	bool IDictionary.Contains(object key)
	{
		return _formBag.Contains(key);
	}

	IDictionaryEnumerator IDictionary.GetEnumerator()
	{
		return _formBag.GetEnumerator();
	}

	void IDictionary.Remove(object key)
	{
		_formBag.Remove(key);
	}

	void ICollection.CopyTo(Array array, int index)
	{
		_formBag.Values.CopyTo(array, index);
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return ((IDictionary)this).GetEnumerator();
	}

	private void EnsureSerializableType(object stateBagObject)
	{
		if (stateBagObject != null && !stateBagObject.GetType().IsSerializable)
		{
			Monitoring.LogEventTag(1831893349u, MonitoringEvent.IpfsNonSerializableBusinessLogic, _solution, stateBagObject.GetType().FullName);
			throw new SerializationException();
		}
	}
}
