using System;
using Cil;

namespace Microsoft.SharePoint.Administration.Generated
{
	// Token: 0x020000D0 RID: 208
	internal class SuiteSearchSmiley : BaseSlapiEvent
	{
		// Token: 0x17000163 RID: 355
		// (get) Token: 0x060006D9 RID: 1753 RVA: 0x00086804 File Offset: 0x00084A04
		// (set) Token: 0x060006DA RID: 1754 RVA: 0x0008680C File Offset: 0x00084A0C
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string PageImpressionId { get; private set; }

		// Token: 0x17000164 RID: 356
		// (get) Token: 0x060006DB RID: 1755 RVA: 0x00086815 File Offset: 0x00084A15
		// (set) Token: 0x060006DC RID: 1756 RVA: 0x0008681D File Offset: 0x00084A1D
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string SmileyType { get; private set; }

		// Token: 0x17000165 RID: 357
		// (get) Token: 0x060006DD RID: 1757 RVA: 0x00086826 File Offset: 0x00084A26
		// (set) Token: 0x060006DE RID: 1758 RVA: 0x0008682E File Offset: 0x00084A2E
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string Message { get; private set; }

		// Token: 0x060006DF RID: 1759 RVA: 0x00086838 File Offset: 0x00084A38
		public SuiteSearchSmiley(SPLogEventUsageEntry entry)
			: base(entry)
		{
			object obj;
			if (entry.CustomProperties.TryGetValue("PageImpressionId", out obj))
			{
				this.PageImpressionId = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("SmileyType", out obj))
			{
				this.SmileyType = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("Message", out obj))
			{
				this.Message = obj as string;
			}
		}
	}
}
