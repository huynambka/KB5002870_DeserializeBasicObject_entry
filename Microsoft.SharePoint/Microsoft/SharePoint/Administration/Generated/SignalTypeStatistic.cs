using System;
using Cil;

namespace Microsoft.SharePoint.Administration.Generated
{
	// Token: 0x020000E1 RID: 225
	internal class SignalTypeStatistic : BaseSlapiEvent
	{
		// Token: 0x170001F1 RID: 497
		// (get) Token: 0x06000806 RID: 2054 RVA: 0x0008878C File Offset: 0x0008698C
		// (set) Token: 0x06000807 RID: 2055 RVA: 0x00088794 File Offset: 0x00086994
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string Type { get; private set; }

		// Token: 0x170001F2 RID: 498
		// (get) Token: 0x06000808 RID: 2056 RVA: 0x0008879D File Offset: 0x0008699D
		// (set) Token: 0x06000809 RID: 2057 RVA: 0x000887A5 File Offset: 0x000869A5
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public int NumberOfSignals { get; private set; }

		// Token: 0x0600080A RID: 2058 RVA: 0x000887B0 File Offset: 0x000869B0
		public SignalTypeStatistic(SPLogEventUsageEntry entry)
			: base(entry)
		{
			object obj;
			if (entry.CustomProperties.TryGetValue("Type", out obj))
			{
				this.Type = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("NumberOfSignals", out obj) && obj is int)
			{
				this.NumberOfSignals = (int)obj;
			}
		}
	}
}
