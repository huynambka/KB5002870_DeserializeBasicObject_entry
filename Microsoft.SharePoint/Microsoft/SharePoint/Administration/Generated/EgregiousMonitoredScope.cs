using System;
using Cil;

namespace Microsoft.SharePoint.Administration.Generated
{
	// Token: 0x02000105 RID: 261
	internal class EgregiousMonitoredScope : BaseSlapiEvent
	{
		// Token: 0x1700033B RID: 827
		// (get) Token: 0x06000ABE RID: 2750 RVA: 0x0008D06C File Offset: 0x0008B26C
		// (set) Token: 0x06000ABF RID: 2751 RVA: 0x0008D074 File Offset: 0x0008B274
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.Hash)]
		public string Name { get; private set; }

		// Token: 0x1700033C RID: 828
		// (get) Token: 0x06000AC0 RID: 2752 RVA: 0x0008D07D File Offset: 0x0008B27D
		// (set) Token: 0x06000AC1 RID: 2753 RVA: 0x0008D085 File Offset: 0x0008B285
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.Hash)]
		public string ParentName { get; private set; }

		// Token: 0x1700033D RID: 829
		// (get) Token: 0x06000AC2 RID: 2754 RVA: 0x0008D08E File Offset: 0x0008B28E
		// (set) Token: 0x06000AC3 RID: 2755 RVA: 0x0008D096 File Offset: 0x0008B296
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public long Duration { get; private set; }

		// Token: 0x1700033E RID: 830
		// (get) Token: 0x06000AC4 RID: 2756 RVA: 0x0008D09F File Offset: 0x0008B29F
		// (set) Token: 0x06000AC5 RID: 2757 RVA: 0x0008D0A7 File Offset: 0x0008B2A7
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public long CpuDuration { get; private set; }

		// Token: 0x1700033F RID: 831
		// (get) Token: 0x06000AC6 RID: 2758 RVA: 0x0008D0B0 File Offset: 0x0008B2B0
		// (set) Token: 0x06000AC7 RID: 2759 RVA: 0x0008D0B8 File Offset: 0x0008B2B8
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public int QueryCount { get; private set; }

		// Token: 0x06000AC8 RID: 2760 RVA: 0x0008D0C4 File Offset: 0x0008B2C4
		public EgregiousMonitoredScope(SPLogEventUsageEntry entry)
			: base(entry)
		{
			object obj;
			if (entry.CustomProperties.TryGetValue("Name", out obj))
			{
				this.Name = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("ParentName", out obj))
			{
				this.ParentName = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("Duration", out obj) && obj is long)
			{
				this.Duration = (long)obj;
			}
			if (entry.CustomProperties.TryGetValue("CpuDuration", out obj) && obj is long)
			{
				this.CpuDuration = (long)obj;
			}
			if (entry.CustomProperties.TryGetValue("QueryCount", out obj) && obj is int)
			{
				this.QueryCount = (int)obj;
			}
		}
	}
}
