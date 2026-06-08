using System;
using System.Collections.Generic;
using System.Linq;

namespace Microsoft.Office.Web.Common.Configuration;

public static class ServicePointConfiguration
{
	private static bool enabledMachine = Environment.MachineName.GetHashCode() % 2 == 0;

	public static bool UseOverwrittenRequestConnectionSettings(string url)
	{
		if (enabledMachine && !string.IsNullOrEmpty(url) && Config.GetClusterSpecificValueWithFallback("UseOverwrittenServicePointSettings", defaultValue: false) && Config.TryGetValue<List<string>>("OverwrittenServicePointSettingsHosts", out var value))
		{
			string host = new Uri(url).Host;
			if (!string.IsNullOrEmpty(host) && value.Any((string s) => s.Equals(host, StringComparison.OrdinalIgnoreCase)))
			{
				Log.TraceTag(8402656u, (LogCategory)385, Log.Level.Info, "UseOverwrittenRequestConnectionSettings:True");
				return true;
			}
		}
		return false;
	}

	public static int? GetOverwrittenServicePointLeaseTimeout()
	{
		if (Config.TryGetValue<int>("OverwrittenServicePointLeaseTimeout", out var value))
		{
			return value;
		}
		return null;
	}

	public static int? GetOverwrittenServicePointMaxIdleTime()
	{
		if (Config.TryGetValue<int>("OverwrittenServicePointMaxIdleTime", out var value))
		{
			return value;
		}
		return null;
	}
}
