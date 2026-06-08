using System;
using System.Collections.Generic;
using System.Xml.Serialization;

namespace Microsoft.PerformancePoint.Scorecards;

[Serializable]
public class DictionaryWrapper<TKey, TValue> : ICloneable
{
	private List<TKey> keys = new List<TKey>();

	private List<TValue> values = new List<TValue>();

	private Dictionary<TKey, KeyValuePair<int, TValue>> dictionary;

	[XmlArray]
	public List<TKey> Keys => keys;

	[XmlArray]
	public List<TValue> Values => values;

	[XmlIgnore]
	private Dictionary<TKey, KeyValuePair<int, TValue>> Dictionary
	{
		get
		{
			if (this.dictionary == null)
			{
				Dictionary<TKey, KeyValuePair<int, TValue>> dictionary = new Dictionary<TKey, KeyValuePair<int, TValue>>();
				for (int i = 0; i < keys.Count; i++)
				{
					dictionary[keys[i]] = new KeyValuePair<int, TValue>(i, values[i]);
				}
				this.dictionary = dictionary;
				return dictionary;
			}
			return this.dictionary;
		}
	}

	[XmlIgnore]
	public TValue this[TKey key]
	{
		get
		{
			return Dictionary[key].Value;
		}
		set
		{
			int num;
			if (Dictionary.TryGetValue(key, out var value2))
			{
				num = value2.Key;
				values[num] = value;
			}
			else
			{
				num = keys.Count;
				keys.Insert(num, key);
				values.Insert(num, value);
			}
			value2 = new KeyValuePair<int, TValue>(num, value);
			Dictionary[key] = value2;
		}
	}

	public DictionaryWrapper()
	{
	}

	public DictionaryWrapper(DictionaryWrapper<TKey, TValue> template)
	{
		CollectionUtils.DeepCopyList(template.Keys, Keys);
		CollectionUtils.DeepCopyList(template.Values, Values);
	}

	public bool ContainsKey(TKey key)
	{
		return Dictionary.ContainsKey(key);
	}

	public void Remove(TKey key)
	{
		if (Dictionary.ContainsKey(key))
		{
			if (Dictionary.TryGetValue(key, out var value))
			{
				values.Remove(value.Value);
			}
			keys.Remove(key);
			Dictionary.Remove(key);
		}
	}

	public void Clear()
	{
		Dictionary.Clear();
		keys.Clear();
		values.Clear();
	}

	public object Clone()
	{
		return new DictionaryWrapper<TKey, TValue>(this);
	}
}
