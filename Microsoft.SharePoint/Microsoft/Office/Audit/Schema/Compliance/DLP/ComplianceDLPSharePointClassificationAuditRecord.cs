using System;
using System.Runtime.Serialization;

namespace Microsoft.Office.Audit.Schema.Compliance.DLP
{
	// Token: 0x020002EE RID: 750
	[DataContract]
	public class ComplianceDLPSharePointClassificationAuditRecord : ComplianceDLPClassificationBaseAuditRecord
	{
		// Token: 0x0600248B RID: 9355 RVA: 0x001E8F9E File Offset: 0x001E719E
		public ComplianceDLPSharePointClassificationAuditRecord()
		{
			base.RecordType = AuditLogRecordType.ComplianceDLPSharePointClassification;
			base.Workload = WorkloadType.SharePoint.ToString();
		}

		// Token: 0x17000924 RID: 2340
		// (get) Token: 0x0600248C RID: 9356 RVA: 0x001E8FBF File Offset: 0x001E71BF
		// (set) Token: 0x0600248D RID: 9357 RVA: 0x001E8FC7 File Offset: 0x001E71C7
		[DataMember(EmitDefaultValue = false)]
		public SharePointDocumentMetaDataInfo SharePointMetaData { get; set; }

		// Token: 0x0600248E RID: 9358 RVA: 0x001E8FD0 File Offset: 0x001E71D0
		public override void Initialize()
		{
			base.Initialize();
		}

		// Token: 0x0600248F RID: 9359 RVA: 0x001E8FD8 File Offset: 0x001E71D8
		public override void Validate()
		{
			base.Validate();
		}

		// Token: 0x06002490 RID: 9360 RVA: 0x001E8FE0 File Offset: 0x001E71E0
		public override void Visit(IAuditRecordVisitor visitor)
		{
			visitor.Visit(this);
		}

		// Token: 0x06002491 RID: 9361 RVA: 0x001E8FE9 File Offset: 0x001E71E9
		[OnDeserializing]
		private void OnDeserializing(StreamingContext context)
		{
			this.Initialize();
		}
	}
}
