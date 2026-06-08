namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal enum SqlserverStatementStartingState
{
	Normal,
	Recompiled,
	ExecutionPlanFlush
}
