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

	[XmlElement(Order = 0)]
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

	[XmlElement(Order = 1)]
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

	[XmlElement(Order = 2)]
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

	[XmlElement(Order = 3)]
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

	[XmlElement(Order = 4)]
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

	[XmlElement(Order = 5)]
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

	[XmlElement(Order = 6)]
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

	[XmlArray(Order = 7)]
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

	[XmlElement(Order = 8)]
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

	[XmlElement(Order = 9)]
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

	[XmlArray(Order = 10)]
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

	[XmlElement(Order = 11)]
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

	[XmlElement(Order = 12)]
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

	[XmlElement(Order = 13)]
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

	[XmlElement(Order = 14)]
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

	[XmlElement(Order = 15)]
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

	[XmlElement(Order = 16)]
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

	[XmlElement(Order = 17)]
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

	[XmlArray(Order = 18)]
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

	[XmlElement(Order = 19)]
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

	[XmlElement(Order = 20)]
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

	[XmlArray(Order = 21)]
	[XmlArrayItem("AcceptItem", typeof(AcceptItemType), IsNullable = false)]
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

	[XmlElement(Order = 22)]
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

	[XmlElement(Order = 23)]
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

	[XmlElement(Order = 24)]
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

	[XmlElement(Order = 25)]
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

	[XmlElement(Order = 26)]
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

	[XmlElement(Order = 27)]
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

	[XmlElement("ExtendedProperty", Order = 28)]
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

	[XmlElement(DataType = "language", Order = 29)]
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

	[XmlElement(Order = 30)]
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

	[XmlElement(Order = 31)]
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

	[XmlElement(Order = 32)]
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
}
