using System;
using System.Collections.Generic;
using System.Globalization;
using System.Security;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.AppManagement;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint;

internal sealed class SPSiteSubscriptionAutoHostedAppLicence
{
	private SPServiceContext serviceContext;

	public SPSiteSubscriptionAutoHostedAppLicence(SPWeb web)
	{
		if (web == null)
		{
			throw new ArgumentNullException("web");
		}
		serviceContext = SPServiceContext.GetContext(web.Site);
	}

	public SPSiteSubscriptionAutoHostedAppLicence(SPServiceContext serviceContext)
	{
		if (serviceContext == null)
		{
			throw new ArgumentNullException("serviceContext");
		}
		this.serviceContext = serviceContext;
	}

	public SPSiteSubscriptionAutoHostedAppLicenseInfo GetSiteSubscriptionAppSeatData()
	{
		AppManagementServiceApplicationProxy proxy = GetProxy();
		SPSiteSubscriptionAutoHostedAppLicenseInfo sPSiteSubscriptionAutoHostedAppLicenseInfo = null;
		using (new SPServiceContextScope(serviceContext))
		{
			return proxy.GetSiteSubscriptionAppSeatData();
		}
	}

	private AppManagementServiceApplicationProxy GetProxy()
	{
		AppManagementServiceApplicationProxy proxy = AppManagementServiceApplicationProxy.GetProxy(serviceContext);
		if (proxy == null)
		{
			throw new InvalidOperationException(SPResource.GetString(CultureInfo.CurrentUICulture, "AppManagementServiceProxyNotAvailable"));
		}
		return proxy;
	}

	internal static SPSiteSubscriptionAutoHostedAppLicenseInfo IncrementSiteSubscriptionAppInstanceCounter()
	{
		if (SPFarm.Local.CurrentUserIsAdministrator())
		{
			SPServiceContext current = SPServiceContext.Current;
			AppManagementServiceApplicationProxy proxy = GetProxy(current);
			return proxy.IncrementSiteSubscriptionAppInstanceCounter();
		}
		throw new SecurityException(SPResource.GetString("AccessDenied"));
	}

	internal static SPSiteSubscriptionAutoHostedAppLicenseInfo DecrementSiteSubscriptionAppInstanceCounter()
	{
		if (SPFarm.Local.CurrentUserIsAdministrator())
		{
			SPServiceContext current = SPServiceContext.Current;
			AppManagementServiceApplicationProxy proxy = GetProxy(current);
			return proxy.DecrementSiteSubscriptionAppInstanceCounter();
		}
		throw new SecurityException(SPResource.GetString("AccessDenied"));
	}

	internal static void SetSiteSubscriptionAppInstanceCounter(Dictionary<Guid, int> siteSubscriptionAppInstanceCountCatalog)
	{
		if (SPFarm.Local.CurrentUserIsAdministrator())
		{
			foreach (KeyValuePair<Guid, int> item in siteSubscriptionAppInstanceCountCatalog)
			{
				SPSiteSubscriptionIdentifier siteSubscriptionId = new SPSiteSubscriptionIdentifier(item.Key);
				SPServiceContext context = SPServiceContext.GetContext(SPServiceApplicationProxyGroup.Default, siteSubscriptionId);
				using (new SPServiceContextScope(context))
				{
					AppManagementServiceApplicationProxy proxy = GetProxy(SPServiceContext.Current);
					SPSiteSubscriptionAutoHostedAppLicenseInfo siteSubscriptionAppSeatData = proxy.GetSiteSubscriptionAppSeatData();
					if (siteSubscriptionAppSeatData != null && siteSubscriptionAppSeatData.CurrentAutohostedAppInstanceCount != item.Value)
					{
						try
						{
							proxy.SetSiteSubscriptionAppInstanceCounter(item.Key, item.Value);
							ULS.SendTraceTag(2144391u, ULSCat.msoulscat_WSS_AppHostingQuotaManagement, ULSTraceLevel.Verbose, "Updating auto hosted app instance counter for {0} from {1} to {2}", item.Key.ToString(), siteSubscriptionAppSeatData.CurrentAutohostedAppInstanceCount, item.Value);
						}
						catch (Exception ex)
						{
							ULS.SendTraceTag(2144392u, ULSCat.msoulscat_WSS_AppHostingQuotaManagement, ULSTraceLevel.Unexpected, "Exception in setting AppInstanceCounter", ex.Message);
						}
					}
				}
			}
			return;
		}
		throw new SecurityException(SPResource.GetString("AccessDenied"));
	}

	private static AppManagementServiceApplicationProxy GetProxy(SPServiceContext context)
	{
		AppManagementServiceApplicationProxy proxy = AppManagementServiceApplicationProxy.GetProxy(context);
		if (proxy == null)
		{
			throw new InvalidOperationException(SPResource.GetString(CultureInfo.CurrentUICulture, "AppManagementServiceProxyNotAvailable"));
		}
		return proxy;
	}
}
