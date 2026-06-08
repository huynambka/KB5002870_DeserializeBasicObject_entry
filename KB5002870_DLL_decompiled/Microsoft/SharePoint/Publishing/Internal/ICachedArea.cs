using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;

namespace Microsoft.SharePoint.Publishing.Internal;

internal interface ICachedArea : ICachedObject, IDisposable, ICacheAble
{
	bool IsArea { get; }

	int AuthenticatedPageCacheProfileId { get; }

	Guid PagesListId { get; }

	string PagesListName { get; }

	Hashtable Properties { get; }

	int AnonymousPageCacheProfileId { get; }

	string VariationGroupId { get; }

	ThreadSafeCache<string, CachedCatalogInfo> CatalogSettingsCache { get; }

	List<string> CatalogQueryProperties { get; }

	bool IsMarkedAsInVariationSourceHierarchy { get; }

	int VariationLocaleLcid { get; }

	string Locale { get; }

	Dictionary<Guid, AddinSettings> SiteServicesAddinsSettingsCache { get; }

	string PublicSiteUrl { get; }

	string DefaultPageUrl { get; }

	int LocaleLcid { get; }

	int LanguageLcid { get; }

	string[] ChildWebNames { get; }

	bool InheritCurrentNavigation { get; }

	bool NavigationShowSiblings { get; }

	bool CurrentNavigationIncludeSubSites { get; }

	bool CurrentNavigationIncludePages { get; }

	bool GlobalNavigationIncludePages { get; }

	bool InheritGlobalNavigation { get; }

	bool GlobalNavigationIncludeSubSites { get; }

	int GlobalNavigationDynamicChildLimit { get; }

	int CurrentNavigationDynamicChildLimit { get; }

	AutomaticSortingMethod NavigationAutomaticSortingMethod { get; }

	OrderingMethod NavigationOrderingMethod { get; }

	bool NavigationSortAscending { get; }

	int CollationLCID { get; }

	string GetEffectiveAvailablePageLayoutsString(ICachedObjectFactory factory);

	string GetEffectiveDefaultPageLayoutString();

	string GetEffectiveNewPageUrlToken();

	ICachedList GetChildListByGuid(Guid listIdGuid);

	SiteDataResults GetCrossListQueryResults(SPSiteDataQuery query, SPWeb currentContext, bool onlyPopulateCache, bool useSpQueryOnList, int localLcid);

	void SetParent(ICachedArea parentArea);

	ICachedList GetChildListByUrl(string listurl);

	List<ICachedListItem> GetChildForListByQuery(string listName, SPQuery query, SPWeb contextWeb, bool onlyPopulateCache, ref List<ICachedObjectWrapper> itemsFetched, bool skipIfThrottled = false);

	DataTable GetCrossListQuery(SPSiteDataQuery query, SPWeb currentContext, bool onlyPopulateCache, bool useSpQueryOnList, int localLcid = 0);

	ICachedList GetChildList(string listName);
}
