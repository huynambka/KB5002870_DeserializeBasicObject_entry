using System;
using Cil;

namespace Microsoft.SharePoint.Administration.Generated
{
	// Token: 0x020000CB RID: 203
	internal class AnalyticsUsageEntryUserIdMismatch : BaseSlapiEvent
	{
		// Token: 0x17000152 RID: 338
		// (get) Token: 0x060006B2 RID: 1714 RVA: 0x0008644C File Offset: 0x0008464C
		// (set) Token: 0x060006B3 RID: 1715 RVA: 0x00086454 File Offset: 0x00084654
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public bool Anonymous { get; private set; }

		// Token: 0x060006B4 RID: 1716 RVA: 0x00086460 File Offset: 0x00084660
		public AnalyticsUsageEntryUserIdMismatch(SPLogEventUsageEntry entry)
			: base(entry)
		{
			object obj;
			if (entry.CustomProperties.TryGetValue("Anonymous", out obj) && obj is bool)
			{
				this.Anonymous = (bool)obj;
			}
		}
	}
}
