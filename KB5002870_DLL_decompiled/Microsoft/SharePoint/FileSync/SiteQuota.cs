namespace Microsoft.SharePoint.FileSync;

internal class SiteQuota
{
	internal QuotaState QuotaState { get; set; }

	internal long StorageQuota { get; set; }

	internal long StorageUsed { get; set; }
}
