using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Xml.Serialization;

namespace Microsoft.Office.Access.Services.WebService;

[DataContract]
public class ProtocolVersionList
{
	[DataMember]
	[XmlElement("ProtocolVersion")]
	public List<string> Versions { get; set; }

	public ProtocolVersionList()
	{
	}

	internal ProtocolVersionList(List<string> versions)
	{
		Versions = versions;
	}
}
