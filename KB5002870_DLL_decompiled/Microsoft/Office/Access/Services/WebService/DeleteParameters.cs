using System.Runtime.Serialization;
using System.Xml.Serialization;

namespace Microsoft.Office.Access.Services.WebService;

[DataContract]
public class DeleteParameters : ServiceParameters
{
	[DataMember]
	[XmlAttribute]
	public string ProtocolVersion { get; set; }

	[DataMember]
	[XmlAttribute]
	public int ID { get; set; }

	[DataMember]
	[XmlAttribute]
	public string ObjectVersion { get; set; }

	public DeleteParameters()
	{
	}

	internal DeleteParameters(string protocolVersion, int id, string objectVersion)
	{
		ProtocolVersion = protocolVersion;
		ID = id;
		ObjectVersion = objectVersion;
	}
}
