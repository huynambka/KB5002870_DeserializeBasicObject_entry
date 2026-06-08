namespace Microsoft.Office.Web.Common.CrossCompiled.Collections;

public interface IXDictionary<TKey, TValue>
{
	int Count { get; }

	TValue this[TKey key] { get; set; }

	IXList<TKey> Keys { get; }

	IXList<TValue> Values { get; }

	void Add(TKey key, TValue val);

	void Remove(TKey key);

	bool ContainsKey(TKey key);

	TValue Get(TKey key);

	TValue GetOrElse(TKey key, TValue defaultValue);

	void ForEach(XDictionaryForEachCallback<TKey, TValue> callback);

	bool TryGetValue(TKey key, out TValue value);
}
