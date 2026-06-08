using System;
using Cil;

namespace Microsoft.SharePoint.Administration.Generated
{
	// Token: 0x020000EE RID: 238
	internal class ModifiedSignalsToSignalStore : BaseSlapiEvent
	{
		// Token: 0x17000241 RID: 577
		// (get) Token: 0x060008B3 RID: 2227 RVA: 0x00089914 File Offset: 0x00087B14
		// (set) Token: 0x060008B4 RID: 2228 RVA: 0x0008991C File Offset: 0x00087B1C
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public int NumberOfEntriesFilteredOut { get; private set; }

		// Token: 0x17000242 RID: 578
		// (get) Token: 0x060008B5 RID: 2229 RVA: 0x00089925 File Offset: 0x00087B25
		// (set) Token: 0x060008B6 RID: 2230 RVA: 0x0008992D File Offset: 0x00087B2D
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public int NumberOfSignalsSucceeded { get; private set; }

		// Token: 0x17000243 RID: 579
		// (get) Token: 0x060008B7 RID: 2231 RVA: 0x00089936 File Offset: 0x00087B36
		// (set) Token: 0x060008B8 RID: 2232 RVA: 0x0008993E File Offset: 0x00087B3E
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public int NumberOfSignalsFailed { get; private set; }

		// Token: 0x060008B9 RID: 2233 RVA: 0x00089948 File Offset: 0x00087B48
		public ModifiedSignalsToSignalStore(SPLogEventUsageEntry entry)
			: base(entry)
		{
			object obj;
			if (entry.CustomProperties.TryGetValue("NumberOfEntriesFilteredOut", out obj) && obj is int)
			{
				this.NumberOfEntriesFilteredOut = (int)obj;
			}
			if (entry.CustomProperties.TryGetValue("NumberOfSignalsSucceeded", out obj) && obj is int)
			{
				this.NumberOfSignalsSucceeded = (int)obj;
			}
			if (entry.CustomProperties.TryGetValue("NumberOfSignalsFailed", out obj) && obj is int)
			{
				this.NumberOfSignalsFailed = (int)obj;
			}
		}
	}
}
