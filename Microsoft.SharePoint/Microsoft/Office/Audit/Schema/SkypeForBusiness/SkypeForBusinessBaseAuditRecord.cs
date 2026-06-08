using System;
using System.Runtime.Serialization;

namespace Microsoft.Office.Audit.Schema.SkypeForBusiness
{
	// Token: 0x0200030C RID: 780
	[DataContract]
	public abstract class SkypeForBusinessBaseAuditRecord : AuditRecord
	{
		// Token: 0x060025D5 RID: 9685 RVA: 0x001E9C73 File Offset: 0x001E7E73
		protected SkypeForBusinessBaseAuditRecord()
		{
			base.Workload = WorkloadType.SkypeForBusiness.ToString();
		}

		// Token: 0x170009A1 RID: 2465
		// (get) Token: 0x060025D6 RID: 9686 RVA: 0x001E9C8C File Offset: 0x001E7E8C
		// (set) Token: 0x060025D7 RID: 9687 RVA: 0x001E9C94 File Offset: 0x001E7E94
		[DataMember(IsRequired = true)]
		public SkypeForBusinessEventType SkypeForBusinessEventType { get; set; }

		// Token: 0x170009A2 RID: 2466
		// (get) Token: 0x060025D8 RID: 9688 RVA: 0x001E9C9D File Offset: 0x001E7E9D
		// (set) Token: 0x060025D9 RID: 9689 RVA: 0x001E9CA5 File Offset: 0x001E7EA5
		[DataMember(EmitDefaultValue = false)]
		public string TenantName { get; set; }

		// Token: 0x060025DA RID: 9690 RVA: 0x001E9CAE File Offset: 0x001E7EAE
		public override void Initialize()
		{
			base.Initialize();
		}

		// Token: 0x060025DB RID: 9691 RVA: 0x001E9CB6 File Offset: 0x001E7EB6
		public override void Validate()
		{
			base.Validate();
		}
	}
}
