using System;
using System.Runtime.Serialization;

namespace Microsoft.Office.Audit.Schema.Compliance.DLP
{
	// Token: 0x020002EB RID: 747
	[DataContract]
	public abstract class ComplianceDLPClassificationBaseAuditRecord : ComplianceBaseAuditRecord
	{
		// Token: 0x17000919 RID: 2329
		// (get) Token: 0x0600246B RID: 9323 RVA: 0x001E8EAB File Offset: 0x001E70AB
		// (set) Token: 0x0600246C RID: 9324 RVA: 0x001E8EB3 File Offset: 0x001E70B3
		[DataMember(EmitDefaultValue = false)]
		public ClassificationInfo ClassificationInfo { get; set; }

		// Token: 0x0600246D RID: 9325 RVA: 0x001E8EBC File Offset: 0x001E70BC
		public override void Initialize()
		{
			base.Initialize();
		}

		// Token: 0x0600246E RID: 9326 RVA: 0x001E8EC4 File Offset: 0x001E70C4
		public override void Validate()
		{
			base.Validate();
		}
	}
}
