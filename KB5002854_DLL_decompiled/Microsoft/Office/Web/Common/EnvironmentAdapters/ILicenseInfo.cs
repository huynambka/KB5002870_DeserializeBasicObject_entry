using System;

namespace Microsoft.Office.Web.Common.EnvironmentAdapters;

public interface ILicenseInfo
{
	bool HasValidLicense { get; set; }

	DateTime LicenseExpirationDateTime { get; set; }

	string UrlToRedirect { get; set; }

	bool ShouldRenewLicenseToken();
}
