using System.Collections.Generic;

namespace Microsoft.Office.Visio.Server.Model;

internal abstract class VObjectList<T> where T : VObject
{
	private readonly List<T> items;

	public int Count => items.Count;

	public T this[int index] => items[index];

	internal VObjectList()
	{
		items = new List<T>();
	}

	internal VObjectList(int capacity)
	{
		items = new List<T>(capacity);
	}

	internal virtual void Add(T item)
	{
		items.Add(item);
	}
}
