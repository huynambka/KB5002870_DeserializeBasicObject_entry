using System;
using System.Runtime.Serialization;

namespace Microsoft.Office.Audit.Schema.SLAPI.PowerBI
{
	// Token: 0x02000362 RID: 866
	[DataContract]
	public abstract class PowerBIBaseAuditRecord : AuditRecord
	{
		// Token: 0x06002906 RID: 10502 RVA: 0x001EBAB2 File Offset: 0x001E9CB2
		protected PowerBIBaseAuditRecord()
		{
			base.Workload = WorkloadType.PowerBI.ToString();
		}

		// Token: 0x17000AD3 RID: 2771
		// (get) Token: 0x06002907 RID: 10503 RVA: 0x001EBACC File Offset: 0x001E9CCC
		// (set) Token: 0x06002908 RID: 10504 RVA: 0x001EBAD4 File Offset: 0x001E9CD4
		[DataMember(EmitDefaultValue = false, IsRequired = true)]
		public string Activity { get; set; }

		// Token: 0x17000AD4 RID: 2772
		// (get) Token: 0x06002909 RID: 10505 RVA: 0x001EBADD File Offset: 0x001E9CDD
		// (set) Token: 0x0600290A RID: 10506 RVA: 0x001EBAE5 File Offset: 0x001E9CE5
		[DataMember(EmitDefaultValue = false)]
		public string UserAgent { get; set; }

		// Token: 0x17000AD5 RID: 2773
		// (get) Token: 0x0600290B RID: 10507 RVA: 0x001EBAEE File Offset: 0x001E9CEE
		// (set) Token: 0x0600290C RID: 10508 RVA: 0x001EBAF6 File Offset: 0x001E9CF6
		[DataMember(EmitDefaultValue = false)]
		public string Environment { get; set; }

		// Token: 0x0600290D RID: 10509 RVA: 0x001EBAFF File Offset: 0x001E9CFF
		public override void Initialize()
		{
			base.Initialize();
		}

		// Token: 0x0600290E RID: 10510 RVA: 0x001EBB07 File Offset: 0x001E9D07
		public override void Validate()
		{
			base.Validate();
		}
	}
}
