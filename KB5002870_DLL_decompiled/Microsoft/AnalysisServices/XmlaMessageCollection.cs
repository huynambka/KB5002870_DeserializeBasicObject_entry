using System;
using System.Collections;

namespace Microsoft.AnalysisServices;

[Serializable]
public sealed class XmlaMessageCollection : ICollection, IEnumerable
{
	private ArrayList items = new ArrayList();

	bool ICollection.IsSynchronized => false;

	object ICollection.SyncRoot => this;

	public int Count => items.Count;

	public XmlaMessage this[int index] => (XmlaMessage)items[index];

	void ICollection.CopyTo(Array array, int index)
	{
		items.CopyTo(array, index);
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return items.GetEnumerator();
	}

	internal XmlaMessageCollection()
	{
	}

	internal void Add(XmlaMessage item)
	{
		items.Add(item);
	}

	internal void Clear()
	{
		items.Clear();
	}
}
