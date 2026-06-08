using System;
using System.CodeDom.Compiler;
using System.Xml.Serialization;

namespace Microsoft.Excel.Streaming.UsageReporting;

[GeneratedCode("System.Xml", "4.0.30319.34230")]
[Serializable]
[XmlType(Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.AnalysisServices.SPAddin16.WebServices")]
public enum RequestType
{
	Execute,
	Discover,
	Process
}
