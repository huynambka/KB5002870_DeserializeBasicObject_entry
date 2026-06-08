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
public class WorkingHours
{
	private SerializableTimeZone timeZoneField;

	private WorkingPeriod[] workingPeriodArrayField;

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
