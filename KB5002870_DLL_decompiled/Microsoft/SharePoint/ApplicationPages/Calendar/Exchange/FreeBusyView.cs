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
public class FreeBusyView
{
	private FreeBusyViewType freeBusyViewTypeField;

	private string mergedFreeBusyField;

	private CalendarEvent[] calendarEventArrayField;

	private WorkingHours workingHoursField;

	[XmlElement(Order = 0)]
	public FreeBusyViewType FreeBusyViewType
	{
		get
		{
			return freeBusyViewTypeField;
		}
		set
		{
			freeBusyViewTypeField = value;
		}
	}

	[XmlElement(Order = 1)]
	public string MergedFreeBusy
	{
		get
		{
			return mergedFreeBusyField;
		}
		set
		{
			mergedFreeBusyField = value;
		}
	}

	[XmlArray(Order = 2)]
	[XmlArrayItem(IsNullable = false)]
	public CalendarEvent[] CalendarEventArray
	{
		get
		{
			return calendarEventArrayField;
		}
		set
		{
			calendarEventArrayField = value;
		}
	}

	[XmlElement(Order = 3)]
	public WorkingHours WorkingHours
	{
		get
		{
			return workingHoursField;
		}
		set
		{
			workingHoursField = value;
		}
	}
}
