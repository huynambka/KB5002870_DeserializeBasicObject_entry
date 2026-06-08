using System.Xml.Serialization;

namespace Microsoft.AnalysisServices;

public enum DataEncodingHint
{
	[XmlElement(Namespace = "http://schemas.microsoft.com/analysisservices/2013/engine/500")]
	AutomaticEncoding,
	[XmlElement(Namespace = "http://schemas.microsoft.com/analysisservices/2013/engine/500/500")]
	ValueEncoding,
	[XmlElement(Namespace = "http://schemas.microsoft.com/analysisservices/2013/engine/500/500")]
	HashEncoding
}
