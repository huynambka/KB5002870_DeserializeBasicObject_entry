using System;
using System.Runtime.Serialization;

namespace Microsoft.Office.Audit.Schema.SLAPI.SecurityComplianceCenter
{
	// Token: 0x0200036D RID: 877
	[DataContract]
	public class SecurityComplianceCenterEOPCmdletAuditRecord : SecurityComplianceCenterBaseAuditRecord
	{
		// Token: 0x0600295C RID: 10588 RVA: 0x001EBDAF File Offset: 0x001E9FAF
		public SecurityComplianceCenterEOPCmdletAuditRecord()
		{
			base.RecordType = AuditLogRecordType.SecurityComplianceCenterEOPCmdlet;
		}

		// Token: 0x17000AF1 RID: 2801
		// (get) Token: 0x0600295D RID: 10589 RVA: 0x001EBDBF File Offset: 0x001E9FBF
		// (set) Token: 0x0600295E RID: 10590 RVA: 0x001EBDC7 File Offset: 0x001E9FC7
		[DataMember(EmitDefaultValue = false)]
		public DateTime? StartTime { get; set; }

		// Token: 0x17000AF2 RID: 2802
		// (get) Token: 0x0600295F RID: 10591 RVA: 0x001EBDD0 File Offset: 0x001E9FD0
		// (set) Token: 0x06002960 RID: 10592 RVA: 0x001EBDD8 File Offset: 0x001E9FD8
		[DataMember(EmitDefaultValue = false)]
		public string ClientRequestId { get; set; }

		// Token: 0x17000AF3 RID: 2803
		// (get) Token: 0x06002961 RID: 10593 RVA: 0x001EBDE1 File Offset: 0x001E9FE1
		// (set) Token: 0x06002962 RID: 10594 RVA: 0x001EBDE9 File Offset: 0x001E9FE9
		[DataMember(EmitDefaultValue = false)]
		public string CmdletVersion { get; set; }

		// Token: 0x17000AF4 RID: 2804
		// (get) Token: 0x06002963 RID: 10595 RVA: 0x001EBDF2 File Offset: 0x001E9FF2
		// (set) Token: 0x06002964 RID: 10596 RVA: 0x001EBDFA File Offset: 0x001E9FFA
		[DataMember(EmitDefaultValue = false)]
		public string EffectiveOrganization { get; set; }

		// Token: 0x17000AF5 RID: 2805
		// (get) Token: 0x06002965 RID: 10597 RVA: 0x001EBE03 File Offset: 0x001EA003
		// (set) Token: 0x06002966 RID: 10598 RVA: 0x001EBE0B File Offset: 0x001EA00B
		[DataMember(EmitDefaultValue = false)]
		public string UserServicePlan { get; set; }

		// Token: 0x17000AF6 RID: 2806
		// (get) Token: 0x06002967 RID: 10599 RVA: 0x001EBE14 File Offset: 0x001EA014
		// (set) Token: 0x06002968 RID: 10600 RVA: 0x001EBE1C File Offset: 0x001EA01C
		[DataMember(EmitDefaultValue = false)]
		public string ClientApplication { get; set; }

		// Token: 0x17000AF7 RID: 2807
		// (get) Token: 0x06002969 RID: 10601 RVA: 0x001EBE25 File Offset: 0x001EA025
		// (set) Token: 0x0600296A RID: 10602 RVA: 0x001EBE2D File Offset: 0x001EA02D
		[DataMember(EmitDefaultValue = false)]
		public string NonPIIParameters { get; set; }

		// Token: 0x17000AF8 RID: 2808
		// (get) Token: 0x0600296B RID: 10603 RVA: 0x001EBE36 File Offset: 0x001EA036
		// (set) Token: 0x0600296C RID: 10604 RVA: 0x001EBE3E File Offset: 0x001EA03E
		[DataMember(EmitDefaultValue = false)]
		public string Parameters { get; set; }

		// Token: 0x0600296D RID: 10605 RVA: 0x001EBE47 File Offset: 0x001EA047
		public override void Initialize()
		{
			base.Initialize();
		}

		// Token: 0x0600296E RID: 10606 RVA: 0x001EBE4F File Offset: 0x001EA04F
		public override void Validate()
		{
			base.Validate();
		}

		// Token: 0x0600296F RID: 10607 RVA: 0x001EBE57 File Offset: 0x001EA057
		[OnDeserializing]
		private void OnDeserializing(StreamingContext context)
		{
			this.Initialize();
		}
	}
}
