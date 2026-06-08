namespace Microsoft.SharePoint.Utilities;

public enum SPRequestThrottleLevel
{
	Normal = 0,
	FirstStage = 16,
	SecondStage = 32,
	Never = 48,
	NotSet = 64
}
