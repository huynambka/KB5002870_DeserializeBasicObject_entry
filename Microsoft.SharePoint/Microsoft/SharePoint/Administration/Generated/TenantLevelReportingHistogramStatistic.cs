using System;
using Cil;

namespace Microsoft.SharePoint.Administration.Generated
{
	// Token: 0x020000F0 RID: 240
	internal class TenantLevelReportingHistogramStatistic : BaseSlapiEvent
	{
		// Token: 0x17000248 RID: 584
		// (get) Token: 0x060008C3 RID: 2243 RVA: 0x00089AB4 File Offset: 0x00087CB4
		// (set) Token: 0x060008C4 RID: 2244 RVA: 0x00089ABC File Offset: 0x00087CBC
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string Name { get; private set; }

		// Token: 0x17000249 RID: 585
		// (get) Token: 0x060008C5 RID: 2245 RVA: 0x00089AC5 File Offset: 0x00087CC5
		// (set) Token: 0x060008C6 RID: 2246 RVA: 0x00089ACD File Offset: 0x00087CCD
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string TenantId { get; private set; }

		// Token: 0x1700024A RID: 586
		// (get) Token: 0x060008C7 RID: 2247 RVA: 0x00089AD6 File Offset: 0x00087CD6
		// (set) Token: 0x060008C8 RID: 2248 RVA: 0x00089ADE File Offset: 0x00087CDE
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string Bucket { get; private set; }

		// Token: 0x1700024B RID: 587
		// (get) Token: 0x060008C9 RID: 2249 RVA: 0x00089AE7 File Offset: 0x00087CE7
		// (set) Token: 0x060008CA RID: 2250 RVA: 0x00089AEF File Offset: 0x00087CEF
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public double Value { get; private set; }

		// Token: 0x1700024C RID: 588
		// (get) Token: 0x060008CB RID: 2251 RVA: 0x00089AF8 File Offset: 0x00087CF8
		// (set) Token: 0x060008CC RID: 2252 RVA: 0x00089B00 File Offset: 0x00087D00
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public DateTime LoggerRunTime { get; private set; }

		// Token: 0x060008CD RID: 2253 RVA: 0x00089B0C File Offset: 0x00087D0C
		public TenantLevelReportingHistogramStatistic(SPLogEventUsageEntry entry)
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
			if (entry.CustomProperties.TryGetValue("Bucket", out obj))
			{
				this.Bucket = obj as string;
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
