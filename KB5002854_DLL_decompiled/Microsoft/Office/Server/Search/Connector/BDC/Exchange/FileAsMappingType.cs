using System;
using System.CodeDom.Compiler;
using System.Xml.Serialization;

namespace Microsoft.Office.Server.Search.Connector.BDC.Exchange;

[GeneratedCode("wsdl", "2.0.50727.42")]
[Serializable]
[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
public enum FileAsMappingType
{
	None,
	LastCommaFirst,
	FirstSpaceLast,
	Company,
	LastCommaFirstCompany,
	CompanyLastFirst,
	LastFirst,
	LastFirstCompany,
	CompanyLastCommaFirst,
	LastFirstSuffix,
	LastSpaceFirstCompany,
	CompanyLastSpaceFirst,
	LastSpaceFirst
}
