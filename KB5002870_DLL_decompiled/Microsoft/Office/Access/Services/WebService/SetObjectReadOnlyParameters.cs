using System.Runtime.Serialization;
using System.Xml.Serialization;

namespace Microsoft.Office.Access.Services.WebService;

[DataContract]
public class SetObjectReadOnlyParameters : ServiceParameters
{
	[DataMember]
	[XmlAttribute]
	public string ProtocolVersion { get; set; }

	[DataMember]
	[XmlAttribute]
	public string ObjectName { get; set; }

	[DataMember]
	[XmlAttribute]
	public bool MarkReadOnly { get; set; }
}
