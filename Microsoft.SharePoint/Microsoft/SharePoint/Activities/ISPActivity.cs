using System;
using System.Collections.Generic;

namespace Microsoft.SharePoint.Activities
{
	// Token: 0x0200021E RID: 542
	internal interface ISPActivity
	{
		// Token: 0x170006B9 RID: 1721
		// (get) Token: 0x06001CF0 RID: 7408
		string ActivityId { get; }

		// Token: 0x170006BA RID: 1722
		// (get) Token: 0x06001CF1 RID: 7409
		IEnumerable<SPActivityType> ActivityTypes { get; }

		// Token: 0x170006BB RID: 1723
		// (get) Token: 0x06001CF2 RID: 7410
		DateTime RecordedTime { get; }

		// Token: 0x170006BC RID: 1724
		// (get) Token: 0x06001CF3 RID: 7411
		DateTime? ObservedTime { get; }

		// Token: 0x170006BD RID: 1725
		// (get) Token: 0x06001CF4 RID: 7412
		bool IsCoalesced { get; }

		// Token: 0x170006BE RID: 1726
		// (get) Token: 0x06001CF5 RID: 7413
		DateTime? LastRecordedTime { get; }

		// Token: 0x170006BF RID: 1727
		// (get) Token: 0x06001CF6 RID: 7414
		int? UIVersion { get; }

		// Token: 0x170006C0 RID: 1728
		// (get) Token: 0x06001CF7 RID: 7415
		string UIVersionLabel { get; }

		// Token: 0x170006C1 RID: 1729
		// (get) Token: 0x06001CF8 RID: 7416
		ISPActivityUser ActorUser { get; }

		// Token: 0x170006C2 RID: 1730
		// (get) Token: 0x06001CF9 RID: 7417
		bool IsInDoc { get; }

		// Token: 0x170006C3 RID: 1731
		// (get) Token: 0x06001CFA RID: 7418
		string InDocContentId { get; }

		// Token: 0x170006C4 RID: 1732
		// (get) Token: 0x06001CFB RID: 7419
		string InDocNavigationId { get; }

		// Token: 0x06001CFC RID: 7420
		OutputProperties GetOutputProperties(SPActivityType type);
	}
}
