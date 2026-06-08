using System.Xml.Serialization;

namespace Microsoft.Office.Access.Services;

public enum AccessObjectType
{
	[XmlEnum]
	Unknown,
	[XmlEnum]
	Table,
	[XmlEnum]
	Query,
	[XmlEnum]
	DataMacro,
	[XmlEnum]
	Form,
	[XmlEnum]
	UIMacro,
	[XmlEnum]
	Report,
	[XmlEnum]
	Image,
	[XmlEnum]
	NavigationPane,
	[XmlEnum]
	AccessProperties,
	[XmlEnum]
	ApplicationVersion,
	[XmlEnum]
	ApplicationLogic,
	[XmlEnum]
	ApplicationStyle,
	[XmlEnum]
	LinkedTable,
	[XmlEnum]
	EmbeddedExpression,
	[XmlEnum]
	LinkedQuery,
	[XmlEnum]
	NavBarSettings
}
