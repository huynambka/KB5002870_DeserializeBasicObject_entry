using System.Collections.Generic;

namespace Microsoft.Office.Visio.Server.Model;

internal class LookupTable<TKey, TItem> : ILookupTable
{
	private readonly Dictionary<TKey, TItem> items;

	public int Count => items.Count;

	internal Dictionary<TKey, TItem> Items => items;

	internal LookupTable()
	{
		items = new Dictionary<TKey, TItem>();
	}

	internal LookupTable(IEqualityComparer<TKey> comparer)
	{
		items = new Dictionary<TKey, TItem>(comparer);
	}

	internal LookupTable(int capacity)
	{
		items = new Dictionary<TKey, TItem>(capacity);
	}

	internal LookupTable(int capacity, IEqualityComparer<TKey> comparer)
	{
		items = new Dictionary<TKey, TItem>(capacity, comparer);
	}

	public virtual bool ContainsKey(TKey key)
	{
		return items.ContainsKey(key);
	}

	public virtual bool TryGetItem(TKey key, out TItem item)
	{
		return items.TryGetValue(key, out item);
	}

	bool ILookupTable.ContainsKey(object key)
	{
		return ContainsKey((TKey)key);
	}

	bool ILookupTable.TryGetItem(object key, out object item)
	{
		TItem item2;
		bool result = TryGetItem((TKey)key, out item2);
		item = item2;
		return result;
	}

	void ILookupTable.Add(object key, object item)
	{
		items.Add((TKey)key, (TItem)item);
	}
}
