using System.Collections.Generic;
using System.Xml.Serialization;

namespace Microsoft.Office.Server.Discovery;

public class ContentContainsSensitiveInformation
{
	[XmlElement("SensitiveInformationType")]
	public List<SensitiveInformationType> SensitiveInformationType = new List<SensitiveInformationType>();
}
