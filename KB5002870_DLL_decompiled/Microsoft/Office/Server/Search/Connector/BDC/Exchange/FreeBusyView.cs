using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.Office.Server.Search.Connector.BDC.Exchange;

[DebuggerStepThrough]
[DesignerCategory("code")]
[GeneratedCode("wsdl", "2.0.50727.42")]
[Serializable]
[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
public class FreeBusyView
{
	private FreeBusyViewType freeBusyViewTypeField;

	private string mergedFreeBusyField;

	private CalendarEvent[] calendarEventArrayField;

	private WorkingHours workingHoursField;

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
