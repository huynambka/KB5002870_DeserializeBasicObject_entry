using System;
using System.Runtime.Serialization;

namespace Microsoft.Office.Audit.Schema.Sway
{
	// Token: 0x02000312 RID: 786
	[DataContract]
	public class SwayAuditRecord : AuditRecord
	{
		// Token: 0x060025FD RID: 9725 RVA: 0x001E9DF3 File Offset: 0x001E7FF3
		public SwayAuditRecord()
		{
			base.RecordType = AuditLogRecordType.Sway;
			base.Workload = WorkloadType.Sway.ToString();
		}

		// Token: 0x170009AD RID: 2477
		// (get) Token: 0x060025FE RID: 9726 RVA: 0x001E9E14 File Offset: 0x001E8014
		// (set) Token: 0x060025FF RID: 9727 RVA: 0x001E9E1C File Offset: 0x001E801C
		[DataMember(EmitDefaultValue = false)]
		public ObjectType ObjectType { get; set; }

		// Token: 0x170009AE RID: 2478
		// (get) Token: 0x06002600 RID: 9728 RVA: 0x001E9E25 File Offset: 0x001E8025
		// (set) Token: 0x06002601 RID: 9729 RVA: 0x001E9E2D File Offset: 0x001E802D
		[DataMember(EmitDefaultValue = false)]
		public Endpoint Endpoint { get; set; }

		// Token: 0x170009AF RID: 2479
		// (get) Token: 0x06002602 RID: 9730 RVA: 0x001E9E36 File Offset: 0x001E8036
		// (set) Token: 0x06002603 RID: 9731 RVA: 0x001E9E3E File Offset: 0x001E803E
		[DataMember(EmitDefaultValue = false)]
		public string BrowserName { get; set; }

		// Token: 0x170009B0 RID: 2480
		// (get) Token: 0x06002604 RID: 9732 RVA: 0x001E9E47 File Offset: 0x001E8047
		// (set) Token: 0x06002605 RID: 9733 RVA: 0x001E9E4F File Offset: 0x001E804F
		[DataMember(EmitDefaultValue = false)]
		public DeviceType DeviceType { get; set; }

		// Token: 0x170009B1 RID: 2481
		// (get) Token: 0x06002606 RID: 9734 RVA: 0x001E9E58 File Offset: 0x001E8058
		// (set) Token: 0x06002607 RID: 9735 RVA: 0x001E9E60 File Offset: 0x001E8060
		[DataMember(EmitDefaultValue = false)]
		public string SwayLookupId { get; set; }

		// Token: 0x170009B2 RID: 2482
		// (get) Token: 0x06002608 RID: 9736 RVA: 0x001E9E69 File Offset: 0x001E8069
		// (set) Token: 0x06002609 RID: 9737 RVA: 0x001E9E71 File Offset: 0x001E8071
		[DataMember(EmitDefaultValue = false)]
		public string SiteUrl { get; set; }

		// Token: 0x170009B3 RID: 2483
		// (get) Token: 0x0600260A RID: 9738 RVA: 0x001E9E7A File Offset: 0x001E807A
		// (set) Token: 0x0600260B RID: 9739 RVA: 0x001E9E82 File Offset: 0x001E8082
		[DataMember(EmitDefaultValue = false)]
		public OperationResult OperationResult { get; set; }

		// Token: 0x0600260C RID: 9740 RVA: 0x001E9E8B File Offset: 0x001E808B
		public override void Initialize()
		{
			base.Initialize();
		}

		// Token: 0x0600260D RID: 9741 RVA: 0x001E9E94 File Offset: 0x001E8094
		public override void Validate()
		{
			base.Validate();
			SwayAuditOperation swayAuditOperation;
			if (!Enum.TryParse<SwayAuditOperation>(base.Operation, false, out swayAuditOperation))
			{
				throw new InvalidAuditOperationException(base.RecordType, base.Operation);
			}
		}

		// Token: 0x0600260E RID: 9742 RVA: 0x001E9EC9 File Offset: 0x001E80C9
		public override void Visit(IAuditRecordVisitor visitor)
		{
			visitor.Visit(this);
		}

		// Token: 0x0600260F RID: 9743 RVA: 0x001E9ED2 File Offset: 0x001E80D2
		[OnDeserializing]
		private void OnDeserializing(StreamingContext context)
		{
			this.Initialize();
		}
	}
}
