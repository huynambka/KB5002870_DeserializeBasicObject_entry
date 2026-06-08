using System;
using Cil;

namespace Microsoft.SharePoint.Administration.Generated
{
	// Token: 0x020000EF RID: 239
	internal class FarmLevelStatistic : BaseSlapiEvent
	{
		// Token: 0x17000244 RID: 580
		// (get) Token: 0x060008BA RID: 2234 RVA: 0x000899D4 File Offset: 0x00087BD4
		// (set) Token: 0x060008BB RID: 2235 RVA: 0x000899DC File Offset: 0x00087BDC
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string AnalysisRun { get; private set; }

		// Token: 0x17000245 RID: 581
		// (get) Token: 0x060008BC RID: 2236 RVA: 0x000899E5 File Offset: 0x00087BE5
		// (set) Token: 0x060008BD RID: 2237 RVA: 0x000899ED File Offset: 0x00087BED
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string StatisticName { get; private set; }

		// Token: 0x17000246 RID: 582
		// (get) Token: 0x060008BE RID: 2238 RVA: 0x000899F6 File Offset: 0x00087BF6
		// (set) Token: 0x060008BF RID: 2239 RVA: 0x000899FE File Offset: 0x00087BFE
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string SignalType { get; private set; }

		// Token: 0x17000247 RID: 583
		// (get) Token: 0x060008C0 RID: 2240 RVA: 0x00089A07 File Offset: 0x00087C07
		// (set) Token: 0x060008C1 RID: 2241 RVA: 0x00089A0F File Offset: 0x00087C0F
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public int Value { get; private set; }

		// Token: 0x060008C2 RID: 2242 RVA: 0x00089A18 File Offset: 0x00087C18
		public FarmLevelStatistic(SPLogEventUsageEntry entry)
			: base(entry)
		{
			object obj;
			if (entry.CustomProperties.TryGetValue("AnalysisRun", out obj))
			{
				this.AnalysisRun = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("StatisticName", out obj))
			{
				this.StatisticName = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("SignalType", out obj))
			{
				this.SignalType = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("Value", out obj) && obj is int)
			{
				this.Value = (int)obj;
			}
		}
	}
}
