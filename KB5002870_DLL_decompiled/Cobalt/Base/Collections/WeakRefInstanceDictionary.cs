using System;
using System.Collections.Generic;

namespace Cobalt.Base.Collections;

public class WeakRefInstanceDictionary<TKey, TType> where TType : class
{
	private readonly Dictionary<TKey, WeakReference<TType>> _dictionary;

	public WeakRefInstanceDictionary()
	{
		_dictionary = new Dictionary<TKey, WeakReference<TType>>();
	}

	public bool TryGetInstance(TKey key, out TType instance)
	{
		if (!_dictionary.TryGetValue(key, out var value))
		{
			instance = null;
			return false;
		}
		if (value.TryGetTarget(out instance))
		{
			return true;
		}
		_dictionary.Remove(key);
		return false;
	}

	public void Add(TKey key, TType instance)
	{
		_dictionary.Add(key, new WeakReference<TType>(instance));
	}
}
