namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal enum SqlserverHadrCommitPolicy
{
	ArrayLast = 4,
	Delay = 1,
	DoNothing = 0,
	KillAll = 3,
	WaitForHarden = 2
}
