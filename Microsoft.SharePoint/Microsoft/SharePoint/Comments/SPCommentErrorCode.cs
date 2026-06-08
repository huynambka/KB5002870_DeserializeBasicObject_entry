using System;

namespace Microsoft.SharePoint.Comments
{
	// Token: 0x02001173 RID: 4467
	internal enum SPCommentErrorCode
	{
		// Token: 0x04006637 RID: 26167
		EmptyText,
		// Token: 0x04006638 RID: 26168
		TextTooLong,
		// Token: 0x04006639 RID: 26169
		CommentsDisabledOnItem,
		// Token: 0x0400663A RID: 26170
		CommentsDisabledOnWeb,
		// Token: 0x0400663B RID: 26171
		CommentsDisabledOnTenant,
		// Token: 0x0400663C RID: 26172
		CommentsDisabledOnSite,
		// Token: 0x0400663D RID: 26173
		CommentLikeLimitExceeded,
		// Token: 0x0400663E RID: 26174
		MaxNumberOfComments,
		// Token: 0x0400663F RID: 26175
		Unknown,
		// Token: 0x04006640 RID: 26176
		NotEnoughPermissions
	}
}
