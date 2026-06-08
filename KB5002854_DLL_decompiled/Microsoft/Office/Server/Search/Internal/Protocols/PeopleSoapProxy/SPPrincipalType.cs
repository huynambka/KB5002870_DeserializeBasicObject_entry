using System;
using System.CodeDom.Compiler;
using System.Xml.Serialization;

namespace Microsoft.Office.Server.Search.Internal.Protocols.PeopleSoapProxy;

[Flags]
[GeneratedCode("wsdl", "2.0.50727.3038")]
[Serializable]
[XmlType(Namespace = "http://schemas.microsoft.com/sharepoint/soap/")]
public enum SPPrincipalType
{
	None = 1,
	User = 2,
	DistributionList = 4,
	SecurityGroup = 8,
	SharePointGroup = 0x10,
	All = 0x20
}
