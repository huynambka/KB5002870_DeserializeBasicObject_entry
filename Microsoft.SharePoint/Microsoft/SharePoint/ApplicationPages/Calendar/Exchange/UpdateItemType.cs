using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.ApplicationPages.Calendar.Exchange
{
	// Token: 0x02000F03 RID: 3843
	[DesignerCategory("code")]
	[DebuggerStepThrough]
	[GeneratedCode("svcutil", "3.0.4506.648")]
	[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/messages")]
	[Serializable]
	public class UpdateItemType : BaseRequestType
	{
		// Token: 0x1700307B RID: 12411
		// (get) Token: 0x06009E6F RID: 40559 RVA: 0x0040C7B8 File Offset: 0x0040A9B8
		// (set) Token: 0x06009E70 RID: 40560 RVA: 0x0040C7C0 File Offset: 0x0040A9C0
		[XmlElement(Order = 0)]
		public TargetFolderIdType SavedItemFolderId
		{
			get
			{
				return this.savedItemFolderIdField;
			}
			set
			{
				this.savedItemFolderIdField = value;
			}
		}

		// Token: 0x1700307C RID: 12412
		// (get) Token: 0x06009E71 RID: 40561 RVA: 0x0040C7C9 File Offset: 0x0040A9C9
		// (set) Token: 0x06009E72 RID: 40562 RVA: 0x0040C7D1 File Offset: 0x0040A9D1
		[XmlArray(Order = 1)]
		[XmlArrayItem("ItemChange", Namespace = "http://schemas.microsoft.com/exchange/services/2006/types", IsNullable = false)]
		public ItemChangeType[] ItemChanges
		{
			get
			{
				return this.itemChangesField;
			}
			set
			{
				this.itemChangesField = value;
			}
		}

		// Token: 0x1700307D RID: 12413
		// (get) Token: 0x06009E73 RID: 40563 RVA: 0x0040C7DA File Offset: 0x0040A9DA
		// (set) Token: 0x06009E74 RID: 40564 RVA: 0x0040C7E2 File Offset: 0x0040A9E2
		[XmlAttribute]
		public ConflictResolutionType ConflictResolution
		{
			get
			{
				return this.conflictResolutionField;
			}
			set
			{
				this.conflictResolutionField = value;
			}
		}

		// Token: 0x1700307E RID: 12414
		// (get) Token: 0x06009E75 RID: 40565 RVA: 0x0040C7EB File Offset: 0x0040A9EB
		// (set) Token: 0x06009E76 RID: 40566 RVA: 0x0040C7F3 File Offset: 0x0040A9F3
		[XmlAttribute]
		public MessageDispositionType MessageDisposition
		{
			get
			{
				return this.messageDispositionField;
			}
			set
			{
				this.messageDispositionField = value;
			}
		}

		// Token: 0x1700307F RID: 12415
		// (get) Token: 0x06009E77 RID: 40567 RVA: 0x0040C7FC File Offset: 0x0040A9FC
		// (set) Token: 0x06009E78 RID: 40568 RVA: 0x0040C804 File Offset: 0x0040AA04
		[XmlIgnore]
		public bool MessageDispositionSpecified
		{
			get
			{
				return this.messageDispositionFieldSpecified;
			}
			set
			{
				this.messageDispositionFieldSpecified = value;
			}
		}

		// Token: 0x17003080 RID: 12416
		// (get) Token: 0x06009E79 RID: 40569 RVA: 0x0040C80D File Offset: 0x0040AA0D
		// (set) Token: 0x06009E7A RID: 40570 RVA: 0x0040C815 File Offset: 0x0040AA15
		[XmlAttribute]
		public CalendarItemUpdateOperationType SendMeetingInvitationsOrCancellations
		{
			get
			{
				return this.sendMeetingInvitationsOrCancellationsField;
			}
			set
			{
				this.sendMeetingInvitationsOrCancellationsField = value;
			}
		}

		// Token: 0x17003081 RID: 12417
		// (get) Token: 0x06009E7B RID: 40571 RVA: 0x0040C81E File Offset: 0x0040AA1E
		// (set) Token: 0x06009E7C RID: 40572 RVA: 0x0040C826 File Offset: 0x0040AA26
		[XmlIgnore]
		public bool SendMeetingInvitationsOrCancellationsSpecified
		{
			get
			{
				return this.sendMeetingInvitationsOrCancellationsFieldSpecified;
			}
			set
			{
				this.sendMeetingInvitationsOrCancellationsFieldSpecified = value;
			}
		}

		// Token: 0x04005A99 RID: 23193
		private TargetFolderIdType savedItemFolderIdField;

		// Token: 0x04005A9A RID: 23194
		private ItemChangeType[] itemChangesField;

		// Token: 0x04005A9B RID: 23195
		private ConflictResolutionType conflictResolutionField;

		// Token: 0x04005A9C RID: 23196
		private MessageDispositionType messageDispositionField;

		// Token: 0x04005A9D RID: 23197
		private bool messageDispositionFieldSpecified;

		// Token: 0x04005A9E RID: 23198
		private CalendarItemUpdateOperationType sendMeetingInvitationsOrCancellationsField;

		// Token: 0x04005A9F RID: 23199
		private bool sendMeetingInvitationsOrCancellationsFieldSpecified;
	}
}
