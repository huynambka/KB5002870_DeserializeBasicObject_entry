using System;
using System.Collections.Generic;
using System.Collections.Immutable;

namespace Cobalt.Base.Collections;

public static class DictionaryExtensions
{
	public static IDictionary<TKey, TValue> AsReadOnly<TKey, TValue>(this IDictionary<TKey, TValue> dictionary)
	{
		return new ReadOnlyDictionary<TKey, TValue>(dictionary);
	}

	public static TValue GetValue<TKey, TValue>(this Dictionary<TKey, TValue> dictionary, TKey key, ErrorValue cobaltError)
	{
		if (dictionary.TryGetValue(key, out var value))
		{
			return value;
		}
		throw new ErrorExceptionTag(23602833u, cobaltError);
	}

	public static TValue GetAddIfNot<TKey, TValue>(this IDictionary<TKey, TValue> dictionary, TKey key) where TValue : new()
	{
		if (!dictionary.TryGetValue(key, out var value))
		{
			value = new TValue();
			dictionary.Add(key, value);
		}
		return value;
	}

	public static TValue GetAddIfNot<TKey, TValue>(this IDictionary<TKey, TValue> dictionary, TKey key, Func<TValue> createNew)
	{
		if (!dictionary.TryGetValue(key, out var value))
		{
			value = createNew();
			dictionary.Add(key, value);
		}
		return value;
	}

	public static TValue GetAddIfNot<TKey, TValue>(this Builder<TKey, TValue> builder, TKey key) where TValue : new()
	{
		TValue val = default(TValue);
		if (!builder.TryGetValue(key, ref val))
		{
			val = new TValue();
			builder.Add(key, val);
		}
		return val;
	}

	public static TValue GetAddIfNot<TKey, TValue>(this Builder<TKey, TValue> builder, TKey key, Func<TValue> createNew)
	{
		TValue val = default(TValue);
		if (!builder.TryGetValue(key, ref val))
		{
			val = createNew();
			builder.Add(key, val);
		}
		return val;
	}

	public static TValue GetDefaultIfNot<TKey, TValue>(this IDictionary<TKey, TValue> dictionary, TKey key) where TValue : new()
	{
		if (!dictionary.TryGetValue(key, out var value))
		{
			return default(TValue);
		}
		return value;
	}

	public static TValue GetNullIfNot<TKey, TValue>(this IDictionary<TKey, TValue> dictionary, TKey key) where TValue : class
	{
		if (!dictionary.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}
}
