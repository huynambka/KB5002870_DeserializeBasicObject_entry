namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal enum SqlserverTranState
{
	Begin,
	Commit,
	Rollback,
	Savepoint
}
