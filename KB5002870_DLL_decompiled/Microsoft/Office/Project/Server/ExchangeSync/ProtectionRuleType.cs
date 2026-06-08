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
public class ProtectionRuleType
{
	private ProtectionRuleConditionType conditionField;

	private ProtectionRuleActionType actionField;

	private string nameField;

	private bool userOverridableField;

	private int priorityField;

	public ProtectionRuleConditionType Condition
	{
		get
		{
			return conditionField;
		}
		set
		{
			conditionField = value;
		}
	}

	public ProtectionRuleActionType Action
	{
		get
		{
			return actionField;
		}
		set
		{
			actionField = value;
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

	[XmlAttribute]
	public bool UserOverridable
	{
		get
		{
			return userOverridableField;
		}
		set
		{
			userOverridableField = value;
		}
	}

	[XmlAttribute]
	public int Priority
	{
		get
		{
			return priorityField;
		}
		set
		{
			priorityField = value;
		}
	}
}
