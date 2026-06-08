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
public class ArrayOfTransitionsType
{
	private TransitionType[] itemsField;

	private string idField;

	[XmlElement("AbsoluteDateTransition", typeof(AbsoluteDateTransitionType))]
	[XmlElement("RecurringDateTransition", typeof(RecurringDateTransitionType))]
	[XmlElement("RecurringDayTransition", typeof(RecurringDayTransitionType))]
	[XmlElement("Transition", typeof(TransitionType))]
	public TransitionType[] Items
	{
		get
		{
			return itemsField;
		}
		set
		{
			itemsField = value;
		}
	}

	[XmlAttribute]
	public string Id
	{
		get
		{
			return idField;
		}
		set
		{
			idField = value;
		}
	}
}
