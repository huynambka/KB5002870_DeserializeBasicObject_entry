using System;
using System.Collections.Generic;
using System.Runtime.Serialization;

namespace Microsoft.Office.Audit.Schema.ThreatFinder
{
	// Token: 0x02000370 RID: 880
	[DataContract]
	public class ThreatFinderAuditRecord : AuditRecord
	{
		// Token: 0x06002995 RID: 10645 RVA: 0x001EBFA6 File Offset: 0x001EA1A6
		public ThreatFinderAuditRecord()
		{
			base.RecordType = AuditLogRecordType.ThreatFinder;
			base.Workload = WorkloadType.SecurityComplianceCenter.ToString();
		}

		// Token: 0x17000B07 RID: 2823
		// (get) Token: 0x06002996 RID: 10646 RVA: 0x001EBFC8 File Offset: 0x001EA1C8
		// (set) Token: 0x06002997 RID: 10647 RVA: 0x001EBFD0 File Offset: 0x001EA1D0
		[DataMember(EmitDefaultValue = false, IsRequired = true)]
		public string CampaignId { get; set; }

		// Token: 0x17000B08 RID: 2824
		// (get) Token: 0x06002998 RID: 10648 RVA: 0x001EBFD9 File Offset: 0x001EA1D9
		// (set) Token: 0x06002999 RID: 10649 RVA: 0x001EBFE1 File Offset: 0x001EA1E1
		[DataMember(EmitDefaultValue = false, IsRequired = true)]
		public string CampaignType { get; set; }

		// Token: 0x17000B09 RID: 2825
		// (get) Token: 0x0600299A RID: 10650 RVA: 0x001EBFEA File Offset: 0x001EA1EA
		// (set) Token: 0x0600299B RID: 10651 RVA: 0x001EBFF2 File Offset: 0x001EA1F2
		[DataMember(EmitDefaultValue = false, IsRequired = true)]
		public string DisplayName { get; set; }

		// Token: 0x17000B0A RID: 2826
		// (get) Token: 0x0600299C RID: 10652 RVA: 0x001EBFFB File Offset: 0x001EA1FB
		// (set) Token: 0x0600299D RID: 10653 RVA: 0x001EC003 File Offset: 0x001EA203
		[DataMember(IsRequired = true)]
		public DateTime CampaignInitiationTime { get; set; }

		// Token: 0x17000B0B RID: 2827
		// (get) Token: 0x0600299E RID: 10654 RVA: 0x001EC00C File Offset: 0x001EA20C
		// (set) Token: 0x0600299F RID: 10655 RVA: 0x001EC014 File Offset: 0x001EA214
		[DataMember(IsRequired = true)]
		public List<string> Recipients { get; set; }

		// Token: 0x060029A0 RID: 10656 RVA: 0x001EC01D File Offset: 0x001EA21D
		public override void Initialize()
		{
			base.Initialize();
		}

		// Token: 0x060029A1 RID: 10657 RVA: 0x001EC025 File Offset: 0x001EA225
		public override void Validate()
		{
			base.Validate();
		}

		// Token: 0x060029A2 RID: 10658 RVA: 0x001EC02D File Offset: 0x001EA22D
		public override void Visit(IAuditRecordVisitor visitor)
		{
			visitor.Visit(this);
		}

		// Token: 0x060029A3 RID: 10659 RVA: 0x001EC036 File Offset: 0x001EA236
		[OnDeserializing]
		private void OnDeserializing(StreamingContext context)
		{
			this.Initialize();
		}
	}
}
