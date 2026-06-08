using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using Microsoft.SharePoint.Client;

namespace Microsoft.Office.Server.Search.lib.OM.SearchSubscriptionSettings;

[ClientCallableType(Name = "SearchTenantSettings", ServerTypeId = "{6925583d-b964-4799-94f7-8d569e0deb9c}", ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
[DataContract]
public class SearchTenantSettings
{
	[DataMember]
	public Guid RealmId { get; set; }

	[DataMember]
	public Guid TenantId { get; set; }

	[DataMember]
	public bool IsActive { get; private set; }

	[DataMember]
	public bool IsReadonly { get; private set; }

	[DataMember]
	public IDictionary<string, object> Settings { get; set; }

	[DataMember]
	public long SettingsVersion { get; private set; }

	[DataMember]
	public DateTime LastUpdateTimeUtc { get; private set; }

	[DataMember]
	public TenantRoutingSettings TenantRoutingSettings { get; set; }

	[ClientCallable(ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public SearchTenantSettings(Guid tenantId, Guid realmId, bool isActive, bool isReadonly, long settingsVersion, DateTime lastUpdateTimeUtc, IDictionary<string, object> settings)
	{
		TenantId = tenantId;
		RealmId = realmId;
		IsActive = isActive;
		IsReadonly = isReadonly;
		SettingsVersion = settingsVersion;
		LastUpdateTimeUtc = lastUpdateTimeUtc;
		Settings = settings;
	}

	[ClientCallable(ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public SearchTenantSettings(Guid tenantId, Guid realmId, bool isActive, bool isReadonly, long settingsVersion, DateTime lastUpdateTimeUtc, IDictionary<string, object> settings, TenantRoutingSettings tenantRoutingSettings = null)
		: this(tenantId, realmId, isActive, isReadonly, settingsVersion, lastUpdateTimeUtc, settings)
	{
		TenantRoutingSettings = tenantRoutingSettings;
	}

	public override bool Equals(object obj)
	{
		if (obj == null || GetType() != obj.GetType())
		{
			return false;
		}
		if (!(obj is SearchTenantSettings searchTenantSettings))
		{
			return false;
		}
		if (!RealmId.Equals(searchTenantSettings.RealmId) || !TenantId.Equals(searchTenantSettings.TenantId) || !IsActive.Equals(searchTenantSettings.IsActive) || !IsReadonly.Equals(searchTenantSettings.IsReadonly))
		{
			return false;
		}
		if (Settings == null)
		{
			return searchTenantSettings.Settings == null;
		}
		if (searchTenantSettings.Settings == null)
		{
			return false;
		}
		if (Settings.Count != searchTenantSettings.Settings.Count)
		{
			return false;
		}
		foreach (KeyValuePair<string, object> setting in Settings)
		{
			if (!searchTenantSettings.Settings.TryGetValue(setting.Key, out var value) || setting.Value.Equals(value))
			{
				return false;
			}
		}
		if (TenantRoutingSettings == null)
		{
			return searchTenantSettings.TenantRoutingSettings == null;
		}
		return TenantRoutingSettings.Equals(searchTenantSettings.TenantRoutingSettings);
	}

	public override int GetHashCode()
	{
		int num = 23;
		if (Settings == null)
		{
			num = num * 19 + RealmId.GetHashCode();
			num = num * 19 + TenantId.GetHashCode();
			num = num * 19 + IsActive.GetHashCode();
			num = num * 19 + IsReadonly.GetHashCode();
			return num * 19 + ((TenantRoutingSettings != null) ? TenantRoutingSettings.GetHashCode() : 0);
		}
		num = num * 19 + ((TenantRoutingSettings != null) ? TenantRoutingSettings.GetHashCode() : 0);
		return num * 19 + Settings.Aggregate(0, (int i, KeyValuePair<string, object> setting) => i ^ (setting.Key.GetHashCode() * 397) ^ setting.Value.GetHashCode());
	}
}
