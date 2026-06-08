namespace Microsoft.SharePoint.Sharing.UrlUtility;

internal interface IShareByLinkUrlResource
{
	string TenantHostName { get; }

	bool IsValidUrl { get; }
}
