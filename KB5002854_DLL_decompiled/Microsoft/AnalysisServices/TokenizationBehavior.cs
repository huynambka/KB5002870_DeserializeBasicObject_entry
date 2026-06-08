using System.Xml.Serialization;

namespace Microsoft.AnalysisServices;

public enum TokenizationBehavior
{
	[XmlElement(Namespace = "http://schemas.microsoft.com/analysisservices/2013/engine/500")]
	TokenizationNone,
	[XmlElement(Namespace = "http://schemas.microsoft.com/analysisservices/2013/engine/500/500")]
	TokenizationText
}
