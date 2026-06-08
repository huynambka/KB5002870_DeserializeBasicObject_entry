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
[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
public class CalendarEvent
{
	private DateTime startTimeField;

	private DateTime endTimeField;

	private LegacyFreeBusyType busyTypeField;

	private CalendarEventDetails calendarEventDetailsField;

	[XmlElement(Order = 0)]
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

	[XmlElement(Order = 1)]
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

	[XmlElement(Order = 2)]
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

	[XmlElement(Order = 3)]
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
