using System;
using System.Collections.Generic;
using System.Threading;
using System.Web;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Administration;

internal abstract class SPResourceTrackingSettingsWithCache : SPResourceTrackingSettings
{
	private SPResourceTallyCache<string> m_cache;

	internal SPResourceTallyCache<string> Cache
	{
		get
		{
			if (m_cache == null && base.WindowCount > 0 && base.WindowSize > TimeSpan.Zero)
			{
				SPResourceTallyCache<string> value = new SPResourceTallyCache<string>(TallyCalculator, base.WindowCount, new SPLongTickTimer(base.WindowSize.Ticks), StringComparer.Ordinal);
				Interlocked.CompareExchange(ref m_cache, value, null);
			}
			return m_cache;
		}
	}

	internal abstract SPResourceTallyType ResourceTallyType { get; }

	internal SPResourceTrackingSettingsWithCache(SPFarm farm)
		: base(farm)
	{
	}

	public SPResourceTrackingSettingsWithCache()
	{
	}

	protected internal override void InvalidateCache()
	{
		m_cache = null;
	}

	internal abstract SPResourceTrackingSettings SettingsFromContext(HttpContext context);

	private SPResourceTally GetTallyFromContext(HttpContext context, string name, SPResourceKind kind, int slots, SPLongTickTimer timer)
	{
		int num = 0;
		int num2 = 0;
		Dictionary<string, SPResourceThrottlingThresholds> customThrottlingLimits = null;
		SPResourceTrackingSettings sPResourceTrackingSettings = SettingsFromContext(context);
		SPWebApplication contextWebApplication = SPControl.GetContextWebApplication(context);
		if (sPResourceTrackingSettings != null && contextWebApplication != null && (sPResourceTrackingSettings.Rules.TryGetValue(kind, name, out var rule) || sPResourceTrackingSettings.Rules.TryGetValue(kind, null, out rule)))
		{
			if (num < rule.ThrottlingLimit)
			{
				num = rule.ThrottlingLimit;
			}
			if (num2 < rule.LoggingLimit)
			{
				num2 = rule.LoggingLimit;
			}
			if (rule.CustomThrottlingLimits != null)
			{
				customThrottlingLimits = rule.CustomThrottlingLimits;
			}
		}
		if (num == 0)
		{
			num = int.MaxValue;
		}
		if (num2 == 0)
		{
			num2 = int.MaxValue;
		}
		SPResourceTally result = null;
		if (num2 != int.MaxValue || num != int.MaxValue)
		{
			SPResourceTallySettings settings = new SPResourceTallySettings(timer, kind, GetDistributedCache(ResourceTallyType, kind, name), num2, num, ResourceTallyType, customThrottlingLimits);
			result = new SPResourceTally(settings, slots);
		}
		return result;
	}

	private SPResourceTallyDistributedCache GetDistributedCache(SPResourceTallyType tallyType, SPResourceKind kind, string identity)
	{
		if (base.UseFarmWideTally)
		{
			SPResourceTallyCache<string> cache = Cache;
			if (cache != null)
			{
				return cache.GetDistributedCache(tallyType, kind, identity);
			}
		}
		return null;
	}

	private SPResourceTally TallyCalculator(string name, SPResourceKind kind, int slots, SPLongTickTimer timer)
	{
		return GetTallyFromContext(HttpContext.Current, name, kind, slots, timer);
	}
}
