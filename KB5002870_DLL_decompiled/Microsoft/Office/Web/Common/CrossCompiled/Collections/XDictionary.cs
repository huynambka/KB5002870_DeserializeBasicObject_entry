using System;
using System.Collections.Generic;

namespace Microsoft.Office.Web.Common.CrossCompiled.Collections;

public class XDictionary<TKey, TValue> : AXDictionary<TKey, TValue>
{
	private readonly Dictionary<TKey, TValue> _dictionary;

	public override TValue this[TKey key]
	{
		get
		{
			_dictionary.TryGetValue(key, out var value);
			return value;
		}
		set
		{
			_dictionary[key] = value;
		}
	}

	public override int Count
	{
		get
		{
			return _dictionary.Count;
		}
		protected set
		{
			throw new NotImplementedException();
		}
	}

	public override IXList<TKey> Keys => new XList<TKey>(new List<TKey>(_dictionary.Keys));

	public override IXList<TValue> Values => new XList<TValue>(new List<TValue>(_dictionary.Values));

	public XDictionary()
	{
		_dictionary = new Dictionary<TKey, TValue>();
	}

	public override void Remove(TKey key)
	{
		_dictionary.Remove(key);
	}

	public override bool ContainsKey(TKey key)
	{
		return _dictionary.ContainsKey(key);
	}

	public override bool TryGetValue(TKey key, out TValue value)
	{
		return _dictionary.TryGetValue(key, out value);
	}

	public override void ForEach(XDictionaryForEachCallback<TKey, TValue> callback)
	{
		foreach (KeyValuePair<TKey, TValue> item in _dictionary)
		{
			if (!callback(item.Key, item.Value))
			{
				break;
			}
		}
	}
}
