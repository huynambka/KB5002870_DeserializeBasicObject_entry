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
[XmlInclude(typeof(AcceptItemType))]
[XmlInclude(typeof(CancelCalendarItemType))]
[XmlInclude(typeof(DeclineItemType))]
[XmlInclude(typeof(ForwardItemType))]
[XmlInclude(typeof(MeetingCancellationMessageType))]
[XmlInclude(typeof(MeetingMessageType))]
[XmlInclude(typeof(MeetingRequestMessageType))]
[XmlInclude(typeof(MeetingResponseMessageType))]
[XmlInclude(typeof(PostReplyItemBaseType))]
[XmlInclude(typeof(PostReplyItemType))]
[XmlInclude(typeof(ReferenceItemResponseType))]
[XmlInclude(typeof(RemoveItemType))]
[XmlInclude(typeof(ReplyAllToItemType))]
[XmlInclude(typeof(ReplyToItemType))]
[XmlInclude(typeof(ResponseObjectCoreType))]
[XmlInclude(typeof(ResponseObjectType))]
[XmlInclude(typeof(SmartResponseBaseType))]
[XmlInclude(typeof(SmartResponseType))]
[XmlInclude(typeof(SuppressReadReceiptType))]
[XmlInclude(typeof(TentativelyAcceptItemType))]
[XmlInclude(typeof(WellKnownResponseObjectType))]
[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
public class MessageType : ItemType
{
	private SingleRecipientType senderField;

	private EmailAddressType[] toRecipientsField;

	private EmailAddressType[] ccRecipientsField;

	private EmailAddressType[] bccRecipientsField;

	private bool isReadReceiptRequestedField;

	private bool isReadReceiptRequestedFieldSpecified;

	private bool isDeliveryReceiptRequestedField;

	private bool isDeliveryReceiptRequestedFieldSpecified;

	private byte[] conversationIndexField;

	private string conversationTopicField;

	private SingleRecipientType fromField;

	private string internetMessageIdField;

	private bool isReadField;

	private bool isReadFieldSpecified;

	private bool isResponseRequestedField;

	private bool isResponseRequestedFieldSpecified;

	private string referencesField;

	private EmailAddressType[] replyToField;

	private SingleRecipientType receivedByField;

	private SingleRecipientType receivedRepresentingField;

	[XmlElement(Order = 0)]
	public SingleRecipientType Sender
	{
		get
		{
			return senderField;
		}
		set
		{
			senderField = value;
		}
	}

	[XmlArray(Order = 1)]
	[XmlArrayItem("Mailbox", IsNullable = false)]
	public EmailAddressType[] ToRecipients
	{
		get
		{
			return toRecipientsField;
		}
		set
		{
			toRecipientsField = value;
		}
	}

	[XmlArray(Order = 2)]
	[XmlArrayItem("Mailbox", IsNullable = false)]
	public EmailAddressType[] CcRecipients
	{
		get
		{
			return ccRecipientsField;
		}
		set
		{
			ccRecipientsField = value;
		}
	}

	[XmlArray(Order = 3)]
	[XmlArrayItem("Mailbox", IsNullable = false)]
	public EmailAddressType[] BccRecipients
	{
		get
		{
			return bccRecipientsField;
		}
		set
		{
			bccRecipientsField = value;
		}
	}

	[XmlElement(Order = 4)]
	public bool IsReadReceiptRequested
	{
		get
		{
			return isReadReceiptRequestedField;
		}
		set
		{
			isReadReceiptRequestedField = value;
		}
	}

	[XmlIgnore]
	public bool IsReadReceiptRequestedSpecified
	{
		get
		{
			return isReadReceiptRequestedFieldSpecified;
		}
		set
		{
			isReadReceiptRequestedFieldSpecified = value;
		}
	}

	[XmlElement(Order = 5)]
	public bool IsDeliveryReceiptRequested
	{
		get
		{
			return isDeliveryReceiptRequestedField;
		}
		set
		{
			isDeliveryReceiptRequestedField = value;
		}
	}

	[XmlIgnore]
	public bool IsDeliveryReceiptRequestedSpecified
	{
		get
		{
			return isDeliveryReceiptRequestedFieldSpecified;
		}
		set
		{
			isDeliveryReceiptRequestedFieldSpecified = value;
		}
	}

	[XmlElement(DataType = "base64Binary", Order = 6)]
	public byte[] ConversationIndex
	{
		get
		{
			return conversationIndexField;
		}
		set
		{
			conversationIndexField = value;
		}
	}

	[XmlElement(Order = 7)]
	public string ConversationTopic
	{
		get
		{
			return conversationTopicField;
		}
		set
		{
			conversationTopicField = value;
		}
	}

	[XmlElement(Order = 8)]
	public SingleRecipientType From
	{
		get
		{
			return fromField;
		}
		set
		{
			fromField = value;
		}
	}

	[XmlElement(Order = 9)]
	public string InternetMessageId
	{
		get
		{
			return internetMessageIdField;
		}
		set
		{
			internetMessageIdField = value;
		}
	}

	[XmlElement(Order = 10)]
	public bool IsRead
	{
		get
		{
			return isReadField;
		}
		set
		{
			isReadField = value;
		}
	}

	[XmlIgnore]
	public bool IsReadSpecified
	{
		get
		{
			return isReadFieldSpecified;
		}
		set
		{
			isReadFieldSpecified = value;
		}
	}

	[XmlElement(Order = 11)]
	public bool IsResponseRequested
	{
		get
		{
			return isResponseRequestedField;
		}
		set
		{
			isResponseRequestedField = value;
		}
	}

	[XmlIgnore]
	public bool IsResponseRequestedSpecified
	{
		get
		{
			return isResponseRequestedFieldSpecified;
		}
		set
		{
			isResponseRequestedFieldSpecified = value;
		}
	}

	[XmlElement(Order = 12)]
	public string References
	{
		get
		{
			return referencesField;
		}
		set
		{
			referencesField = value;
		}
	}

	[XmlArray(Order = 13)]
	[XmlArrayItem("Mailbox", IsNullable = false)]
	public EmailAddressType[] ReplyTo
	{
		get
		{
			return replyToField;
		}
		set
		{
			replyToField = value;
		}
	}

	[XmlElement(Order = 14)]
	public SingleRecipientType ReceivedBy
	{
		get
		{
			return receivedByField;
		}
		set
		{
			receivedByField = value;
		}
	}

	[XmlElement(Order = 15)]
	public SingleRecipientType ReceivedRepresenting
	{
		get
		{
			return receivedRepresentingField;
		}
		set
		{
			receivedRepresentingField = value;
		}
	}
}
