using System;
using System.Runtime.Serialization;

namespace Microsoft.Office.Audit.Schema.Compliance.DLP
{
	// Token: 0x020002E9 RID: 745
	[DataContract]
	public class ComplianceDLPSharePointAuditRecord : ComplianceDLPBaseAuditRecord
	{
		// Token: 0x06002449 RID: 9289 RVA: 0x001E8D81 File Offset: 0x001E6F81
		public ComplianceDLPSharePointAuditRecord()
		{
			base.RecordType = AuditLogRecordType.ComplianceDLPSharePoint;
			base.Workload = WorkloadType.SharePoint.ToString();
		}

		// Token: 0x1700090D RID: 2317
		// (get) Token: 0x0600244A RID: 9290 RVA: 0x001E8DA2 File Offset: 0x001E6FA2
		// (set) Token: 0x0600244B RID: 9291 RVA: 0x001E8DAA File Offset: 0x001E6FAA
		[DataMember(EmitDefaultValue = false)]
		public SharePointMetaDataInfo SharePointMetaData { get; set; }

		// Token: 0x0600244C RID: 9292 RVA: 0x001E8DB3 File Offset: 0x001E6FB3
		public override void Initialize()
		{
			base.Initialize();
		}

		// Token: 0x0600244D RID: 9293 RVA: 0x001E8DBB File Offset: 0x001E6FBB
		public override void Validate()
		{
			base.Validate();
		}

		// Token: 0x0600244E RID: 9294 RVA: 0x001E8DC3 File Offset: 0x001E6FC3
		public override void Visit(IAuditRecordVisitor visitor)
		{
			visitor.Visit(this);
		}

		// Token: 0x0600244F RID: 9295 RVA: 0x001E8DCC File Offset: 0x001E6FCC
		[OnDeserializing]
		private void OnDeserializing(StreamingContext context)
		{
			this.Initialize();
		}
	}
}
