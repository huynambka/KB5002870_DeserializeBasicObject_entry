namespace Microsoft.Office.Project.PWA.ProjectDetailPagesCore;

internal enum EditState
{
	Unknown,
	CheckedOutByCurrentUser,
	CanBeChekedOutByCurrentUser,
	CheckedOutByAnotherUser,
	CheckedOutInAnotherSession
}
