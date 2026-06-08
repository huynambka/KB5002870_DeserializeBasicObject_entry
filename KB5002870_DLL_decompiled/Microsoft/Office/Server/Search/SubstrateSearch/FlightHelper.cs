using System;
using System.Collections.Generic;
using System.Net.NetworkInformation;
using Microsoft.Ceres.CoreServices.Services.Logging;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;

namespace Microsoft.Office.Server.Search.SubstrateSearch;

internal class FlightHelper
{
	private static readonly LogContext LogContext = new LogContext("FlightHelper");

	internal static bool IsFeatureEnabled(VariantConfigurationSnapshot snapshot, ExpFeatureId featureId, SearchRequestConfig config = null, bool throwOnEmptyContext = true)
	{
		if (snapshot == null)
		{
			ULS.SendTraceTag(25041102u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Medium, LogContext.Format("Snapshot is null.", new object[0]));
		}
		if (SPContext.Current == null)
		{
			ULS.SendTraceTag(25041103u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Medium, LogContext.Format("SPContext is null.", new object[0]));
		}
		if (snapshot == null && SPContext.Current == null)
		{
			if (throwOnEmptyContext)
			{
				throw new ArgumentNullException("snapshot, context");
			}
			return false;
		}
		if (SPContext.Current == null)
		{
			if (!KillSwitchControl.SubstrateSearchExtraVariantConfigurationSnapshotContext)
			{
				return snapshot.GetExpFeature<IExpFeatureToggle>(featureId, ExtractExtraContext(config)).Enabled;
			}
			return snapshot.GetExpFeature<IExpFeatureToggle>(featureId, new KeyValuePair<string, string>[0]).Enabled;
		}
		return VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, featureId);
	}

	internal static bool IsTestEnvironment()
	{
		if (IPGlobalProperties.GetIPGlobalProperties().DomainName.EndsWith("extest.microsoft.com", StringComparison.OrdinalIgnoreCase))
		{
			return true;
		}
		return false;
	}

	private static KeyValuePair<string, string>[] ExtractExtraContext(SearchRequestConfig config)
	{
		if (config == null)
		{
			return null;
		}
		List<KeyValuePair<string, string>> list = new List<KeyValuePair<string, string>>(2);
		if (config.QueryProperties != null)
		{
			list.Add(new KeyValuePair<string, string>("tenant", config.QueryProperties.PartitionId.ToString()));
		}
		if (config.LoginName != null)
		{
			list.Add(new KeyValuePair<string, string>("user", config.LoginName));
		}
		return list.ToArray();
	}
}
