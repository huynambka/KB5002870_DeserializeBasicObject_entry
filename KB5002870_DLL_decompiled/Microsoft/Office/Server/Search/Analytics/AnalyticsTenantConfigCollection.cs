using System;
using System.Collections;
using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Search.Analytics;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal class AnalyticsTenantConfigCollection : IEnumerable<AnalyticsTenantConfig>, IEnumerable<KeyValuePair<Guid, AnalyticsTenantConfig>>, IEnumerable
{
	internal Dictionary<Guid, AnalyticsTenantSettingsData> _tenantSettingsCollection;

	internal AnalyticsTenantConfigCollection()
	{
		_tenantSettingsCollection = new Dictionary<Guid, AnalyticsTenantSettingsData>();
	}

	internal void Add(AnalyticsTenantSettingsData ts)
	{
		_tenantSettingsCollection.Add(ts.TenantId, ts);
	}

	internal static AnalyticsTenantConfig GetLocal(SearchServiceApplication serviceApplication, Guid tenantId)
	{
		return GetSingle((IAnalyticsServiceApplication)(object)serviceApplication, tenantId);
	}

	internal static AnalyticsTenantConfigCollection GetLocal(SearchServiceApplication serviceApplication)
	{
		return GetAll((IAnalyticsServiceApplication)(object)serviceApplication, 20000);
	}

	internal static AnalyticsTenantConfig GetRemote(SearchServiceApplicationProxy proxy, Guid tenantId)
	{
		return GetSingle((IAnalyticsServiceApplication)(object)proxy, tenantId);
	}

	internal static AnalyticsTenantConfigCollection GetRemote(SearchServiceApplicationProxy proxy)
	{
		return GetAll((IAnalyticsServiceApplication)(object)proxy, 1000);
	}

	internal static AnalyticsTenantConfig GetSingle(IAnalyticsServiceApplication application, Guid tenantId)
	{
		if (application == null)
		{
			throw new ArgumentNullException("application");
		}
		AnalyticsTenantConfig result = null;
		AnalyticsTenantSettingsData rawAnayticsTenantSettings = application.GetRawAnayticsTenantSettings(tenantId);
		if (rawAnayticsTenantSettings != null)
		{
			result = new AnalyticsTenantConfig(rawAnayticsTenantSettings);
		}
		return result;
	}

	internal static AnalyticsTenantConfigCollection GetAll(IAnalyticsServiceApplication application, int maxBatchSize)
	{
		if (application == null)
		{
			throw new ArgumentNullException("application");
		}
		AnalyticsTenantConfigCollection analyticsTenantConfigCollection = new AnalyticsTenantConfigCollection();
		AnalyticsTenantSettingsDataBatch rawAnalyticsTenantSettingsBatch = application.GetRawAnalyticsTenantSettingsBatch(maxBatchSize, Guid.Empty);
		while (rawAnalyticsTenantSettingsBatch != null && rawAnalyticsTenantSettingsBatch.Settings != null && rawAnalyticsTenantSettingsBatch.Settings.Count > 0)
		{
			foreach (AnalyticsTenantSettingsData setting in rawAnalyticsTenantSettingsBatch.Settings)
			{
				analyticsTenantConfigCollection.Add(setting);
			}
			if (rawAnalyticsTenantSettingsBatch.Settings.Count < maxBatchSize)
			{
				break;
			}
			rawAnalyticsTenantSettingsBatch = application.GetRawAnalyticsTenantSettingsBatch(maxBatchSize, rawAnalyticsTenantSettingsBatch.LastTenantId);
		}
		return analyticsTenantConfigCollection;
	}

	internal AnalyticsTenantConfig GetAnalyticsTenantConfig(Guid tenantId)
	{
		AnalyticsTenantConfig result = null;
		if (_tenantSettingsCollection.ContainsKey(tenantId))
		{
			result = new AnalyticsTenantConfig(_tenantSettingsCollection[tenantId]);
		}
		return result;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	IEnumerator<AnalyticsTenantConfig> IEnumerable<AnalyticsTenantConfig>.GetEnumerator()
	{
		return new AnalyticsTenantConfigEnumerator(this);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public IEnumerator GetEnumerator()
	{
		return new AnalyticsTenantConfigEnumerator(this);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	IEnumerator<KeyValuePair<Guid, AnalyticsTenantConfig>> IEnumerable<KeyValuePair<Guid, AnalyticsTenantConfig>>.GetEnumerator()
	{
		return new AnalyticsTenantConfigEnumerator(this);
	}
}
