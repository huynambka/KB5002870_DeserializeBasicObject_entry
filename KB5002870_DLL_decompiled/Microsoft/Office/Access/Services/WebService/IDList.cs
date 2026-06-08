using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Xml.Serialization;

namespace Microsoft.Office.Access.Services.WebService;

[DataContract]
public class IDList
{
	[DataMember]
	[XmlElement("ID")]
	public List<int> IDs { get; set; }

	public IDList()
	{
	}

	public IDList(List<int> ids)
	{
		IDs = ids;
	}
}
