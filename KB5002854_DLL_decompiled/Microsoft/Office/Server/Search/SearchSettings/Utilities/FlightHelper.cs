using System;
using System.Collections.Generic;
using Microsoft.Ceres.Flighting;
using Microsoft.Office.Server.Search.SearchSettings.SqlOM;
using Microsoft.Office.Server.Search.SearchSettings.SqlOM.Query;
using Microsoft.Office.Server.Search.SearchSettings.SqlOM.SearchSubscriptionSettings;

namespace Microsoft.Office.Server.Search.SearchSettings.Utilities;

internal static class FlightHelper
{
	private static readonly Dictionary<Type, int> FlightDictionary = new Dictionary<Type, int>
	{
		{
			typeof(QueryThrottlingSettings),
			0
		},
		{
			typeof(IQueryLanguageResources),
			2
		},
		{
			typeof(RankingSearchSettings),
			4
		},
		{
			typeof(SearchSubscriptionSettingsAccessor),
			8
		}
	};

	internal static bool IsAccessorEnabled<T>()
	{
		if (!IsMasterFlightOn())
		{
			return false;
		}
		if (FlightDictionary.TryGetValue(typeof(T), out var value))
		{
			switch (value)
			{
			case 0:
				return IsQueryThrottlingSettingsEnabled();
			case 2:
				return IsQueryLanguageResourcesSettingsEnabled();
			case 4:
				return IsRankingSettingsEnabled();
			case 8:
				return IsSearchSubscriptionSettingsEnabled();
			}
		}
		throw new NotSupportedException();
	}

	private static bool IsMasterFlightOn()
	{
		return VariantConfigurationCache.IsFeatureEnabled((ExpFeatureId)1597837002);
	}

	private static bool IsQueryLanguageResourcesSettingsEnabled()
	{
		return VariantConfigurationCache.IsFeatureEnabled((ExpFeatureId)1099473259);
	}

	private static bool IsRankingSettingsEnabled()
	{
		return VariantConfigurationCache.IsFeatureEnabled((ExpFeatureId)(-1767963470));
	}

	private static bool IsQueryThrottlingSettingsEnabled()
	{
		return VariantConfigurationCache.IsFeatureEnabled((ExpFeatureId)(-1283955864));
	}

	private static bool IsSearchSubscriptionSettingsEnabled()
	{
		return VariantConfigurationCache.IsFeatureEnabled((ExpFeatureId)694153146);
	}
}
