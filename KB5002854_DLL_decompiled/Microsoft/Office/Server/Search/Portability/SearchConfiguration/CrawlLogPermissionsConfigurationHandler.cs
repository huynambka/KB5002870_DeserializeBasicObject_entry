using System;
using System.Collections.Generic;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.Office.Server.Search.Query;

namespace Microsoft.Office.Server.Search.Portability.SearchConfiguration;

internal sealed class CrawlLogPermissionsConfigurationHandler : ISearchConfigurationHandler
{
	private readonly ISearchAdminServiceApplication searchAdminServiceApplication;

	public CrawlLogPermissionsConfigurationHandler(ISearchAdminServiceApplication searchAdminServiceApplication)
	{
		this.searchAdminServiceApplication = searchAdminServiceApplication;
	}

	public ISearchConfiguration Export(SearchObjectOwner configurationOwner)
	{
		ISearchConfiguration result = null;
		if (configurationOwner.Level == SearchObjectLevel.SPSiteSubscription)
		{
			List<string> crawlLogPrincipal = searchAdminServiceApplication.GetCrawlLogPrincipal(configurationOwner.SPSiteSubscriptionId);
			result = new CrawlLogPermissionsConfiguration(crawlLogPrincipal);
		}
		return result;
	}

	public Type GetConfigurationType()
	{
		return typeof(CrawlLogPermissionsConfiguration);
	}
}
