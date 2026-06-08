using System;
using System.Collections.Generic;
using System.Runtime.Serialization;

namespace Microsoft.Office.Audit.Schema.SLAPI.ThreatIntelligence
{
	// Token: 0x02000374 RID: 884
	[DataContract]
	public class ThreatIntelligenceMailData : AuditRecord
	{
		// Token: 0x060029DB RID: 10715 RVA: 0x001EC234 File Offset: 0x001EA434
		public ThreatIntelligenceMailData()
		{
			base.RecordType = AuditLogRecordType.ThreatIntelligence;
			base.Workload = WorkloadType.ThreatIntelligence.ToString();
		}

		// Token: 0x17000B21 RID: 2849
		// (get) Token: 0x060029DC RID: 10716 RVA: 0x001EC256 File Offset: 0x001EA456
		// (set) Token: 0x060029DD RID: 10717 RVA: 0x001EC25E File Offset: 0x001EA45E
		[DataMember(EmitDefaultValue = false)]
		public Guid? NetworkMessageId { get; set; }

		// Token: 0x17000B22 RID: 2850
		// (get) Token: 0x060029DE RID: 10718 RVA: 0x001EC267 File Offset: 0x001EA467
		// (set) Token: 0x060029DF RID: 10719 RVA: 0x001EC26F File Offset: 0x001EA46F
		[DataMember(EmitDefaultValue = false)]
		public string InternetMessageId { get; set; }

		// Token: 0x17000B23 RID: 2851
		// (get) Token: 0x060029E0 RID: 10720 RVA: 0x001EC278 File Offset: 0x001EA478
		// (set) Token: 0x060029E1 RID: 10721 RVA: 0x001EC280 File Offset: 0x001EA480
		[DataMember(EmitDefaultValue = false)]
		public List<AttachmentData> AttachmentData { get; set; }

		// Token: 0x17000B24 RID: 2852
		// (get) Token: 0x060029E2 RID: 10722 RVA: 0x001EC289 File Offset: 0x001EA489
		// (set) Token: 0x060029E3 RID: 10723 RVA: 0x001EC291 File Offset: 0x001EA491
		[DataMember(EmitDefaultValue = false)]
		public List<string> Recipients { get; set; }

		// Token: 0x17000B25 RID: 2853
		// (get) Token: 0x060029E4 RID: 10724 RVA: 0x001EC29A File Offset: 0x001EA49A
		// (set) Token: 0x060029E5 RID: 10725 RVA: 0x001EC2A2 File Offset: 0x001EA4A2
		[DataMember(EmitDefaultValue = false)]
		public string Subject { get; set; }

		// Token: 0x17000B26 RID: 2854
		// (get) Token: 0x060029E6 RID: 10726 RVA: 0x001EC2AB File Offset: 0x001EA4AB
		// (set) Token: 0x060029E7 RID: 10727 RVA: 0x001EC2B3 File Offset: 0x001EA4B3
		[DataMember(EmitDefaultValue = false)]
		public DateTime? MessageTime { get; set; }

		// Token: 0x17000B27 RID: 2855
		// (get) Token: 0x060029E8 RID: 10728 RVA: 0x001EC2BC File Offset: 0x001EA4BC
		// (set) Token: 0x060029E9 RID: 10729 RVA: 0x001EC2C4 File Offset: 0x001EA4C4
		[DataMember(EmitDefaultValue = false)]
		public string Verdict { get; set; }

		// Token: 0x17000B28 RID: 2856
		// (get) Token: 0x060029EA RID: 10730 RVA: 0x001EC2CD File Offset: 0x001EA4CD
		// (set) Token: 0x060029EB RID: 10731 RVA: 0x001EC2D5 File Offset: 0x001EA4D5
		[DataMember(EmitDefaultValue = false)]
		public string P1Sender { get; set; }

		// Token: 0x17000B29 RID: 2857
		// (get) Token: 0x060029EC RID: 10732 RVA: 0x001EC2DE File Offset: 0x001EA4DE
		// (set) Token: 0x060029ED RID: 10733 RVA: 0x001EC2E6 File Offset: 0x001EA4E6
		[DataMember(EmitDefaultValue = false)]
		public string SenderIp { get; set; }

		// Token: 0x17000B2A RID: 2858
		// (get) Token: 0x060029EE RID: 10734 RVA: 0x001EC2EF File Offset: 0x001EA4EF
		// (set) Token: 0x060029EF RID: 10735 RVA: 0x001EC2F7 File Offset: 0x001EA4F7
		[DataMember(EmitDefaultValue = false)]
		public string DetectionType { get; set; }

		// Token: 0x060029F0 RID: 10736 RVA: 0x001EC300 File Offset: 0x001EA500
		public override void Initialize()
		{
			base.Initialize();
		}

		// Token: 0x060029F1 RID: 10737 RVA: 0x001EC308 File Offset: 0x001EA508
		public override void Validate()
		{
			base.Validate();
		}

		// Token: 0x060029F2 RID: 10738 RVA: 0x001EC310 File Offset: 0x001EA510
		[OnDeserializing]
		private void OnDeserializing(StreamingContext context)
		{
			this.Initialize();
		}
	}
}
