using System.Collections.Generic;
using Microsoft.Office.Web.Common.EnvironmentAdapters;

namespace Microsoft.Office.Web.Common.Flighting;

public abstract class AEnableableSettingFlightingAttendant<T> : IAppSettingsProvider where T : IEnableableSetting
{
	protected abstract string ConfigSetting { get; }

	protected abstract string SettingName { get; }

	public virtual bool IsFeatureEnabledAndOnFlight(BaseDocument baseDoc)
	{
		if (Config.GetClusterSpecificValueWithFallback(ConfigSetting, defaultValue: false))
		{
			return baseDoc.GetFlightedSetting<T>().Enabled;
		}
		return false;
	}

	public virtual bool IsFeatureEnabledAndOnFlight(string flightId, string testFlightId)
	{
		if (Config.GetClusterSpecificValueWithFallback(ConfigSetting, defaultValue: false))
		{
			return FlightContext.GetFlightedSetting<T>(flightId, testFlightId).Enabled;
		}
		return false;
	}

	public virtual Dictionary<string, string> GetAppSettings(BaseDocument baseDoc)
	{
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		bool flag = IsFeatureEnabledAndOnFlight(baseDoc);
		dictionary.Add(SettingName, flag.ToString().ToLowerInvariant());
		return dictionary;
	}
}
