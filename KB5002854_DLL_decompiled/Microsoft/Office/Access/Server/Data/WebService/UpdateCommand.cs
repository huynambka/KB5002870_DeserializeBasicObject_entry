using System.Xml.Serialization;

namespace Microsoft.Office.Access.Server.Data.WebService;

public enum UpdateCommand
{
	[XmlEnum("u")]
	Update,
	[XmlEnum("i")]
	Insert,
	[XmlEnum("d")]
	Delete
}
