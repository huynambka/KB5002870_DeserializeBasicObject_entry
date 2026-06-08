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
public class ProtectionRuleAndType
{
	private object[] itemsField;

	private ItemsChoiceType3[] itemsElementNameField;

	[XmlChoiceIdentifier("ItemsElementName")]
	[XmlElement("AllInternal", typeof(string))]
	[XmlElement("And", typeof(ProtectionRuleAndType))]
	[XmlElement("RecipientIs", typeof(ProtectionRuleRecipientIsType))]
	[XmlElement("SenderDepartments", typeof(ProtectionRuleSenderDepartmentsType))]
	[XmlElement("True", typeof(string))]
	public object[] Items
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

	[XmlElement("ItemsElementName")]
	[XmlIgnore]
	public ItemsChoiceType3[] ItemsElementName
	{
		get
		{
			return itemsElementNameField;
		}
		set
		{
			itemsElementNameField = value;
		}
	}
}
