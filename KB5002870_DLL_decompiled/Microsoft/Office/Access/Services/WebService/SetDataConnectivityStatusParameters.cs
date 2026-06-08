using System.Runtime.Serialization;
using System.Xml.Serialization;
using Microsoft.Office.Access.Services.Data;

namespace Microsoft.Office.Access.Services.WebService;

[DataContract]
public class SetDataConnectivityStatusParameters : ServiceParameters
{
	[DataMember]
	[XmlAttribute]
	public string ProtocolVersion { get; set; }

	[DataMember]
	[XmlAttribute]
	public ConnectivityPermissionLevel Permission { get; set; }

	[DataMember]
	[XmlAttribute]
	public bool IsEnabled { get; set; }
}
