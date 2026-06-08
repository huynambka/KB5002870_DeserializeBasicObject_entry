using System;
using System.Collections.Generic;
using System.Globalization;
using Microsoft.SharePoint.AppManagement;

namespace Microsoft.SharePoint;

internal sealed class TenantAppManager
{
	internal const int MaxRowsForSearch = 2000;

	private SPServiceContext serviceContext;

	private SPWeb web;

	private Guid TenantId
	{
		get
		{
			if (web.Site.SiteSubscription != null)
			{
				return web.Site.SiteSubscription.Id;
			}
			return Guid.Empty;
		}
	}

	internal TenantAppManager(SPWeb web)
	{
		if (web == null)
		{
			throw new ArgumentNullException("web");
		}
		this.web = web;
		serviceContext = SPServiceContext.GetContext(web.Site);
	}

	internal IEnumerable<SPMarketplaceAppInfo> GetAppsInTenant(string searchWord, int maxRows)
	{
		return GetAppsInTenant(TenantId, searchWord, maxRows);
	}

	internal IEnumerable<SPMarketplaceAppInfo> GetAppsInTenant(Guid siteSubscriptionId, string searchWord, int maxRows)
	{
		AppManagementServiceApplicationProxy proxy = GetProxy();
		int maxRows2 = maxRows;
		if (searchWord != null)
		{
			searchWord = searchWord.Trim();
		}
		if (!string.IsNullOrEmpty(searchWord))
		{
			maxRows2 = 2000;
		}
		IEnumerable<SPMarketplaceAppInfo> appsInTenant;
		using (new SPServiceContextScope(serviceContext))
		{
			appsInTenant = proxy.GetAppsInTenant(siteSubscriptionId, maxRows2);
		}
		if (!string.IsNullOrEmpty(searchWord))
		{
			int num = 0;
			List<SPMarketplaceAppInfo> list = new List<SPMarketplaceAppInfo>();
			foreach (SPMarketplaceAppInfo item in appsInTenant)
			{
				if (item.AppName.IndexOf(searchWord, StringComparison.CurrentCultureIgnoreCase) != -1)
				{
					list.Add(item);
					num++;
					if (num >= maxRows)
					{
						break;
					}
				}
			}
			return list;
		}
		return appsInTenant;
	}

	private AppManagementServiceApplicationProxy GetProxy()
	{
		AppManagementServiceApplicationProxy proxy = AppManagementServiceApplicationProxy.GetProxy(serviceContext);
		if (proxy == null)
		{
			throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "AppManagementServiceProxyNotAvailable"));
		}
		return proxy;
	}
}
