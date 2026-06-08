using System;
using System.Collections.Generic;
using System.Data.Linq;
using System.Linq;
using System.Runtime.Serialization;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.Office.Server.Search.Portability.SearchConfiguration;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Internal;

namespace Microsoft.Office.Server.Search.Portability.Helpers;

internal static class SearchConfigurationPortabilityHelper
{
	internal static readonly Guid ContentPushTenantConfigurationKillSwitch = new Guid("8960FE18-8A92-4A09-B362-B27BD76B7A76");

	internal static IEnumerable<Type> DefaultConfigurationTypes => from handler in CreateDefaultConfigurationHandlers(SearchConfigurationPortabilityContext.DummyConfigurationPortabilityContext)
		select handler.GetConfigurationType();

	internal static IEnumerable<ISearchConfigurationHandler> CreateDefaultConfigurationHandlers(ISearchConfigurationPortabilityContext searchConfigurationPortabilityContext)
	{
		List<ISearchConfigurationHandler> list = new List<ISearchConfigurationHandler>();
		list.Add(new SearchSchemaConfigurationPortabilityHandler(searchConfigurationPortabilityContext));
		list.Add(new SearchRankingModelConfigurationPortabilityHandler(searchConfigurationPortabilityContext));
		list.Add(new SearchQueryConfigurationPortabilityHandler(searchConfigurationPortabilityContext.ExportImportManager));
		list.Add(new SearchQuerySuggestionConfigurationHandler(searchConfigurationPortabilityContext));
		list.Add(new QueryClientTypeMappingConfigurationHandler(searchConfigurationPortabilityContext.QueryClientTpeClientTypeOperations));
		list.Add(new SearchAuthorityPagesConfigurationHandler(searchConfigurationPortabilityContext.SearchSiteAdministrationServiceApplication));
		list.Add(new CrawlLogPermissionsConfigurationHandler(searchConfigurationPortabilityContext.SearchAdminServiceApplication));
		list.Add(new SearchSubscriptionSettingsConfigurationPortabilityHandler(searchConfigurationPortabilityContext));
		List<ISearchConfigurationHandler> list2 = list;
		if (!SPKillSwitch.IsActivated(ContentPushTenantConfigurationKillSwitch, "7/26/2017", "ContentPushTenantConfigurationKillSwitch"))
		{
			list2.Add(new ContentPushTenantConfigurationHandler(searchConfigurationPortabilityContext));
		}
		return list2;
	}

	internal static IEnumerable<ISearchConfigurationPortabilityHandler> CreateLegacyConfigurationHandlers(ISearchConfigurationPortabilityContext searchConfigurationPortabilityContext)
	{
		List<ISearchConfigurationPortabilityHandler> list = new List<ISearchConfigurationPortabilityHandler>();
		list.Add(new SearchSchemaConfigurationPortabilityHandler(searchConfigurationPortabilityContext));
		list.Add(new SearchQueryConfigurationPortabilityHandler(searchConfigurationPortabilityContext.ExportImportManager));
		list.Add(new SearchRankingModelConfigurationPortabilityHandler(searchConfigurationPortabilityContext));
		return list;
	}

	internal static IEnumerable<SearchObjectOwner> GetAllLocallyKnownSearchObjectOwners(IEnumerable<Guid> siteSubscriptionIds, string settingsDbConnectionString)
	{
		HashSet<SearchObjectOwner> hashSet;
		using (DataContext dataContext = new DataContext(settingsDbConnectionString))
		{
			Table<MSSOwners> table = dataContext.GetTable<MSSOwners>();
			IQueryable<SearchObjectOwner> collection = from configurationOwner in table
				where siteSubscriptionIds.Contains(configurationOwner.TenantId.GetValueOrDefault())
				select configurationOwner.CreateSearchObjectOwner();
			hashSet = new HashSet<SearchObjectOwner>(collection);
			Table<MSSSiteCollection> table2 = dataContext.GetTable<MSSSiteCollection>();
			IQueryable<SearchObjectOwner> queryable = from siteSubscriptionSchemaOwner in table2
				where siteSubscriptionIds.Contains(siteSubscriptionSchemaOwner.TenantId)
				select siteSubscriptionSchemaOwner.CreateSearchObjectOwner();
			foreach (SearchObjectOwner item in queryable)
			{
				hashSet.Add(item);
			}
		}
		foreach (Guid siteSubscriptionId in siteSubscriptionIds)
		{
			hashSet.Add(new SearchObjectOwner(Guid.Empty, Guid.Empty, siteSubscriptionId, SearchObjectOwner.LocalSPFarmId));
		}
		return hashSet;
	}

	internal static SPSiteSubscription GetSiteSubscriptionObject(IEnumerable<KeyValuePair<SearchObjectOwner, IEnumerable<ISearchConfiguration>>> searchConfiguration)
	{
		return GetSharepointSiteSubscription(searchConfiguration.Single((KeyValuePair<SearchObjectOwner, IEnumerable<ISearchConfiguration>> ownerConfigurationPair) => ownerConfigurationPair.Key.Level == SearchObjectLevel.SPSiteSubscription).Key.SPSiteSubscriptionId);
	}

	private static SPSiteSubscription GetSharepointSiteSubscription(Guid siteSubscriptionId)
	{
		return ((IEnumerable<SPSiteSubscription>)SPFarm.Local.SiteSubscriptions).Single((SPSiteSubscription siteSub) => siteSub.Id.Id == siteSubscriptionId);
	}

	internal static HashSet<SearchObjectOwner> GetAllSearchObjectOwners(SPSiteSubscription siteSubscription)
	{
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Invalid comparison between Unknown and I4
		HashSet<SearchObjectOwner> hashSet = new HashSet<SearchObjectOwner>();
		SPWeb contextWeb = null;
		foreach (SPSite sharepointSite in siteSubscription.GetSharepointSites())
		{
			SPWeb val = null;
			foreach (SPWeb sharepointWeb in sharepointSite.GetSharepointWebs())
			{
				hashSet.Add(new SearchObjectOwner(SearchObjectLevel.SPWeb, sharepointWeb));
				if (sharepointWeb.CurrentUser.IsSiteAdmin)
				{
					val = sharepointWeb;
				}
			}
			hashSet.Add(new SearchObjectOwner(SearchObjectLevel.SPSite, val));
			if ((int)sharepointSite.AdministrationSiteType == 1)
			{
				contextWeb = val;
			}
		}
		hashSet.Add(new SearchObjectOwner(SearchObjectLevel.SPSiteSubscription, contextWeb));
		return hashSet;
	}

	private static IEnumerable<SPSite> GetSharepointSites(this SPSiteSubscription siteSubscription)
	{
		return (IEnumerable<SPSite>)siteSubscription.Sites;
	}

	private static IEnumerable<SPWeb> GetSharepointWebs(this SPSite site)
	{
		return (IEnumerable<SPWeb>)site.AllWebs;
	}

	internal static DataContractSerializer CreateXmlSerializer(IEnumerable<Type> configurationTypes)
	{
		return new DataContractSerializer(typeof(Dictionary<SearchObjectOwner, IEnumerable<ISearchConfiguration>>), configurationTypes);
	}
}
