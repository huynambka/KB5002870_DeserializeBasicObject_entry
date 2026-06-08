using System;
using System.CodeDom.Compiler;
using System.Xml.Serialization;

namespace Microsoft.Office.Project.Server.ExchangeSync;

[GeneratedCode("System.Xml", "2.0.50727.4016")]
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
	LastSpaceFirst,
	DisplayName,
	FirstName,
	LastFirstMiddleSuffix,
	LastName,
	Empty
}
