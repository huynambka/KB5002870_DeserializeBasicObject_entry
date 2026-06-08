using System.Runtime.Serialization;
using System.Xml.Serialization;
using Microsoft.Office.Access.Services.Data;

namespace Microsoft.Office.Access.Services.WebService;

[DataContract]
public class DeleteFirewallRulesParameters : ServiceParameters
{
	[DataMember]
	[XmlAttribute]
	public string ProtocolVersion { get; set; }

	[DataMember]
	[XmlAttribute]
	public DeleteFirewallRulesOption DeleteOption { get; set; }

	[DataMember]
	public FirewallRulesList SpecifiedFirewallRules { get; set; }
}
