using System;
using System.Collections.Generic;
using Microsoft.Office.Server.Search.Administration;

namespace Microsoft.Office.Server.Search.Portability.SearchConfiguration;

internal sealed class SearchAuthorityPagesConfigurationHandler : ISearchConfigurationHandler
{
	private readonly ISearchSiteAdministrationServiceApplication searchSiteAdministrationServiceApplication;

	public SearchAuthorityPagesConfigurationHandler(ISearchSiteAdministrationServiceApplication searchSiteAdministrationServiceApplication)
	{
		this.searchSiteAdministrationServiceApplication = searchSiteAdministrationServiceApplication;
	}

	public ISearchConfiguration Export(SearchObjectOwner configurationOwner)
	{
		ISearchConfiguration result = null;
		if (configurationOwner.Level == SearchObjectLevel.SPSiteSubscription)
		{
			List<AuthorityPage> authorityPages = searchSiteAdministrationServiceApplication.GetAuthorityPages(configurationOwner);
			List<DemotedSite> demotedSites = searchSiteAdministrationServiceApplication.GetDemotedSites(configurationOwner);
			result = new SearchAuthorityPagesConfiguration(authorityPages, demotedSites);
		}
		return result;
	}

	public Type GetConfigurationType()
	{
		return typeof(SearchAuthorityPagesConfiguration);
	}
}
