using System.Xml.Serialization;

namespace Microsoft.AnalysisServices;

public enum ColumnUsage
{
	[XmlElement(Namespace = "http://schemas.microsoft.com/analysisservices/2013/engine/500/500")]
	DAXUsage,
	[XmlElement(Namespace = "http://schemas.microsoft.com/analysisservices/2013/engine/500")]
	UnrestrictedUsage
}
