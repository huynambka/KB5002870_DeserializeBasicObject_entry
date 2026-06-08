using System;
using System.Runtime.Serialization;

namespace Microsoft.Office.Audit.Schema.SecurityComplianceCenter
{
	// Token: 0x02000368 RID: 872
	[DataContract]
	public abstract class SecurityComplianceCenterBaseAuditRecord : AuditRecord
	{
		// Token: 0x0600293D RID: 10557 RVA: 0x001EBC80 File Offset: 0x001E9E80
		protected SecurityComplianceCenterBaseAuditRecord()
		{
			base.Workload = WorkloadType.SecurityComplianceCenter.ToString();
		}

		// Token: 0x17000AE7 RID: 2791
		// (get) Token: 0x0600293E RID: 10558 RVA: 0x001EBC9A File Offset: 0x001E9E9A
		// (set) Token: 0x0600293F RID: 10559 RVA: 0x001EBCA2 File Offset: 0x001E9EA2
		[DataMember(IsRequired = true)]
		public SecurityComplianceCenterEventType SecurityComplianceCenterEventType { get; set; }

		// Token: 0x06002940 RID: 10560 RVA: 0x001EBCAB File Offset: 0x001E9EAB
		public override void Initialize()
		{
			base.Initialize();
		}

		// Token: 0x06002941 RID: 10561 RVA: 0x001EBCB3 File Offset: 0x001E9EB3
		public override void Validate()
		{
			base.Validate();
		}
	}
}
