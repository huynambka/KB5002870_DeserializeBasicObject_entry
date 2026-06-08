using System;
using System.Collections.Generic;
using System.Runtime.Serialization;

namespace Microsoft.Office.Audit.Schema.SLAPI.CRM
{
	// Token: 0x02000335 RID: 821
	[DataContract]
	public abstract class CRMBaseAuditRecord : AuditRecord
	{
		// Token: 0x06002733 RID: 10035 RVA: 0x001EA841 File Offset: 0x001E8A41
		protected CRMBaseAuditRecord()
		{
			base.Workload = WorkloadType.CRM.ToString();
		}

		// Token: 0x17000A1F RID: 2591
		// (get) Token: 0x06002734 RID: 10036 RVA: 0x001EA85B File Offset: 0x001E8A5B
		// (set) Token: 0x06002735 RID: 10037 RVA: 0x001EA863 File Offset: 0x001E8A63
		[DataMember(EmitDefaultValue = false, IsRequired = true)]
		public string CrmOrganizationUniqueName { get; set; }

		// Token: 0x17000A20 RID: 2592
		// (get) Token: 0x06002736 RID: 10038 RVA: 0x001EA86C File Offset: 0x001E8A6C
		// (set) Token: 0x06002737 RID: 10039 RVA: 0x001EA874 File Offset: 0x001E8A74
		[DataMember(EmitDefaultValue = false, IsRequired = true)]
		public string InstanceUrl { get; set; }

		// Token: 0x17000A21 RID: 2593
		// (get) Token: 0x06002738 RID: 10040 RVA: 0x001EA87D File Offset: 0x001E8A7D
		// (set) Token: 0x06002739 RID: 10041 RVA: 0x001EA885 File Offset: 0x001E8A85
		[DataMember(EmitDefaultValue = false)]
		public string ItemUrl { get; set; }

		// Token: 0x17000A22 RID: 2594
		// (get) Token: 0x0600273A RID: 10042 RVA: 0x001EA88E File Offset: 0x001E8A8E
		// (set) Token: 0x0600273B RID: 10043 RVA: 0x001EA896 File Offset: 0x001E8A96
		[DataMember(EmitDefaultValue = false)]
		public string ItemType { get; set; }

		// Token: 0x17000A23 RID: 2595
		// (get) Token: 0x0600273C RID: 10044 RVA: 0x001EA89F File Offset: 0x001E8A9F
		// (set) Token: 0x0600273D RID: 10045 RVA: 0x001EA8A7 File Offset: 0x001E8AA7
		[DataMember(EmitDefaultValue = false)]
		public string UserAgent { get; set; }

		// Token: 0x17000A24 RID: 2596
		// (get) Token: 0x0600273E RID: 10046 RVA: 0x001EA8B0 File Offset: 0x001E8AB0
		// (set) Token: 0x0600273F RID: 10047 RVA: 0x001EA8B8 File Offset: 0x001E8AB8
		[DataMember(EmitDefaultValue = false)]
		public List<NameValuePair> Fields { get; set; }

		// Token: 0x06002740 RID: 10048 RVA: 0x001EA8C1 File Offset: 0x001E8AC1
		public override void Initialize()
		{
			base.Initialize();
		}

		// Token: 0x06002741 RID: 10049 RVA: 0x001EA8C9 File Offset: 0x001E8AC9
		public override void Validate()
		{
			base.Validate();
		}
	}
}
