using System;
using System.Runtime.Serialization;

namespace Microsoft.Office.Audit.Schema.MicrosoftFlow
{
	// Token: 0x02000344 RID: 836
	[DataContract]
	public class MicrosoftFlowAuditRecord : AuditRecord
	{
		// Token: 0x060027F5 RID: 10229 RVA: 0x001EAF30 File Offset: 0x001E9130
		public MicrosoftFlowAuditRecord()
		{
			base.RecordType = AuditLogRecordType.MicrosoftFlow;
			base.Workload = WorkloadType.MicrosoftFlow.ToString();
		}

		// Token: 0x17000A71 RID: 2673
		// (get) Token: 0x060027F6 RID: 10230 RVA: 0x001EAF52 File Offset: 0x001E9152
		// (set) Token: 0x060027F7 RID: 10231 RVA: 0x001EAF5A File Offset: 0x001E915A
		[DataMember(EmitDefaultValue = false)]
		public string UserUPN { get; set; }

		// Token: 0x17000A72 RID: 2674
		// (get) Token: 0x060027F8 RID: 10232 RVA: 0x001EAF63 File Offset: 0x001E9163
		// (set) Token: 0x060027F9 RID: 10233 RVA: 0x001EAF6B File Offset: 0x001E916B
		[DataMember(EmitDefaultValue = false)]
		public string FlowDetailsUrl { get; set; }

		// Token: 0x17000A73 RID: 2675
		// (get) Token: 0x060027FA RID: 10234 RVA: 0x001EAF74 File Offset: 0x001E9174
		// (set) Token: 0x060027FB RID: 10235 RVA: 0x001EAF7C File Offset: 0x001E917C
		[DataMember(EmitDefaultValue = false)]
		public UserAccess UserTypeInitiated { get; set; }

		// Token: 0x17000A74 RID: 2676
		// (get) Token: 0x060027FC RID: 10236 RVA: 0x001EAF85 File Offset: 0x001E9185
		// (set) Token: 0x060027FD RID: 10237 RVA: 0x001EAF8D File Offset: 0x001E918D
		[DataMember(EmitDefaultValue = false)]
		public string FlowConnectorNames { get; set; }

		// Token: 0x17000A75 RID: 2677
		// (get) Token: 0x060027FE RID: 10238 RVA: 0x001EAF96 File Offset: 0x001E9196
		// (set) Token: 0x060027FF RID: 10239 RVA: 0x001EAF9E File Offset: 0x001E919E
		[DataMember(EmitDefaultValue = false)]
		public string RecipientUPN { get; set; }

		// Token: 0x17000A76 RID: 2678
		// (get) Token: 0x06002800 RID: 10240 RVA: 0x001EAFA7 File Offset: 0x001E91A7
		// (set) Token: 0x06002801 RID: 10241 RVA: 0x001EAFAF File Offset: 0x001E91AF
		[DataMember(EmitDefaultValue = false)]
		public SharingPermissionType SharingPermission { get; set; }

		// Token: 0x17000A77 RID: 2679
		// (get) Token: 0x06002802 RID: 10242 RVA: 0x001EAFB8 File Offset: 0x001E91B8
		// (set) Token: 0x06002803 RID: 10243 RVA: 0x001EAFC0 File Offset: 0x001E91C0
		[DataMember(EmitDefaultValue = false)]
		public string LicenseDisplayName { get; set; }

		// Token: 0x06002804 RID: 10244 RVA: 0x001EAFC9 File Offset: 0x001E91C9
		public override void Initialize()
		{
			base.Initialize();
		}

		// Token: 0x06002805 RID: 10245 RVA: 0x001EAFD4 File Offset: 0x001E91D4
		public override void Validate()
		{
			base.Validate();
			MicrosoftFlowAuditOperation microsoftFlowAuditOperation;
			if (!Enum.TryParse<MicrosoftFlowAuditOperation>(base.Operation, false, out microsoftFlowAuditOperation))
			{
				throw new InvalidAuditOperationException(base.RecordType, base.Operation);
			}
		}

		// Token: 0x06002806 RID: 10246 RVA: 0x001EB009 File Offset: 0x001E9209
		public override void Visit(IAuditRecordVisitor visitor)
		{
			visitor.Visit(this);
		}

		// Token: 0x06002807 RID: 10247 RVA: 0x001EB012 File Offset: 0x001E9212
		[OnDeserializing]
		private void OnDeserializing(StreamingContext context)
		{
			this.Initialize();
		}
	}
}
