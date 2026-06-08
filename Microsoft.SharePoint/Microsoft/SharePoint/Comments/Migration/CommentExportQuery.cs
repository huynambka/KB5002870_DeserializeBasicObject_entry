using System;

namespace Microsoft.SharePoint.Comments.Migration
{
	// Token: 0x02001169 RID: 4457
	internal class CommentExportQuery
	{
		// Token: 0x17003592 RID: 13714
		// (get) Token: 0x0600B25C RID: 45660 RVA: 0x0047CA81 File Offset: 0x0047AC81
		// (set) Token: 0x0600B25D RID: 45661 RVA: 0x0047CA89 File Offset: 0x0047AC89
		internal Guid DocId { get; set; }

		// Token: 0x17003593 RID: 13715
		// (get) Token: 0x0600B25E RID: 45662 RVA: 0x0047CA92 File Offset: 0x0047AC92
		// (set) Token: 0x0600B25F RID: 45663 RVA: 0x0047CA9A File Offset: 0x0047AC9A
		internal int PageSize { get; set; }

		// Token: 0x17003594 RID: 13716
		// (get) Token: 0x0600B260 RID: 45664 RVA: 0x0047CAA3 File Offset: 0x0047ACA3
		// (set) Token: 0x0600B261 RID: 45665 RVA: 0x0047CAAB File Offset: 0x0047ACAB
		internal string SkipToken { get; set; }

		// Token: 0x0600B262 RID: 45666 RVA: 0x0047CAB4 File Offset: 0x0047ACB4
		internal CommentExportQuery()
		{
			this.PageSize = 2000;
		}

		// Token: 0x040065FD RID: 26109
		private const int DefaultPageSize = 2000;
	}
}
