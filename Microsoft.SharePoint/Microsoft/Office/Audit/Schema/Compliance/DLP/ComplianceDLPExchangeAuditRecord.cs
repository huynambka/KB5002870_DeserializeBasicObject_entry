using System;
using System.Runtime.Serialization;

namespace Microsoft.Office.Audit.Schema.Compliance.DLP
{
	// Token: 0x020002E7 RID: 743
	[DataContract]
	public class ComplianceDLPExchangeAuditRecord : ComplianceDLPBaseAuditRecord
	{
		// Token: 0x0600242C RID: 9260 RVA: 0x001E8C81 File Offset: 0x001E6E81
		public ComplianceDLPExchangeAuditRecord()
		{
			base.RecordType = AuditLogRecordType.ComplianceDLPExchange;
			base.Workload = WorkloadType.Exchange.ToString();
		}

		// Token: 0x17000903 RID: 2307
		// (get) Token: 0x0600242D RID: 9261 RVA: 0x001E8CA2 File Offset: 0x001E6EA2
		// (set) Token: 0x0600242E RID: 9262 RVA: 0x001E8CAA File Offset: 0x001E6EAA
		[DataMember(EmitDefaultValue = false)]
		public SharePointMetaDataInfo SharePointMetaData { get; set; }

		// Token: 0x0600242F RID: 9263 RVA: 0x001E8CB3 File Offset: 0x001E6EB3
		public override void Initialize()
		{
			base.Initialize();
		}

		// Token: 0x06002430 RID: 9264 RVA: 0x001E8CBB File Offset: 0x001E6EBB
		public override void Validate()
		{
			base.Validate();
		}

		// Token: 0x06002431 RID: 9265 RVA: 0x001E8CC3 File Offset: 0x001E6EC3
		public override void Visit(IAuditRecordVisitor visitor)
		{
			visitor.Visit(this);
		}

		// Token: 0x06002432 RID: 9266 RVA: 0x001E8CCC File Offset: 0x001E6ECC
		[OnDeserializing]
		private void OnDeserializing(StreamingContext context)
		{
			this.Initialize();
		}
	}
}
