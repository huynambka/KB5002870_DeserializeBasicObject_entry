using System;
using Cil;

namespace Microsoft.SharePoint.Administration.Generated
{
	// Token: 0x020000CE RID: 206
	internal class SuiteSearchImpressionResult : BaseSlapiEvent
	{
		// Token: 0x17000159 RID: 345
		// (get) Token: 0x060006C3 RID: 1731 RVA: 0x000865F0 File Offset: 0x000847F0
		// (set) Token: 0x060006C4 RID: 1732 RVA: 0x000865F8 File Offset: 0x000847F8
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string PageImpressionId { get; private set; }

		// Token: 0x1700015A RID: 346
		// (get) Token: 0x060006C5 RID: 1733 RVA: 0x00086601 File Offset: 0x00084801
		// (set) Token: 0x060006C6 RID: 1734 RVA: 0x00086609 File Offset: 0x00084809
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string BlockIndex { get; private set; }

		// Token: 0x1700015B RID: 347
		// (get) Token: 0x060006C7 RID: 1735 RVA: 0x00086612 File Offset: 0x00084812
		// (set) Token: 0x060006C8 RID: 1736 RVA: 0x0008661A File Offset: 0x0008481A
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string ChangedDate { get; private set; }

		// Token: 0x1700015C RID: 348
		// (get) Token: 0x060006C9 RID: 1737 RVA: 0x00086623 File Offset: 0x00084823
		// (set) Token: 0x060006CA RID: 1738 RVA: 0x0008662B File Offset: 0x0008482B
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.HashAndEncrypt)]
		public string ResultId { get; private set; }

		// Token: 0x1700015D RID: 349
		// (get) Token: 0x060006CB RID: 1739 RVA: 0x00086634 File Offset: 0x00084834
		// (set) Token: 0x060006CC RID: 1740 RVA: 0x0008663C File Offset: 0x0008483C
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string ResultPosition { get; private set; }

		// Token: 0x1700015E RID: 350
		// (get) Token: 0x060006CD RID: 1741 RVA: 0x00086645 File Offset: 0x00084845
		// (set) Token: 0x060006CE RID: 1742 RVA: 0x0008664D File Offset: 0x0008484D
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string ResultType { get; private set; }

		// Token: 0x060006CF RID: 1743 RVA: 0x00086658 File Offset: 0x00084858
		public SuiteSearchImpressionResult(SPLogEventUsageEntry entry)
			: base(entry)
		{
			object obj;
			if (entry.CustomProperties.TryGetValue("PageImpressionId", out obj))
			{
				this.PageImpressionId = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("BlockIndex", out obj))
			{
				this.BlockIndex = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("ChangedDate", out obj))
			{
				this.ChangedDate = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("ResultId", out obj))
			{
				this.ResultId = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("ResultPosition", out obj))
			{
				this.ResultPosition = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("ResultType", out obj))
			{
				this.ResultType = obj as string;
			}
		}
	}
}
