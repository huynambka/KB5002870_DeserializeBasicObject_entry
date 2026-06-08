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
public class RecurringDayTransitionType : RecurringTimeTransitionType
{
	private string dayOfWeekField;

	private int occurrenceField;

	public string DayOfWeek
	{
		get
		{
			return dayOfWeekField;
		}
		set
		{
			dayOfWeekField = value;
		}
	}

	public int Occurrence
	{
		get
		{
			return occurrenceField;
		}
		set
		{
			occurrenceField = value;
		}
	}
}
