namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal enum SqlserverOnlineIndexBuildStage
{
	Start = 1,
	Stage1ExecutionBegin,
	Stage1ExecutionEnd,
	Stage2ExecutionBegin,
	Stage2ExecutionEnd,
	InsertedRowCount,
	Done
}
