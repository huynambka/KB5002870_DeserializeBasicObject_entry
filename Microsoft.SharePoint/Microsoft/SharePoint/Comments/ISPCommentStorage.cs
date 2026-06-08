using System;

namespace Microsoft.SharePoint.Comments
{
	// Token: 0x02001167 RID: 4455
	internal interface ISPCommentStorage : IDisposable
	{
		// Token: 0x0600B241 RID: 45633
		AddCommentResult AddComment(SPListItem item, CommentData comment);

		// Token: 0x0600B242 RID: 45634
		void DeleteComment(SPComment comment);

		// Token: 0x0600B243 RID: 45635
		void DeleteComments(SPListItem item);

		// Token: 0x0600B244 RID: 45636
		SPComment GetComment(SPListItem commentedItem, int id);

		// Token: 0x0600B245 RID: 45637
		CommentQueryResult GetComments(SPListItem commentedItem, CommentQuery query);

		// Token: 0x0600B246 RID: 45638
		bool GetCommentsDisabled(SPListItem commentedItem);

		// Token: 0x0600B247 RID: 45639
		void SaveComment(SPComment comment);

		// Token: 0x0600B248 RID: 45640
		void SetCommentsDisabled(SPListItem commentedItem, bool value);
	}
}
