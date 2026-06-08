using System;

namespace Microsoft.SharePoint.Portal.UserProfiles;

internal static class MySiteFeaturesUtilities
{
	internal static bool HasFeatureUpgradedTo(SPWeb web, Guid featureGuid, string versionString)
	{
		if (web == null || featureGuid == Guid.Empty || string.IsNullOrWhiteSpace(versionString))
		{
			return false;
		}
		Version value = new Version(versionString);
		SPFeature val = web.Site.Features[featureGuid];
		if (val != null)
		{
			return val.Version.CompareTo(value) >= 0;
		}
		return false;
	}
}
