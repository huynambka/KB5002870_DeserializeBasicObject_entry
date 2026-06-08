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
public class MailTips
{
	private EmailAddressType recipientAddressField;

	private MailTipTypes pendingMailTipsField;

	private OutOfOfficeMailTip outOfOfficeField;

	private bool mailboxFullField;

	private bool mailboxFullFieldSpecified;

	private string customMailTipField;

	private int totalMemberCountField;

	private bool totalMemberCountFieldSpecified;

	private int externalMemberCountField;

	private bool externalMemberCountFieldSpecified;

	private int maxMessageSizeField;

	private bool maxMessageSizeFieldSpecified;

	private bool deliveryRestrictedField;

	private bool deliveryRestrictedFieldSpecified;

	private bool isModeratedField;

	private bool isModeratedFieldSpecified;

	private bool invalidRecipientField;

	private bool invalidRecipientFieldSpecified;

	public EmailAddressType RecipientAddress
	{
		get
		{
			return recipientAddressField;
		}
		set
		{
			recipientAddressField = value;
		}
	}

	public MailTipTypes PendingMailTips
	{
		get
		{
			return pendingMailTipsField;
		}
		set
		{
			pendingMailTipsField = value;
		}
	}

	public OutOfOfficeMailTip OutOfOffice
	{
		get
		{
			return outOfOfficeField;
		}
		set
		{
			outOfOfficeField = value;
		}
	}

	public bool MailboxFull
	{
		get
		{
			return mailboxFullField;
		}
		set
		{
			mailboxFullField = value;
		}
	}

	[XmlIgnore]
	public bool MailboxFullSpecified
	{
		get
		{
			return mailboxFullFieldSpecified;
		}
		set
		{
			mailboxFullFieldSpecified = value;
		}
	}

	public string CustomMailTip
	{
		get
		{
			return customMailTipField;
		}
		set
		{
			customMailTipField = value;
		}
	}

	public int TotalMemberCount
	{
		get
		{
			return totalMemberCountField;
		}
		set
		{
			totalMemberCountField = value;
		}
	}

	[XmlIgnore]
	public bool TotalMemberCountSpecified
	{
		get
		{
			return totalMemberCountFieldSpecified;
		}
		set
		{
			totalMemberCountFieldSpecified = value;
		}
	}

	public int ExternalMemberCount
	{
		get
		{
			return externalMemberCountField;
		}
		set
		{
			externalMemberCountField = value;
		}
	}

	[XmlIgnore]
	public bool ExternalMemberCountSpecified
	{
		get
		{
			return externalMemberCountFieldSpecified;
		}
		set
		{
			externalMemberCountFieldSpecified = value;
		}
	}

	public int MaxMessageSize
	{
		get
		{
			return maxMessageSizeField;
		}
		set
		{
			maxMessageSizeField = value;
		}
	}

	[XmlIgnore]
	public bool MaxMessageSizeSpecified
	{
		get
		{
			return maxMessageSizeFieldSpecified;
		}
		set
		{
			maxMessageSizeFieldSpecified = value;
		}
	}

	public bool DeliveryRestricted
	{
		get
		{
			return deliveryRestrictedField;
		}
		set
		{
			deliveryRestrictedField = value;
		}
	}

	[XmlIgnore]
	public bool DeliveryRestrictedSpecified
	{
		get
		{
			return deliveryRestrictedFieldSpecified;
		}
		set
		{
			deliveryRestrictedFieldSpecified = value;
		}
	}

	public bool IsModerated
	{
		get
		{
			return isModeratedField;
		}
		set
		{
			isModeratedField = value;
		}
	}

	[XmlIgnore]
	public bool IsModeratedSpecified
	{
		get
		{
			return isModeratedFieldSpecified;
		}
		set
		{
			isModeratedFieldSpecified = value;
		}
	}

	public bool InvalidRecipient
	{
		get
		{
			return invalidRecipientField;
		}
		set
		{
			invalidRecipientField = value;
		}
	}

	[XmlIgnore]
	public bool InvalidRecipientSpecified
	{
		get
		{
			return invalidRecipientFieldSpecified;
		}
		set
		{
			invalidRecipientFieldSpecified = value;
		}
	}
}
