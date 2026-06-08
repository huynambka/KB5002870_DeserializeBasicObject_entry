using System;
using System.Collections.Generic;

namespace Microsoft.Office.Visio.Server.Model;

internal sealed class NameLookupTable<TItem> : LookupTable<string, TItem>, ILookupTable
{
	internal NameLookupTable()
		: base((IEqualityComparer<string>)StringComparer.OrdinalIgnoreCase)
	{
	}

	internal NameLookupTable(int capacity)
		: base(capacity, (IEqualityComparer<string>)StringComparer.OrdinalIgnoreCase)
	{
	}

	public override bool ContainsKey(string key)
	{
		return base.Items.ContainsKey(key);
	}

	public override bool TryGetItem(string key, out TItem item)
	{
		return base.Items.TryGetValue(key, out item);
	}

	void ILookupTable.Add(object key, object item)
	{
		base.Items.Add((string)key, (TItem)item);
	}
}
