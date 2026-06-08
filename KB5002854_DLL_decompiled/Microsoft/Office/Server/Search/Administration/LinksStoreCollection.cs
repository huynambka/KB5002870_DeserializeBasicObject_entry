using System;
using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Search.Administration;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class LinksStoreCollection : UpdatableCollection<Guid, LinksStore>
{
	private SearchServiceApplication application;

	internal LinksStoreCollection(SearchServiceApplication application)
	{
		this.application = application;
	}

	public LinksStore Create(SearchLinksDatabase db)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Invalid comparison between Unknown and I4
		if ((int)SPServer.LocalServerRole == 3)
		{
			ULS.SendTraceTag(7905433u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, "Unexpected usage of SPServerRole.SingleServer detected.  This server role is no longer supported.  Use SPServerRole.SingleServerFarm instead.");
			throw new InvalidOperationException(StringResourceManager.GetString(LocStringId.TopologyChangeInStandaloneInstall));
		}
		return CreateInternal(db);
	}

	public LinksStore Create(SPDatabaseParameters databaseParameters)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Invalid comparison between Unknown and I4
		if ((int)SPServer.LocalServerRole == 3)
		{
			ULS.SendTraceTag(7905434u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, "Unexpected usage of SPServerRole.SingleServer detected.  This server role is no longer supported.  Use SPServerRole.SingleServerFarm instead.");
			throw new InvalidOperationException(StringResourceManager.GetString(LocStringId.TopologyChangeInStandaloneInstall));
		}
		SearchLinksDatabase db = SearchLinksDatabase.CreateInstance(((SPPersistedObject)application).Farm, databaseParameters);
		return CreateInternal(db);
	}

	public LinksStore Create(string connectionString)
	{
		SPDatabaseParameters databaseParameters = SPDatabaseParameters.FromConnectionString(connectionString, (SPDatabaseParameterOptions)0);
		return Create(databaseParameters);
	}

	internal LinksStore Register(SearchLinksDatabase db)
	{
		Guid id = application.SettingsSearchApi.RegisterLinksStore(db);
		ForceRefresh();
		return base[id];
	}

	internal LinksStore CreateInternal(SearchLinksDatabase db)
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
		Dictionary<Guid, LinksStore> dictionary = new Dictionary<Guid, LinksStore>();
		foreach (SearchApi.LinksStoreInfo linkStore in GetLinkStores(application))
		{
			if (values != null && values.TryGetValue(linkStore.id, out var value))
			{
				value.Refresh(linkStore);
			}
			else
			{
				value = new LinksStore(application, linkStore);
			}
			dictionary.Add(linkStore.id, value);
		}
		values = dictionary;
	}

	private static IEnumerable<SearchApi.LinksStoreInfo> GetLinkStores(SearchServiceApplication application)
	{
		return application.SettingsSearchApi.GetLinksStores();
	}

	internal void UpdateLinksStoreId(Guid oldId, Guid newId, string newName)
	{
		application.SettingsSearchApi.UpdateLinksStoreId(oldId, newId, newName);
		if (values.TryGetValue(oldId, out var value))
		{
			values.Remove(oldId);
			values.Add(newId, value);
		}
	}
}
