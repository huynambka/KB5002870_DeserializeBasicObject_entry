using System;
using Cil;

namespace Microsoft.SharePoint.Administration.Generated
{
	// Token: 0x020000CC RID: 204
	internal class SuiteSearchImpression : BaseSlapiEvent
	{
		// Token: 0x17000153 RID: 339
		// (get) Token: 0x060006B5 RID: 1717 RVA: 0x0008649C File Offset: 0x0008469C
		// (set) Token: 0x060006B6 RID: 1718 RVA: 0x000864A4 File Offset: 0x000846A4
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string PageImpressionId { get; private set; }

		// Token: 0x060006B7 RID: 1719 RVA: 0x000864B0 File Offset: 0x000846B0
		public SuiteSearchImpression(SPLogEventUsageEntry entry)
			: base(entry)
		{
			object obj;
			if (entry.CustomProperties.TryGetValue("PageImpressionId", out obj))
			{
				this.PageImpressionId = obj as string;
			}
		}
	}
}
