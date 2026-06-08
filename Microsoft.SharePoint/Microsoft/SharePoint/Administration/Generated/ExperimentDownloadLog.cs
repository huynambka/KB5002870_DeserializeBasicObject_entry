using System;
using Cil;

namespace Microsoft.SharePoint.Administration.Generated
{
	// Token: 0x0200012F RID: 303
	internal class ExperimentDownloadLog : BaseSlapiEvent
	{
		// Token: 0x17000557 RID: 1367
		// (get) Token: 0x06000F20 RID: 3872 RVA: 0x00094654 File Offset: 0x00092854
		// (set) Token: 0x06000F21 RID: 3873 RVA: 0x0009465C File Offset: 0x0009285C
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string ExperimentName { get; private set; }

		// Token: 0x17000558 RID: 1368
		// (get) Token: 0x06000F22 RID: 3874 RVA: 0x00094665 File Offset: 0x00092865
		// (set) Token: 0x06000F23 RID: 3875 RVA: 0x0009466D File Offset: 0x0009286D
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public bool Success { get; private set; }

		// Token: 0x17000559 RID: 1369
		// (get) Token: 0x06000F24 RID: 3876 RVA: 0x00094676 File Offset: 0x00092876
		// (set) Token: 0x06000F25 RID: 3877 RVA: 0x0009467E File Offset: 0x0009287E
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public bool Cumulative { get; private set; }

		// Token: 0x06000F26 RID: 3878 RVA: 0x00094688 File Offset: 0x00092888
		public ExperimentDownloadLog(SPLogEventUsageEntry entry)
			: base(entry)
		{
			object obj;
			if (entry.CustomProperties.TryGetValue("ExperimentName", out obj))
			{
				this.ExperimentName = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("Success", out obj) && obj is bool)
			{
				this.Success = (bool)obj;
			}
			if (entry.CustomProperties.TryGetValue("Cumulative", out obj) && obj is bool)
			{
				this.Cumulative = (bool)obj;
			}
		}
	}
}
