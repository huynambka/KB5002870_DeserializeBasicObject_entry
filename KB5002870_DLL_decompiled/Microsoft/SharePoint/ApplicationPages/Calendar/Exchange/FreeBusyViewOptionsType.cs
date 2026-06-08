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
public class FreeBusyViewOptionsType
{
	private Duration timeWindowField;

	private int mergedFreeBusyIntervalInMinutesField;

	private bool mergedFreeBusyIntervalInMinutesFieldSpecified;

	private FreeBusyViewType requestedViewField;

	private bool requestedViewFieldSpecified;

	[XmlElement(Order = 0)]
	public Duration TimeWindow
	{
		get
		{
			return timeWindowField;
		}
		set
		{
			timeWindowField = value;
		}
	}

	[XmlElement(Order = 1)]
	public int MergedFreeBusyIntervalInMinutes
	{
		get
		{
			return mergedFreeBusyIntervalInMinutesField;
		}
		set
		{
			mergedFreeBusyIntervalInMinutesField = value;
		}
	}

	[XmlIgnore]
	public bool MergedFreeBusyIntervalInMinutesSpecified
	{
		get
		{
			return mergedFreeBusyIntervalInMinutesFieldSpecified;
		}
		set
		{
			mergedFreeBusyIntervalInMinutesFieldSpecified = value;
		}
	}

	[XmlElement(Order = 2)]
	public FreeBusyViewType RequestedView
	{
		get
		{
			return requestedViewField;
		}
		set
		{
			requestedViewField = value;
		}
	}

	[XmlIgnore]
	public bool RequestedViewSpecified
	{
		get
		{
			return requestedViewFieldSpecified;
		}
		set
		{
			requestedViewFieldSpecified = value;
		}
	}
}
