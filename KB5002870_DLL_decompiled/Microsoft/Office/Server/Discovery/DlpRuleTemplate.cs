using System.Xml.Serialization;

namespace Microsoft.Office.Server.Discovery;

public class DlpRuleTemplate
{
	[XmlAttribute("id")]
	public string Id;

	[XmlAttribute("name")]
	public string Name;

	[XmlAttribute("index")]
	public string Index;

	[XmlElement("Conditions")]
	public Conditions conditions;
}
