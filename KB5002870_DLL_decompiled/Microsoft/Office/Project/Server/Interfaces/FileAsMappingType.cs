using System;
using System.CodeDom.Compiler;
using System.Xml.Serialization;

namespace Microsoft.Office.Project.Server.Interfaces;

[GeneratedCode("svcutil", "3.0.4506.2152")]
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
