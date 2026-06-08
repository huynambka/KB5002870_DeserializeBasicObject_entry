using System.Collections.Generic;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.ApplicationPages.MetaWeblog;

[XmlRoot("methodResponse", Namespace = "", IsNullable = false)]
public class MethodResponse
{
	[XmlArrayItem("param")]
	public List<Value> @params;

	public MethodResponse()
	{
		@params = new List<Value>();
	}

	public MethodResponse(int numberOfParameters)
	{
		@params = new List<Value>(numberOfParameters);
	}

	public void AddParam(object o)
	{
		@params.Add(new Value(new Value(o)));
	}
}
