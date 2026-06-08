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
public class EmailAddressDictionaryEntryType
{
	private EmailAddressKeyType keyField;

	private string nameField;

	private string routingTypeField;

	private MailboxTypeType mailboxTypeField;

	private bool mailboxTypeFieldSpecified;

	private string valueField;

	[XmlAttribute]
	public EmailAddressKeyType Key
	{
		get
		{
			return keyField;
		}
		set
		{
			keyField = value;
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
	public string RoutingType
	{
		get
		{
			return routingTypeField;
		}
		set
		{
			routingTypeField = value;
		}
	}

	[XmlAttribute]
	public MailboxTypeType MailboxType
	{
		get
		{
			return mailboxTypeField;
		}
		set
		{
			mailboxTypeField = value;
		}
	}

	[XmlIgnore]
	public bool MailboxTypeSpecified
	{
		get
		{
			return mailboxTypeFieldSpecified;
		}
		set
		{
			mailboxTypeFieldSpecified = value;
		}
	}

	[XmlText]
	public string Value
	{
		get
		{
			return valueField;
		}
		set
		{
			valueField = value;
		}
	}
}
