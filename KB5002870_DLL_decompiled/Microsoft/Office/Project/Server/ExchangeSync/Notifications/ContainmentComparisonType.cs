using System;
using System.CodeDom.Compiler;
using System.Xml.Serialization;

namespace Microsoft.Office.Project.Server.ExchangeSync.Notifications;

[GeneratedCode("wsdl", "2.0.50727.42")]
[Serializable]
[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
public enum ContainmentComparisonType
{
	Exact,
	IgnoreCase,
	IgnoreNonSpacingCharacters,
	Loose,
	IgnoreCaseAndNonSpacingCharacters,
	LooseAndIgnoreCase,
	LooseAndIgnoreNonSpace,
	LooseAndIgnoreCaseAndIgnoreNonSpace
}
