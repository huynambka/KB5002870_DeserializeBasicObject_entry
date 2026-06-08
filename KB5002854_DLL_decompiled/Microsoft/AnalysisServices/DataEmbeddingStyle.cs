using System.Xml.Serialization;

namespace Microsoft.AnalysisServices;

public enum DataEmbeddingStyle
{
	[XmlElement(Namespace = "http://schemas.microsoft.com/analysisservices/2011/engine/300")]
	NotEmbedded,
	[XmlElement(Namespace = "http://schemas.microsoft.com/analysisservices/2011/engine/300/300")]
	Embedded
}
