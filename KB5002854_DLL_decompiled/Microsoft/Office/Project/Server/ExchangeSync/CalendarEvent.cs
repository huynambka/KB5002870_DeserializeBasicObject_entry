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
public class CalendarEvent
{
	private DateTime startTimeField;

	private DateTime endTimeField;

	private LegacyFreeBusyType busyTypeField;

	private CalendarEventDetails calendarEventDetailsField;

	public DateTime StartTime
	{
		get
		{
			return startTimeField;
		}
		set
		{
			startTimeField = value;
		}
	}

	public DateTime EndTime
	{
		get
		{
			return endTimeField;
		}
		set
		{
			endTimeField = value;
		}
	}

	public LegacyFreeBusyType BusyType
	{
		get
		{
			return busyTypeField;
		}
		set
		{
			busyTypeField = value;
		}
	}

	public CalendarEventDetails CalendarEventDetails
	{
		get
		{
			return calendarEventDetailsField;
		}
		set
		{
			calendarEventDetailsField = value;
		}
	}
}
