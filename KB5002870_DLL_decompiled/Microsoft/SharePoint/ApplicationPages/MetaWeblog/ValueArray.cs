using System;

namespace Microsoft.SharePoint.ApplicationPages.MetaWeblog;

[Serializable]
public class ValueArray
{
	public ValueArrayData data;

	public ValueArray()
	{
		data = new ValueArrayData();
	}

	public void AddValue(object o)
	{
		data.valueList.Add(new Value(o));
	}
}
