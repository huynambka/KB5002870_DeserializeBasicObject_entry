using System.Xml.Serialization;

namespace Microsoft.Office.Server.Discovery;

public class SensitiveInformationType
{
	[XmlAttribute("name")]
	public string Name;
}
