using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.ApplicationPages.Calendar.Exchange
{
	// Token: 0x02000F07 RID: 3847
	[GeneratedCode("svcutil", "3.0.4506.648")]
	[DesignerCategory("code")]
	[DebuggerStepThrough]
	[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/messages")]
	[Serializable]
	public class CreateItemType : BaseRequestType
	{
		// Token: 0x17003082 RID: 12418
		// (get) Token: 0x06009E7E RID: 40574 RVA: 0x0040C837 File Offset: 0x0040AA37
		// (set) Token: 0x06009E7F RID: 40575 RVA: 0x0040C83F File Offset: 0x0040AA3F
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

		// Token: 0x17003083 RID: 12419
		// (get) Token: 0x06009E80 RID: 40576 RVA: 0x0040C848 File Offset: 0x0040AA48
		// (set) Token: 0x06009E81 RID: 40577 RVA: 0x0040C850 File Offset: 0x0040AA50
		[XmlElement(Order = 1)]
		public NonEmptyArrayOfAllItemsType Items
		{
			get
			{
				return this.itemsField;
			}
			set
			{
				this.itemsField = value;
			}
		}

		// Token: 0x17003084 RID: 12420
		// (get) Token: 0x06009E82 RID: 40578 RVA: 0x0040C859 File Offset: 0x0040AA59
		// (set) Token: 0x06009E83 RID: 40579 RVA: 0x0040C861 File Offset: 0x0040AA61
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

		// Token: 0x17003085 RID: 12421
		// (get) Token: 0x06009E84 RID: 40580 RVA: 0x0040C86A File Offset: 0x0040AA6A
		// (set) Token: 0x06009E85 RID: 40581 RVA: 0x0040C872 File Offset: 0x0040AA72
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

		// Token: 0x17003086 RID: 12422
		// (get) Token: 0x06009E86 RID: 40582 RVA: 0x0040C87B File Offset: 0x0040AA7B
		// (set) Token: 0x06009E87 RID: 40583 RVA: 0x0040C883 File Offset: 0x0040AA83
		[XmlAttribute]
		public CalendarItemCreateOrDeleteOperationType SendMeetingInvitations
		{
			get
			{
				return this.sendMeetingInvitationsField;
			}
			set
			{
				this.sendMeetingInvitationsField = value;
			}
		}

		// Token: 0x17003087 RID: 12423
		// (get) Token: 0x06009E88 RID: 40584 RVA: 0x0040C88C File Offset: 0x0040AA8C
		// (set) Token: 0x06009E89 RID: 40585 RVA: 0x0040C894 File Offset: 0x0040AA94
		[XmlIgnore]
		public bool SendMeetingInvitationsSpecified
		{
			get
			{
				return this.sendMeetingInvitationsFieldSpecified;
			}
			set
			{
				this.sendMeetingInvitationsFieldSpecified = value;
			}
		}

		// Token: 0x04005AAE RID: 23214
		private TargetFolderIdType savedItemFolderIdField;

		// Token: 0x04005AAF RID: 23215
		private NonEmptyArrayOfAllItemsType itemsField;

		// Token: 0x04005AB0 RID: 23216
		private MessageDispositionType messageDispositionField;

		// Token: 0x04005AB1 RID: 23217
		private bool messageDispositionFieldSpecified;

		// Token: 0x04005AB2 RID: 23218
		private CalendarItemCreateOrDeleteOperationType sendMeetingInvitationsField;

		// Token: 0x04005AB3 RID: 23219
		private bool sendMeetingInvitationsFieldSpecified;
	}
}
