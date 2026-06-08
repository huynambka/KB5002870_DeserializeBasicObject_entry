using System;
using System.Collections.Generic;
using System.Web;
using Microsoft.Office.Web.Common.EnvironmentAdapters;

namespace Microsoft.Office.Web.Common.Util;

public static class PrivateCatalogUtil
{
	private const string PrivateCatalogSupportingHostsConfigSetting = "PrivateCatalogSupportingHosts";

	private const string PrivateCatalogUnsupportedTenantIdsConfigSetting = "PrivateCatalogUnsupportedTenantIds";

	public static bool ShouldDisplayPrivateCatalogTab(BaseDocument baseDocument)
	{
		bool flag = false;
		if (HttpContext.Current != null)
		{
			flag = HttpContext.Current.Request.QueryString[CommonConstants.LicensedUserParamName] == CommonConstants.LicensedUserIsTrueParamValue;
		}
		bool num = Config.IsProductionEnvironment() && DogfoodUtil.IsDogfoodEnvironment();
		bool flag2 = HostSupportsPrivateCatalog(baseDocument);
		bool flag3 = IsTenantUnsupported(baseDocument);
		if (!(num || flag3))
		{
			return flag || flag2;
		}
		return false;
	}

	public static bool ShouldDisplaySignOutFromPrivateCatalogMessage(BaseDocument baseDocument)
	{
		return !HostSupportsPrivateCatalog(baseDocument);
	}

	private static bool HostSupportsPrivateCatalog(BaseDocument baseDocument)
	{
		bool flag = ConfigSettingsUtil.ListValueContainsEntry("PrivateCatalogSupportingHosts", baseDocument.FileSource);
		Log.TraceTag(22377046u, (LogCategory)29, Log.Level.Info, "PrivateCatalogUtil.HostSupportsPrivateCatalog: ", flag);
		return flag;
	}

	private static bool IsTenantUnsupported(BaseDocument baseDocument)
	{
		List<string> clusterSpecificValueWithFallback = Config.GetClusterSpecificValueWithFallback<List<string>>("PrivateCatalogUnsupportedTenantIds", null);
		if (clusterSpecificValueWithFallback == null || string.IsNullOrWhiteSpace(baseDocument.TenantId) || !Guid.TryParse(baseDocument.TenantId, out var result))
		{
			return false;
		}
		foreach (string item in clusterSpecificValueWithFallback)
		{
			if (result.Equals(Guid.Parse(item)))
			{
				Log.TraceTag(37340318u, (LogCategory)29, Log.Level.Info, "PrivateCatalogUtil.IsTenantUnsupported - true");
				return true;
			}
		}
		return false;
	}
}
