using System;
using System.Collections.Generic;

namespace Microsoft.SharePoint.Comments
{
	// Token: 0x02001162 RID: 4450
	internal class CommentQueryResult
	{
		// Token: 0x0600B22B RID: 45611 RVA: 0x0047C622 File Offset: 0x0047A822
		internal CommentQueryResult()
		{
			this.Comments = new List<SPComment>();
			this.PageInfo = "";
			this.HasNextLink = false;
			this.Limit = 0;
			this.TotalCount = 0L;
		}

		// Token: 0x040065E8 RID: 26088
		internal List<SPComment> Comments;

		// Token: 0x040065E9 RID: 26089
		internal string PageInfo;

		// Token: 0x040065EA RID: 26090
		internal bool HasNextLink;

		// Token: 0x040065EB RID: 26091
		internal int Limit;

		// Token: 0x040065EC RID: 26092
		internal long TotalCount;
	}
}
