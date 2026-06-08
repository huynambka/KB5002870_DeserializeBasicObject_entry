using System;
using System.Collections.Generic;
using System.Runtime.Serialization;

namespace Microsoft.Office.Audit.Schema.CRM
{
	// Token: 0x02000334 RID: 820
	[DataContract]
	public abstract class CRMBaseAuditRecord : AuditRecord
	{
		// Token: 0x06002724 RID: 10020 RVA: 0x001EA7B1 File Offset: 0x001E89B1
		protected CRMBaseAuditRecord()
		{
			base.Workload = WorkloadType.CRM.ToString();
		}

		// Token: 0x17000A19 RID: 2585
		// (get) Token: 0x06002725 RID: 10021 RVA: 0x001EA7CB File Offset: 0x001E89CB
		// (set) Token: 0x06002726 RID: 10022 RVA: 0x001EA7D3 File Offset: 0x001E89D3
		[DataMember(EmitDefaultValue = false, IsRequired = true)]
		public string CrmOrganizationUniqueName { get; set; }

		// Token: 0x17000A1A RID: 2586
		// (get) Token: 0x06002727 RID: 10023 RVA: 0x001EA7DC File Offset: 0x001E89DC
		// (set) Token: 0x06002728 RID: 10024 RVA: 0x001EA7E4 File Offset: 0x001E89E4
		[DataMember(EmitDefaultValue = false, IsRequired = true)]
		public string InstanceUrl { get; set; }

		// Token: 0x17000A1B RID: 2587
		// (get) Token: 0x06002729 RID: 10025 RVA: 0x001EA7ED File Offset: 0x001E89ED
		// (set) Token: 0x0600272A RID: 10026 RVA: 0x001EA7F5 File Offset: 0x001E89F5
		[DataMember(EmitDefaultValue = false)]
		public string ItemUrl { get; set; }

		// Token: 0x17000A1C RID: 2588
		// (get) Token: 0x0600272B RID: 10027 RVA: 0x001EA7FE File Offset: 0x001E89FE
		// (set) Token: 0x0600272C RID: 10028 RVA: 0x001EA806 File Offset: 0x001E8A06
		[DataMember(EmitDefaultValue = false)]
		public string ItemType { get; set; }

		// Token: 0x17000A1D RID: 2589
		// (get) Token: 0x0600272D RID: 10029 RVA: 0x001EA80F File Offset: 0x001E8A0F
		// (set) Token: 0x0600272E RID: 10030 RVA: 0x001EA817 File Offset: 0x001E8A17
		[DataMember(EmitDefaultValue = false)]
		public string UserAgent { get; set; }

		// Token: 0x17000A1E RID: 2590
		// (get) Token: 0x0600272F RID: 10031 RVA: 0x001EA820 File Offset: 0x001E8A20
		// (set) Token: 0x06002730 RID: 10032 RVA: 0x001EA828 File Offset: 0x001E8A28
		[DataMember(EmitDefaultValue = false)]
		public List<NameValuePair> Fields { get; set; }

		// Token: 0x06002731 RID: 10033 RVA: 0x001EA831 File Offset: 0x001E8A31
		public override void Initialize()
		{
			base.Initialize();
		}

		// Token: 0x06002732 RID: 10034 RVA: 0x001EA839 File Offset: 0x001E8A39
		public override void Validate()
		{
			base.Validate();
		}
	}
}
