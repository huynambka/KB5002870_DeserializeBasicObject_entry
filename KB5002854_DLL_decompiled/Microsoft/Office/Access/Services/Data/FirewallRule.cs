using System.Xml.Serialization;

namespace Microsoft.Office.Access.Services.Data;

public class FirewallRule
{
	internal string Name { get; set; }

	[XmlAttribute]
	public string StartIPAddress { get; set; }

	[XmlAttribute]
	public string EndIPAddress { get; set; }

	public FirewallRule()
		: this(null, null, null)
	{
	}

	internal FirewallRule(string name, string startIP, string endIP)
	{
		Name = name;
		StartIPAddress = startIP;
		EndIPAddress = endIP;
	}
}
