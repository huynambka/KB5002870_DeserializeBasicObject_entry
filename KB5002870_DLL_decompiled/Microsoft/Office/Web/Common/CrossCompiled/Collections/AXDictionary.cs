namespace Microsoft.Office.Web.Common.CrossCompiled.Collections;

public abstract class AXDictionary<TKey, TValue> : IXDictionary<TKey, TValue>
{
	public abstract int Count { get; protected set; }

	public abstract TValue this[TKey key] { get; set; }

	public abstract IXList<TKey> Keys { get; }

	public abstract IXList<TValue> Values { get; }

	public abstract void Remove(TKey key);

	public abstract bool ContainsKey(TKey key);

	public abstract void ForEach(XDictionaryForEachCallback<TKey, TValue> callback);

	public abstract bool TryGetValue(TKey key, out TValue value);

	public void Add(TKey key, TValue val)
	{
		this[key] = val;
	}

	public TValue Get(TKey key)
	{
		return this[key];
	}

	public TValue GetOrElse(TKey key, TValue defaultValue)
	{
		if (!TryGetValue(key, out var value))
		{
			return defaultValue;
		}
		return value;
	}
}
