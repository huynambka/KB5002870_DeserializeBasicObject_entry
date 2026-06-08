using System;
using System.Collections.Generic;

namespace Microsoft.SharePoint.Likes
{
	// Token: 0x02001C84 RID: 7300
	internal class LikedByQueryResult
	{
		// Token: 0x170057D4 RID: 22484
		// (get) Token: 0x060120DD RID: 73949 RVA: 0x006F2CE1 File Offset: 0x006F0EE1
		// (set) Token: 0x060120DE RID: 73950 RVA: 0x006F2CE9 File Offset: 0x006F0EE9
		internal List<SPLikeInformation> LikesInfo { get; set; }

		// Token: 0x170057D5 RID: 22485
		// (get) Token: 0x060120DF RID: 73951 RVA: 0x006F2CF2 File Offset: 0x006F0EF2
		// (set) Token: 0x060120E0 RID: 73952 RVA: 0x006F2CFA File Offset: 0x006F0EFA
		internal string SkipToken { get; set; }

		// Token: 0x170057D6 RID: 22486
		// (get) Token: 0x060120E1 RID: 73953 RVA: 0x006F2D03 File Offset: 0x006F0F03
		// (set) Token: 0x060120E2 RID: 73954 RVA: 0x006F2D0B File Offset: 0x006F0F0B
		internal long? TotalCount { get; set; }

		// Token: 0x170057D7 RID: 22487
		// (get) Token: 0x060120E3 RID: 73955 RVA: 0x006F2D14 File Offset: 0x006F0F14
		// (set) Token: 0x060120E4 RID: 73956 RVA: 0x006F2D1C File Offset: 0x006F0F1C
		internal bool? IsLikedByUser { get; set; }

		// Token: 0x060120E5 RID: 73957 RVA: 0x006F2D28 File Offset: 0x006F0F28
		internal LikedByQueryResult()
		{
			this.TotalCount = null;
			this.SkipToken = null;
			this.LikesInfo = new List<SPLikeInformation>();
		}
	}
}
