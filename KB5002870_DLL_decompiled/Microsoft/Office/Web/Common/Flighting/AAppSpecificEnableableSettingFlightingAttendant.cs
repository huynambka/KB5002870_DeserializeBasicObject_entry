using Microsoft.Office.Web.Common.EnvironmentAdapters;

namespace Microsoft.Office.Web.Common.Flighting;

public abstract class AAppSpecificEnableableSettingFlightingAttendant<T> : AEnableableSettingFlightingAttendant<T> where T : IEnableableSetting
{
	protected abstract string AppSpecificConfigSetting { get; }

	public override bool IsFeatureEnabledAndOnFlight(BaseDocument baseDoc)
	{
		if (Config.GetClusterSpecificValueWithFallback(AppSpecificConfigSetting, defaultValue: false))
		{
			return base.IsFeatureEnabledAndOnFlight(baseDoc);
		}
		return false;
	}
}
