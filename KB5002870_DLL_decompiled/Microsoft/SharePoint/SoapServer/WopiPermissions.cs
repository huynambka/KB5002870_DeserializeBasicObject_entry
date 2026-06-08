namespace Microsoft.SharePoint.SoapServer;

internal class WopiPermissions
{
	public bool CanRead { get; set; }

	public bool CanReview { get; set; }

	public bool RestrictedWebUse { get; set; }

	public bool CanWrite { get; set; }

	public bool CanUseClient { get; set; }

	public bool CanDownload { get; set; }

	public bool HasEditLicense { get; set; }

	public string Licenses { get; set; }
}
