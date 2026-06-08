using System;
using System.CodeDom.Compiler;
using System.Xml.Serialization;

namespace Microsoft.Office.Server.Search.Internal.Protocols.SiteData;

[GeneratedCode("wsdl", "4.0.30319.1")]
[Serializable]
[XmlType(Namespace = "http://schemas.microsoft.com/sharepoint/soap/")]
public enum ObjectType
{
	VirtualServer,
	ContentDatabase,
	SiteCollection,
	Site,
	List,
	Folder,
	ListItem,
	ListItemAttachments
}
