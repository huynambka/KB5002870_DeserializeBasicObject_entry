using System.Xml.Serialization;

namespace Microsoft.Office.Server.Discovery;

public class AccessScope
{
	[XmlElement("AccessScopeValue")]
	public string accessScopeValue;
}
