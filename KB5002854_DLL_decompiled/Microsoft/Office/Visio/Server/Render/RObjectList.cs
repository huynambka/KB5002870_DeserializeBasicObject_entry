using System.Collections.Generic;

namespace Microsoft.Office.Visio.Server.Render;

internal class RObjectList<T> where T : RObject
{
	private List<T> items;

	public int Count => items.Count;

	public T this[int index] => items[index];

	internal RObjectList()
	{
		items = new List<T>();
	}

	internal virtual void Add(T item)
	{
		items.Add(item);
	}
}
