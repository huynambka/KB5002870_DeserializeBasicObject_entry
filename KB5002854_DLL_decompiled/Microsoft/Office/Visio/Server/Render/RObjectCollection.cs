using System.Collections.Generic;

namespace Microsoft.Office.Visio.Server.Render;

internal class RObjectCollection<TKey, TValue> where TValue : RObject
{
	private Dictionary<TKey, TValue> dic;

	internal int Count => dic.Count;

	internal Dictionary<TKey, TValue> Dic => dic;

	internal RObjectCollection()
	{
		dic = new Dictionary<TKey, TValue>();
	}

	internal void Add(object key, object item)
	{
		dic.Add((TKey)key, (TValue)item);
	}

	internal bool TryGetItem(TKey key, out TValue item)
	{
		return dic.TryGetValue(key, out item);
	}
}
