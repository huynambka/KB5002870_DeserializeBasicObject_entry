using System.Xml.Serialization;

namespace Microsoft.Office.Access.Services.Data;

public enum DeleteFirewallRulesOption
{
	[XmlEnum("Specified")]
	Specified,
	[XmlEnum("All")]
	All
}
