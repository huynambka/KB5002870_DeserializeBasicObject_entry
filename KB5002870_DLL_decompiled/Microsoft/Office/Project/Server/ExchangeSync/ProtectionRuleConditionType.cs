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
public class ProtectionRuleConditionType
{
	private object itemField;

	private ItemChoiceType1 itemElementNameField;

	[XmlChoiceIdentifier("ItemElementName")]
	[XmlElement("AllInternal", typeof(string))]
	[XmlElement("And", typeof(ProtectionRuleAndType))]
	[XmlElement("RecipientIs", typeof(ProtectionRuleRecipientIsType))]
	[XmlElement("SenderDepartments", typeof(ProtectionRuleSenderDepartmentsType))]
	[XmlElement("True", typeof(string))]
	public object Item
	{
		get
		{
			return itemField;
		}
		set
		{
			itemField = value;
		}
	}

	[XmlIgnore]
	public ItemChoiceType1 ItemElementName
	{
		get
		{
			return itemElementNameField;
		}
		set
		{
			itemElementNameField = value;
		}
	}
}
