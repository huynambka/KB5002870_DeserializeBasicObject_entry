using System.Runtime.Serialization;
using System.Xml.Serialization;

namespace Microsoft.Office.Access.Services.WebService;

[DataContract]
public class AddFirewallRuleParameters : ServiceParameters
{
	[DataMember]
	[XmlAttribute]
	public string ProtocolVersion { get; set; }

	[DataMember]
	[XmlAttribute]
	public string StartIPAddress { get; set; }

	[DataMember]
	[XmlAttribute]
	public string EndIPAddress { get; set; }
}
