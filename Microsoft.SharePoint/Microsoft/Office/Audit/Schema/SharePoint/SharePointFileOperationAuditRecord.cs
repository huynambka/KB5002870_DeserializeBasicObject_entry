using System;
using System.Runtime.Serialization;

namespace Microsoft.Office.Audit.Schema.SharePoint
{
	// Token: 0x02000308 RID: 776
	[DataContract]
	public class SharePointFileOperationAuditRecord : SharePointBaseAuditRecord
	{
		// Token: 0x06002592 RID: 9618 RVA: 0x001E9A28 File Offset: 0x001E7C28
		public SharePointFileOperationAuditRecord()
		{
			base.RecordType = AuditLogRecordType.SharePointFileOperation;
		}

		// Token: 0x17000987 RID: 2439
		// (get) Token: 0x06002593 RID: 9619 RVA: 0x001E9A37 File Offset: 0x001E7C37
		// (set) Token: 0x06002594 RID: 9620 RVA: 0x001E9A3F File Offset: 0x001E7C3F
		[DataMember(EmitDefaultValue = false, IsRequired = true)]
		public string SiteUrl { get; set; }

		// Token: 0x17000988 RID: 2440
		// (get) Token: 0x06002595 RID: 9621 RVA: 0x001E9A48 File Offset: 0x001E7C48
		// (set) Token: 0x06002596 RID: 9622 RVA: 0x001E9A50 File Offset: 0x001E7C50
		[DataMember(EmitDefaultValue = false)]
		public string SourceRelativeUrl { get; set; }

		// Token: 0x17000989 RID: 2441
		// (get) Token: 0x06002597 RID: 9623 RVA: 0x001E9A59 File Offset: 0x001E7C59
		// (set) Token: 0x06002598 RID: 9624 RVA: 0x001E9A61 File Offset: 0x001E7C61
		[DataMember(EmitDefaultValue = false, IsRequired = true)]
		public string SourceFileName { get; set; }

		// Token: 0x1700098A RID: 2442
		// (get) Token: 0x06002599 RID: 9625 RVA: 0x001E9A6A File Offset: 0x001E7C6A
		// (set) Token: 0x0600259A RID: 9626 RVA: 0x001E9A72 File Offset: 0x001E7C72
		[DataMember(EmitDefaultValue = false)]
		public string SourceFileExtension { get; set; }

		// Token: 0x1700098B RID: 2443
		// (get) Token: 0x0600259B RID: 9627 RVA: 0x001E9A7B File Offset: 0x001E7C7B
		// (set) Token: 0x0600259C RID: 9628 RVA: 0x001E9A83 File Offset: 0x001E7C83
		[DataMember(EmitDefaultValue = false)]
		public string DestinationRelativeUrl { get; set; }

		// Token: 0x1700098C RID: 2444
		// (get) Token: 0x0600259D RID: 9629 RVA: 0x001E9A8C File Offset: 0x001E7C8C
		// (set) Token: 0x0600259E RID: 9630 RVA: 0x001E9A94 File Offset: 0x001E7C94
		[DataMember(EmitDefaultValue = false)]
		public string DestinationFileName { get; set; }

		// Token: 0x1700098D RID: 2445
		// (get) Token: 0x0600259F RID: 9631 RVA: 0x001E9A9D File Offset: 0x001E7C9D
		// (set) Token: 0x060025A0 RID: 9632 RVA: 0x001E9AA5 File Offset: 0x001E7CA5
		[DataMember(EmitDefaultValue = false)]
		public string DestinationFileExtension { get; set; }

		// Token: 0x1700098E RID: 2446
		// (get) Token: 0x060025A1 RID: 9633 RVA: 0x001E9AAE File Offset: 0x001E7CAE
		// (set) Token: 0x060025A2 RID: 9634 RVA: 0x001E9AB6 File Offset: 0x001E7CB6
		[DataMember(EmitDefaultValue = false)]
		public string UserSharedWith { get; set; }

		// Token: 0x1700098F RID: 2447
		// (get) Token: 0x060025A3 RID: 9635 RVA: 0x001E9ABF File Offset: 0x001E7CBF
		// (set) Token: 0x060025A4 RID: 9636 RVA: 0x001E9AC7 File Offset: 0x001E7CC7
		[DataMember(EmitDefaultValue = false)]
		public string SharingType { get; set; }

		// Token: 0x17000990 RID: 2448
		// (get) Token: 0x060025A5 RID: 9637 RVA: 0x001E9AD0 File Offset: 0x001E7CD0
		// (set) Token: 0x060025A6 RID: 9638 RVA: 0x001E9AD8 File Offset: 0x001E7CD8
		[DataMember(EmitDefaultValue = false)]
		public string SourceLabel { get; set; }

		// Token: 0x17000991 RID: 2449
		// (get) Token: 0x060025A7 RID: 9639 RVA: 0x001E9AE1 File Offset: 0x001E7CE1
		// (set) Token: 0x060025A8 RID: 9640 RVA: 0x001E9AE9 File Offset: 0x001E7CE9
		[DataMember(EmitDefaultValue = false)]
		public string DestinationLabel { get; set; }

		// Token: 0x17000992 RID: 2450
		// (get) Token: 0x060025A9 RID: 9641 RVA: 0x001E9AF2 File Offset: 0x001E7CF2
		// (set) Token: 0x060025AA RID: 9642 RVA: 0x001E9AFA File Offset: 0x001E7CFA
		[DataMember(EmitDefaultValue = false)]
		public string DocumentVersion { get; set; }

		// Token: 0x17000993 RID: 2451
		// (get) Token: 0x060025AB RID: 9643 RVA: 0x001E9B03 File Offset: 0x001E7D03
		// (set) Token: 0x060025AC RID: 9644 RVA: 0x001E9B0B File Offset: 0x001E7D0B
		[DataMember(EmitDefaultValue = false)]
		public string ItemsAffected { get; set; }

		// Token: 0x17000994 RID: 2452
		// (get) Token: 0x060025AD RID: 9645 RVA: 0x001E9B14 File Offset: 0x001E7D14
		// (set) Token: 0x060025AE RID: 9646 RVA: 0x001E9B1C File Offset: 0x001E7D1C
		[DataMember(EmitDefaultValue = false)]
		public string FileSyncBytesCommitted { get; set; }

		// Token: 0x17000995 RID: 2453
		// (get) Token: 0x060025AF RID: 9647 RVA: 0x001E9B25 File Offset: 0x001E7D25
		// (set) Token: 0x060025B0 RID: 9648 RVA: 0x001E9B2D File Offset: 0x001E7D2D
		[DataMember(EmitDefaultValue = false)]
		public string VirusVendor { get; set; }

		// Token: 0x17000996 RID: 2454
		// (get) Token: 0x060025B1 RID: 9649 RVA: 0x001E9B36 File Offset: 0x001E7D36
		// (set) Token: 0x060025B2 RID: 9650 RVA: 0x001E9B3E File Offset: 0x001E7D3E
		[DataMember(EmitDefaultValue = false)]
		public string VirusInfo { get; set; }

		// Token: 0x060025B3 RID: 9651 RVA: 0x001E9B47 File Offset: 0x001E7D47
		public override void Initialize()
		{
			base.Initialize();
		}

		// Token: 0x060025B4 RID: 9652 RVA: 0x001E9B4F File Offset: 0x001E7D4F
		public override void Validate()
		{
			base.Validate();
		}

		// Token: 0x060025B5 RID: 9653 RVA: 0x001E9B57 File Offset: 0x001E7D57
		public override void Visit(IAuditRecordVisitor visitor)
		{
			visitor.Visit(this);
		}

		// Token: 0x060025B6 RID: 9654 RVA: 0x001E9B60 File Offset: 0x001E7D60
		[OnDeserializing]
		private void OnDeserializing(StreamingContext context)
		{
			this.Initialize();
		}
	}
}
