using System;
using System.CodeDom.Compiler;
using System.Xml.Serialization;

namespace Microsoft.Office.Server.Search.Connector.BDC.TopicPagesConnector;

[GeneratedCode("wsdl", "4.0.30319.1")]
[Serializable]
[XmlType(Namespace = "http://schemas.microsoft.com/sharepoint/soap/")]
public enum PublishingObjectType
{
	ListItem,
	File,
	AccessDenied,
	FileNotFound,
	UnrecoverableFailure,
	Undefined
}
