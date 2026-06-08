using System.Linq;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Flighting;

namespace Microsoft.Office.InfoPath.Server.DocumentLifetime;

internal static class FeatureFlightingStatusRetriever
{
	private static readonly ExpFeatureId[] FlightableFeaturesRelevantToInfoPath = new ExpFeatureId[0];

	public static ExpFeatureId[] GetFlightedFeatures()
	{
		SPWeb web = SiteAndWebCache.Fetch().EnsureRequestWeb();
		return FlightableFeaturesRelevantToInfoPath.Where((ExpFeatureId feature) => DarkDeploymentUtility.IsFeatureEnabled(feature, web)).ToArray();
	}
}
