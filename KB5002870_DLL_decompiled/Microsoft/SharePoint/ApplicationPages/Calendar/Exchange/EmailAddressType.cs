using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.ApplicationPages.Calendar.Exchange;

[DebuggerStepThrough]
[DesignerCategory("code")]
[GeneratedCode("svcutil", "3.0.4506.648")]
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

	[XmlElement(Order = 0)]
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

	[XmlElement(Order = 1)]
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

	[XmlElement(Order = 2)]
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

	[XmlElement(Order = 3)]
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

	[XmlElement(Order = 4)]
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
