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
public class ConnectingSIDType
{
	private string itemField;

	private ItemChoiceType itemElementNameField;

	[XmlChoiceIdentifier("ItemElementName")]
	[XmlElement("PrimarySmtpAddress", typeof(string))]
	[XmlElement("PrincipalName", typeof(string))]
	[XmlElement("SID", typeof(string))]
	[XmlElement("SmtpAddress", typeof(string))]
	public string Item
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
	public ItemChoiceType ItemElementName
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
