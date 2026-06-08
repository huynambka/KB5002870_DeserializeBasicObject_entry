using System;
using System.Collections;
using System.Runtime.InteropServices;

namespace Microsoft.AnalysisServices;

[Guid("357DB182-675C-42B4-87E4-AC47FB8D4D5A")]
[Serializable]
public class XmlaWarningCollection : ICollection, IEnumerable
{
	private ArrayList items = new ArrayList();

	bool ICollection.IsSynchronized => false;

	object ICollection.SyncRoot => this;

	public int Count => items.Count;

	public XmlaWarning this[int index] => (XmlaWarning)items[index];

	void ICollection.CopyTo(Array array, int index)
	{
		items.CopyTo(array, index);
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return items.GetEnumerator();
	}

	internal void Add(XmlaWarning item)
	{
		items.Add(item);
	}
}
