using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics
{
	// Token: 0x02002AF6 RID: 10998
	internal sealed class WaitInfo : SqlExtendedEvent
	{
		// Token: 0x1700856E RID: 34158
		// (get) Token: 0x0601A766 RID: 108390 RVA: 0x009484F5 File Offset: 0x009466F5
		// (set) Token: 0x0601A767 RID: 108391 RVA: 0x009484FD File Offset: 0x009466FD
		public SqlosWaitTypes WaitType { get; set; }

		// Token: 0x1700856F RID: 34159
		// (get) Token: 0x0601A768 RID: 108392 RVA: 0x00948506 File Offset: 0x00946706
		// (set) Token: 0x0601A769 RID: 108393 RVA: 0x0094850E File Offset: 0x0094670E
		public SqlosEventOpcode Opcode { get; set; }

		// Token: 0x17008570 RID: 34160
		// (get) Token: 0x0601A76A RID: 108394 RVA: 0x00948517 File Offset: 0x00946717
		// (set) Token: 0x0601A76B RID: 108395 RVA: 0x0094851F File Offset: 0x0094671F
		public ulong Duration { get; set; }

		// Token: 0x17008571 RID: 34161
		// (get) Token: 0x0601A76C RID: 108396 RVA: 0x00948528 File Offset: 0x00946728
		// (set) Token: 0x0601A76D RID: 108397 RVA: 0x00948530 File Offset: 0x00946730
		public ulong MaxDuration { get; set; }

		// Token: 0x17008572 RID: 34162
		// (get) Token: 0x0601A76E RID: 108398 RVA: 0x00948539 File Offset: 0x00946739
		// (set) Token: 0x0601A76F RID: 108399 RVA: 0x00948541 File Offset: 0x00946741
		public ulong TotalDuration { get; set; }

		// Token: 0x17008573 RID: 34163
		// (get) Token: 0x0601A770 RID: 108400 RVA: 0x0094854A File Offset: 0x0094674A
		// (set) Token: 0x0601A771 RID: 108401 RVA: 0x00948552 File Offset: 0x00946752
		public ulong SignalDuration { get; set; }

		// Token: 0x17008574 RID: 34164
		// (get) Token: 0x0601A772 RID: 108402 RVA: 0x0094855B File Offset: 0x0094675B
		// (set) Token: 0x0601A773 RID: 108403 RVA: 0x00948563 File Offset: 0x00946763
		public ulong CompletedCount { get; set; }

		// Token: 0x17008575 RID: 34165
		// (get) Token: 0x0601A774 RID: 108404 RVA: 0x0094856C File Offset: 0x0094676C
		public override string EventName
		{
			get
			{
				return "sqlos.wait_info";
			}
		}

		// Token: 0x0601A775 RID: 108405 RVA: 0x00948574 File Offset: 0x00946774
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.WaitType = (SqlosWaitTypes)Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.Opcode = (SqlosEventOpcode)Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 2:
				this.Duration = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 3:
				this.MaxDuration = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 4:
				this.TotalDuration = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 5:
				this.SignalDuration = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 6:
				this.CompletedCount = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			default:
				return;
			}
		}
	}
}
