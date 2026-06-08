using System;
using System.Runtime.Serialization;

namespace Microsoft.Office.Audit.Schema.SLAPI.SecurityComplianceCenter
{
	// Token: 0x0200036A RID: 874
	[DataContract]
	public abstract class SecurityComplianceCenterBaseAuditRecord : AuditRecord
	{
		// Token: 0x06002942 RID: 10562 RVA: 0x001EBCBB File Offset: 0x001E9EBB
		protected SecurityComplianceCenterBaseAuditRecord()
		{
			base.Workload = WorkloadType.SecurityComplianceCenter.ToString();
		}

		// Token: 0x17000AE8 RID: 2792
		// (get) Token: 0x06002943 RID: 10563 RVA: 0x001EBCD5 File Offset: 0x001E9ED5
		// (set) Token: 0x06002944 RID: 10564 RVA: 0x001EBCDD File Offset: 0x001E9EDD
		[DataMember(IsRequired = true)]
		public SecurityComplianceCenterEventType SecurityComplianceCenterEventType { get; set; }

		// Token: 0x06002945 RID: 10565 RVA: 0x001EBCE6 File Offset: 0x001E9EE6
		public override void Initialize()
		{
			base.Initialize();
		}

		// Token: 0x06002946 RID: 10566 RVA: 0x001EBCEE File Offset: 0x001E9EEE
		public override void Validate()
		{
			base.Validate();
		}
	}
}
