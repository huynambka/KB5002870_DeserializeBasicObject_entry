using System;
using Cil;

namespace Microsoft.SharePoint.Administration.Generated
{
	// Token: 0x020000F1 RID: 241
	internal class TenantLevelReportingStatistic : BaseSlapiEvent
	{
		// Token: 0x1700024D RID: 589
		// (get) Token: 0x060008CE RID: 2254 RVA: 0x00089BD0 File Offset: 0x00087DD0
		// (set) Token: 0x060008CF RID: 2255 RVA: 0x00089BD8 File Offset: 0x00087DD8
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string Name { get; private set; }

		// Token: 0x1700024E RID: 590
		// (get) Token: 0x060008D0 RID: 2256 RVA: 0x00089BE1 File Offset: 0x00087DE1
		// (set) Token: 0x060008D1 RID: 2257 RVA: 0x00089BE9 File Offset: 0x00087DE9
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string TenantId { get; private set; }

		// Token: 0x1700024F RID: 591
		// (get) Token: 0x060008D2 RID: 2258 RVA: 0x00089BF2 File Offset: 0x00087DF2
		// (set) Token: 0x060008D3 RID: 2259 RVA: 0x00089BFA File Offset: 0x00087DFA
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public double Value { get; private set; }

		// Token: 0x17000250 RID: 592
		// (get) Token: 0x060008D4 RID: 2260 RVA: 0x00089C03 File Offset: 0x00087E03
		// (set) Token: 0x060008D5 RID: 2261 RVA: 0x00089C0B File Offset: 0x00087E0B
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public DateTime LoggerRunTime { get; private set; }

		// Token: 0x060008D6 RID: 2262 RVA: 0x00089C14 File Offset: 0x00087E14
		public TenantLevelReportingStatistic(SPLogEventUsageEntry entry)
			: base(entry)
		{
			object obj;
			if (entry.CustomProperties.TryGetValue("Name", out obj))
			{
				this.Name = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("TenantId", out obj))
			{
				this.TenantId = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("Value", out obj) && obj is double)
			{
				this.Value = (double)obj;
			}
			if (entry.CustomProperties.TryGetValue("LoggerRunTime", out obj) && obj is DateTime)
			{
				this.LoggerRunTime = (DateTime)obj;
			}
		}
	}
}
