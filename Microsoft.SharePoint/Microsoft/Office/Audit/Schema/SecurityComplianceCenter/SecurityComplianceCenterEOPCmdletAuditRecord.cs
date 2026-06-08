using System;
using System.Runtime.Serialization;

namespace Microsoft.Office.Audit.Schema.SecurityComplianceCenter
{
	// Token: 0x0200036C RID: 876
	[DataContract]
	public class SecurityComplianceCenterEOPCmdletAuditRecord : SecurityComplianceCenterBaseAuditRecord
	{
		// Token: 0x06002947 RID: 10567 RVA: 0x001EBCF6 File Offset: 0x001E9EF6
		public SecurityComplianceCenterEOPCmdletAuditRecord()
		{
			base.RecordType = AuditLogRecordType.SecurityComplianceCenterEOPCmdlet;
		}

		// Token: 0x17000AE9 RID: 2793
		// (get) Token: 0x06002948 RID: 10568 RVA: 0x001EBD06 File Offset: 0x001E9F06
		// (set) Token: 0x06002949 RID: 10569 RVA: 0x001EBD0E File Offset: 0x001E9F0E
		[DataMember(EmitDefaultValue = false)]
		public DateTime? StartTime { get; set; }

		// Token: 0x17000AEA RID: 2794
		// (get) Token: 0x0600294A RID: 10570 RVA: 0x001EBD17 File Offset: 0x001E9F17
		// (set) Token: 0x0600294B RID: 10571 RVA: 0x001EBD1F File Offset: 0x001E9F1F
		[DataMember(EmitDefaultValue = false)]
		public string ClientRequestId { get; set; }

		// Token: 0x17000AEB RID: 2795
		// (get) Token: 0x0600294C RID: 10572 RVA: 0x001EBD28 File Offset: 0x001E9F28
		// (set) Token: 0x0600294D RID: 10573 RVA: 0x001EBD30 File Offset: 0x001E9F30
		[DataMember(EmitDefaultValue = false)]
		public string CmdletVersion { get; set; }

		// Token: 0x17000AEC RID: 2796
		// (get) Token: 0x0600294E RID: 10574 RVA: 0x001EBD39 File Offset: 0x001E9F39
		// (set) Token: 0x0600294F RID: 10575 RVA: 0x001EBD41 File Offset: 0x001E9F41
		[DataMember(EmitDefaultValue = false)]
		public string EffectiveOrganization { get; set; }

		// Token: 0x17000AED RID: 2797
		// (get) Token: 0x06002950 RID: 10576 RVA: 0x001EBD4A File Offset: 0x001E9F4A
		// (set) Token: 0x06002951 RID: 10577 RVA: 0x001EBD52 File Offset: 0x001E9F52
		[DataMember(EmitDefaultValue = false)]
		public string UserServicePlan { get; set; }

		// Token: 0x17000AEE RID: 2798
		// (get) Token: 0x06002952 RID: 10578 RVA: 0x001EBD5B File Offset: 0x001E9F5B
		// (set) Token: 0x06002953 RID: 10579 RVA: 0x001EBD63 File Offset: 0x001E9F63
		[DataMember(EmitDefaultValue = false)]
		public string ClientApplication { get; set; }

		// Token: 0x17000AEF RID: 2799
		// (get) Token: 0x06002954 RID: 10580 RVA: 0x001EBD6C File Offset: 0x001E9F6C
		// (set) Token: 0x06002955 RID: 10581 RVA: 0x001EBD74 File Offset: 0x001E9F74
		[DataMember(EmitDefaultValue = false)]
		public string NonPIIParameters { get; set; }

		// Token: 0x17000AF0 RID: 2800
		// (get) Token: 0x06002956 RID: 10582 RVA: 0x001EBD7D File Offset: 0x001E9F7D
		// (set) Token: 0x06002957 RID: 10583 RVA: 0x001EBD85 File Offset: 0x001E9F85
		[DataMember(EmitDefaultValue = false)]
		public string Parameters { get; set; }

		// Token: 0x06002958 RID: 10584 RVA: 0x001EBD8E File Offset: 0x001E9F8E
		public override void Initialize()
		{
			base.Initialize();
		}

		// Token: 0x06002959 RID: 10585 RVA: 0x001EBD96 File Offset: 0x001E9F96
		public override void Validate()
		{
			base.Validate();
		}

		// Token: 0x0600295A RID: 10586 RVA: 0x001EBD9E File Offset: 0x001E9F9E
		public override void Visit(IAuditRecordVisitor visitor)
		{
			visitor.Visit(this);
		}

		// Token: 0x0600295B RID: 10587 RVA: 0x001EBDA7 File Offset: 0x001E9FA7
		[OnDeserializing]
		private void OnDeserializing(StreamingContext context)
		{
			this.Initialize();
		}
	}
}
