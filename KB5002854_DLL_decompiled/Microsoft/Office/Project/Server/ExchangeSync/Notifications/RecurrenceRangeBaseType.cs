using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.Office.Project.Server.ExchangeSync.Notifications;

[DebuggerStepThrough]
[DesignerCategory("code")]
[GeneratedCode("wsdl", "2.0.50727.42")]
[Serializable]
[XmlInclude(typeof(EndDateRecurrenceRangeType))]
[XmlInclude(typeof(NoEndRecurrenceRangeType))]
[XmlInclude(typeof(NumberedRecurrenceRangeType))]
[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
public abstract class RecurrenceRangeBaseType
{
	private DateTime startDateField;

	[XmlElement(DataType = "date")]
	public DateTime StartDate
	{
		get
		{
			return startDateField;
		}
		set
		{
			startDateField = value;
		}
	}
}
