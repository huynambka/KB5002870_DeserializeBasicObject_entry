namespace Microsoft.SharePoint.Translation;

internal enum WorkItemRecordResult
{
	ErrorBegin,
	WorkItemFailed,
	ErrorEnd,
	WarningBegin,
	WorkItemThrottled,
	WarningEnd,
	SuccessBegin,
	WorkItemStarted,
	WorkItemCompleted,
	SuccessEnd
}
