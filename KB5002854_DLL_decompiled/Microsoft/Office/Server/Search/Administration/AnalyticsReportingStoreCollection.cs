using System;
using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Search.Administration;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class AnalyticsReportingStoreCollection : UpdatableCollection<Guid, AnalyticsReportingStore>
{
	private SearchServiceApplication application;

	internal AnalyticsReportingStoreCollection(SearchServiceApplication application)
	{
		this.application = application;
	}

	public AnalyticsReportingStore Create(SearchAnalyticsReportingDatabase db)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Invalid comparison between Unknown and I4
		if ((int)SPServer.LocalServerRole == 3)
		{
			ULS.SendTraceTag(7905428u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, "Unexpected usage of SPServerRole.SingleServer detected.  This server role is no longer supported.  Use SPServerRole.SingleServerFarm instead.");
			throw new InvalidOperationException(StringResourceManager.GetString(LocStringId.TopologyChangeInStandaloneInstall));
		}
		return CreateInternal(db);
	}

	public AnalyticsReportingStore Create(SPDatabaseParameters databaseParameters)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Invalid comparison between Unknown and I4
		if ((int)SPServer.LocalServerRole == 3)
		{
			ULS.SendTraceTag(7905429u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, "Unexpected usage of SPServerRole.SingleServer detected.  This server role is no longer supported.  Use SPServerRole.SingleServerFarm instead.");
			throw new InvalidOperationException(StringResourceManager.GetString(LocStringId.TopologyChangeInStandaloneInstall));
		}
		SearchAnalyticsReportingDatabase db = SearchAnalyticsReportingDatabase.CreateInstance(((SPPersistedObject)application).Farm, databaseParameters);
		return CreateInternal(db);
	}

	public AnalyticsReportingStore Create(string connectionString)
	{
		SPDatabaseParameters databaseParameters = SPDatabaseParameters.FromConnectionString(connectionString, (SPDatabaseParameterOptions)0);
		return Create(databaseParameters);
	}

	internal AnalyticsReportingStore Register(SearchAnalyticsReportingDatabase db)
	{
		Guid id = application.SettingsSearchApi.RegisterAnalyticsReportingStore(db);
		ForceRefresh();
		return base[id];
	}

	internal AnalyticsReportingStore CreateInternal(SearchAnalyticsReportingDatabase db)
	{
		if ((SPPersistedObject)(object)db == (SPPersistedObject)null)
		{
			throw new ArgumentNullException("db");
		}
		((SPPersistedObject)db).Provision();
		((SPPersistedObject)db).Update();
		db.SynchronizeAccessRules(application);
		return Register(db);
	}

	protected override void Refresh()
	{
		Dictionary<Guid, AnalyticsReportingStore> dictionary = new Dictionary<Guid, AnalyticsReportingStore>();
		foreach (SearchApi.AnalyticsReportingStoreInfo analyticsReportingStore in GetAnalyticsReportingStores(application))
		{
			if (values != null && values.TryGetValue(analyticsReportingStore.id, out var value))
			{
				value.Refresh(analyticsReportingStore);
			}
			else
			{
				value = new AnalyticsReportingStore(application, analyticsReportingStore);
			}
			dictionary.Add(analyticsReportingStore.id, value);
		}
		values = dictionary;
	}

	private static IEnumerable<SearchApi.AnalyticsReportingStoreInfo> GetAnalyticsReportingStores(SearchServiceApplication application)
	{
		return application.SettingsSearchApi.GetAnalyticsReportingStores();
	}

	internal void UpdateAnalyticsReportingStoreId(Guid oldId, Guid newId, string newName)
	{
		application.SettingsSearchApi.UpdateAnalyticsReportingStoreId(oldId, newId, newName);
		if (values.TryGetValue(oldId, out var value))
		{
			values.Remove(oldId);
			values.Add(newId, value);
		}
	}
}
