using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.ApplicationPages.Calendar.Exchange;

[DebuggerStepThrough]
[DesignerCategory("code")]
[GeneratedCode("svcutil", "3.0.4506.648")]
[Serializable]
[XmlInclude(typeof(EndDateRecurrenceRangeType))]
[XmlInclude(typeof(NoEndRecurrenceRangeType))]
[XmlInclude(typeof(NumberedRecurrenceRangeType))]
[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
public abstract class RecurrenceRangeBaseType
{
	private DateTime startDateField;

	[XmlElement(DataType = "date", Order = 0)]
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
