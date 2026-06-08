using System;
using System.Runtime.Serialization;

namespace Microsoft.Office.Audit.Schema.SharePoint
{
	// Token: 0x0200030A RID: 778
	[DataContract]
	public class SharePointSharingOperationAuditRecord : SharePointAuditRecord
	{
		// Token: 0x060025C2 RID: 9666 RVA: 0x001E9BCB File Offset: 0x001E7DCB
		public SharePointSharingOperationAuditRecord()
		{
			base.RecordType = AuditLogRecordType.SharePointSharingOperation;
		}

		// Token: 0x1700099A RID: 2458
		// (get) Token: 0x060025C3 RID: 9667 RVA: 0x001E9BDB File Offset: 0x001E7DDB
		// (set) Token: 0x060025C4 RID: 9668 RVA: 0x001E9BE3 File Offset: 0x001E7DE3
		[DataMember(EmitDefaultValue = false)]
		public string TargetUserOrGroupName { get; set; }

		// Token: 0x1700099B RID: 2459
		// (get) Token: 0x060025C5 RID: 9669 RVA: 0x001E9BEC File Offset: 0x001E7DEC
		// (set) Token: 0x060025C6 RID: 9670 RVA: 0x001E9BF4 File Offset: 0x001E7DF4
		[DataMember(EmitDefaultValue = false)]
		public string TargetUserOrGroupType { get; set; }

		// Token: 0x1700099C RID: 2460
		// (get) Token: 0x060025C7 RID: 9671 RVA: 0x001E9BFD File Offset: 0x001E7DFD
		// (set) Token: 0x060025C8 RID: 9672 RVA: 0x001E9C05 File Offset: 0x001E7E05
		[DataMember(EmitDefaultValue = false)]
		public string SiteUrl { get; set; }

		// Token: 0x1700099D RID: 2461
		// (get) Token: 0x060025C9 RID: 9673 RVA: 0x001E9C0E File Offset: 0x001E7E0E
		// (set) Token: 0x060025CA RID: 9674 RVA: 0x001E9C16 File Offset: 0x001E7E16
		[DataMember(EmitDefaultValue = false)]
		public string SourceRelativeUrl { get; set; }

		// Token: 0x1700099E RID: 2462
		// (get) Token: 0x060025CB RID: 9675 RVA: 0x001E9C1F File Offset: 0x001E7E1F
		// (set) Token: 0x060025CC RID: 9676 RVA: 0x001E9C27 File Offset: 0x001E7E27
		[DataMember(EmitDefaultValue = false)]
		public string SourceFileName { get; set; }

		// Token: 0x1700099F RID: 2463
		// (get) Token: 0x060025CD RID: 9677 RVA: 0x001E9C30 File Offset: 0x001E7E30
		// (set) Token: 0x060025CE RID: 9678 RVA: 0x001E9C38 File Offset: 0x001E7E38
		[DataMember(EmitDefaultValue = false)]
		public string SourceFileExtension { get; set; }

		// Token: 0x170009A0 RID: 2464
		// (get) Token: 0x060025CF RID: 9679 RVA: 0x001E9C41 File Offset: 0x001E7E41
		// (set) Token: 0x060025D0 RID: 9680 RVA: 0x001E9C49 File Offset: 0x001E7E49
		[DataMember(EmitDefaultValue = false)]
		public string UniqueSharingId { get; set; }

		// Token: 0x060025D1 RID: 9681 RVA: 0x001E9C52 File Offset: 0x001E7E52
		public override void Initialize()
		{
			base.Initialize();
		}

		// Token: 0x060025D2 RID: 9682 RVA: 0x001E9C5A File Offset: 0x001E7E5A
		public override void Validate()
		{
			base.Validate();
		}

		// Token: 0x060025D3 RID: 9683 RVA: 0x001E9C62 File Offset: 0x001E7E62
		public override void Visit(IAuditRecordVisitor visitor)
		{
			visitor.Visit(this);
		}

		// Token: 0x060025D4 RID: 9684 RVA: 0x001E9C6B File Offset: 0x001E7E6B
		[OnDeserializing]
		private void OnDeserializing(StreamingContext context)
		{
			this.Initialize();
		}
	}
}
