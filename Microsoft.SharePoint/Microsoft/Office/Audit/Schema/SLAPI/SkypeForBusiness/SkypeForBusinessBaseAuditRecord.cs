using System;
using System.Runtime.Serialization;

namespace Microsoft.Office.Audit.Schema.SLAPI.SkypeForBusiness
{
	// Token: 0x0200030E RID: 782
	[DataContract]
	public abstract class SkypeForBusinessBaseAuditRecord : AuditRecord
	{
		// Token: 0x060025DC RID: 9692 RVA: 0x001E9CBE File Offset: 0x001E7EBE
		protected SkypeForBusinessBaseAuditRecord()
		{
			base.Workload = WorkloadType.SkypeForBusiness.ToString();
		}

		// Token: 0x170009A3 RID: 2467
		// (get) Token: 0x060025DD RID: 9693 RVA: 0x001E9CD7 File Offset: 0x001E7ED7
		// (set) Token: 0x060025DE RID: 9694 RVA: 0x001E9CDF File Offset: 0x001E7EDF
		[DataMember(IsRequired = true)]
		public SkypeForBusinessEventType SkypeForBusinessEventType { get; set; }

		// Token: 0x170009A4 RID: 2468
		// (get) Token: 0x060025DF RID: 9695 RVA: 0x001E9CE8 File Offset: 0x001E7EE8
		// (set) Token: 0x060025E0 RID: 9696 RVA: 0x001E9CF0 File Offset: 0x001E7EF0
		[DataMember(EmitDefaultValue = false)]
		public string TenantName { get; set; }

		// Token: 0x060025E1 RID: 9697 RVA: 0x001E9CF9 File Offset: 0x001E7EF9
		public override void Initialize()
		{
			base.Initialize();
		}

		// Token: 0x060025E2 RID: 9698 RVA: 0x001E9D01 File Offset: 0x001E7F01
		public override void Validate()
		{
			base.Validate();
		}
	}
}
