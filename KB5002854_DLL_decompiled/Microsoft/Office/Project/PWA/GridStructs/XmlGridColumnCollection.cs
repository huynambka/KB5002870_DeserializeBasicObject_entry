using System;
using System.Collections.Specialized;
using System.Runtime.Serialization;
using Microsoft.Office.Project.PWA.CommonControls;

namespace Microsoft.Office.Project.PWA.GridStructs;

[Serializable]
public sealed class XmlGridColumnCollection : NameObjectCollectionBase
{
	public XmlGridColumn this[int index] => (XmlGridColumn)BaseGet(index);

	public XmlGridColumn this[string key]
	{
		get
		{
			return (XmlGridColumn)BaseGet(key);
		}
		set
		{
			BaseSet(key, value);
		}
	}

	public XmlGridColumnCollection()
	{
	}

	private XmlGridColumnCollection(SerializationInfo info, StreamingContext context)
		: base(info, context)
	{
	}

	public XmlGridColumn Add(XmlGridColumn value)
	{
		if (value == null || value.ID == null || value.ID == string.Empty)
		{
			throw new Exception("XmlGridColumn structures added to XmlGridColumnCollection must have a valid ID property.");
		}
		BaseAdd(value.ID, value);
		return value;
	}

	public void Remove(string key)
	{
		BaseRemove(key);
	}

	public void Remove(int index)
	{
		BaseRemoveAt(index);
	}

	public void Clear()
	{
		BaseClear();
	}
}
