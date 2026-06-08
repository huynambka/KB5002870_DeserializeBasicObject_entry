using System;
using System.Collections.Generic;
using System.Globalization;
using System.Runtime.Caching;
using System.Web;
using Microsoft.Office.Project.Server.Administration;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Flighting;

namespace Microsoft.Office.Project.Server.Library;

internal static class Flighting
{
	private static Dictionary<ExpFeatureId, bool> _unitTestOverrides;

	internal static void SetFlightStatusForUnitTests(ExpFeatureId feature, bool flightEnabled)
	{
		_unitTestOverrides = _unitTestOverrides ?? new Dictionary<ExpFeatureId, bool>();
		_unitTestOverrides[feature] = flightEnabled;
	}

	public static bool IsFlightEnabled(SPSite site, Guid correlationId, ExpFeatureId feature)
	{
		string key = string.Format(CultureInfo.InvariantCulture, "FlightCache_{0}_{1}", new object[2]
		{
			(int)feature,
			correlationId
		});
		bool? flag;
		if (HttpContext.Current != null)
		{
			flag = HttpContext.Current.Items[key] as bool?;
			if (flag.HasValue)
			{
				return flag.Value;
			}
		}
		else
		{
			flag = PSMemoryCache.Default[key] as bool?;
			if (flag.HasValue)
			{
				return flag.Value;
			}
		}
		flag = DarkDeploymentUtility.IsFeatureEnabledForSite(feature, SPContext.Current, site);
		if (HttpContext.Current != null)
		{
			HttpContext.Current.Items[key] = flag.Value;
		}
		else
		{
			PSMemoryCache.Default.Set(key, flag.Value, new CacheItemPolicy
			{
				AbsoluteExpiration = DateTime.UtcNow.AddSeconds(5.0)
			});
		}
		return flag.Value;
	}

	public static bool IsFlightEnabled(IPJContext context, ExpFeatureId feature)
	{
		if (_unitTestOverrides != null && _unitTestOverrides.ContainsKey(feature))
		{
			return _unitTestOverrides[feature];
		}
		return IsFlightEnabled(context.Site, context.CorrelationId, feature);
	}
}
