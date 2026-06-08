namespace Microsoft.SharePoint.Diagnostics;

internal enum SqlosTaskTransition
{
	Resuming,
	InstantResuming,
	Suspending,
	SwitchToPreemptive,
	SwitchToNonPreemptive,
	Attach,
	Detach
}
