using System;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.Publishing.WebControls;

[Serializable]
[XmlType(Namespace = "urn:prime-schema")]
public enum ConsoleErrorDisplayType
{
	Message,
	Image,
	DismissalLink
}
