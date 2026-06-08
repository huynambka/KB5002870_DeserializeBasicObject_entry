using System;
using Microsoft.Office.Web.Common.EnvironmentAdapters;

namespace Microsoft.Office.Web.Common;

public class LicensedUserFinderResult
{
	public BaseUser BaseUser { get; set; }

	public bool IsUserAuthenticated { get; set; }

	public bool IsUserLicensed { get; set; }

	public DateTime LicenseExpirationDateTime { get; set; }
}
