namespace Microsoft.SharePoint.Comments;

internal enum SPCommentErrorCode
{
	EmptyText,
	TextTooLong,
	CommentsDisabledOnItem,
	CommentsDisabledOnWeb,
	CommentsDisabledOnTenant,
	CommentsDisabledOnSite,
	CommentLikeLimitExceeded,
	MaxNumberOfComments,
	Unknown,
	NotEnoughPermissions
}
