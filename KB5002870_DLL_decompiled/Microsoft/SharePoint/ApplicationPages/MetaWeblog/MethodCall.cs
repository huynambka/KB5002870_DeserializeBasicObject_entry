using System;
using System.Collections.Generic;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.ApplicationPages.MetaWeblog;

[Serializable]
[XmlRoot("methodCall", Namespace = "", IsNullable = false)]
public class MethodCall
{
	public string methodName;

	[XmlArrayItem("param", IsNullable = false)]
	public List<Value> @params;

	public Value this[int i] => @params[i];

	public MethodCall()
	{
		@params = new List<Value>();
	}
}
