using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Xml.Serialization;
using Microsoft.Office.Access.Services.Data;

namespace Microsoft.Office.Access.Services.WebService;

[DataContract]
public class FirewallRulesList
{
	[DataMember]
	[XmlElement("FirewallRule")]
	public List<FirewallRule> RulesList { get; set; }

	public FirewallRulesList()
	{
	}

	public FirewallRulesList(List<FirewallRule> rules)
	{
		RulesList = rules;
	}
}
