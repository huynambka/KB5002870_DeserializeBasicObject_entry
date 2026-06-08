namespace Microsoft.SharePoint;

public enum SPCopyErrorCode
{
	Success,
	Unknown,
	SourceAndTargetSame,
	TargetCheckedOut,
	TargetDoesNotExist,
	SourceDoesNotExist
}
