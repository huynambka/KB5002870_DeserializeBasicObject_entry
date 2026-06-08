namespace Microsoft.SharePoint.Administration;

internal class SPRequestManagementProcessResult
{
	public bool IsThrottled { get; set; }

	public bool IsFailedRequest { get; set; }

	public SPRoutingMachineInfo RouteTarget { get; set; }

	public long? UploadDuration { get; set; }

	public long? ResponseDuration { get; set; }

	public long? DownloadDuration { get; set; }
}
