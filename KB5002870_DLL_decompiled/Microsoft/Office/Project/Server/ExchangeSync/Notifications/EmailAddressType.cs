using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.Office.Project.Server.ExchangeSync.Notifications;

[DebuggerStepThrough]
[DesignerCategory("code")]
[GeneratedCode("wsdl", "2.0.50727.42")]
[Serializable]
[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
public class EmailAddressType : BaseEmailAddressType
{
	private string nameField;

	private string emailAddressField;

	private string routingTypeField;

	private MailboxTypeType mailboxTypeField;

	private bool mailboxTypeFieldSpecified;

	private ItemIdType itemIdField;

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

	public string EmailAddress
	{
		get
		{
			return emailAddressField;
		}
		set
		{
			emailAddressField = value;
		}
	}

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

	public ItemIdType ItemId
	{
		get
		{
			return itemIdField;
		}
		set
		{
			itemIdField = value;
		}
	}
}
