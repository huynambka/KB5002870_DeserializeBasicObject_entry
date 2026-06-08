using System.Xml.Serialization;

namespace Microsoft.AnalysisServices;

public enum ActiveState
{
	[XmlElement(Namespace = "http://schemas.microsoft.com/analysisservices/2013/engine/500")]
	ActiveStateIgnore,
	[XmlElement(Namespace = "http://schemas.microsoft.com/analysisservices/2013/engine/500/500")]
	ActiveStateActive,
	[XmlElement(Namespace = "http://schemas.microsoft.com/analysisservices/2013/engine/500/500")]
	ActiveStateInactive
}
