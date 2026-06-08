using Microsoft.SharePoint.Flighting;

namespace Microsoft.Office.Server.Search.DelveApi;

internal interface IFlightConfiguration
{
	bool IsFlightEnabled(ExpFeatureId featureId);

	bool IsServerFlightEnabled(ExpFeatureId featureId);

	bool IsQueryOverrideFlightEnabled(string featureId);
}
