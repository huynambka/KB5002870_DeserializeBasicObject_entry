using System.Xml.Serialization;

namespace Microsoft.Office.Server.Discovery;

public class Conditions
{
	[XmlElement("AccessScope")]
	public AccessScope accessScope;

	[XmlElement("ContentContainsSensitiveInformation")]
	public ContentContainsSensitiveInformation contentContainsSensitiveInformation;
}
