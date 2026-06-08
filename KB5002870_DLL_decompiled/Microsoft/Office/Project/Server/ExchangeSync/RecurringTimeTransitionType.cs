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
[XmlInclude(typeof(RecurringDateTransitionType))]
[XmlInclude(typeof(RecurringDayTransitionType))]
[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
public abstract class RecurringTimeTransitionType : TransitionType
{
	private string timeOffsetField;

	private int monthField;

	[XmlElement(DataType = "duration")]
	public string TimeOffset
	{
		get
		{
			return timeOffsetField;
		}
		set
		{
			timeOffsetField = value;
		}
	}

	public int Month
	{
		get
		{
			return monthField;
		}
		set
		{
			monthField = value;
		}
	}
}
