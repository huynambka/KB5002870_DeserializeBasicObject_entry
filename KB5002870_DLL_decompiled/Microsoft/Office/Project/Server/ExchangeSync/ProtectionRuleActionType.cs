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
public class ProtectionRuleActionType
{
	private ProtectionRuleArgumentType[] argumentField;

	private ProtectionRuleActionKindType nameField;

	[XmlElement("Argument")]
	public ProtectionRuleArgumentType[] Argument
	{
		get
		{
			return argumentField;
		}
		set
		{
			argumentField = value;
		}
	}

	[XmlAttribute]
	public ProtectionRuleActionKindType Name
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
