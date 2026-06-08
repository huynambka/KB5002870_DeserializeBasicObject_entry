using System;
using System.Runtime.Serialization;

namespace Microsoft.Office.Audit.Schema.SLAPI.MicrosoftFlow
{
	// Token: 0x02000348 RID: 840
	[DataContract]
	public class MicrosoftFlowAuditRecord : AuditRecord
	{
		// Token: 0x06002808 RID: 10248 RVA: 0x001EB01A File Offset: 0x001E921A
		public MicrosoftFlowAuditRecord()
		{
			base.RecordType = AuditLogRecordType.MicrosoftFlow;
			base.Workload = WorkloadType.MicrosoftFlow.ToString();
		}

		// Token: 0x17000A78 RID: 2680
		// (get) Token: 0x06002809 RID: 10249 RVA: 0x001EB03C File Offset: 0x001E923C
		// (set) Token: 0x0600280A RID: 10250 RVA: 0x001EB044 File Offset: 0x001E9244
		[DataMember(EmitDefaultValue = false, Name = "<UserUPN>")]
		public string UserUPN { get; set; }

		// Token: 0x17000A79 RID: 2681
		// (get) Token: 0x0600280B RID: 10251 RVA: 0x001EB04D File Offset: 0x001E924D
		// (set) Token: 0x0600280C RID: 10252 RVA: 0x001EB055 File Offset: 0x001E9255
		[DataMember(EmitDefaultValue = false)]
		public string FlowDetailsUrl { get; set; }

		// Token: 0x17000A7A RID: 2682
		// (get) Token: 0x0600280D RID: 10253 RVA: 0x001EB05E File Offset: 0x001E925E
		// (set) Token: 0x0600280E RID: 10254 RVA: 0x001EB066 File Offset: 0x001E9266
		[DataMember(EmitDefaultValue = false)]
		public UserAccess UserTypeInitiated { get; set; }

		// Token: 0x17000A7B RID: 2683
		// (get) Token: 0x0600280F RID: 10255 RVA: 0x001EB06F File Offset: 0x001E926F
		// (set) Token: 0x06002810 RID: 10256 RVA: 0x001EB077 File Offset: 0x001E9277
		[DataMember(EmitDefaultValue = false)]
		public string FlowConnectorNames { get; set; }

		// Token: 0x17000A7C RID: 2684
		// (get) Token: 0x06002811 RID: 10257 RVA: 0x001EB080 File Offset: 0x001E9280
		// (set) Token: 0x06002812 RID: 10258 RVA: 0x001EB088 File Offset: 0x001E9288
		[DataMember(EmitDefaultValue = false, Name = "<RecipientUPN>")]
		public string RecipientUPN { get; set; }

		// Token: 0x17000A7D RID: 2685
		// (get) Token: 0x06002813 RID: 10259 RVA: 0x001EB091 File Offset: 0x001E9291
		// (set) Token: 0x06002814 RID: 10260 RVA: 0x001EB099 File Offset: 0x001E9299
		[DataMember(EmitDefaultValue = false)]
		public SharingPermissionType SharingPermission { get; set; }

		// Token: 0x17000A7E RID: 2686
		// (get) Token: 0x06002815 RID: 10261 RVA: 0x001EB0A2 File Offset: 0x001E92A2
		// (set) Token: 0x06002816 RID: 10262 RVA: 0x001EB0AA File Offset: 0x001E92AA
		[DataMember(EmitDefaultValue = false)]
		public string LicenseDisplayName { get; set; }

		// Token: 0x06002817 RID: 10263 RVA: 0x001EB0B3 File Offset: 0x001E92B3
		public override void Initialize()
		{
			base.Initialize();
		}

		// Token: 0x06002818 RID: 10264 RVA: 0x001EB0BC File Offset: 0x001E92BC
		public override void Validate()
		{
			base.Validate();
			MicrosoftFlowAuditOperation microsoftFlowAuditOperation;
			if (!Enum.TryParse<MicrosoftFlowAuditOperation>(base.Operation, false, out microsoftFlowAuditOperation))
			{
				throw new InvalidAuditOperationException(base.RecordType, base.Operation);
			}
		}

		// Token: 0x06002819 RID: 10265 RVA: 0x001EB0F1 File Offset: 0x001E92F1
		[OnDeserializing]
		private void OnDeserializing(StreamingContext context)
		{
			this.Initialize();
		}
	}
}
