using System;
using System.ComponentModel;

namespace Microsoft.Office.Server.Search.Administration;

internal static class FastServiceApplicationPropertiesHelper
{
	public static string GetPropertyString(FastServiceApplicationProperties property)
	{
		switch (property)
		{
		default:
			throw new InvalidEnumArgumentException("property", (int)property, typeof(FastServiceApplicationProperties));
		case FastServiceApplicationProperties.FASTSearchContextProperties:
		case FastServiceApplicationProperties.FASTSearchAdminServiceAuthenticationUser:
		case FastServiceApplicationProperties.FASTSearchAdminServiceLocation:
		case FastServiceApplicationProperties.FASTSearchQueryServiceLocation:
		case FastServiceApplicationProperties.FASTSearchContextCacheTimeout:
		case FastServiceApplicationProperties.FASTSearchManagedPropertyResultMapping:
		case FastServiceApplicationProperties.FASTSearchDisableUserContext:
		case FastServiceApplicationProperties.FASTSearchResourceStoreLocation:
		case FastServiceApplicationProperties.FASTSearchAlternateAccessMapProperties:
			return property.ToString("F");
		}
	}

	public static string GetHostPort(string hostportlocation)
	{
		if (!string.IsNullOrEmpty(hostportlocation) && hostportlocation.StartsWith("http://", StringComparison.OrdinalIgnoreCase))
		{
			hostportlocation = hostportlocation.Substring(7);
		}
		return hostportlocation;
	}

	public static string GetProtocolHostPort(string hostportlocation)
	{
		if (!string.IsNullOrEmpty(hostportlocation))
		{
			if (hostportlocation.EndsWith("/", StringComparison.OrdinalIgnoreCase))
			{
				hostportlocation = hostportlocation.Substring(0, hostportlocation.Length - 1);
			}
			if (hostportlocation.Contains("//"))
			{
				return hostportlocation;
			}
			return "http://" + hostportlocation;
		}
		return hostportlocation;
	}
}
