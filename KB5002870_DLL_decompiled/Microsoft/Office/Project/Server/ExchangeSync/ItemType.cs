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
[XmlInclude(typeof(AcceptItemType))]
[XmlInclude(typeof(AcceptSharingInvitationType))]
[XmlInclude(typeof(CalendarItemType))]
[XmlInclude(typeof(CancelCalendarItemType))]
[XmlInclude(typeof(ContactItemType))]
[XmlInclude(typeof(DeclineItemType))]
[XmlInclude(typeof(DistributionListType))]
[XmlInclude(typeof(ForwardItemType))]
[XmlInclude(typeof(MeetingCancellationMessageType))]
[XmlInclude(typeof(MeetingMessageType))]
[XmlInclude(typeof(MeetingRequestMessageType))]
[XmlInclude(typeof(MeetingResponseMessageType))]
[XmlInclude(typeof(MessageType))]
[XmlInclude(typeof(PostItemType))]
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
[XmlInclude(typeof(TaskType))]
[XmlInclude(typeof(TentativelyAcceptItemType))]
[XmlInclude(typeof(WellKnownResponseObjectType))]
[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
public class ItemType
{
	private MimeContentType mimeContentField;

	private ItemIdType itemIdField;

	private FolderIdType parentFolderIdField;

	private string itemClassField;

	private string subjectField;

	private SensitivityChoicesType sensitivityField;

	private bool sensitivityFieldSpecified;

	private BodyType bodyField;

	private AttachmentType[] attachmentsField;

	private DateTime dateTimeReceivedField;

	private bool dateTimeReceivedFieldSpecified;

	private int sizeField;

	private bool sizeFieldSpecified;

	private string[] categoriesField;

	private ImportanceChoicesType importanceField;

	private bool importanceFieldSpecified;

	private string inReplyToField;

	private bool isSubmittedField;

	private bool isSubmittedFieldSpecified;

	private bool isDraftField;

	private bool isDraftFieldSpecified;

	private bool isFromMeField;

	private bool isFromMeFieldSpecified;

	private bool isResendField;

	private bool isResendFieldSpecified;

	private bool isUnmodifiedField;

	private bool isUnmodifiedFieldSpecified;

	private InternetHeaderType[] internetMessageHeadersField;

	private DateTime dateTimeSentField;

	private bool dateTimeSentFieldSpecified;

	private DateTime dateTimeCreatedField;

	private bool dateTimeCreatedFieldSpecified;

	private ResponseObjectType[] responseObjectsField;

	private DateTime reminderDueByField;

	private bool reminderDueByFieldSpecified;

	private bool reminderIsSetField;

	private bool reminderIsSetFieldSpecified;

	private string reminderMinutesBeforeStartField;

	private string displayCcField;

	private string displayToField;

	private bool hasAttachmentsField;

	private bool hasAttachmentsFieldSpecified;

	private ExtendedPropertyType[] extendedPropertyField;

	private string cultureField;

	private EffectiveRightsType effectiveRightsField;

	private string lastModifiedNameField;

	private DateTime lastModifiedTimeField;

	private bool lastModifiedTimeFieldSpecified;

	private bool isAssociatedField;

	private bool isAssociatedFieldSpecified;

	private string webClientReadFormQueryStringField;

	private string webClientEditFormQueryStringField;

	private ItemIdType conversationIdField;

	private BodyType uniqueBodyField;

	public MimeContentType MimeContent
	{
		get
		{
			return mimeContentField;
		}
		set
		{
			mimeContentField = value;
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

	public FolderIdType ParentFolderId
	{
		get
		{
			return parentFolderIdField;
		}
		set
		{
			parentFolderIdField = value;
		}
	}

	public string ItemClass
	{
		get
		{
			return itemClassField;
		}
		set
		{
			itemClassField = value;
		}
	}

	public string Subject
	{
		get
		{
			return subjectField;
		}
		set
		{
			subjectField = value;
		}
	}

	public SensitivityChoicesType Sensitivity
	{
		get
		{
			return sensitivityField;
		}
		set
		{
			sensitivityField = value;
		}
	}

	[XmlIgnore]
	public bool SensitivitySpecified
	{
		get
		{
			return sensitivityFieldSpecified;
		}
		set
		{
			sensitivityFieldSpecified = value;
		}
	}

	public BodyType Body
	{
		get
		{
			return bodyField;
		}
		set
		{
			bodyField = value;
		}
	}

	[XmlArrayItem("FileAttachment", typeof(FileAttachmentType), IsNullable = false)]
	[XmlArrayItem("ItemAttachment", typeof(ItemAttachmentType), IsNullable = false)]
	public AttachmentType[] Attachments
	{
		get
		{
			return attachmentsField;
		}
		set
		{
			attachmentsField = value;
		}
	}

	public DateTime DateTimeReceived
	{
		get
		{
			return dateTimeReceivedField;
		}
		set
		{
			dateTimeReceivedField = value;
		}
	}

	[XmlIgnore]
	public bool DateTimeReceivedSpecified
	{
		get
		{
			return dateTimeReceivedFieldSpecified;
		}
		set
		{
			dateTimeReceivedFieldSpecified = value;
		}
	}

	public int Size
	{
		get
		{
			return sizeField;
		}
		set
		{
			sizeField = value;
		}
	}

	[XmlIgnore]
	public bool SizeSpecified
	{
		get
		{
			return sizeFieldSpecified;
		}
		set
		{
			sizeFieldSpecified = value;
		}
	}

	[XmlArrayItem("String", IsNullable = false)]
	public string[] Categories
	{
		get
		{
			return categoriesField;
		}
		set
		{
			categoriesField = value;
		}
	}

	public ImportanceChoicesType Importance
	{
		get
		{
			return importanceField;
		}
		set
		{
			importanceField = value;
		}
	}

	[XmlIgnore]
	public bool ImportanceSpecified
	{
		get
		{
			return importanceFieldSpecified;
		}
		set
		{
			importanceFieldSpecified = value;
		}
	}

	public string InReplyTo
	{
		get
		{
			return inReplyToField;
		}
		set
		{
			inReplyToField = value;
		}
	}

	public bool IsSubmitted
	{
		get
		{
			return isSubmittedField;
		}
		set
		{
			isSubmittedField = value;
		}
	}

	[XmlIgnore]
	public bool IsSubmittedSpecified
	{
		get
		{
			return isSubmittedFieldSpecified;
		}
		set
		{
			isSubmittedFieldSpecified = value;
		}
	}

	public bool IsDraft
	{
		get
		{
			return isDraftField;
		}
		set
		{
			isDraftField = value;
		}
	}

	[XmlIgnore]
	public bool IsDraftSpecified
	{
		get
		{
			return isDraftFieldSpecified;
		}
		set
		{
			isDraftFieldSpecified = value;
		}
	}

	public bool IsFromMe
	{
		get
		{
			return isFromMeField;
		}
		set
		{
			isFromMeField = value;
		}
	}

	[XmlIgnore]
	public bool IsFromMeSpecified
	{
		get
		{
			return isFromMeFieldSpecified;
		}
		set
		{
			isFromMeFieldSpecified = value;
		}
	}

	public bool IsResend
	{
		get
		{
			return isResendField;
		}
		set
		{
			isResendField = value;
		}
	}

	[XmlIgnore]
	public bool IsResendSpecified
	{
		get
		{
			return isResendFieldSpecified;
		}
		set
		{
			isResendFieldSpecified = value;
		}
	}

	public bool IsUnmodified
	{
		get
		{
			return isUnmodifiedField;
		}
		set
		{
			isUnmodifiedField = value;
		}
	}

	[XmlIgnore]
	public bool IsUnmodifiedSpecified
	{
		get
		{
			return isUnmodifiedFieldSpecified;
		}
		set
		{
			isUnmodifiedFieldSpecified = value;
		}
	}

	[XmlArrayItem("InternetMessageHeader", IsNullable = false)]
	public InternetHeaderType[] InternetMessageHeaders
	{
		get
		{
			return internetMessageHeadersField;
		}
		set
		{
			internetMessageHeadersField = value;
		}
	}

	public DateTime DateTimeSent
	{
		get
		{
			return dateTimeSentField;
		}
		set
		{
			dateTimeSentField = value;
		}
	}

	[XmlIgnore]
	public bool DateTimeSentSpecified
	{
		get
		{
			return dateTimeSentFieldSpecified;
		}
		set
		{
			dateTimeSentFieldSpecified = value;
		}
	}

	public DateTime DateTimeCreated
	{
		get
		{
			return dateTimeCreatedField;
		}
		set
		{
			dateTimeCreatedField = value;
		}
	}

	[XmlIgnore]
	public bool DateTimeCreatedSpecified
	{
		get
		{
			return dateTimeCreatedFieldSpecified;
		}
		set
		{
			dateTimeCreatedFieldSpecified = value;
		}
	}

	[XmlArrayItem("AcceptItem", typeof(AcceptItemType), IsNullable = false)]
	[XmlArrayItem("AcceptSharingInvitation", typeof(AcceptSharingInvitationType), IsNullable = false)]
	[XmlArrayItem("CancelCalendarItem", typeof(CancelCalendarItemType), IsNullable = false)]
	[XmlArrayItem("DeclineItem", typeof(DeclineItemType), IsNullable = false)]
	[XmlArrayItem("ForwardItem", typeof(ForwardItemType), IsNullable = false)]
	[XmlArrayItem("PostReplyItem", typeof(PostReplyItemType), IsNullable = false)]
	[XmlArrayItem("RemoveItem", typeof(RemoveItemType), IsNullable = false)]
	[XmlArrayItem("ReplyAllToItem", typeof(ReplyAllToItemType), IsNullable = false)]
	[XmlArrayItem("ReplyToItem", typeof(ReplyToItemType), IsNullable = false)]
	[XmlArrayItem("SuppressReadReceipt", typeof(SuppressReadReceiptType), IsNullable = false)]
	[XmlArrayItem("TentativelyAcceptItem", typeof(TentativelyAcceptItemType), IsNullable = false)]
	public ResponseObjectType[] ResponseObjects
	{
		get
		{
			return responseObjectsField;
		}
		set
		{
			responseObjectsField = value;
		}
	}

	public DateTime ReminderDueBy
	{
		get
		{
			return reminderDueByField;
		}
		set
		{
			reminderDueByField = value;
		}
	}

	[XmlIgnore]
	public bool ReminderDueBySpecified
	{
		get
		{
			return reminderDueByFieldSpecified;
		}
		set
		{
			reminderDueByFieldSpecified = value;
		}
	}

	public bool ReminderIsSet
	{
		get
		{
			return reminderIsSetField;
		}
		set
		{
			reminderIsSetField = value;
		}
	}

	[XmlIgnore]
	public bool ReminderIsSetSpecified
	{
		get
		{
			return reminderIsSetFieldSpecified;
		}
		set
		{
			reminderIsSetFieldSpecified = value;
		}
	}

	public string ReminderMinutesBeforeStart
	{
		get
		{
			return reminderMinutesBeforeStartField;
		}
		set
		{
			reminderMinutesBeforeStartField = value;
		}
	}

	public string DisplayCc
	{
		get
		{
			return displayCcField;
		}
		set
		{
			displayCcField = value;
		}
	}

	public string DisplayTo
	{
		get
		{
			return displayToField;
		}
		set
		{
			displayToField = value;
		}
	}

	public bool HasAttachments
	{
		get
		{
			return hasAttachmentsField;
		}
		set
		{
			hasAttachmentsField = value;
		}
	}

	[XmlIgnore]
	public bool HasAttachmentsSpecified
	{
		get
		{
			return hasAttachmentsFieldSpecified;
		}
		set
		{
			hasAttachmentsFieldSpecified = value;
		}
	}

	[XmlElement("ExtendedProperty")]
	public ExtendedPropertyType[] ExtendedProperty
	{
		get
		{
			return extendedPropertyField;
		}
		set
		{
			extendedPropertyField = value;
		}
	}

	[XmlElement(DataType = "language")]
	public string Culture
	{
		get
		{
			return cultureField;
		}
		set
		{
			cultureField = value;
		}
	}

	public EffectiveRightsType EffectiveRights
	{
		get
		{
			return effectiveRightsField;
		}
		set
		{
			effectiveRightsField = value;
		}
	}

	public string LastModifiedName
	{
		get
		{
			return lastModifiedNameField;
		}
		set
		{
			lastModifiedNameField = value;
		}
	}

	public DateTime LastModifiedTime
	{
		get
		{
			return lastModifiedTimeField;
		}
		set
		{
			lastModifiedTimeField = value;
		}
	}

	[XmlIgnore]
	public bool LastModifiedTimeSpecified
	{
		get
		{
			return lastModifiedTimeFieldSpecified;
		}
		set
		{
			lastModifiedTimeFieldSpecified = value;
		}
	}

	public bool IsAssociated
	{
		get
		{
			return isAssociatedField;
		}
		set
		{
			isAssociatedField = value;
		}
	}

	[XmlIgnore]
	public bool IsAssociatedSpecified
	{
		get
		{
			return isAssociatedFieldSpecified;
		}
		set
		{
			isAssociatedFieldSpecified = value;
		}
	}

	public string WebClientReadFormQueryString
	{
		get
		{
			return webClientReadFormQueryStringField;
		}
		set
		{
			webClientReadFormQueryStringField = value;
		}
	}

	public string WebClientEditFormQueryString
	{
		get
		{
			return webClientEditFormQueryStringField;
		}
		set
		{
			webClientEditFormQueryStringField = value;
		}
	}

	public ItemIdType ConversationId
	{
		get
		{
			return conversationIdField;
		}
		set
		{
			conversationIdField = value;
		}
	}

	public BodyType UniqueBody
	{
		get
		{
			return uniqueBodyField;
		}
		set
		{
			uniqueBodyField = value;
		}
	}
}
