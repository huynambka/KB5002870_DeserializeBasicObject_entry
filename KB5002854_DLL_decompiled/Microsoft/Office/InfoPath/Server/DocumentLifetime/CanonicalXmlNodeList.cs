using System;
using System.Collections;
using System.Xml;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.InfoPath.Server.DocumentLifetime;

internal class CanonicalXmlNodeList : XmlNodeList, IList, ICollection, IEnumerable
{
	private ArrayList m_nodeArray;

	public override int Count => m_nodeArray.Count;

	public bool IsFixedSize => m_nodeArray.IsFixedSize;

	public bool IsReadOnly => m_nodeArray.IsReadOnly;

	object IList.this[int index]
	{
		get
		{
			return m_nodeArray[index];
		}
		set
		{
			if (!(value is XmlNode))
			{
				ULS.ShipAssertTag(1831888240u, ULSCat.msoulscat_formservices_runtime, false, "Value is not of type System.Xml.XmlNode");
				throw new ArgumentException(string.Empty, "Value");
			}
			m_nodeArray[index] = value;
		}
	}

	public object SyncRoot => m_nodeArray.SyncRoot;

	public bool IsSynchronized => m_nodeArray.IsSynchronized;

	internal CanonicalXmlNodeList()
	{
		m_nodeArray = new ArrayList();
	}

	public override XmlNode Item(int index)
	{
		return (XmlNode)m_nodeArray[index];
	}

	public override IEnumerator GetEnumerator()
	{
		return m_nodeArray.GetEnumerator();
	}

	public int Add(object node)
	{
		if (!(node is XmlNode))
		{
			ULS.ShipAssertTag(1831888238u, ULSCat.msoulscat_formservices_runtime, false, "Argument 'node' is not of type System.Xml.XmlNode");
			throw new ArgumentException(string.Empty, "node");
		}
		return m_nodeArray.Add(node);
	}

	public void Clear()
	{
		m_nodeArray.Clear();
	}

	public bool Contains(object value)
	{
		return m_nodeArray.Contains(value);
	}

	public int IndexOf(object value)
	{
		return m_nodeArray.IndexOf(value);
	}

	public void Insert(int index, object node)
	{
		if (!(node is XmlNode))
		{
			ULS.ShipAssertTag(1831888239u, ULSCat.msoulscat_formservices_runtime, false, "Argument 'node' is not of type System.Xml.XmlNode");
			throw new ArgumentException(string.Empty, "node");
		}
		m_nodeArray.Insert(index, node);
	}

	public void Remove(object value)
	{
		m_nodeArray.Remove(value);
	}

	public void RemoveAt(int index)
	{
		m_nodeArray.RemoveAt(index);
	}

	public void CopyTo(Array array, int index)
	{
		m_nodeArray.CopyTo(array, index);
	}
}
