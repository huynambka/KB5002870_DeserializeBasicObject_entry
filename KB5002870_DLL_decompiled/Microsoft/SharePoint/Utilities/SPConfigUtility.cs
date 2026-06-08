using System;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;

namespace Microsoft.SharePoint.Utilities;

internal static class SPConfigUtility
{
	internal enum FlightEnvironment
	{
		SPOOnly = 1,
		OnPremOnly,
		OnPremAndSPO
	}

	internal static bool GetIsSPO(bool defaultValue)
	{
		bool flag = defaultValue;
		try
		{
			flag = SPFarm.IsSPO;
		}
		catch (Exception ex)
		{
			LogTraceTag(TaggingUtilities.ReserveTag(8185433u), TraceSeverity.Unexpected, "Exception loading flag status. Exception: '{0}'.", ex);
			flag = defaultValue;
		}
		LogTraceTag(TaggingUtilities.ReserveTag(8185434u), TraceSeverity.Verbose, "GetIsSPO returning '{0}'.", flag);
		return flag;
	}

	internal static bool IsCodeEnabled(ExpFeatureId feature, FlightEnvironment envSupported)
	{
		bool flag = false;
		if (FlightEnvironment.SPOOnly == envSupported)
		{
			if (GetIsSPO(defaultValue: true))
			{
				flag = VariantConfiguration.IsGlobalExpFeatureToggleEnabled(feature);
				LogTraceTag(TaggingUtilities.ReserveTag(8185435u), TraceSeverity.Verbose, "IsCodeEnabled returning '{0}' for Feature '{1}' because envSupported is '{2}', isSPO is 'true', Flight enabled is '{3}'.", flag, feature, envSupported, flag);
			}
			else
			{
				flag = false;
				LogTraceTag(TaggingUtilities.ReserveTag(8185436u), TraceSeverity.Verbose, "IsCodeEnabled returning '{0}' for Feature '{1}' because envSupported is '{2}',isSPO is 'false'", flag, feature, envSupported);
			}
		}
		else if (FlightEnvironment.OnPremOnly == envSupported)
		{
			if (GetIsSPO(defaultValue: false))
			{
				flag = false;
				LogTraceTag(TaggingUtilities.ReserveTag(8185437u), TraceSeverity.Verbose, "IsCodeEnabled returning '{0}' for Feature '{1}' because envSupported is '{2}',isSPO is 'true'", flag, feature, envSupported);
			}
			else
			{
				flag = VariantConfiguration.IsGlobalExpFeatureToggleEnabled(feature);
				LogTraceTag(TaggingUtilities.ReserveTag(8185438u), TraceSeverity.Verbose, "IsCodeEnabled returning '{0}' for Feature '{1}' because envSupported is '{2}',isSPO is 'false',Flight enabled is '{3}'.", flag, feature, envSupported, flag);
			}
		}
		else if (FlightEnvironment.OnPremAndSPO == envSupported)
		{
			flag = VariantConfiguration.IsGlobalExpFeatureToggleEnabled(feature);
			LogTraceTag(TaggingUtilities.ReserveTag(8185439u), TraceSeverity.Verbose, "IsCodeEnabled returning '{0}' for Feature '{1}' because envSupported is '{2}',Flight enabled is '{3}'.", flag, feature, envSupported, flag);
		}
		else
		{
			flag = false;
			LogTraceTag(TaggingUtilities.ReserveTag(8185440u), TraceSeverity.Unexpected, "IsCodeEnabled returning 'false'. Invalid argument for envSupported: '{0}'.", envSupported);
		}
		return flag;
	}

	private static ULSCat GetTraceCategory()
	{
		return ULSCat.msoulscat_WSS_Configuration;
	}

	private static void LogTraceTag(uint tag, TraceSeverity severity, string message, params object[] values)
	{
		ULS.SendTraceTag(tag, GetTraceCategory(), SPDiagnosticsService.TraceSeverityToULSTraceSeverity(severity), message, values);
	}
}
