using System.Xml.Serialization;

namespace Microsoft.AnalysisServices;

public enum MemberKeysUnique
{
	[XmlElement(Namespace = "http://schemas.microsoft.com/analysisservices/2003/engine/2")]
	NotUnique,
	[XmlElement(Namespace = "http://schemas.microsoft.com/analysisservices/2003/engine/2/2")]
	Unique
}
