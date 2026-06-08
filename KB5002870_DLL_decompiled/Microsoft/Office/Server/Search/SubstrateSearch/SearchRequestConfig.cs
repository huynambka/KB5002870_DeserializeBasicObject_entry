using Microsoft.Office.Server.Search.Query;
using Microsoft.SharePoint.Flighting.Runtime;

namespace Microsoft.Office.Server.Search.SubstrateSearch;

internal class SearchRequestConfig
{
	internal RoutingConfig RoutingConfig { get; private set; }

	internal QueryProperties QueryProperties { get; private set; }

	internal VariantConfigurationSnapshot VariantConfigurationSnapshot { get; private set; }

	internal LogEvent Telemetry { get; private set; }

	internal string LoginName { get; private set; }

	internal DebugMode DebugMode { get; private set; }

	internal AuthMode AuthMode { get; private set; }

	internal SPSearchContext SPSearchContext { get; private set; }

	internal UserMode UserMode { get; private set; }

	internal SearchRequestConfig(QueryProperties properties, VariantConfigurationSnapshot snapshot, RoutingConfig routingConfig, DebugMode debugMode = DebugMode.None, string loginName = null, SPSearchContext spSearchContext = null)
	{
		QueryProperties = properties;
		VariantConfigurationSnapshot = snapshot;
		RoutingConfig = routingConfig;
		DebugMode = debugMode;
		LoginName = loginName;
		SPSearchContext = spSearchContext;
		Telemetry = new LogEvent();
		UpdateDebugMode();
		UpdateAuthMode();
		if (!KillSwitchControl.SubstrateSearchUserModeDetection)
		{
			UpdateUserMode();
		}
	}

	private void UpdateDebugMode()
	{
		if (FlightHelper.IsTestEnvironment())
		{
			DebugMode = DebugMode.TDSTesting;
		}
	}

	private void UpdateAuthMode()
	{
		if (DebugMode == DebugMode.DevboxTesting)
		{
			AuthMode = AuthMode.DevboxTesting;
		}
		else if (DebugMode == DebugMode.TDSTesting)
		{
			AuthMode = AuthMode.TDSTesting;
		}
	}

	private void UpdateUserMode()
	{
		bool isRegularIntranetUser = true;
		if (IdentityHelper.IsRegularIntranetUser(out isRegularIntranetUser) && !isRegularIntranetUser)
		{
			UserMode = UserMode.Guest;
		}
		else
		{
			UserMode = UserMode.Regular;
		}
		if (IdentityHelper.IsAppOnlyQuery())
		{
			UserMode = UserMode.AppOnly;
		}
		Telemetry.UserMode = UserMode.ToString();
	}
}
