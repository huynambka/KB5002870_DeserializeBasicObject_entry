namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal enum SqlosTaskTransition
{
	Attach = 5,
	Detach = 6,
	InstantResuming = 1,
	Resuming = 0,
	Suspending = 2,
	SwitchToNonPreemptive = 4,
	SwitchToPreemptive = 3
}
