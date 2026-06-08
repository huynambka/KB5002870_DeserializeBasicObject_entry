using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.PerformancePoint.Scorecards.Client;

[DebuggerStepThrough]
[DesignerCategory("code")]
[GeneratedCode("wsdl", "3.5.21022.8")]
[Serializable]
[XmlType(Namespace = "http://schemas.microsoft.com/office/excel/server/webservices")]
public class TypeExporter
{
	private CellError cellErrorField;

	public CellError CellError
	{
		get
		{
			return cellErrorField;
		}
		set
		{
			cellErrorField = value;
		}
	}
}
