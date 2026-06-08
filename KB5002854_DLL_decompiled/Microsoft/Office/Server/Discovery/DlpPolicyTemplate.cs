using System.Xml.Serialization;

namespace Microsoft.Office.Server.Discovery;

public class DlpPolicyTemplate
{
	[XmlAttribute("id")]
	public string Id;

	[XmlAttribute("name")]
	public string Name;

	[XmlAttribute("version")]
	public string Version;

	[XmlElement("ShortDescription")]
	public string shortDescription;

	[XmlElement("Description")]
	public string description;

	[XmlElement("SupportedContent")]
	public string supportedContent;

	[XmlElement("DlpRuleTemplate")]
	public DlpRuleTemplate dlpRuleTemplate;
}
