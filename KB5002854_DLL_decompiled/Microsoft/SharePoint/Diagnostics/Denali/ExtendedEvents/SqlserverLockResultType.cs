namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal enum SqlserverLockResultType
{
	CANCEL = -2,
	DEADLOCK = -3,
	OK = 0,
	OKWAIT = 1,
	RESULTSINDISTRIBUTEDMODE = -5,
	TIMEDOUT = -1,
	TMABORT = -4
}
