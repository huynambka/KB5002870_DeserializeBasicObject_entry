using System;
using System.Runtime.Serialization;

namespace Microsoft.Office.Audit.Schema.SkypeForBusiness
{
	// Token: 0x02000310 RID: 784
	[DataContract]
	public class SkypeForBusinessPSTNUsageAuditRecord : SkypeForBusinessBaseAuditRecord
	{
		// Token: 0x060025E3 RID: 9699 RVA: 0x001E9D09 File Offset: 0x001E7F09
		public SkypeForBusinessPSTNUsageAuditRecord()
		{
			base.RecordType = AuditLogRecordType.SkypeForBusinessPSTNUsage;
		}

		// Token: 0x170009A5 RID: 2469
		// (get) Token: 0x060025E4 RID: 9700 RVA: 0x001E9D19 File Offset: 0x001E7F19
		// (set) Token: 0x060025E5 RID: 9701 RVA: 0x001E9D21 File Offset: 0x001E7F21
		[DataMember(EmitDefaultValue = false)]
		public string TelephoneNumber { get; set; }

		// Token: 0x170009A6 RID: 2470
		// (get) Token: 0x060025E6 RID: 9702 RVA: 0x001E9D2A File Offset: 0x001E7F2A
		// (set) Token: 0x060025E7 RID: 9703 RVA: 0x001E9D32 File Offset: 0x001E7F32
		[DataMember(EmitDefaultValue = false)]
		public string CallID { get; set; }

		// Token: 0x170009A7 RID: 2471
		// (get) Token: 0x060025E8 RID: 9704 RVA: 0x001E9D3B File Offset: 0x001E7F3B
		// (set) Token: 0x060025E9 RID: 9705 RVA: 0x001E9D43 File Offset: 0x001E7F43
		[DataMember(EmitDefaultValue = false)]
		public string Location { get; set; }

		// Token: 0x170009A8 RID: 2472
		// (get) Token: 0x060025EA RID: 9706 RVA: 0x001E9D4C File Offset: 0x001E7F4C
		// (set) Token: 0x060025EB RID: 9707 RVA: 0x001E9D54 File Offset: 0x001E7F54
		[DataMember(EmitDefaultValue = false)]
		public string CallDuration { get; set; }

		// Token: 0x170009A9 RID: 2473
		// (get) Token: 0x060025EC RID: 9708 RVA: 0x001E9D5D File Offset: 0x001E7F5D
		// (set) Token: 0x060025ED RID: 9709 RVA: 0x001E9D65 File Offset: 0x001E7F65
		[DataMember(EmitDefaultValue = false)]
		public string Currency { get; set; }

		// Token: 0x170009AA RID: 2474
		// (get) Token: 0x060025EE RID: 9710 RVA: 0x001E9D6E File Offset: 0x001E7F6E
		// (set) Token: 0x060025EF RID: 9711 RVA: 0x001E9D76 File Offset: 0x001E7F76
		[DataMember(EmitDefaultValue = false)]
		public float? CallCharge { get; set; }

		// Token: 0x060025F0 RID: 9712 RVA: 0x001E9D7F File Offset: 0x001E7F7F
		public override void Initialize()
		{
			base.Initialize();
		}

		// Token: 0x060025F1 RID: 9713 RVA: 0x001E9D87 File Offset: 0x001E7F87
		public override void Validate()
		{
			base.Validate();
		}

		// Token: 0x060025F2 RID: 9714 RVA: 0x001E9D8F File Offset: 0x001E7F8F
		public override void Visit(IAuditRecordVisitor visitor)
		{
			visitor.Visit(this);
		}

		// Token: 0x060025F3 RID: 9715 RVA: 0x001E9D98 File Offset: 0x001E7F98
		[OnDeserializing]
		private void OnDeserializing(StreamingContext context)
		{
			this.Initialize();
		}
	}
}
