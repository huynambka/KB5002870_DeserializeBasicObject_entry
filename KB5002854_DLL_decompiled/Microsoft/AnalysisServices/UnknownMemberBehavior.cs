using System.Xml.Serialization;

namespace Microsoft.AnalysisServices;

public enum UnknownMemberBehavior
{
	Visible,
	Hidden,
	None,
	[XmlElement(Namespace = "http://schemas.microsoft.com/analysisservices/2010/engine/200/200")]
	AutomaticNull
}
