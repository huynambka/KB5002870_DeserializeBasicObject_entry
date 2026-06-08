using System.Xml.Serialization;

namespace Microsoft.AnalysisServices;

public enum ServerLocation
{
	[XmlElement(Namespace = "http://schemas.microsoft.com/analysisservices/2012/engine/400")]
	OnPremise,
	[XmlElement(Namespace = "http://schemas.microsoft.com/analysisservices/2012/engine/400")]
	Azure
}
