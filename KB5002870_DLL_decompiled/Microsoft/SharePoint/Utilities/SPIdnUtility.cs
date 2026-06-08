using System.Collections.Generic;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;

namespace Microsoft.SharePoint.Utilities;

internal static class SPIdnUtility
{
	public static bool IsIDNFlightEnabled()
	{
		bool result = false;
		VariantConfigurationSnapshot globalSnapshot = VariantConfiguration.GetGlobalSnapshot();
		if (globalSnapshot != null)
		{
			IExpFeatureToggle expFeature = globalSnapshot.GetExpFeature<IExpFeatureToggle>(ExpFeatureId.IDN, new KeyValuePair<string, string>[0]);
			if (expFeature != null)
			{
				result = expFeature.Enabled;
			}
		}
		return result;
	}
}
