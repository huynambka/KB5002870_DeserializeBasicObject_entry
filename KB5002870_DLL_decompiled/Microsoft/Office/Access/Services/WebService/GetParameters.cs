using System.Runtime.Serialization;
using System.Xml.Serialization;

namespace Microsoft.Office.Access.Services.WebService;

[DataContract]
public class GetParameters : ServiceParameters
{
	[DataMember]
	[XmlAttribute]
	public string ProtocolVersion { get; set; }

	[DataMember]
	[XmlAttribute]
	public int ID { get; set; }

	public GetParameters()
	{
	}

	internal GetParameters(string protocolVersion, int id)
	{
		ProtocolVersion = protocolVersion;
		ID = id;
	}
}
