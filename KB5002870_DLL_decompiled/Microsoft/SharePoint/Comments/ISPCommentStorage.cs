using System;

namespace Microsoft.SharePoint.Comments;

internal interface ISPCommentStorage : IDisposable
{
	AddCommentResult AddComment(SPListItem item, CommentData comment);

	void DeleteComment(SPComment comment);

	void DeleteComments(SPListItem item);

	SPComment GetComment(SPListItem commentedItem, int id);

	CommentQueryResult GetComments(SPListItem commentedItem, CommentQuery query);

	bool GetCommentsDisabled(SPListItem commentedItem);

	void SaveComment(SPComment comment);

	void SetCommentsDisabled(SPListItem commentedItem, bool value);
}
