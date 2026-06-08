using System.Xml.Serialization;

namespace Microsoft.AnalysisServices;

public enum CrossFilterDirection
{
	[XmlElement(Namespace = "http://schemas.microsoft.com/analysisservices/2013/engine/500")]
	ToEndFiltersFromEnd,
	[XmlElement(Namespace = "http://schemas.microsoft.com/analysisservices/2013/engine/500/500")]
	FromEndFiltersToEnd,
	[XmlElement(Namespace = "http://schemas.microsoft.com/analysisservices/2013/engine/500/500")]
	CrossFilterAll
}
