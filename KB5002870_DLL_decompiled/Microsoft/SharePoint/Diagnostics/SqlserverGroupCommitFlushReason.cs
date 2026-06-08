namespace Microsoft.SharePoint.Diagnostics;

internal enum SqlserverGroupCommitFlushReason
{
	WaitersLimitReached,
	TimeLimitReached,
	ImmediateRequest
}
