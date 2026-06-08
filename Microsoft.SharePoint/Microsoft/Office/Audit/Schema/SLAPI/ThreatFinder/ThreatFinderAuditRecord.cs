using System;
using System.Collections.Generic;
using System.Runtime.Serialization;

namespace Microsoft.Office.Audit.Schema.SLAPI.ThreatFinder
{
	// Token: 0x02000371 RID: 881
	[DataContract]
	public class ThreatFinderAuditRecord : AuditRecord
	{
		// Token: 0x060029A4 RID: 10660 RVA: 0x001EC03E File Offset: 0x001EA23E
		public ThreatFinderAuditRecord()
		{
			base.RecordType = AuditLogRecordType.ThreatFinder;
			base.Workload = WorkloadType.SecurityComplianceCenter.ToString();
		}

		// Token: 0x17000B0C RID: 2828
		// (get) Token: 0x060029A5 RID: 10661 RVA: 0x001EC060 File Offset: 0x001EA260
		// (set) Token: 0x060029A6 RID: 10662 RVA: 0x001EC068 File Offset: 0x001EA268
		[DataMember(EmitDefaultValue = false, IsRequired = true)]
		public string CampaignId { get; set; }

		// Token: 0x17000B0D RID: 2829
		// (get) Token: 0x060029A7 RID: 10663 RVA: 0x001EC071 File Offset: 0x001EA271
		// (set) Token: 0x060029A8 RID: 10664 RVA: 0x001EC079 File Offset: 0x001EA279
		[DataMember(EmitDefaultValue = false, IsRequired = true)]
		public string CampaignType { get; set; }

		// Token: 0x17000B0E RID: 2830
		// (get) Token: 0x060029A9 RID: 10665 RVA: 0x001EC082 File Offset: 0x001EA282
		// (set) Token: 0x060029AA RID: 10666 RVA: 0x001EC08A File Offset: 0x001EA28A
		[DataMember(EmitDefaultValue = false, IsRequired = true)]
		public string DisplayName { get; set; }

		// Token: 0x17000B0F RID: 2831
		// (get) Token: 0x060029AB RID: 10667 RVA: 0x001EC093 File Offset: 0x001EA293
		// (set) Token: 0x060029AC RID: 10668 RVA: 0x001EC09B File Offset: 0x001EA29B
		[DataMember(IsRequired = true)]
		public DateTime CampaignInitiationTime { get; set; }

		// Token: 0x17000B10 RID: 2832
		// (get) Token: 0x060029AD RID: 10669 RVA: 0x001EC0A4 File Offset: 0x001EA2A4
		// (set) Token: 0x060029AE RID: 10670 RVA: 0x001EC0AC File Offset: 0x001EA2AC
		[DataMember(IsRequired = true)]
		public List<string> Recipients { get; set; }

		// Token: 0x060029AF RID: 10671 RVA: 0x001EC0B5 File Offset: 0x001EA2B5
		public override void Initialize()
		{
			base.Initialize();
		}

		// Token: 0x060029B0 RID: 10672 RVA: 0x001EC0BD File Offset: 0x001EA2BD
		public override void Validate()
		{
			base.Validate();
		}

		// Token: 0x060029B1 RID: 10673 RVA: 0x001EC0C5 File Offset: 0x001EA2C5
		[OnDeserializing]
		private void OnDeserializing(StreamingContext context)
		{
			this.Initialize();
		}
	}
}
