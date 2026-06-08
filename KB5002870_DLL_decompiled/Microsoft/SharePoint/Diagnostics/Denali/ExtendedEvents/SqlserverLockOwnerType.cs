namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal enum SqlserverLockOwnerType
{
	Cursor = 2,
	ExclusiveXactWorkspace = 5,
	LastLockInfoOwner = 8,
	LockConflictNotificationObject = 6,
	LockTableIterator = 7,
	Session = 3,
	SharedXactWorkspace = 4,
	Transaction = 1
}
