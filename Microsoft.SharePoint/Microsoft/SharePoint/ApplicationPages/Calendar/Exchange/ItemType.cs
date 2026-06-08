using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.ApplicationPages.Calendar.Exchange
{
	// Token: 0x02000DC7 RID: 3527
	[XmlInclude(typeof(PostItemType))]
	[XmlInclude(typeof(CancelCalendarItemType))]
	[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
	[XmlInclude(typeof(TaskType))]
	[XmlInclude(typeof(DistributionListType))]
	[XmlInclude(typeof(ContactItemType))]
	[XmlInclude(typeof(CalendarItemType))]
	[XmlInclude(typeof(MessageType))]
	[XmlInclude(typeof(MeetingMessageType))]
	[XmlInclude(typeof(MeetingCancellationMessageType))]
	[XmlInclude(typeof(MeetingResponseMessageType))]
	[XmlInclude(typeof(MeetingRequestMessageType))]
	[XmlInclude(typeof(ResponseObjectCoreType))]
	[XmlInclude(typeof(ResponseObjectType))]
	[XmlInclude(typeof(PostReplyItemBaseType))]
	[XmlInclude(typeof(PostReplyItemType))]
	[XmlInclude(typeof(RemoveItemType))]
	[XmlInclude(typeof(ReferenceItemResponseType))]
	[XmlInclude(typeof(SuppressReadReceiptType))]
	[XmlInclude(typeof(SmartResponseBaseType))]
	[XmlInclude(typeof(SmartResponseType))]
	[XmlInclude(typeof(ForwardItemType))]
	[XmlInclude(typeof(ReplyAllToItemType))]
	[XmlInclude(typeof(ReplyToItemType))]
	[XmlInclude(typeof(WellKnownResponseObjectType))]
	[XmlInclude(typeof(DeclineItemType))]
	[XmlInclude(typeof(TentativelyAcceptItemType))]
	[XmlInclude(typeof(AcceptItemType))]
	[GeneratedCode("svcutil", "3.0.4506.648")]
	[DebuggerStepThrough]
	[DesignerCategory("code")]
	[Serializable]
	public class ItemType
	{
		// Token: 0x17002D63 RID: 11619
		// (get) Token: 0x0600973A RID: 38714 RVA: 0x00408AF1 File Offset: 0x00406CF1
		// (set) Token: 0x0600973B RID: 38715 RVA: 0x00408AF9 File Offset: 0x00406CF9
		[XmlElement(Order = 0)]
		public MimeContentType MimeContent
		{
			get
			{
				return this.mimeContentField;
			}
			set
			{
				this.mimeContentField = value;
			}
		}

		// Token: 0x17002D64 RID: 11620
		// (get) Token: 0x0600973C RID: 38716 RVA: 0x00408B02 File Offset: 0x00406D02
		// (set) Token: 0x0600973D RID: 38717 RVA: 0x00408B0A File Offset: 0x00406D0A
		[XmlElement(Order = 1)]
		public ItemIdType ItemId
		{
			get
			{
				return this.itemIdField;
			}
			set
			{
				this.itemIdField = value;
			}
		}

		// Token: 0x17002D65 RID: 11621
		// (get) Token: 0x0600973E RID: 38718 RVA: 0x00408B13 File Offset: 0x00406D13
		// (set) Token: 0x0600973F RID: 38719 RVA: 0x00408B1B File Offset: 0x00406D1B
		[XmlElement(Order = 2)]
		public FolderIdType ParentFolderId
		{
			get
			{
				return this.parentFolderIdField;
			}
			set
			{
				this.parentFolderIdField = value;
			}
		}

		// Token: 0x17002D66 RID: 11622
		// (get) Token: 0x06009740 RID: 38720 RVA: 0x00408B24 File Offset: 0x00406D24
		// (set) Token: 0x06009741 RID: 38721 RVA: 0x00408B2C File Offset: 0x00406D2C
		[XmlElement(Order = 3)]
		public string ItemClass
		{
			get
			{
				return this.itemClassField;
			}
			set
			{
				this.itemClassField = value;
			}
		}

		// Token: 0x17002D67 RID: 11623
		// (get) Token: 0x06009742 RID: 38722 RVA: 0x00408B35 File Offset: 0x00406D35
		// (set) Token: 0x06009743 RID: 38723 RVA: 0x00408B3D File Offset: 0x00406D3D
		[XmlElement(Order = 4)]
		public string Subject
		{
			get
			{
				return this.subjectField;
			}
			set
			{
				this.subjectField = value;
			}
		}

		// Token: 0x17002D68 RID: 11624
		// (get) Token: 0x06009744 RID: 38724 RVA: 0x00408B46 File Offset: 0x00406D46
		// (set) Token: 0x06009745 RID: 38725 RVA: 0x00408B4E File Offset: 0x00406D4E
		[XmlElement(Order = 5)]
		public SensitivityChoicesType Sensitivity
		{
			get
			{
				return this.sensitivityField;
			}
			set
			{
				this.sensitivityField = value;
			}
		}

		// Token: 0x17002D69 RID: 11625
		// (get) Token: 0x06009746 RID: 38726 RVA: 0x00408B57 File Offset: 0x00406D57
		// (set) Token: 0x06009747 RID: 38727 RVA: 0x00408B5F File Offset: 0x00406D5F
		[XmlIgnore]
		public bool SensitivitySpecified
		{
			get
			{
				return this.sensitivityFieldSpecified;
			}
			set
			{
				this.sensitivityFieldSpecified = value;
			}
		}

		// Token: 0x17002D6A RID: 11626
		// (get) Token: 0x06009748 RID: 38728 RVA: 0x00408B68 File Offset: 0x00406D68
		// (set) Token: 0x06009749 RID: 38729 RVA: 0x00408B70 File Offset: 0x00406D70
		[XmlElement(Order = 6)]
		public BodyType Body
		{
			get
			{
				return this.bodyField;
			}
			set
			{
				this.bodyField = value;
			}
		}

		// Token: 0x17002D6B RID: 11627
		// (get) Token: 0x0600974A RID: 38730 RVA: 0x00408B79 File Offset: 0x00406D79
		// (set) Token: 0x0600974B RID: 38731 RVA: 0x00408B81 File Offset: 0x00406D81
		[XmlArrayItem("FileAttachment", typeof(FileAttachmentType), IsNullable = false)]
		[XmlArray(Order = 7)]
		[XmlArrayItem("ItemAttachment", typeof(ItemAttachmentType), IsNullable = false)]
		public AttachmentType[] Attachments
		{
			get
			{
				return this.attachmentsField;
			}
			set
			{
				this.attachmentsField = value;
			}
		}

		// Token: 0x17002D6C RID: 11628
		// (get) Token: 0x0600974C RID: 38732 RVA: 0x00408B8A File Offset: 0x00406D8A
		// (set) Token: 0x0600974D RID: 38733 RVA: 0x00408B92 File Offset: 0x00406D92
		[XmlElement(Order = 8)]
		public DateTime DateTimeReceived
		{
			get
			{
				return this.dateTimeReceivedField;
			}
			set
			{
				this.dateTimeReceivedField = value;
			}
		}

		// Token: 0x17002D6D RID: 11629
		// (get) Token: 0x0600974E RID: 38734 RVA: 0x00408B9B File Offset: 0x00406D9B
		// (set) Token: 0x0600974F RID: 38735 RVA: 0x00408BA3 File Offset: 0x00406DA3
		[XmlIgnore]
		public bool DateTimeReceivedSpecified
		{
			get
			{
				return this.dateTimeReceivedFieldSpecified;
			}
			set
			{
				this.dateTimeReceivedFieldSpecified = value;
			}
		}

		// Token: 0x17002D6E RID: 11630
		// (get) Token: 0x06009750 RID: 38736 RVA: 0x00408BAC File Offset: 0x00406DAC
		// (set) Token: 0x06009751 RID: 38737 RVA: 0x00408BB4 File Offset: 0x00406DB4
		[XmlElement(Order = 9)]
		public int Size
		{
			get
			{
				return this.sizeField;
			}
			set
			{
				this.sizeField = value;
			}
		}

		// Token: 0x17002D6F RID: 11631
		// (get) Token: 0x06009752 RID: 38738 RVA: 0x00408BBD File Offset: 0x00406DBD
		// (set) Token: 0x06009753 RID: 38739 RVA: 0x00408BC5 File Offset: 0x00406DC5
		[XmlIgnore]
		public bool SizeSpecified
		{
			get
			{
				return this.sizeFieldSpecified;
			}
			set
			{
				this.sizeFieldSpecified = value;
			}
		}

		// Token: 0x17002D70 RID: 11632
		// (get) Token: 0x06009754 RID: 38740 RVA: 0x00408BCE File Offset: 0x00406DCE
		// (set) Token: 0x06009755 RID: 38741 RVA: 0x00408BD6 File Offset: 0x00406DD6
		[XmlArrayItem("String", IsNullable = false)]
		[XmlArray(Order = 10)]
		public string[] Categories
		{
			get
			{
				return this.categoriesField;
			}
			set
			{
				this.categoriesField = value;
			}
		}

		// Token: 0x17002D71 RID: 11633
		// (get) Token: 0x06009756 RID: 38742 RVA: 0x00408BDF File Offset: 0x00406DDF
		// (set) Token: 0x06009757 RID: 38743 RVA: 0x00408BE7 File Offset: 0x00406DE7
		[XmlElement(Order = 11)]
		public ImportanceChoicesType Importance
		{
			get
			{
				return this.importanceField;
			}
			set
			{
				this.importanceField = value;
			}
		}

		// Token: 0x17002D72 RID: 11634
		// (get) Token: 0x06009758 RID: 38744 RVA: 0x00408BF0 File Offset: 0x00406DF0
		// (set) Token: 0x06009759 RID: 38745 RVA: 0x00408BF8 File Offset: 0x00406DF8
		[XmlIgnore]
		public bool ImportanceSpecified
		{
			get
			{
				return this.importanceFieldSpecified;
			}
			set
			{
				this.importanceFieldSpecified = value;
			}
		}

		// Token: 0x17002D73 RID: 11635
		// (get) Token: 0x0600975A RID: 38746 RVA: 0x00408C01 File Offset: 0x00406E01
		// (set) Token: 0x0600975B RID: 38747 RVA: 0x00408C09 File Offset: 0x00406E09
		[XmlElement(Order = 12)]
		public string InReplyTo
		{
			get
			{
				return this.inReplyToField;
			}
			set
			{
				this.inReplyToField = value;
			}
		}

		// Token: 0x17002D74 RID: 11636
		// (get) Token: 0x0600975C RID: 38748 RVA: 0x00408C12 File Offset: 0x00406E12
		// (set) Token: 0x0600975D RID: 38749 RVA: 0x00408C1A File Offset: 0x00406E1A
		[XmlElement(Order = 13)]
		public bool IsSubmitted
		{
			get
			{
				return this.isSubmittedField;
			}
			set
			{
				this.isSubmittedField = value;
			}
		}

		// Token: 0x17002D75 RID: 11637
		// (get) Token: 0x0600975E RID: 38750 RVA: 0x00408C23 File Offset: 0x00406E23
		// (set) Token: 0x0600975F RID: 38751 RVA: 0x00408C2B File Offset: 0x00406E2B
		[XmlIgnore]
		public bool IsSubmittedSpecified
		{
			get
			{
				return this.isSubmittedFieldSpecified;
			}
			set
			{
				this.isSubmittedFieldSpecified = value;
			}
		}

		// Token: 0x17002D76 RID: 11638
		// (get) Token: 0x06009760 RID: 38752 RVA: 0x00408C34 File Offset: 0x00406E34
		// (set) Token: 0x06009761 RID: 38753 RVA: 0x00408C3C File Offset: 0x00406E3C
		[XmlElement(Order = 14)]
		public bool IsDraft
		{
			get
			{
				return this.isDraftField;
			}
			set
			{
				this.isDraftField = value;
			}
		}

		// Token: 0x17002D77 RID: 11639
		// (get) Token: 0x06009762 RID: 38754 RVA: 0x00408C45 File Offset: 0x00406E45
		// (set) Token: 0x06009763 RID: 38755 RVA: 0x00408C4D File Offset: 0x00406E4D
		[XmlIgnore]
		public bool IsDraftSpecified
		{
			get
			{
				return this.isDraftFieldSpecified;
			}
			set
			{
				this.isDraftFieldSpecified = value;
			}
		}

		// Token: 0x17002D78 RID: 11640
		// (get) Token: 0x06009764 RID: 38756 RVA: 0x00408C56 File Offset: 0x00406E56
		// (set) Token: 0x06009765 RID: 38757 RVA: 0x00408C5E File Offset: 0x00406E5E
		[XmlElement(Order = 15)]
		public bool IsFromMe
		{
			get
			{
				return this.isFromMeField;
			}
			set
			{
				this.isFromMeField = value;
			}
		}

		// Token: 0x17002D79 RID: 11641
		// (get) Token: 0x06009766 RID: 38758 RVA: 0x00408C67 File Offset: 0x00406E67
		// (set) Token: 0x06009767 RID: 38759 RVA: 0x00408C6F File Offset: 0x00406E6F
		[XmlIgnore]
		public bool IsFromMeSpecified
		{
			get
			{
				return this.isFromMeFieldSpecified;
			}
			set
			{
				this.isFromMeFieldSpecified = value;
			}
		}

		// Token: 0x17002D7A RID: 11642
		// (get) Token: 0x06009768 RID: 38760 RVA: 0x00408C78 File Offset: 0x00406E78
		// (set) Token: 0x06009769 RID: 38761 RVA: 0x00408C80 File Offset: 0x00406E80
		[XmlElement(Order = 16)]
		public bool IsResend
		{
			get
			{
				return this.isResendField;
			}
			set
			{
				this.isResendField = value;
			}
		}

		// Token: 0x17002D7B RID: 11643
		// (get) Token: 0x0600976A RID: 38762 RVA: 0x00408C89 File Offset: 0x00406E89
		// (set) Token: 0x0600976B RID: 38763 RVA: 0x00408C91 File Offset: 0x00406E91
		[XmlIgnore]
		public bool IsResendSpecified
		{
			get
			{
				return this.isResendFieldSpecified;
			}
			set
			{
				this.isResendFieldSpecified = value;
			}
		}

		// Token: 0x17002D7C RID: 11644
		// (get) Token: 0x0600976C RID: 38764 RVA: 0x00408C9A File Offset: 0x00406E9A
		// (set) Token: 0x0600976D RID: 38765 RVA: 0x00408CA2 File Offset: 0x00406EA2
		[XmlElement(Order = 17)]
		public bool IsUnmodified
		{
			get
			{
				return this.isUnmodifiedField;
			}
			set
			{
				this.isUnmodifiedField = value;
			}
		}

		// Token: 0x17002D7D RID: 11645
		// (get) Token: 0x0600976E RID: 38766 RVA: 0x00408CAB File Offset: 0x00406EAB
		// (set) Token: 0x0600976F RID: 38767 RVA: 0x00408CB3 File Offset: 0x00406EB3
		[XmlIgnore]
		public bool IsUnmodifiedSpecified
		{
			get
			{
				return this.isUnmodifiedFieldSpecified;
			}
			set
			{
				this.isUnmodifiedFieldSpecified = value;
			}
		}

		// Token: 0x17002D7E RID: 11646
		// (get) Token: 0x06009770 RID: 38768 RVA: 0x00408CBC File Offset: 0x00406EBC
		// (set) Token: 0x06009771 RID: 38769 RVA: 0x00408CC4 File Offset: 0x00406EC4
		[XmlArrayItem("InternetMessageHeader", IsNullable = false)]
		[XmlArray(Order = 18)]
		public InternetHeaderType[] InternetMessageHeaders
		{
			get
			{
				return this.internetMessageHeadersField;
			}
			set
			{
				this.internetMessageHeadersField = value;
			}
		}

		// Token: 0x17002D7F RID: 11647
		// (get) Token: 0x06009772 RID: 38770 RVA: 0x00408CCD File Offset: 0x00406ECD
		// (set) Token: 0x06009773 RID: 38771 RVA: 0x00408CD5 File Offset: 0x00406ED5
		[XmlElement(Order = 19)]
		public DateTime DateTimeSent
		{
			get
			{
				return this.dateTimeSentField;
			}
			set
			{
				this.dateTimeSentField = value;
			}
		}

		// Token: 0x17002D80 RID: 11648
		// (get) Token: 0x06009774 RID: 38772 RVA: 0x00408CDE File Offset: 0x00406EDE
		// (set) Token: 0x06009775 RID: 38773 RVA: 0x00408CE6 File Offset: 0x00406EE6
		[XmlIgnore]
		public bool DateTimeSentSpecified
		{
			get
			{
				return this.dateTimeSentFieldSpecified;
			}
			set
			{
				this.dateTimeSentFieldSpecified = value;
			}
		}

		// Token: 0x17002D81 RID: 11649
		// (get) Token: 0x06009776 RID: 38774 RVA: 0x00408CEF File Offset: 0x00406EEF
		// (set) Token: 0x06009777 RID: 38775 RVA: 0x00408CF7 File Offset: 0x00406EF7
		[XmlElement(Order = 20)]
		public DateTime DateTimeCreated
		{
			get
			{
				return this.dateTimeCreatedField;
			}
			set
			{
				this.dateTimeCreatedField = value;
			}
		}

		// Token: 0x17002D82 RID: 11650
		// (get) Token: 0x06009778 RID: 38776 RVA: 0x00408D00 File Offset: 0x00406F00
		// (set) Token: 0x06009779 RID: 38777 RVA: 0x00408D08 File Offset: 0x00406F08
		[XmlIgnore]
		public bool DateTimeCreatedSpecified
		{
			get
			{
				return this.dateTimeCreatedFieldSpecified;
			}
			set
			{
				this.dateTimeCreatedFieldSpecified = value;
			}
		}

		// Token: 0x17002D83 RID: 11651
		// (get) Token: 0x0600977A RID: 38778 RVA: 0x00408D11 File Offset: 0x00406F11
		// (set) Token: 0x0600977B RID: 38779 RVA: 0x00408D19 File Offset: 0x00406F19
		[XmlArrayItem("ForwardItem", typeof(ForwardItemType), IsNullable = false)]
		[XmlArrayItem("CancelCalendarItem", typeof(CancelCalendarItemType), IsNullable = false)]
		[XmlArrayItem("DeclineItem", typeof(DeclineItemType), IsNullable = false)]
		[XmlArray(Order = 21)]
		[XmlArrayItem("PostReplyItem", typeof(PostReplyItemType), IsNullable = false)]
		[XmlArrayItem("RemoveItem", typeof(RemoveItemType), IsNullable = false)]
		[XmlArrayItem("ReplyAllToItem", typeof(ReplyAllToItemType), IsNullable = false)]
		[XmlArrayItem("ReplyToItem", typeof(ReplyToItemType), IsNullable = false)]
		[XmlArrayItem("SuppressReadReceipt", typeof(SuppressReadReceiptType), IsNullable = false)]
		[XmlArrayItem("TentativelyAcceptItem", typeof(TentativelyAcceptItemType), IsNullable = false)]
		[XmlArrayItem("AcceptItem", typeof(AcceptItemType), IsNullable = false)]
		public ResponseObjectType[] ResponseObjects
		{
			get
			{
				return this.responseObjectsField;
			}
			set
			{
				this.responseObjectsField = value;
			}
		}

		// Token: 0x17002D84 RID: 11652
		// (get) Token: 0x0600977C RID: 38780 RVA: 0x00408D22 File Offset: 0x00406F22
		// (set) Token: 0x0600977D RID: 38781 RVA: 0x00408D2A File Offset: 0x00406F2A
		[XmlElement(Order = 22)]
		public DateTime ReminderDueBy
		{
			get
			{
				return this.reminderDueByField;
			}
			set
			{
				this.reminderDueByField = value;
			}
		}

		// Token: 0x17002D85 RID: 11653
		// (get) Token: 0x0600977E RID: 38782 RVA: 0x00408D33 File Offset: 0x00406F33
		// (set) Token: 0x0600977F RID: 38783 RVA: 0x00408D3B File Offset: 0x00406F3B
		[XmlIgnore]
		public bool ReminderDueBySpecified
		{
			get
			{
				return this.reminderDueByFieldSpecified;
			}
			set
			{
				this.reminderDueByFieldSpecified = value;
			}
		}

		// Token: 0x17002D86 RID: 11654
		// (get) Token: 0x06009780 RID: 38784 RVA: 0x00408D44 File Offset: 0x00406F44
		// (set) Token: 0x06009781 RID: 38785 RVA: 0x00408D4C File Offset: 0x00406F4C
		[XmlElement(Order = 23)]
		public bool ReminderIsSet
		{
			get
			{
				return this.reminderIsSetField;
			}
			set
			{
				this.reminderIsSetField = value;
			}
		}

		// Token: 0x17002D87 RID: 11655
		// (get) Token: 0x06009782 RID: 38786 RVA: 0x00408D55 File Offset: 0x00406F55
		// (set) Token: 0x06009783 RID: 38787 RVA: 0x00408D5D File Offset: 0x00406F5D
		[XmlIgnore]
		public bool ReminderIsSetSpecified
		{
			get
			{
				return this.reminderIsSetFieldSpecified;
			}
			set
			{
				this.reminderIsSetFieldSpecified = value;
			}
		}

		// Token: 0x17002D88 RID: 11656
		// (get) Token: 0x06009784 RID: 38788 RVA: 0x00408D66 File Offset: 0x00406F66
		// (set) Token: 0x06009785 RID: 38789 RVA: 0x00408D6E File Offset: 0x00406F6E
		[XmlElement(Order = 24)]
		public string ReminderMinutesBeforeStart
		{
			get
			{
				return this.reminderMinutesBeforeStartField;
			}
			set
			{
				this.reminderMinutesBeforeStartField = value;
			}
		}

		// Token: 0x17002D89 RID: 11657
		// (get) Token: 0x06009786 RID: 38790 RVA: 0x00408D77 File Offset: 0x00406F77
		// (set) Token: 0x06009787 RID: 38791 RVA: 0x00408D7F File Offset: 0x00406F7F
		[XmlElement(Order = 25)]
		public string DisplayCc
		{
			get
			{
				return this.displayCcField;
			}
			set
			{
				this.displayCcField = value;
			}
		}

		// Token: 0x17002D8A RID: 11658
		// (get) Token: 0x06009788 RID: 38792 RVA: 0x00408D88 File Offset: 0x00406F88
		// (set) Token: 0x06009789 RID: 38793 RVA: 0x00408D90 File Offset: 0x00406F90
		[XmlElement(Order = 26)]
		public string DisplayTo
		{
			get
			{
				return this.displayToField;
			}
			set
			{
				this.displayToField = value;
			}
		}

		// Token: 0x17002D8B RID: 11659
		// (get) Token: 0x0600978A RID: 38794 RVA: 0x00408D99 File Offset: 0x00406F99
		// (set) Token: 0x0600978B RID: 38795 RVA: 0x00408DA1 File Offset: 0x00406FA1
		[XmlElement(Order = 27)]
		public bool HasAttachments
		{
			get
			{
				return this.hasAttachmentsField;
			}
			set
			{
				this.hasAttachmentsField = value;
			}
		}

		// Token: 0x17002D8C RID: 11660
		// (get) Token: 0x0600978C RID: 38796 RVA: 0x00408DAA File Offset: 0x00406FAA
		// (set) Token: 0x0600978D RID: 38797 RVA: 0x00408DB2 File Offset: 0x00406FB2
		[XmlIgnore]
		public bool HasAttachmentsSpecified
		{
			get
			{
				return this.hasAttachmentsFieldSpecified;
			}
			set
			{
				this.hasAttachmentsFieldSpecified = value;
			}
		}

		// Token: 0x17002D8D RID: 11661
		// (get) Token: 0x0600978E RID: 38798 RVA: 0x00408DBB File Offset: 0x00406FBB
		// (set) Token: 0x0600978F RID: 38799 RVA: 0x00408DC3 File Offset: 0x00406FC3
		[XmlElement("ExtendedProperty", Order = 28)]
		public ExtendedPropertyType[] ExtendedProperty
		{
			get
			{
				return this.extendedPropertyField;
			}
			set
			{
				this.extendedPropertyField = value;
			}
		}

		// Token: 0x17002D8E RID: 11662
		// (get) Token: 0x06009790 RID: 38800 RVA: 0x00408DCC File Offset: 0x00406FCC
		// (set) Token: 0x06009791 RID: 38801 RVA: 0x00408DD4 File Offset: 0x00406FD4
		[XmlElement(DataType = "language", Order = 29)]
		public string Culture
		{
			get
			{
				return this.cultureField;
			}
			set
			{
				this.cultureField = value;
			}
		}

		// Token: 0x17002D8F RID: 11663
		// (get) Token: 0x06009792 RID: 38802 RVA: 0x00408DDD File Offset: 0x00406FDD
		// (set) Token: 0x06009793 RID: 38803 RVA: 0x00408DE5 File Offset: 0x00406FE5
		[XmlElement(Order = 30)]
		public EffectiveRightsType EffectiveRights
		{
			get
			{
				return this.effectiveRightsField;
			}
			set
			{
				this.effectiveRightsField = value;
			}
		}

		// Token: 0x17002D90 RID: 11664
		// (get) Token: 0x06009794 RID: 38804 RVA: 0x00408DEE File Offset: 0x00406FEE
		// (set) Token: 0x06009795 RID: 38805 RVA: 0x00408DF6 File Offset: 0x00406FF6
		[XmlElement(Order = 31)]
		public string LastModifiedName
		{
			get
			{
				return this.lastModifiedNameField;
			}
			set
			{
				this.lastModifiedNameField = value;
			}
		}

		// Token: 0x17002D91 RID: 11665
		// (get) Token: 0x06009796 RID: 38806 RVA: 0x00408DFF File Offset: 0x00406FFF
		// (set) Token: 0x06009797 RID: 38807 RVA: 0x00408E07 File Offset: 0x00407007
		[XmlElement(Order = 32)]
		public DateTime LastModifiedTime
		{
			get
			{
				return this.lastModifiedTimeField;
			}
			set
			{
				this.lastModifiedTimeField = value;
			}
		}

		// Token: 0x17002D92 RID: 11666
		// (get) Token: 0x06009798 RID: 38808 RVA: 0x00408E10 File Offset: 0x00407010
		// (set) Token: 0x06009799 RID: 38809 RVA: 0x00408E18 File Offset: 0x00407018
		[XmlIgnore]
		public bool LastModifiedTimeSpecified
		{
			get
			{
				return this.lastModifiedTimeFieldSpecified;
			}
			set
			{
				this.lastModifiedTimeFieldSpecified = value;
			}
		}

		// Token: 0x0400555B RID: 21851
		private MimeContentType mimeContentField;

		// Token: 0x0400555C RID: 21852
		private ItemIdType itemIdField;

		// Token: 0x0400555D RID: 21853
		private FolderIdType parentFolderIdField;

		// Token: 0x0400555E RID: 21854
		private string itemClassField;

		// Token: 0x0400555F RID: 21855
		private string subjectField;

		// Token: 0x04005560 RID: 21856
		private SensitivityChoicesType sensitivityField;

		// Token: 0x04005561 RID: 21857
		private bool sensitivityFieldSpecified;

		// Token: 0x04005562 RID: 21858
		private BodyType bodyField;

		// Token: 0x04005563 RID: 21859
		private AttachmentType[] attachmentsField;

		// Token: 0x04005564 RID: 21860
		private DateTime dateTimeReceivedField;

		// Token: 0x04005565 RID: 21861
		private bool dateTimeReceivedFieldSpecified;

		// Token: 0x04005566 RID: 21862
		private int sizeField;

		// Token: 0x04005567 RID: 21863
		private bool sizeFieldSpecified;

		// Token: 0x04005568 RID: 21864
		private string[] categoriesField;

		// Token: 0x04005569 RID: 21865
		private ImportanceChoicesType importanceField;

		// Token: 0x0400556A RID: 21866
		private bool importanceFieldSpecified;

		// Token: 0x0400556B RID: 21867
		private string inReplyToField;

		// Token: 0x0400556C RID: 21868
		private bool isSubmittedField;

		// Token: 0x0400556D RID: 21869
		private bool isSubmittedFieldSpecified;

		// Token: 0x0400556E RID: 21870
		private bool isDraftField;

		// Token: 0x0400556F RID: 21871
		private bool isDraftFieldSpecified;

		// Token: 0x04005570 RID: 21872
		private bool isFromMeField;

		// Token: 0x04005571 RID: 21873
		private bool isFromMeFieldSpecified;

		// Token: 0x04005572 RID: 21874
		private bool isResendField;

		// Token: 0x04005573 RID: 21875
		private bool isResendFieldSpecified;

		// Token: 0x04005574 RID: 21876
		private bool isUnmodifiedField;

		// Token: 0x04005575 RID: 21877
		private bool isUnmodifiedFieldSpecified;

		// Token: 0x04005576 RID: 21878
		private InternetHeaderType[] internetMessageHeadersField;

		// Token: 0x04005577 RID: 21879
		private DateTime dateTimeSentField;

		// Token: 0x04005578 RID: 21880
		private bool dateTimeSentFieldSpecified;

		// Token: 0x04005579 RID: 21881
		private DateTime dateTimeCreatedField;

		// Token: 0x0400557A RID: 21882
		private bool dateTimeCreatedFieldSpecified;

		// Token: 0x0400557B RID: 21883
		private ResponseObjectType[] responseObjectsField;

		// Token: 0x0400557C RID: 21884
		private DateTime reminderDueByField;

		// Token: 0x0400557D RID: 21885
		private bool reminderDueByFieldSpecified;

		// Token: 0x0400557E RID: 21886
		private bool reminderIsSetField;

		// Token: 0x0400557F RID: 21887
		private bool reminderIsSetFieldSpecified;

		// Token: 0x04005580 RID: 21888
		private string reminderMinutesBeforeStartField;

		// Token: 0x04005581 RID: 21889
		private string displayCcField;

		// Token: 0x04005582 RID: 21890
		private string displayToField;

		// Token: 0x04005583 RID: 21891
		private bool hasAttachmentsField;

		// Token: 0x04005584 RID: 21892
		private bool hasAttachmentsFieldSpecified;

		// Token: 0x04005585 RID: 21893
		private ExtendedPropertyType[] extendedPropertyField;

		// Token: 0x04005586 RID: 21894
		private string cultureField;

		// Token: 0x04005587 RID: 21895
		private EffectiveRightsType effectiveRightsField;

		// Token: 0x04005588 RID: 21896
		private string lastModifiedNameField;

		// Token: 0x04005589 RID: 21897
		private DateTime lastModifiedTimeField;

		// Token: 0x0400558A RID: 21898
		private bool lastModifiedTimeFieldSpecified;
	}
}
