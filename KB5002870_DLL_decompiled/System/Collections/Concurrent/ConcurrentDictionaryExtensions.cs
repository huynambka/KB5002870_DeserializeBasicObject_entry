namespace System.Collections.Concurrent;

internal static class ConcurrentDictionaryExtensions
{
	internal static TValue GetOrAdd<TKey, TValue, TArg>(this ConcurrentDictionary<TKey, TValue> dictionary, TKey key, Func<TKey, TArg, TValue> valueFactory, TArg arg)
	{
		TValue value;
		do
		{
			if (dictionary.TryGetValue(key, out value))
			{
				return value;
			}
			value = valueFactory(key, arg);
		}
		while (!dictionary.TryAdd(key, value));
		return value;
	}
}
