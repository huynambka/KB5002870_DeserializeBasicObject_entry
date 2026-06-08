using System;
using System.Collections.Generic;
using System.Globalization;
using Microsoft.SharePoint.AppManagement;

namespace Microsoft.SharePoint
{
	// Token: 0x020038C8 RID: 14536
	internal sealed class TenantAppManager
	{
		// Token: 0x1700A92E RID: 43310
		// (get) Token: 0x06021AD4 RID: 137940 RVA: 0x00BBDE91 File Offset: 0x00BBC091
		private Guid TenantId
		{
			get
			{
				if (this.web.Site.SiteSubscription != null)
				{
					return this.web.Site.SiteSubscription.Id;
				}
				return Guid.Empty;
			}
		}

		// Token: 0x06021AD5 RID: 137941 RVA: 0x00BBDEC5 File Offset: 0x00BBC0C5
		internal TenantAppManager(SPWeb web)
		{
			if (web == null)
			{
				throw new ArgumentNullException("web");
			}
			this.web = web;
			this.serviceContext = SPServiceContext.GetContext(web.Site);
		}

		// Token: 0x06021AD6 RID: 137942 RVA: 0x00BBDEF3 File Offset: 0x00BBC0F3
		internal IEnumerable<SPMarketplaceAppInfo> GetAppsInTenant(string searchWord, int maxRows)
		{
			return this.GetAppsInTenant(this.TenantId, searchWord, maxRows);
		}

		// Token: 0x06021AD7 RID: 137943 RVA: 0x00BBDF04 File Offset: 0x00BBC104
		internal IEnumerable<SPMarketplaceAppInfo> GetAppsInTenant(Guid siteSubscriptionId, string searchWord, int maxRows)
		{
			AppManagementServiceApplicationProxy proxy = this.GetProxy();
			int num = maxRows;
			if (searchWord != null)
			{
				searchWord = searchWord.Trim();
			}
			if (!string.IsNullOrEmpty(searchWord))
			{
				num = 2000;
			}
			IEnumerable<SPMarketplaceAppInfo> appsInTenant;
			using (new SPServiceContextScope(this.serviceContext))
			{
				appsInTenant = proxy.GetAppsInTenant(siteSubscriptionId, num);
			}
			if (!string.IsNullOrEmpty(searchWord))
			{
				int num2 = 0;
				List<SPMarketplaceAppInfo> list = new List<SPMarketplaceAppInfo>();
				foreach (SPMarketplaceAppInfo spmarketplaceAppInfo in appsInTenant)
				{
					if (spmarketplaceAppInfo.AppName.IndexOf(searchWord, StringComparison.CurrentCultureIgnoreCase) != -1)
					{
						list.Add(spmarketplaceAppInfo);
						num2++;
						if (num2 >= maxRows)
						{
							break;
						}
					}
				}
				return list;
			}
			return appsInTenant;
		}

		// Token: 0x06021AD8 RID: 137944 RVA: 0x00BBDFD8 File Offset: 0x00BBC1D8
		private AppManagementServiceApplicationProxy GetProxy()
		{
			AppManagementServiceApplicationProxy proxy = AppManagementServiceApplicationProxy.GetProxy(this.serviceContext);
			if (proxy == null)
			{
				throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "AppManagementServiceProxyNotAvailable", new object[0]));
			}
			return proxy;
		}

		// Token: 0x0401B156 RID: 110934
		internal const int MaxRowsForSearch = 2000;

		// Token: 0x0401B157 RID: 110935
		private SPServiceContext serviceContext;

		// Token: 0x0401B158 RID: 110936
		private SPWeb web;
	}
}
