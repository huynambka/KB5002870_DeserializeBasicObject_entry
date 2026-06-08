using System.ComponentModel;

namespace System.Collections.Generic;

[EditorBrowsable(EditorBrowsableState.Never)]
internal static class DictionaryExtensions
{
	public static void RemoveFromDictionary<TKey, TValue>(this IDictionary<TKey, TValue> dictionary, Func<KeyValuePair<TKey, TValue>, bool> removeCondition)
	{
		dictionary.RemoveFromDictionary((KeyValuePair<TKey, TValue> entry, Func<KeyValuePair<TKey, TValue>, bool> innerCondition) => innerCondition(entry), removeCondition);
	}

	public static void RemoveFromDictionary<TKey, TValue, TState>(this IDictionary<TKey, TValue> dictionary, Func<KeyValuePair<TKey, TValue>, TState, bool> removeCondition, TState state)
	{
		int num = 0;
		TKey[] array = new TKey[dictionary.Count];
		foreach (KeyValuePair<TKey, TValue> item in dictionary)
		{
			if (removeCondition(item, state))
			{
				array[num] = item.Key;
				num++;
			}
		}
		for (int i = 0; i < num; i++)
		{
			dictionary.Remove(array[i]);
		}
	}

	public static bool TryGetValue<T>(this IDictionary<string, object> collection, string key, out T value)
	{
		if (collection.TryGetValue(key, out var value2) && value2 is T)
		{
			value = (T)value2;
			return true;
		}
		value = default(T);
		return false;
	}

	internal static IEnumerable<KeyValuePair<string, TValue>> FindKeysWithPrefix<TValue>(this IDictionary<string, TValue> dictionary, string prefix)
	{
		if (dictionary.TryGetValue(prefix, out var exactMatchValue))
		{
			yield return new KeyValuePair<string, TValue>(prefix, exactMatchValue);
		}
		foreach (KeyValuePair<string, TValue> entry in dictionary)
		{
			KeyValuePair<string, TValue> keyValuePair = entry;
			string key = keyValuePair.Key;
			if (key.Length <= prefix.Length || !key.StartsWith(prefix, StringComparison.OrdinalIgnoreCase))
			{
				continue;
			}
			if (prefix.Length == 0)
			{
				yield return entry;
				continue;
			}
			char charAfterPrefix = key[prefix.Length];
			char c = charAfterPrefix;
			if (c == '.' || c == '[')
			{
				yield return entry;
			}
		}
	}
}
