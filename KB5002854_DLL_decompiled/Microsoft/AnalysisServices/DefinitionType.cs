using System.Xml.Serialization;

namespace Microsoft.AnalysisServices;

public enum DefinitionType
{
	[XmlElement(Namespace = "http://schemas.microsoft.com/analysisservices/2013/engine/500")]
	Identity,
	[XmlElement(Namespace = "http://schemas.microsoft.com/analysisservices/2013/engine/500/500")]
	Rule,
	[XmlElement(Namespace = "http://schemas.microsoft.com/analysisservices/2013/engine/500/500")]
	DatetimeToDate
}
