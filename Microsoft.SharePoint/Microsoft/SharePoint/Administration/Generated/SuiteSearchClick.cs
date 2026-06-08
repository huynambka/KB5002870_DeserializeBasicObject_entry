using System;
using Cil;

namespace Microsoft.SharePoint.Administration.Generated
{
	// Token: 0x020000CF RID: 207
	internal class SuiteSearchClick : BaseSlapiEvent
	{
		// Token: 0x1700015F RID: 351
		// (get) Token: 0x060006D0 RID: 1744 RVA: 0x0008672C File Offset: 0x0008492C
		// (set) Token: 0x060006D1 RID: 1745 RVA: 0x00086734 File Offset: 0x00084934
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string PageImpressionId { get; private set; }

		// Token: 0x17000160 RID: 352
		// (get) Token: 0x060006D2 RID: 1746 RVA: 0x0008673D File Offset: 0x0008493D
		// (set) Token: 0x060006D3 RID: 1747 RVA: 0x00086745 File Offset: 0x00084945
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string ClickBlockIndex { get; private set; }

		// Token: 0x17000161 RID: 353
		// (get) Token: 0x060006D4 RID: 1748 RVA: 0x0008674E File Offset: 0x0008494E
		// (set) Token: 0x060006D5 RID: 1749 RVA: 0x00086756 File Offset: 0x00084956
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string ClickResultIndex { get; private set; }

		// Token: 0x17000162 RID: 354
		// (get) Token: 0x060006D6 RID: 1750 RVA: 0x0008675F File Offset: 0x0008495F
		// (set) Token: 0x060006D7 RID: 1751 RVA: 0x00086767 File Offset: 0x00084967
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string ClickType { get; private set; }

		// Token: 0x060006D8 RID: 1752 RVA: 0x00086770 File Offset: 0x00084970
		public SuiteSearchClick(SPLogEventUsageEntry entry)
			: base(entry)
		{
			object obj;
			if (entry.CustomProperties.TryGetValue("PageImpressionId", out obj))
			{
				this.PageImpressionId = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("ClickBlockIndex", out obj))
			{
				this.ClickBlockIndex = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("ClickResultIndex", out obj))
			{
				this.ClickResultIndex = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("ClickType", out obj))
			{
				this.ClickType = obj as string;
			}
		}
	}
}
