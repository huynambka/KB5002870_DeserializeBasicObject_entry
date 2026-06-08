using System.Xml.Serialization;

namespace Microsoft.AnalysisServices;

public enum VertipaqCompressionHint
{
	[XmlElement(Namespace = "http://schemas.microsoft.com/analysisservices/2013/engine/500")]
	VertipaqAutomatic,
	[XmlElement(Namespace = "http://schemas.microsoft.com/analysisservices/2013/engine/500/500")]
	VertipaqExcluded
}
