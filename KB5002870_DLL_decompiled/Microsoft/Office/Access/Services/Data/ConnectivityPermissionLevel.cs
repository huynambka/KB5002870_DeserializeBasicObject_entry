using System.Xml.Serialization;

namespace Microsoft.Office.Access.Services.Data;

public enum ConnectivityPermissionLevel
{
	[XmlEnum("Reader")]
	Reader,
	[XmlEnum("Writer")]
	Writer
}
