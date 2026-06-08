using System;
using System.Collections.Generic;
using System.Runtime.Serialization;

namespace Microsoft.Office.Audit.Schema.MailSubmission
{
	// Token: 0x0200033A RID: 826
	[DataContract]
	public class MailSubmissionData : AuditRecord
	{
		// Token: 0x060027B4 RID: 10164 RVA: 0x001EACD7 File Offset: 0x001E8ED7
		public MailSubmissionData()
		{
			base.RecordType = AuditLogRecordType.MailSubmission;
			base.Workload = WorkloadType.SecurityComplianceCenter.ToString();
		}

		// Token: 0x17000A55 RID: 2645
		// (get) Token: 0x060027B5 RID: 10165 RVA: 0x001EACF9 File Offset: 0x001E8EF9
		// (set) Token: 0x060027B6 RID: 10166 RVA: 0x001EAD01 File Offset: 0x001E8F01
		[DataMember(EmitDefaultValue = false)]
		public string SenderIP { get; set; }

		// Token: 0x17000A56 RID: 2646
		// (get) Token: 0x060027B7 RID: 10167 RVA: 0x001EAD0A File Offset: 0x001E8F0A
		// (set) Token: 0x060027B8 RID: 10168 RVA: 0x001EAD12 File Offset: 0x001E8F12
		[DataMember(EmitDefaultValue = false)]
		public string Subject { get; set; }

		// Token: 0x17000A57 RID: 2647
		// (get) Token: 0x060027B9 RID: 10169 RVA: 0x001EAD1B File Offset: 0x001E8F1B
		// (set) Token: 0x060027BA RID: 10170 RVA: 0x001EAD23 File Offset: 0x001E8F23
		[DataMember(EmitDefaultValue = false)]
		public DateTime? MessageDate { get; set; }

		// Token: 0x17000A58 RID: 2648
		// (get) Token: 0x060027BB RID: 10171 RVA: 0x001EAD2C File Offset: 0x001E8F2C
		// (set) Token: 0x060027BC RID: 10172 RVA: 0x001EAD34 File Offset: 0x001E8F34
		[DataMember(EmitDefaultValue = false)]
		public string Language { get; set; }

		// Token: 0x17000A59 RID: 2649
		// (get) Token: 0x060027BD RID: 10173 RVA: 0x001EAD3D File Offset: 0x001E8F3D
		// (set) Token: 0x060027BE RID: 10174 RVA: 0x001EAD45 File Offset: 0x001E8F45
		[DataMember(EmitDefaultValue = false)]
		public long? BCLValue { get; set; }

		// Token: 0x17000A5A RID: 2650
		// (get) Token: 0x060027BF RID: 10175 RVA: 0x001EAD4E File Offset: 0x001E8F4E
		// (set) Token: 0x060027C0 RID: 10176 RVA: 0x001EAD56 File Offset: 0x001E8F56
		[DataMember(EmitDefaultValue = false)]
		public string P1Sender { get; set; }

		// Token: 0x17000A5B RID: 2651
		// (get) Token: 0x060027C1 RID: 10177 RVA: 0x001EAD5F File Offset: 0x001E8F5F
		// (set) Token: 0x060027C2 RID: 10178 RVA: 0x001EAD67 File Offset: 0x001E8F67
		[DataMember(EmitDefaultValue = false)]
		public string P1SenderDomain { get; set; }

		// Token: 0x17000A5C RID: 2652
		// (get) Token: 0x060027C3 RID: 10179 RVA: 0x001EAD70 File Offset: 0x001E8F70
		// (set) Token: 0x060027C4 RID: 10180 RVA: 0x001EAD78 File Offset: 0x001E8F78
		[DataMember(EmitDefaultValue = false)]
		public string P2Sender { get; set; }

		// Token: 0x17000A5D RID: 2653
		// (get) Token: 0x060027C5 RID: 10181 RVA: 0x001EAD81 File Offset: 0x001E8F81
		// (set) Token: 0x060027C6 RID: 10182 RVA: 0x001EAD89 File Offset: 0x001E8F89
		[DataMember(EmitDefaultValue = false)]
		public string P2SenderDomain { get; set; }

		// Token: 0x17000A5E RID: 2654
		// (get) Token: 0x060027C7 RID: 10183 RVA: 0x001EAD92 File Offset: 0x001E8F92
		// (set) Token: 0x060027C8 RID: 10184 RVA: 0x001EAD9A File Offset: 0x001E8F9A
		[DataMember(EmitDefaultValue = false)]
		public List<string> Recipients { get; set; }

		// Token: 0x17000A5F RID: 2655
		// (get) Token: 0x060027C9 RID: 10185 RVA: 0x001EADA3 File Offset: 0x001E8FA3
		// (set) Token: 0x060027CA RID: 10186 RVA: 0x001EADAB File Offset: 0x001E8FAB
		[DataMember(EmitDefaultValue = false)]
		public int? FilterType { get; set; }

		// Token: 0x17000A60 RID: 2656
		// (get) Token: 0x060027CB RID: 10187 RVA: 0x001EADB4 File Offset: 0x001E8FB4
		// (set) Token: 0x060027CC RID: 10188 RVA: 0x001EADBC File Offset: 0x001E8FBC
		[DataMember(EmitDefaultValue = false)]
		public DateTime? FilteringDate { get; set; }

		// Token: 0x17000A61 RID: 2657
		// (get) Token: 0x060027CD RID: 10189 RVA: 0x001EADC5 File Offset: 0x001E8FC5
		// (set) Token: 0x060027CE RID: 10190 RVA: 0x001EADCD File Offset: 0x001E8FCD
		[DataMember(EmitDefaultValue = false)]
		public int? SubmissionType { get; set; }

		// Token: 0x17000A62 RID: 2658
		// (get) Token: 0x060027CF RID: 10191 RVA: 0x001EADD6 File Offset: 0x001E8FD6
		// (set) Token: 0x060027D0 RID: 10192 RVA: 0x001EADDE File Offset: 0x001E8FDE
		[DataMember(EmitDefaultValue = false)]
		public List<NameValuePair> ExtendedProperties { get; set; }

		// Token: 0x060027D1 RID: 10193 RVA: 0x001EADE7 File Offset: 0x001E8FE7
		public override void Initialize()
		{
			base.Initialize();
		}

		// Token: 0x060027D2 RID: 10194 RVA: 0x001EADEF File Offset: 0x001E8FEF
		public override void Validate()
		{
			base.Validate();
		}

		// Token: 0x060027D3 RID: 10195 RVA: 0x001EADF7 File Offset: 0x001E8FF7
		public override void Visit(IAuditRecordVisitor visitor)
		{
			visitor.Visit(this);
		}

		// Token: 0x060027D4 RID: 10196 RVA: 0x001EAE00 File Offset: 0x001E9000
		[OnDeserializing]
		private void OnDeserializing(StreamingContext context)
		{
			this.Initialize();
		}
	}
}
