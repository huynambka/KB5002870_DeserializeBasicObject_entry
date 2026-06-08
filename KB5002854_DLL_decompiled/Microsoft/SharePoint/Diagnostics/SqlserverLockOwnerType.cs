namespace Microsoft.SharePoint.Diagnostics;

internal enum SqlserverLockOwnerType
{
	Transaction = 1,
	Cursor,
	Session,
	SharedXactWorkspace,
	ExclusiveXactWorkspace,
	WaitForResultsNotificationObject,
	LockTableIterator,
	LastLockInfoOwner
}
