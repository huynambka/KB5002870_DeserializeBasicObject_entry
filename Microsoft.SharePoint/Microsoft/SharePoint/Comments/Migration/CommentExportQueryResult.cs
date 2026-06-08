using System;
using System.Collections.Generic;

namespace Microsoft.SharePoint.Comments.Migration
{
	// Token: 0x0200116A RID: 4458
	internal class CommentExportQueryResult
	{
		// Token: 0x17003595 RID: 13717
		// (get) Token: 0x0600B263 RID: 45667 RVA: 0x0047CAC7 File Offset: 0x0047ACC7
		// (set) Token: 0x0600B264 RID: 45668 RVA: 0x0047CACF File Offset: 0x0047ACCF
		internal IList<CommentExportData> Comments { get; private set; }

		// Token: 0x17003596 RID: 13718
		// (get) Token: 0x0600B265 RID: 45669 RVA: 0x0047CAD8 File Offset: 0x0047ACD8
		// (set) Token: 0x0600B266 RID: 45670 RVA: 0x0047CAE0 File Offset: 0x0047ACE0
		internal string SkipToken { get; private set; }

		// Token: 0x0600B267 RID: 45671 RVA: 0x0047CAE9 File Offset: 0x0047ACE9
		internal CommentExportQueryResult(IList<CommentExportData> comments, string skipToken)
		{
			this.Comments = comments;
			this.SkipToken = skipToken;
		}
	}
}
