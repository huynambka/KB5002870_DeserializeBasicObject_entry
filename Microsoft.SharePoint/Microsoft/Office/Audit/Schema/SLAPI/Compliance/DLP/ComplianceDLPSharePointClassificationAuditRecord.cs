using System;
using System.Runtime.Serialization;

namespace Microsoft.Office.Audit.Schema.SLAPI.Compliance.DLP
{
	// Token: 0x02000327 RID: 807
	[DataContract]
	public class ComplianceDLPSharePointClassificationAuditRecord : ComplianceDLPClassificationBaseAuditRecord
	{
		// Token: 0x060026C3 RID: 9923 RVA: 0x001EA45B File Offset: 0x001E865B
		public ComplianceDLPSharePointClassificationAuditRecord()
		{
			base.RecordType = AuditLogRecordType.ComplianceDLPSharePointClassification;
			base.Workload = WorkloadType.SharePoint.ToString();
		}

		// Token: 0x170009F3 RID: 2547
		// (get) Token: 0x060026C4 RID: 9924 RVA: 0x001EA47C File Offset: 0x001E867C
		// (set) Token: 0x060026C5 RID: 9925 RVA: 0x001EA484 File Offset: 0x001E8684
		[DataMember(EmitDefaultValue = false)]
		public SharePointDocumentMetaDataInfo SharePointMetaData { get; set; }

		// Token: 0x060026C6 RID: 9926 RVA: 0x001EA48D File Offset: 0x001E868D
		public override void Initialize()
		{
			base.Initialize();
		}

		// Token: 0x060026C7 RID: 9927 RVA: 0x001EA495 File Offset: 0x001E8695
		public override void Validate()
		{
			base.Validate();
		}

		// Token: 0x060026C8 RID: 9928 RVA: 0x001EA49D File Offset: 0x001E869D
		[OnDeserializing]
		private void OnDeserializing(StreamingContext context)
		{
			this.Initialize();
		}
	}
}
