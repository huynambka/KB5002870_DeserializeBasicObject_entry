namespace Microsoft.SharePoint.Activities;

internal enum SPActivityType
{
	Unknown = -1,
	None,
	Add,
	Edit,
	DeleteChildItem,
	Rename,
	ChangeVersion,
	Restore,
	MoveAwayChild,
	MoveInto,
	AddComment,
	AddAtMention,
	AddHashtag,
	DeleteHashtag,
	Share,
	AddCommentOnItem,
	AddRevisionSet,
	Checkin,
	Checkout,
	DiscardCheckout
}
