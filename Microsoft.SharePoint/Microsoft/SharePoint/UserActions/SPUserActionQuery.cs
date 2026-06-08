using System;

namespace Microsoft.SharePoint.UserActions
{
	// Token: 0x02001F26 RID: 7974
	internal class SPUserActionQuery
	{
		// Token: 0x17005F68 RID: 24424
		// (get) Token: 0x06013C35 RID: 80949 RVA: 0x007AA32A File Offset: 0x007A852A
		// (set) Token: 0x06013C36 RID: 80950 RVA: 0x007AA332 File Offset: 0x007A8532
		internal int Limit { get; set; }

		// Token: 0x17005F69 RID: 24425
		// (get) Token: 0x06013C37 RID: 80951 RVA: 0x007AA33B File Offset: 0x007A853B
		// (set) Token: 0x06013C38 RID: 80952 RVA: 0x007AA343 File Offset: 0x007A8543
		internal SPUserActionType Type { get; set; }

		// Token: 0x17005F6A RID: 24426
		// (get) Token: 0x06013C39 RID: 80953 RVA: 0x007AA34C File Offset: 0x007A854C
		// (set) Token: 0x06013C3A RID: 80954 RVA: 0x007AA354 File Offset: 0x007A8554
		internal string SkipToken { get; set; }

		// Token: 0x17005F6B RID: 24427
		// (get) Token: 0x06013C3B RID: 80955 RVA: 0x007AA35D File Offset: 0x007A855D
		// (set) Token: 0x06013C3C RID: 80956 RVA: 0x007AA365 File Offset: 0x007A8565
		internal SPUserActionQuerySortType SortType { get; set; }

		// Token: 0x06013C3D RID: 80957 RVA: 0x007AA36E File Offset: 0x007A856E
		internal SPUserActionQuery()
		{
		}
	}
}
