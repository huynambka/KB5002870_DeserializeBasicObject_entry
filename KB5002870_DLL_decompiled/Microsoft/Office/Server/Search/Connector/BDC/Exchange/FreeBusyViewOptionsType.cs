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
public class FreeBusyViewOptionsType
{
	private Duration timeWindowField;

	private int mergedFreeBusyIntervalInMinutesField;

	private bool mergedFreeBusyIntervalInMinutesFieldSpecified;

	private FreeBusyViewType requestedViewField;

	private bool requestedViewFieldSpecified;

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
