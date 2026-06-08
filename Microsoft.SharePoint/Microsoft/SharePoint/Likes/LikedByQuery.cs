using System;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.Likes
{
	// Token: 0x02001C83 RID: 7299
	internal class LikedByQuery
	{
		// Token: 0x170057D1 RID: 22481
		// (get) Token: 0x060120D5 RID: 73941 RVA: 0x006F2C08 File Offset: 0x006F0E08
		// (set) Token: 0x060120D6 RID: 73942 RVA: 0x006F2C10 File Offset: 0x006F0E10
		internal string SkipToken { get; set; }

		// Token: 0x170057D2 RID: 22482
		// (get) Token: 0x060120D7 RID: 73943 RVA: 0x006F2C19 File Offset: 0x006F0E19
		// (set) Token: 0x060120D8 RID: 73944 RVA: 0x006F2C21 File Offset: 0x006F0E21
		internal int? RowLimit { get; set; }

		// Token: 0x170057D3 RID: 22483
		// (get) Token: 0x060120D9 RID: 73945 RVA: 0x006F2C2A File Offset: 0x006F0E2A
		// (set) Token: 0x060120DA RID: 73946 RVA: 0x006F2C32 File Offset: 0x006F0E32
		internal SPUser User { get; set; }

		// Token: 0x060120DB RID: 73947 RVA: 0x006F2C3C File Offset: 0x006F0E3C
		internal LikedByQuery()
		{
			this.RowLimit = null;
			this.SkipToken = null;
			this.User = null;
		}

		// Token: 0x060120DC RID: 73948 RVA: 0x006F2C6C File Offset: 0x006F0E6C
		internal LikedByQuery(RESTfulQuery query)
		{
			this.RowLimit = null;
			this.SkipToken = null;
			this.User = null;
			if (query == null || query.QueryableExpression == null)
			{
				return;
			}
			if (!string.IsNullOrEmpty(query.QueryableExpression.SkipToken))
			{
				this.SkipToken = Uri.UnescapeDataString(query.QueryableExpression.SkipToken);
			}
			this.RowLimit = query.QueryableExpression.Take;
		}
	}
}
