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
public class WorkingHours
{
	private SerializableTimeZone timeZoneField;

	private WorkingPeriod[] workingPeriodArrayField;

	[XmlElement(Order = 0)]
	public SerializableTimeZone TimeZone
	{
		get
		{
			return timeZoneField;
		}
		set
		{
			timeZoneField = value;
		}
	}

	[XmlArray(Order = 1)]
	[XmlArrayItem(IsNullable = false)]
	public WorkingPeriod[] WorkingPeriodArray
	{
		get
		{
			return workingPeriodArrayField;
		}
		set
		{
			workingPeriodArrayField = value;
		}
	}
}
