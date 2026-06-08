using System;
using System.Collections;
using System.Xml;

namespace Microsoft.SharePoint.WebPartPages;

public class UnknownXmlElementCollection : CollectionBase
{
	public XmlElement this[int index] => (XmlElement)base.List[index];

	public object SyncRoot => this;

	public bool IsSynchronized => false;

	public void Add(XmlElement e)
	{
		base.List.Add(e);
	}

	public void Remove(XmlElement e)
	{
		base.List.Remove(e);
	}

	public void CopyTo(XmlElement[] array, int index)
	{
		if (array == null)
		{
			throw new ArgumentNullException();
		}
		for (int i = 0; i < base.Count; i++)
		{
			array.SetValue(this[i], index + i);
		}
	}

	public void Insert(int index, XmlElement value)
	{
		base.List.Insert(index, value);
	}

	public new IEnumerator GetEnumerator()
	{
		return base.GetEnumerator();
	}
}
