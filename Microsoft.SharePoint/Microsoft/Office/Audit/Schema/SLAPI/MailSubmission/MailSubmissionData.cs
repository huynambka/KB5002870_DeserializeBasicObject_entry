using System;
using System.Collections.Generic;
using System.Runtime.Serialization;

namespace Microsoft.Office.Audit.Schema.SLAPI.MailSubmission
{
	// Token: 0x0200033F RID: 831
	[DataContract]
	public class MailSubmissionData : AuditRecord
	{
		// Token: 0x060027D5 RID: 10197 RVA: 0x001EAE08 File Offset: 0x001E9008
		public MailSubmissionData()
		{
			base.RecordType = AuditLogRecordType.MailSubmission;
			base.Workload = WorkloadType.SecurityComplianceCenter.ToString();
		}

		// Token: 0x17000A63 RID: 2659
		// (get) Token: 0x060027D6 RID: 10198 RVA: 0x001EAE2A File Offset: 0x001E902A
		// (set) Token: 0x060027D7 RID: 10199 RVA: 0x001EAE32 File Offset: 0x001E9032
		[DataMember(EmitDefaultValue = false)]
		public string SenderIP { get; set; }

		// Token: 0x17000A64 RID: 2660
		// (get) Token: 0x060027D8 RID: 10200 RVA: 0x001EAE3B File Offset: 0x001E903B
		// (set) Token: 0x060027D9 RID: 10201 RVA: 0x001EAE43 File Offset: 0x001E9043
		[DataMember(EmitDefaultValue = false)]
		public string Subject { get; set; }

		// Token: 0x17000A65 RID: 2661
		// (get) Token: 0x060027DA RID: 10202 RVA: 0x001EAE4C File Offset: 0x001E904C
		// (set) Token: 0x060027DB RID: 10203 RVA: 0x001EAE54 File Offset: 0x001E9054
		[DataMember(EmitDefaultValue = false)]
		public DateTime? MessageDate { get; set; }

		// Token: 0x17000A66 RID: 2662
		// (get) Token: 0x060027DC RID: 10204 RVA: 0x001EAE5D File Offset: 0x001E905D
		// (set) Token: 0x060027DD RID: 10205 RVA: 0x001EAE65 File Offset: 0x001E9065
		[DataMember(EmitDefaultValue = false)]
		public string Language { get; set; }

		// Token: 0x17000A67 RID: 2663
		// (get) Token: 0x060027DE RID: 10206 RVA: 0x001EAE6E File Offset: 0x001E906E
		// (set) Token: 0x060027DF RID: 10207 RVA: 0x001EAE76 File Offset: 0x001E9076
		[DataMember(EmitDefaultValue = false)]
		public long? BCLValue { get; set; }

		// Token: 0x17000A68 RID: 2664
		// (get) Token: 0x060027E0 RID: 10208 RVA: 0x001EAE7F File Offset: 0x001E907F
		// (set) Token: 0x060027E1 RID: 10209 RVA: 0x001EAE87 File Offset: 0x001E9087
		[DataMember(EmitDefaultValue = false)]
		public string P1Sender { get; set; }

		// Token: 0x17000A69 RID: 2665
		// (get) Token: 0x060027E2 RID: 10210 RVA: 0x001EAE90 File Offset: 0x001E9090
		// (set) Token: 0x060027E3 RID: 10211 RVA: 0x001EAE98 File Offset: 0x001E9098
		[DataMember(EmitDefaultValue = false)]
		public string P1SenderDomain { get; set; }

		// Token: 0x17000A6A RID: 2666
		// (get) Token: 0x060027E4 RID: 10212 RVA: 0x001EAEA1 File Offset: 0x001E90A1
		// (set) Token: 0x060027E5 RID: 10213 RVA: 0x001EAEA9 File Offset: 0x001E90A9
		[DataMember(EmitDefaultValue = false)]
		public string P2Sender { get; set; }

		// Token: 0x17000A6B RID: 2667
		// (get) Token: 0x060027E6 RID: 10214 RVA: 0x001EAEB2 File Offset: 0x001E90B2
		// (set) Token: 0x060027E7 RID: 10215 RVA: 0x001EAEBA File Offset: 0x001E90BA
		[DataMember(EmitDefaultValue = false)]
		public string P2SenderDomain { get; set; }

		// Token: 0x17000A6C RID: 2668
		// (get) Token: 0x060027E8 RID: 10216 RVA: 0x001EAEC3 File Offset: 0x001E90C3
		// (set) Token: 0x060027E9 RID: 10217 RVA: 0x001EAECB File Offset: 0x001E90CB
		[DataMember(EmitDefaultValue = false)]
		public List<string> Recipients { get; set; }

		// Token: 0x17000A6D RID: 2669
		// (get) Token: 0x060027EA RID: 10218 RVA: 0x001EAED4 File Offset: 0x001E90D4
		// (set) Token: 0x060027EB RID: 10219 RVA: 0x001EAEDC File Offset: 0x001E90DC
		[DataMember(EmitDefaultValue = false)]
		public int? FilterType { get; set; }

		// Token: 0x17000A6E RID: 2670
		// (get) Token: 0x060027EC RID: 10220 RVA: 0x001EAEE5 File Offset: 0x001E90E5
		// (set) Token: 0x060027ED RID: 10221 RVA: 0x001EAEED File Offset: 0x001E90ED
		[DataMember(EmitDefaultValue = false)]
		public DateTime? FilteringDate { get; set; }

		// Token: 0x17000A6F RID: 2671
		// (get) Token: 0x060027EE RID: 10222 RVA: 0x001EAEF6 File Offset: 0x001E90F6
		// (set) Token: 0x060027EF RID: 10223 RVA: 0x001EAEFE File Offset: 0x001E90FE
		[DataMember(EmitDefaultValue = false)]
		public int? SubmissionType { get; set; }

		// Token: 0x17000A70 RID: 2672
		// (get) Token: 0x060027F0 RID: 10224 RVA: 0x001EAF07 File Offset: 0x001E9107
		// (set) Token: 0x060027F1 RID: 10225 RVA: 0x001EAF0F File Offset: 0x001E910F
		[DataMember(EmitDefaultValue = false)]
		public List<NameValuePair> ExtendedProperties { get; set; }

		// Token: 0x060027F2 RID: 10226 RVA: 0x001EAF18 File Offset: 0x001E9118
		public override void Initialize()
		{
			base.Initialize();
		}

		// Token: 0x060027F3 RID: 10227 RVA: 0x001EAF20 File Offset: 0x001E9120
		public override void Validate()
		{
			base.Validate();
		}

		// Token: 0x060027F4 RID: 10228 RVA: 0x001EAF28 File Offset: 0x001E9128
		[OnDeserializing]
		private void OnDeserializing(StreamingContext context)
		{
			this.Initialize();
		}
	}
}
