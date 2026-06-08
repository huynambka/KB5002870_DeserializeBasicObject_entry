using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.Office.Project.Server.ExchangeSync;

[DebuggerStepThrough]
[DesignerCategory("code")]
[GeneratedCode("System.Xml", "2.0.50727.4016")]
[Serializable]
[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
public class EndDateRecurrenceRangeType : RecurrenceRangeBaseType
{
	private DateTime endDateField;

	[XmlElement(DataType = "date")]
	public DateTime EndDate
	{
		get
		{
			return endDateField;
		}
		set
		{
			endDateField = value;
		}
	}
}
