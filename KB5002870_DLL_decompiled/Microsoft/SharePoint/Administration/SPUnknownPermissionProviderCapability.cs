using System;
using System.Globalization;

namespace Microsoft.SharePoint.Administration;

internal class SPUnknownPermissionProviderCapability : SPCapability
{
	internal static Guid CapabilityID = new Guid("{3934E469-2BCF-498D-830B-C2E44CD847C7}");

	internal static string CapabilityName = "Unknown Permission Provider";

	private Uri permissionRequestScope;

	internal SPUnknownPermissionProviderCapability(Uri permissionRequestScope)
		: base(CapabilityID, CapabilityName, null, SPCapabilityStatus.Unavailable)
	{
		this.permissionRequestScope = permissionRequestScope;
	}

	internal override string GetLogMessage()
	{
		return string.Format(CultureInfo.InvariantCulture, "No permission provider was found for permission request scope {0}", new object[1] { permissionRequestScope });
	}
}
