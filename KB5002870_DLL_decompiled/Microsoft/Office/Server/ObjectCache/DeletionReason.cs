namespace Microsoft.Office.Server.ObjectCache;

public enum DeletionReason
{
	UserRequest,
	ParentDeleted,
	Trim,
	Expired
}
