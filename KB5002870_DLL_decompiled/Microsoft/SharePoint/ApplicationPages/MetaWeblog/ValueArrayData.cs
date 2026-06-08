using System;
using System.Collections.Generic;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.ApplicationPages.MetaWeblog;

[Serializable]
public class ValueArrayData
{
	[XmlElement("value")]
	public List<Value> valueList;

	public ValueArrayData()
	{
		valueList = new List<Value>();
	}
}
