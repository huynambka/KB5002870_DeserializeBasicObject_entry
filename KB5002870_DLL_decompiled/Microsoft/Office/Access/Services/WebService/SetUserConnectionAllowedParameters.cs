using System.Runtime.Serialization;
using System.Xml.Serialization;

namespace Microsoft.Office.Access.Services.WebService;

[DataContract]
public class SetUserConnectionAllowedParameters : ServiceParameters
{
	[DataMember]
	[XmlAttribute]
	public string ProtocolVersion { get; set; }

	[DataMember]
	[XmlAttribute]
	public bool UserConnectionAllowed { get; set; }
}
