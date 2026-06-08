using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x02002984 RID: 10628
	internal sealed class IoaffScanWorkerEnd : SqlDenaliExtendedEvent
	{
		// Token: 0x17007DA7 RID: 32167
		// (get) Token: 0x060196A5 RID: 104101 RVA: 0x00936449 File Offset: 0x00934649
		// (set) Token: 0x060196A6 RID: 104102 RVA: 0x00936451 File Offset: 0x00934651
		public ulong Timestamp { get; set; }

		// Token: 0x17007DA8 RID: 32168
		// (get) Token: 0x060196A7 RID: 104103 RVA: 0x0093645A File Offset: 0x0093465A
		// (set) Token: 0x060196A8 RID: 104104 RVA: 0x00936462 File Offset: 0x00934662
		public string RangeGenerator { get; set; }

		// Token: 0x17007DA9 RID: 32169
		// (get) Token: 0x060196A9 RID: 104105 RVA: 0x0093646B File Offset: 0x0093466B
		// (set) Token: 0x060196AA RID: 104106 RVA: 0x00936473 File Offset: 0x00934673
		public uint WorkerId { get; set; }

		// Token: 0x17007DAA RID: 32170
		// (get) Token: 0x060196AB RID: 104107 RVA: 0x0093647C File Offset: 0x0093467C
		// (set) Token: 0x060196AC RID: 104108 RVA: 0x00936484 File Offset: 0x00934684
		public long TotalPagesRead { get; set; }

		// Token: 0x17007DAB RID: 32171
		// (get) Token: 0x060196AD RID: 104109 RVA: 0x0093648D File Offset: 0x0093468D
		// (set) Token: 0x060196AE RID: 104110 RVA: 0x00936495 File Offset: 0x00934695
		public long TotalPagesProcessed { get; set; }

		// Token: 0x17007DAC RID: 32172
		// (get) Token: 0x060196AF RID: 104111 RVA: 0x0093649E File Offset: 0x0093469E
		// (set) Token: 0x060196B0 RID: 104112 RVA: 0x009364A6 File Offset: 0x009346A6
		public long TotalRangesProcessed { get; set; }

		// Token: 0x17007DAD RID: 32173
		// (get) Token: 0x060196B1 RID: 104113 RVA: 0x009364AF File Offset: 0x009346AF
		// (set) Token: 0x060196B2 RID: 104114 RVA: 0x009364B7 File Offset: 0x009346B7
		public long TotalRangesGeneratedForLocal { get; set; }

		// Token: 0x17007DAE RID: 32174
		// (get) Token: 0x060196B3 RID: 104115 RVA: 0x009364C0 File Offset: 0x009346C0
		// (set) Token: 0x060196B4 RID: 104116 RVA: 0x009364C8 File Offset: 0x009346C8
		public long TotalRangesGeneratedForRemote { get; set; }

		// Token: 0x17007DAF RID: 32175
		// (get) Token: 0x060196B5 RID: 104117 RVA: 0x009364D1 File Offset: 0x009346D1
		// (set) Token: 0x060196B6 RID: 104118 RVA: 0x009364D9 File Offset: 0x009346D9
		public long TotalRangesLocalRebalancedToThis { get; set; }

		// Token: 0x17007DB0 RID: 32176
		// (get) Token: 0x060196B7 RID: 104119 RVA: 0x009364E2 File Offset: 0x009346E2
		// (set) Token: 0x060196B8 RID: 104120 RVA: 0x009364EA File Offset: 0x009346EA
		public long TotalRangesRemoteRebalancedToThis { get; set; }

		// Token: 0x17007DB1 RID: 32177
		// (get) Token: 0x060196B9 RID: 104121 RVA: 0x009364F3 File Offset: 0x009346F3
		// (set) Token: 0x060196BA RID: 104122 RVA: 0x009364FB File Offset: 0x009346FB
		public long TotalPagesLocalRebalancedToThis { get; set; }

		// Token: 0x17007DB2 RID: 32178
		// (get) Token: 0x060196BB RID: 104123 RVA: 0x00936504 File Offset: 0x00934704
		// (set) Token: 0x060196BC RID: 104124 RVA: 0x0093650C File Offset: 0x0093470C
		public long TotalPagesRemoteRebalancedToThis { get; set; }

		// Token: 0x17007DB3 RID: 32179
		// (get) Token: 0x060196BD RID: 104125 RVA: 0x00936515 File Offset: 0x00934715
		// (set) Token: 0x060196BE RID: 104126 RVA: 0x0093651D File Offset: 0x0093471D
		public long TotalRangesLocalRebalancedFromThis { get; set; }

		// Token: 0x17007DB4 RID: 32180
		// (get) Token: 0x060196BF RID: 104127 RVA: 0x00936526 File Offset: 0x00934726
		// (set) Token: 0x060196C0 RID: 104128 RVA: 0x0093652E File Offset: 0x0093472E
		public long TotalRangesRemoteRebalancedFromThis { get; set; }

		// Token: 0x17007DB5 RID: 32181
		// (get) Token: 0x060196C1 RID: 104129 RVA: 0x00936537 File Offset: 0x00934737
		// (set) Token: 0x060196C2 RID: 104130 RVA: 0x0093653F File Offset: 0x0093473F
		public long TotalPagesLocalRebalancedFromThis { get; set; }

		// Token: 0x17007DB6 RID: 32182
		// (get) Token: 0x060196C3 RID: 104131 RVA: 0x00936548 File Offset: 0x00934748
		// (set) Token: 0x060196C4 RID: 104132 RVA: 0x00936550 File Offset: 0x00934750
		public long TotalPagesRemoteRebalancedFromThis { get; set; }

		// Token: 0x17007DB7 RID: 32183
		// (get) Token: 0x060196C5 RID: 104133 RVA: 0x00936559 File Offset: 0x00934759
		// (set) Token: 0x060196C6 RID: 104134 RVA: 0x00936561 File Offset: 0x00934761
		public ulong TotalTimeMs { get; set; }

		// Token: 0x17007DB8 RID: 32184
		// (get) Token: 0x060196C7 RID: 104135 RVA: 0x0093656A File Offset: 0x0093476A
		public override string EventName
		{
			get
			{
				return "sqlserver.ioaff_scan_worker_end";
			}
		}

		// Token: 0x060196C8 RID: 104136 RVA: 0x00936574 File Offset: 0x00934774
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.Timestamp = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.RangeGenerator = value;
				return;
			case 2:
				this.WorkerId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 3:
				this.TotalPagesRead = Convert.ToInt64(value, CultureInfo.InvariantCulture);
				return;
			case 4:
				this.TotalPagesProcessed = Convert.ToInt64(value, CultureInfo.InvariantCulture);
				return;
			case 5:
				this.TotalRangesProcessed = Convert.ToInt64(value, CultureInfo.InvariantCulture);
				return;
			case 6:
				this.TotalRangesGeneratedForLocal = Convert.ToInt64(value, CultureInfo.InvariantCulture);
				return;
			case 7:
				this.TotalRangesGeneratedForRemote = Convert.ToInt64(value, CultureInfo.InvariantCulture);
				return;
			case 8:
				this.TotalRangesLocalRebalancedToThis = Convert.ToInt64(value, CultureInfo.InvariantCulture);
				return;
			case 9:
				this.TotalRangesRemoteRebalancedToThis = Convert.ToInt64(value, CultureInfo.InvariantCulture);
				return;
			case 10:
				this.TotalPagesLocalRebalancedToThis = Convert.ToInt64(value, CultureInfo.InvariantCulture);
				return;
			case 11:
				this.TotalPagesRemoteRebalancedToThis = Convert.ToInt64(value, CultureInfo.InvariantCulture);
				return;
			case 12:
				this.TotalRangesLocalRebalancedFromThis = Convert.ToInt64(value, CultureInfo.InvariantCulture);
				return;
			case 13:
				this.TotalRangesRemoteRebalancedFromThis = Convert.ToInt64(value, CultureInfo.InvariantCulture);
				return;
			case 14:
				this.TotalPagesLocalRebalancedFromThis = Convert.ToInt64(value, CultureInfo.InvariantCulture);
				return;
			case 15:
				this.TotalPagesRemoteRebalancedFromThis = Convert.ToInt64(value, CultureInfo.InvariantCulture);
				return;
			case 16:
				this.TotalTimeMs = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			default:
				return;
			}
		}
	}
}
