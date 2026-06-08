using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.ApplicationPages.Calendar.Exchange
{
	// Token: 0x02000EFF RID: 3839
	[GeneratedCode("svcutil", "3.0.4506.648")]
	[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/messages")]
	[DebuggerStepThrough]
	[DesignerCategory("code")]
	[Serializable]
	public class DeleteItemType : BaseRequestType
	{
		// Token: 0x17003075 RID: 12405
		// (get) Token: 0x06009E62 RID: 40546 RVA: 0x0040C74A File Offset: 0x0040A94A
		// (set) Token: 0x06009E63 RID: 40547 RVA: 0x0040C752 File Offset: 0x0040A952
		[XmlArray(Order = 0)]
		[XmlArrayItem("OccurrenceItemId", typeof(OccurrenceItemIdType), Namespace = "http://schemas.microsoft.com/exchange/services/2006/types", IsNullable = false)]
		[XmlArrayItem("ItemId", typeof(ItemIdType), Namespace = "http://schemas.microsoft.com/exchange/services/2006/types", IsNullable = false)]
		[XmlArrayItem("RecurringMasterItemId", typeof(RecurringMasterItemIdType), Namespace = "http://schemas.microsoft.com/exchange/services/2006/types", IsNullable = false)]
		public BaseItemIdType[] ItemIds
		{
			get
			{
				return this.itemIdsField;
			}
			set
			{
				this.itemIdsField = value;
			}
		}

		// Token: 0x17003076 RID: 12406
		// (get) Token: 0x06009E64 RID: 40548 RVA: 0x0040C75B File Offset: 0x0040A95B
		// (set) Token: 0x06009E65 RID: 40549 RVA: 0x0040C763 File Offset: 0x0040A963
		[XmlAttribute]
		public DisposalType DeleteType
		{
			get
			{
				return this.deleteTypeField;
			}
			set
			{
				this.deleteTypeField = value;
			}
		}

		// Token: 0x17003077 RID: 12407
		// (get) Token: 0x06009E66 RID: 40550 RVA: 0x0040C76C File Offset: 0x0040A96C
		// (set) Token: 0x06009E67 RID: 40551 RVA: 0x0040C774 File Offset: 0x0040A974
		[XmlAttribute]
		public CalendarItemCreateOrDeleteOperationType SendMeetingCancellations
		{
			get
			{
				return this.sendMeetingCancellationsField;
			}
			set
			{
				this.sendMeetingCancellationsField = value;
			}
		}

		// Token: 0x17003078 RID: 12408
		// (get) Token: 0x06009E68 RID: 40552 RVA: 0x0040C77D File Offset: 0x0040A97D
		// (set) Token: 0x06009E69 RID: 40553 RVA: 0x0040C785 File Offset: 0x0040A985
		[XmlIgnore]
		public bool SendMeetingCancellationsSpecified
		{
			get
			{
				return this.sendMeetingCancellationsFieldSpecified;
			}
			set
			{
				this.sendMeetingCancellationsFieldSpecified = value;
			}
		}

		// Token: 0x17003079 RID: 12409
		// (get) Token: 0x06009E6A RID: 40554 RVA: 0x0040C78E File Offset: 0x0040A98E
		// (set) Token: 0x06009E6B RID: 40555 RVA: 0x0040C796 File Offset: 0x0040A996
		[XmlAttribute]
		public AffectedTaskOccurrencesType AffectedTaskOccurrences
		{
			get
			{
				return this.affectedTaskOccurrencesField;
			}
			set
			{
				this.affectedTaskOccurrencesField = value;
			}
		}

		// Token: 0x1700307A RID: 12410
		// (get) Token: 0x06009E6C RID: 40556 RVA: 0x0040C79F File Offset: 0x0040A99F
		// (set) Token: 0x06009E6D RID: 40557 RVA: 0x0040C7A7 File Offset: 0x0040A9A7
		[XmlIgnore]
		public bool AffectedTaskOccurrencesSpecified
		{
			get
			{
				return this.affectedTaskOccurrencesFieldSpecified;
			}
			set
			{
				this.affectedTaskOccurrencesFieldSpecified = value;
			}
		}

		// Token: 0x04005A88 RID: 23176
		private BaseItemIdType[] itemIdsField;

		// Token: 0x04005A89 RID: 23177
		private DisposalType deleteTypeField;

		// Token: 0x04005A8A RID: 23178
		private CalendarItemCreateOrDeleteOperationType sendMeetingCancellationsField;

		// Token: 0x04005A8B RID: 23179
		private bool sendMeetingCancellationsFieldSpecified;

		// Token: 0x04005A8C RID: 23180
		private AffectedTaskOccurrencesType affectedTaskOccurrencesField;

		// Token: 0x04005A8D RID: 23181
		private bool affectedTaskOccurrencesFieldSpecified;
	}
}
