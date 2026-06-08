namespace Microsoft.SharePoint.PageInstrumentation;

public enum PageImpressionClickType
{
	Unknown = -1,
	Navigation,
	Hover,
	HoverWithWAC,
	HoverSection,
	ActionOpen,
	ActionShare,
	Like,
	Unlike,
	Reply,
	CopyLink,
	FollowUp,
	LockThread,
	UnlockThread,
	Author
}
