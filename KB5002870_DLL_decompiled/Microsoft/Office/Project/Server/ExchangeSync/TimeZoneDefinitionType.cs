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
public class TimeZoneDefinitionType
{
	private PeriodType[] periodsField;

	private ArrayOfTransitionsType[] transitionsGroupsField;

	private ArrayOfTransitionsType transitionsField;

	private string idField;

	private string nameField;

	[XmlArrayItem("Period", IsNullable = false)]
	public PeriodType[] Periods
	{
		get
		{
			return periodsField;
		}
		set
		{
			periodsField = value;
		}
	}

	[XmlArrayItem("TransitionsGroup", IsNullable = false)]
	public ArrayOfTransitionsType[] TransitionsGroups
	{
		get
		{
			return transitionsGroupsField;
		}
		set
		{
			transitionsGroupsField = value;
		}
	}

	public ArrayOfTransitionsType Transitions
	{
		get
		{
			return transitionsField;
		}
		set
		{
			transitionsField = value;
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

	[XmlAttribute]
	public string Name
	{
		get
		{
			return nameField;
		}
		set
		{
			nameField = value;
		}
	}
}
