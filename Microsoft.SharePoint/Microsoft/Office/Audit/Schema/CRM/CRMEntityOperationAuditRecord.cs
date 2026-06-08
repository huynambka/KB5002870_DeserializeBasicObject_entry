using System;
using System.Runtime.Serialization;

namespace Microsoft.Office.Audit.Schema.CRM
{
	// Token: 0x02000336 RID: 822
	[DataContract]
	public class CRMEntityOperationAuditRecord : CRMBaseAuditRecord
	{
		// Token: 0x06002742 RID: 10050 RVA: 0x001EA8D1 File Offset: 0x001E8AD1
		public CRMEntityOperationAuditRecord()
		{
			base.RecordType = AuditLogRecordType.CRM;
		}

		// Token: 0x17000A25 RID: 2597
		// (get) Token: 0x06002743 RID: 10051 RVA: 0x001EA8E1 File Offset: 0x001E8AE1
		// (set) Token: 0x06002744 RID: 10052 RVA: 0x001EA8E9 File Offset: 0x001E8AE9
		[DataMember(EmitDefaultValue = false)]
		public Guid? EntityId { get; set; }

		// Token: 0x17000A26 RID: 2598
		// (get) Token: 0x06002745 RID: 10053 RVA: 0x001EA8F2 File Offset: 0x001E8AF2
		// (set) Token: 0x06002746 RID: 10054 RVA: 0x001EA8FA File Offset: 0x001E8AFA
		[DataMember(EmitDefaultValue = false, IsRequired = true)]
		public string EntityName { get; set; }

		// Token: 0x17000A27 RID: 2599
		// (get) Token: 0x06002747 RID: 10055 RVA: 0x001EA903 File Offset: 0x001E8B03
		// (set) Token: 0x06002748 RID: 10056 RVA: 0x001EA90B File Offset: 0x001E8B0B
		[DataMember(EmitDefaultValue = false, IsRequired = true)]
		public string Message { get; set; }

		// Token: 0x17000A28 RID: 2600
		// (get) Token: 0x06002749 RID: 10057 RVA: 0x001EA914 File Offset: 0x001E8B14
		// (set) Token: 0x0600274A RID: 10058 RVA: 0x001EA91C File Offset: 0x001E8B1C
		[DataMember(EmitDefaultValue = false)]
		public string Query { get; set; }

		// Token: 0x17000A29 RID: 2601
		// (get) Token: 0x0600274B RID: 10059 RVA: 0x001EA925 File Offset: 0x001E8B25
		// (set) Token: 0x0600274C RID: 10060 RVA: 0x001EA92D File Offset: 0x001E8B2D
		[DataMember(EmitDefaultValue = false)]
		public string PrimaryFieldValue { get; set; }

		// Token: 0x17000A2A RID: 2602
		// (get) Token: 0x0600274D RID: 10061 RVA: 0x001EA936 File Offset: 0x001E8B36
		// (set) Token: 0x0600274E RID: 10062 RVA: 0x001EA93E File Offset: 0x001E8B3E
		[DataMember(EmitDefaultValue = false)]
		public string UserUpn { get; set; }

		// Token: 0x17000A2B RID: 2603
		// (get) Token: 0x0600274F RID: 10063 RVA: 0x001EA947 File Offset: 0x001E8B47
		// (set) Token: 0x06002750 RID: 10064 RVA: 0x001EA94F File Offset: 0x001E8B4F
		[DataMember(EmitDefaultValue = false)]
		public string OperationType { get; set; }

		// Token: 0x17000A2C RID: 2604
		// (get) Token: 0x06002751 RID: 10065 RVA: 0x001EA958 File Offset: 0x001E8B58
		// (set) Token: 0x06002752 RID: 10066 RVA: 0x001EA960 File Offset: 0x001E8B60
		[DataMember(EmitDefaultValue = false)]
		public bool? IsCustomEntity { get; set; }

		// Token: 0x17000A2D RID: 2605
		// (get) Token: 0x06002753 RID: 10067 RVA: 0x001EA969 File Offset: 0x001E8B69
		// (set) Token: 0x06002754 RID: 10068 RVA: 0x001EA971 File Offset: 0x001E8B71
		[DataMember(EmitDefaultValue = false)]
		public string QueryResults { get; set; }

		// Token: 0x17000A2E RID: 2606
		// (get) Token: 0x06002755 RID: 10069 RVA: 0x001EA97A File Offset: 0x001E8B7A
		// (set) Token: 0x06002756 RID: 10070 RVA: 0x001EA982 File Offset: 0x001E8B82
		[DataMember(EmitDefaultValue = false)]
		public string ServiceName { get; set; }

		// Token: 0x17000A2F RID: 2607
		// (get) Token: 0x06002757 RID: 10071 RVA: 0x001EA98B File Offset: 0x001E8B8B
		// (set) Token: 0x06002758 RID: 10072 RVA: 0x001EA993 File Offset: 0x001E8B93
		[DataMember(EmitDefaultValue = false)]
		public Guid? ServiceContextId { get; set; }

		// Token: 0x17000A30 RID: 2608
		// (get) Token: 0x06002759 RID: 10073 RVA: 0x001EA99C File Offset: 0x001E8B9C
		// (set) Token: 0x0600275A RID: 10074 RVA: 0x001EA9A4 File Offset: 0x001E8BA4
		[DataMember(EmitDefaultValue = false)]
		public string ServiceContextIdType { get; set; }

		// Token: 0x17000A31 RID: 2609
		// (get) Token: 0x0600275B RID: 10075 RVA: 0x001EA9AD File Offset: 0x001E8BAD
		// (set) Token: 0x0600275C RID: 10076 RVA: 0x001EA9B5 File Offset: 0x001E8BB5
		[DataMember(EmitDefaultValue = false)]
		public Guid? SystemUserId { get; set; }

		// Token: 0x17000A32 RID: 2610
		// (get) Token: 0x0600275D RID: 10077 RVA: 0x001EA9BE File Offset: 0x001E8BBE
		// (set) Token: 0x0600275E RID: 10078 RVA: 0x001EA9C6 File Offset: 0x001E8BC6
		[DataMember(EmitDefaultValue = false)]
		public Guid? CorrelationId { get; set; }

		// Token: 0x0600275F RID: 10079 RVA: 0x001EA9CF File Offset: 0x001E8BCF
		public override void Initialize()
		{
			base.Initialize();
		}

		// Token: 0x06002760 RID: 10080 RVA: 0x001EA9D7 File Offset: 0x001E8BD7
		public override void Validate()
		{
			base.Validate();
		}

		// Token: 0x06002761 RID: 10081 RVA: 0x001EA9DF File Offset: 0x001E8BDF
		public override void Visit(IAuditRecordVisitor visitor)
		{
			visitor.Visit(this);
		}

		// Token: 0x06002762 RID: 10082 RVA: 0x001EA9E8 File Offset: 0x001E8BE8
		[OnDeserializing]
		private void OnDeserializing(StreamingContext context)
		{
			this.Initialize();
		}
	}
}
