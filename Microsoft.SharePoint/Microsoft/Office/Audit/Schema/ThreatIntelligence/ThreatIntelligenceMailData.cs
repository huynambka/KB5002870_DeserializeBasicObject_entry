using System;
using System.Collections.Generic;
using System.Runtime.Serialization;

namespace Microsoft.Office.Audit.Schema.ThreatIntelligence
{
	// Token: 0x02000372 RID: 882
	[DataContract]
	public class ThreatIntelligenceMailData : AuditRecord
	{
		// Token: 0x060029B2 RID: 10674 RVA: 0x001EC0CD File Offset: 0x001EA2CD
		public ThreatIntelligenceMailData()
		{
			base.RecordType = AuditLogRecordType.ThreatIntelligence;
			base.Workload = WorkloadType.ThreatIntelligence.ToString();
		}

		// Token: 0x17000B11 RID: 2833
		// (get) Token: 0x060029B3 RID: 10675 RVA: 0x001EC0EF File Offset: 0x001EA2EF
		// (set) Token: 0x060029B4 RID: 10676 RVA: 0x001EC0F7 File Offset: 0x001EA2F7
		[DataMember(EmitDefaultValue = false)]
		public Guid? NetworkMessageId { get; set; }

		// Token: 0x17000B12 RID: 2834
		// (get) Token: 0x060029B5 RID: 10677 RVA: 0x001EC100 File Offset: 0x001EA300
		// (set) Token: 0x060029B6 RID: 10678 RVA: 0x001EC108 File Offset: 0x001EA308
		[DataMember(EmitDefaultValue = false)]
		public string InternetMessageId { get; set; }

		// Token: 0x17000B13 RID: 2835
		// (get) Token: 0x060029B7 RID: 10679 RVA: 0x001EC111 File Offset: 0x001EA311
		// (set) Token: 0x060029B8 RID: 10680 RVA: 0x001EC119 File Offset: 0x001EA319
		[DataMember(EmitDefaultValue = false)]
		public List<AttachmentData> AttachmentData { get; set; }

		// Token: 0x17000B14 RID: 2836
		// (get) Token: 0x060029B9 RID: 10681 RVA: 0x001EC122 File Offset: 0x001EA322
		// (set) Token: 0x060029BA RID: 10682 RVA: 0x001EC12A File Offset: 0x001EA32A
		[DataMember(EmitDefaultValue = false)]
		public List<string> Recipients { get; set; }

		// Token: 0x17000B15 RID: 2837
		// (get) Token: 0x060029BB RID: 10683 RVA: 0x001EC133 File Offset: 0x001EA333
		// (set) Token: 0x060029BC RID: 10684 RVA: 0x001EC13B File Offset: 0x001EA33B
		[DataMember(EmitDefaultValue = false)]
		public string Subject { get; set; }

		// Token: 0x17000B16 RID: 2838
		// (get) Token: 0x060029BD RID: 10685 RVA: 0x001EC144 File Offset: 0x001EA344
		// (set) Token: 0x060029BE RID: 10686 RVA: 0x001EC14C File Offset: 0x001EA34C
		[DataMember(EmitDefaultValue = false)]
		public DateTime? MessageTime { get; set; }

		// Token: 0x17000B17 RID: 2839
		// (get) Token: 0x060029BF RID: 10687 RVA: 0x001EC155 File Offset: 0x001EA355
		// (set) Token: 0x060029C0 RID: 10688 RVA: 0x001EC15D File Offset: 0x001EA35D
		[DataMember(EmitDefaultValue = false)]
		public string Verdict { get; set; }

		// Token: 0x17000B18 RID: 2840
		// (get) Token: 0x060029C1 RID: 10689 RVA: 0x001EC166 File Offset: 0x001EA366
		// (set) Token: 0x060029C2 RID: 10690 RVA: 0x001EC16E File Offset: 0x001EA36E
		[DataMember(EmitDefaultValue = false)]
		public string P1Sender { get; set; }

		// Token: 0x17000B19 RID: 2841
		// (get) Token: 0x060029C3 RID: 10691 RVA: 0x001EC177 File Offset: 0x001EA377
		// (set) Token: 0x060029C4 RID: 10692 RVA: 0x001EC17F File Offset: 0x001EA37F
		[DataMember(EmitDefaultValue = false)]
		public string SenderIp { get; set; }

		// Token: 0x17000B1A RID: 2842
		// (get) Token: 0x060029C5 RID: 10693 RVA: 0x001EC188 File Offset: 0x001EA388
		// (set) Token: 0x060029C6 RID: 10694 RVA: 0x001EC190 File Offset: 0x001EA390
		[DataMember(EmitDefaultValue = false)]
		public string DetectionType { get; set; }

		// Token: 0x060029C7 RID: 10695 RVA: 0x001EC199 File Offset: 0x001EA399
		public override void Initialize()
		{
			base.Initialize();
		}

		// Token: 0x060029C8 RID: 10696 RVA: 0x001EC1A1 File Offset: 0x001EA3A1
		public override void Validate()
		{
			base.Validate();
		}

		// Token: 0x060029C9 RID: 10697 RVA: 0x001EC1A9 File Offset: 0x001EA3A9
		public override void Visit(IAuditRecordVisitor visitor)
		{
			visitor.Visit(this);
		}

		// Token: 0x060029CA RID: 10698 RVA: 0x001EC1B2 File Offset: 0x001EA3B2
		[OnDeserializing]
		private void OnDeserializing(StreamingContext context)
		{
			this.Initialize();
		}
	}
}
