using System.Web;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;

namespace Microsoft.Office.Server.Search.DelveApi.DataAccess;

internal sealed class SharePointFlightConfiguration : FlightConfigurationBase
{
	private SPContext spContext;

	public SharePointFlightConfiguration(SPContext spContext, HttpContext context)
		: base(context)
	{
		this.spContext = spContext;
	}

	public override bool IsFlightEnabled(ExpFeatureId featureId)
	{
		return IsFlightEnabled(featureId, allowClientOverride: true);
	}

	public override bool IsServerFlightEnabled(ExpFeatureId featureId)
	{
		return IsFlightEnabled(featureId, allowClientOverride: false);
	}

	public bool IsFlightEnabled(ExpFeatureId featureId, bool allowClientOverride)
	{
		if (allowClientOverride && IsFlightOverriddenInQueryString(featureId, out var isEnabled))
		{
			LogFlightStatus(featureId.ToString(), isEnabled);
			return isEnabled;
		}
		isEnabled = VariantConfiguration.IsExpFeatureToggleEnabled(spContext, featureId);
		LogFlightStatus(featureId.ToString(), isEnabled);
		return isEnabled;
	}
}
