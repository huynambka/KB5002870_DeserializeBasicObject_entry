namespace Microsoft.SharePoint;

internal interface ILicenseExpirationMonitor
{
	SPAppLicenseType LicenseType { get; }

	bool IsLicenseExpired { get; }

	bool IsTokenExpired { get; }
}
