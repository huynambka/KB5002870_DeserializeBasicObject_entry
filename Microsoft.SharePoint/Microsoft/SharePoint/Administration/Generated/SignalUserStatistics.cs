using System;
using Cil;

namespace Microsoft.SharePoint.Administration.Generated
{
	// Token: 0x020000E0 RID: 224
	internal class SignalUserStatistics : BaseSlapiEvent
	{
		// Token: 0x170001EC RID: 492
		// (get) Token: 0x060007FB RID: 2043 RVA: 0x00088658 File Offset: 0x00086858
		// (set) Token: 0x060007FC RID: 2044 RVA: 0x00088660 File Offset: 0x00086860
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public int NumberOfUsers { get; private set; }

		// Token: 0x170001ED RID: 493
		// (get) Token: 0x060007FD RID: 2045 RVA: 0x00088669 File Offset: 0x00086869
		// (set) Token: 0x060007FE RID: 2046 RVA: 0x00088671 File Offset: 0x00086871
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public int NumberOfSignals { get; private set; }

		// Token: 0x170001EE RID: 494
		// (get) Token: 0x060007FF RID: 2047 RVA: 0x0008867A File Offset: 0x0008687A
		// (set) Token: 0x06000800 RID: 2048 RVA: 0x00088682 File Offset: 0x00086882
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public int MaxSignalsPerUser { get; private set; }

		// Token: 0x170001EF RID: 495
		// (get) Token: 0x06000801 RID: 2049 RVA: 0x0008868B File Offset: 0x0008688B
		// (set) Token: 0x06000802 RID: 2050 RVA: 0x00088693 File Offset: 0x00086893
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public int MinSignalsPerUser { get; private set; }

		// Token: 0x170001F0 RID: 496
		// (get) Token: 0x06000803 RID: 2051 RVA: 0x0008869C File Offset: 0x0008689C
		// (set) Token: 0x06000804 RID: 2052 RVA: 0x000886A4 File Offset: 0x000868A4
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public double AvgSignalsPerUser { get; private set; }

		// Token: 0x06000805 RID: 2053 RVA: 0x000886B0 File Offset: 0x000868B0
		public SignalUserStatistics(SPLogEventUsageEntry entry)
			: base(entry)
		{
			object obj;
			if (entry.CustomProperties.TryGetValue("NumberOfUsers", out obj) && obj is int)
			{
				this.NumberOfUsers = (int)obj;
			}
			if (entry.CustomProperties.TryGetValue("NumberOfSignals", out obj) && obj is int)
			{
				this.NumberOfSignals = (int)obj;
			}
			if (entry.CustomProperties.TryGetValue("MaxSignalsPerUser", out obj) && obj is int)
			{
				this.MaxSignalsPerUser = (int)obj;
			}
			if (entry.CustomProperties.TryGetValue("MinSignalsPerUser", out obj) && obj is int)
			{
				this.MinSignalsPerUser = (int)obj;
			}
			if (entry.CustomProperties.TryGetValue("AvgSignalsPerUser", out obj) && obj is double)
			{
				this.AvgSignalsPerUser = (double)obj;
			}
		}
	}
}
