using System;
using System.CodeDom.Compiler;
using System.Xml.Serialization;

namespace Microsoft.PerformancePoint.Scorecards.Client;

[GeneratedCode("wsdl", "3.5.21022.8")]
[Serializable]
[XmlType(Namespace = "http://schemas.microsoft.com/office/excel/server/webservices")]
public enum CellError
{
	Div0,
	NA,
	Name,
	Null,
	Num,
	Ref,
	Value
}
