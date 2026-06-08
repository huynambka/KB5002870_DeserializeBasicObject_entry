using System;
using System.Runtime.Serialization;

namespace Microsoft.Office.Audit.Schema.SLAPI.CRM
{
	// Token: 0x02000337 RID: 823
	[DataContract]
	public class CRMEntityOperationAuditRecord : CRMBaseAuditRecord
	{
		// Token: 0x06002763 RID: 10083 RVA: 0x001EA9F0 File Offset: 0x001E8BF0
		public CRMEntityOperationAuditRecord()
		{
			base.RecordType = AuditLogRecordType.CRM;
		}

		// Token: 0x17000A33 RID: 2611
		// (get) Token: 0x06002764 RID: 10084 RVA: 0x001EAA00 File Offset: 0x001E8C00
		// (set) Token: 0x06002765 RID: 10085 RVA: 0x001EAA08 File Offset: 0x001E8C08
		[DataMember(EmitDefaultValue = false)]
		public Guid? EntityId { get; set; }

		// Token: 0x17000A34 RID: 2612
		// (get) Token: 0x06002766 RID: 10086 RVA: 0x001EAA11 File Offset: 0x001E8C11
		// (set) Token: 0x06002767 RID: 10087 RVA: 0x001EAA19 File Offset: 0x001E8C19
		[DataMember(EmitDefaultValue = false, IsRequired = true)]
		public string EntityName { get; set; }

		// Token: 0x17000A35 RID: 2613
		// (get) Token: 0x06002768 RID: 10088 RVA: 0x001EAA22 File Offset: 0x001E8C22
		// (set) Token: 0x06002769 RID: 10089 RVA: 0x001EAA2A File Offset: 0x001E8C2A
		[DataMember(EmitDefaultValue = false, IsRequired = true)]
		public string Message { get; set; }

		// Token: 0x17000A36 RID: 2614
		// (get) Token: 0x0600276A RID: 10090 RVA: 0x001EAA33 File Offset: 0x001E8C33
		// (set) Token: 0x0600276B RID: 10091 RVA: 0x001EAA3B File Offset: 0x001E8C3B
		[DataMember(EmitDefaultValue = false)]
		public string Query { get; set; }

		// Token: 0x17000A37 RID: 2615
		// (get) Token: 0x0600276C RID: 10092 RVA: 0x001EAA44 File Offset: 0x001E8C44
		// (set) Token: 0x0600276D RID: 10093 RVA: 0x001EAA4C File Offset: 0x001E8C4C
		[DataMember(EmitDefaultValue = false)]
		public string PrimaryFieldValue { get; set; }

		// Token: 0x17000A38 RID: 2616
		// (get) Token: 0x0600276E RID: 10094 RVA: 0x001EAA55 File Offset: 0x001E8C55
		// (set) Token: 0x0600276F RID: 10095 RVA: 0x001EAA5D File Offset: 0x001E8C5D
		[DataMember(EmitDefaultValue = false)]
		public string UserUpn { get; set; }

		// Token: 0x17000A39 RID: 2617
		// (get) Token: 0x06002770 RID: 10096 RVA: 0x001EAA66 File Offset: 0x001E8C66
		// (set) Token: 0x06002771 RID: 10097 RVA: 0x001EAA6E File Offset: 0x001E8C6E
		[DataMember(EmitDefaultValue = false)]
		public string OperationType { get; set; }

		// Token: 0x17000A3A RID: 2618
		// (get) Token: 0x06002772 RID: 10098 RVA: 0x001EAA77 File Offset: 0x001E8C77
		// (set) Token: 0x06002773 RID: 10099 RVA: 0x001EAA7F File Offset: 0x001E8C7F
		[DataMember(EmitDefaultValue = false)]
		public bool? IsCustomEntity { get; set; }

		// Token: 0x17000A3B RID: 2619
		// (get) Token: 0x06002774 RID: 10100 RVA: 0x001EAA88 File Offset: 0x001E8C88
		// (set) Token: 0x06002775 RID: 10101 RVA: 0x001EAA90 File Offset: 0x001E8C90
		[DataMember(EmitDefaultValue = false)]
		public string QueryResults { get; set; }

		// Token: 0x17000A3C RID: 2620
		// (get) Token: 0x06002776 RID: 10102 RVA: 0x001EAA99 File Offset: 0x001E8C99
		// (set) Token: 0x06002777 RID: 10103 RVA: 0x001EAAA1 File Offset: 0x001E8CA1
		[DataMember(EmitDefaultValue = false)]
		public string ServiceName { get; set; }

		// Token: 0x17000A3D RID: 2621
		// (get) Token: 0x06002778 RID: 10104 RVA: 0x001EAAAA File Offset: 0x001E8CAA
		// (set) Token: 0x06002779 RID: 10105 RVA: 0x001EAAB2 File Offset: 0x001E8CB2
		[DataMember(EmitDefaultValue = false)]
		public Guid? ServiceContextId { get; set; }

		// Token: 0x17000A3E RID: 2622
		// (get) Token: 0x0600277A RID: 10106 RVA: 0x001EAABB File Offset: 0x001E8CBB
		// (set) Token: 0x0600277B RID: 10107 RVA: 0x001EAAC3 File Offset: 0x001E8CC3
		[DataMember(EmitDefaultValue = false)]
		public string ServiceContextIdType { get; set; }

		// Token: 0x17000A3F RID: 2623
		// (get) Token: 0x0600277C RID: 10108 RVA: 0x001EAACC File Offset: 0x001E8CCC
		// (set) Token: 0x0600277D RID: 10109 RVA: 0x001EAAD4 File Offset: 0x001E8CD4
		[DataMember(EmitDefaultValue = false)]
		public Guid? SystemUserId { get; set; }

		// Token: 0x17000A40 RID: 2624
		// (get) Token: 0x0600277E RID: 10110 RVA: 0x001EAADD File Offset: 0x001E8CDD
		// (set) Token: 0x0600277F RID: 10111 RVA: 0x001EAAE5 File Offset: 0x001E8CE5
		[DataMember(EmitDefaultValue = false)]
		public Guid? CorrelationId { get; set; }

		// Token: 0x06002780 RID: 10112 RVA: 0x001EAAEE File Offset: 0x001E8CEE
		public override void Initialize()
		{
			base.Initialize();
		}

		// Token: 0x06002781 RID: 10113 RVA: 0x001EAAF6 File Offset: 0x001E8CF6
		public override void Validate()
		{
			base.Validate();
		}

		// Token: 0x06002782 RID: 10114 RVA: 0x001EAAFE File Offset: 0x001E8CFE
		[OnDeserializing]
		private void OnDeserializing(StreamingContext context)
		{
			this.Initialize();
		}
	}
}
