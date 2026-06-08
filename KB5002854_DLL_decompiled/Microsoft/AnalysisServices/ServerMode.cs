using System.Xml.Serialization;

namespace Microsoft.AnalysisServices;

public enum ServerMode
{
	[XmlElement(Namespace = "http://schemas.microsoft.com/analysisservices/2011/engine/300")]
	Multidimensional,
	[XmlElement(Namespace = "http://schemas.microsoft.com/analysisservices/2011/engine/300")]
	SharePoint,
	[XmlElement(Namespace = "http://schemas.microsoft.com/analysisservices/2011/engine/300")]
	Tabular,
	[XmlElement(Namespace = "http://schemas.microsoft.com/analysisservices/2011/engine/300")]
	Default
}
