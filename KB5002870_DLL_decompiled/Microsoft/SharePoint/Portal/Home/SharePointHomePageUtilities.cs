using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;

namespace Microsoft.SharePoint.Portal.Home;

internal static class SharePointHomePageUtilities
{
	public static bool IsPersonalCacheFlightEnabled => IsFlightEnabled(ExpFeatureId.SharePointHomePersonalCache);

	public static bool IsMicroserviceContextFlightEnabled => IsFlightEnabled(ExpFeatureId.SharePointHomePageMicroserviceContext);

	public static bool IsDeferServiceContextFlightEnabled => IsFlightEnabled(ExpFeatureId.SharePointHomePageDeferServiceContext);

	public static bool IsFlightEnabled(ExpFeatureId flightId)
	{
		return VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, flightId);
	}
}
