namespace Microsoft.SharePoint.FileSync;

internal static class SyncTelemetry
{
	internal static SyncApiTelemetry SyncApi()
	{
		return new SyncApiTelemetry();
	}

	internal static QuotaDataPoint Quota()
	{
		return new QuotaDataPoint();
	}

	internal static NotificationDataPoint Notification()
	{
		return new NotificationDataPoint();
	}
}
