using System.Collections;

namespace Microsoft.SharePoint.WebPartPages;

internal sealed class HashSet
{
	private Hashtable _items;

	public HashSet()
	{
		_items = new Hashtable();
	}

	public bool Add(object item)
	{
		if (_items.ContainsKey(item))
		{
			return true;
		}
		_items.Add(item, item);
		return false;
	}

	public bool Contains(object item)
	{
		return _items.ContainsKey(item);
	}
}
