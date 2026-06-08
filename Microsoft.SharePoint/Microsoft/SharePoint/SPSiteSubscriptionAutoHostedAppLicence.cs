using System;
using System.Collections.Generic;
using System.Globalization;
using System.Security;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.AppManagement;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint
{
	// Token: 0x020038C7 RID: 14535
	internal sealed class SPSiteSubscriptionAutoHostedAppLicence
	{
		// Token: 0x06021ACC RID: 137932 RVA: 0x00BBDB51 File Offset: 0x00BBBD51
		public SPSiteSubscriptionAutoHostedAppLicence(SPWeb web)
		{
			if (web == null)
			{
				throw new ArgumentNullException("web");
			}
			this.serviceContext = SPServiceContext.GetContext(web.Site);
		}

		// Token: 0x06021ACD RID: 137933 RVA: 0x00BBDB78 File Offset: 0x00BBBD78
		public SPSiteSubscriptionAutoHostedAppLicence(SPServiceContext serviceContext)
		{
			if (serviceContext == null)
			{
				throw new ArgumentNullException("serviceContext");
			}
			this.serviceContext = serviceContext;
		}

		// Token: 0x06021ACE RID: 137934 RVA: 0x00BBDB9C File Offset: 0x00BBBD9C
		public SPSiteSubscriptionAutoHostedAppLicenseInfo GetSiteSubscriptionAppSeatData()
		{
			AppManagementServiceApplicationProxy proxy = this.GetProxy();
			SPSiteSubscriptionAutoHostedAppLicenseInfo spsiteSubscriptionAutoHostedAppLicenseInfo = null;
			using (new SPServiceContextScope(this.serviceContext))
			{
				spsiteSubscriptionAutoHostedAppLicenseInfo = proxy.GetSiteSubscriptionAppSeatData();
			}
			return spsiteSubscriptionAutoHostedAppLicenseInfo;
		}

		// Token: 0x06021ACF RID: 137935 RVA: 0x00BBDBE4 File Offset: 0x00BBBDE4
		private AppManagementServiceApplicationProxy GetProxy()
		{
			AppManagementServiceApplicationProxy proxy = AppManagementServiceApplicationProxy.GetProxy(this.serviceContext);
			if (proxy == null)
			{
				throw new InvalidOperationException(SPResource.GetString(CultureInfo.CurrentUICulture, "AppManagementServiceProxyNotAvailable", new object[0]));
			}
			return proxy;
		}

		// Token: 0x06021AD0 RID: 137936 RVA: 0x00BBDC24 File Offset: 0x00BBBE24
		internal static SPSiteSubscriptionAutoHostedAppLicenseInfo IncrementSiteSubscriptionAppInstanceCounter()
		{
			if (SPFarm.Local.CurrentUserIsAdministrator())
			{
				SPServiceContext spserviceContext = SPServiceContext.Current;
				AppManagementServiceApplicationProxy proxy = SPSiteSubscriptionAutoHostedAppLicence.GetProxy(spserviceContext);
				return proxy.IncrementSiteSubscriptionAppInstanceCounter();
			}
			throw new SecurityException(SPResource.GetString("AccessDenied", new object[0]));
		}

		// Token: 0x06021AD1 RID: 137937 RVA: 0x00BBDC68 File Offset: 0x00BBBE68
		internal static SPSiteSubscriptionAutoHostedAppLicenseInfo DecrementSiteSubscriptionAppInstanceCounter()
		{
			if (SPFarm.Local.CurrentUserIsAdministrator())
			{
				SPServiceContext spserviceContext = SPServiceContext.Current;
				AppManagementServiceApplicationProxy proxy = SPSiteSubscriptionAutoHostedAppLicence.GetProxy(spserviceContext);
				return proxy.DecrementSiteSubscriptionAppInstanceCounter();
			}
			throw new SecurityException(SPResource.GetString("AccessDenied", new object[0]));
		}

		// Token: 0x06021AD2 RID: 137938 RVA: 0x00BBDCAC File Offset: 0x00BBBEAC
		internal static void SetSiteSubscriptionAppInstanceCounter(Dictionary<Guid, int> siteSubscriptionAppInstanceCountCatalog)
		{
			if (SPFarm.Local.CurrentUserIsAdministrator())
			{
				using (Dictionary<Guid, int>.Enumerator enumerator = siteSubscriptionAppInstanceCountCatalog.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						KeyValuePair<Guid, int> keyValuePair = enumerator.Current;
						SPSiteSubscriptionIdentifier spsiteSubscriptionIdentifier = new SPSiteSubscriptionIdentifier(keyValuePair.Key);
						SPServiceContext context = SPServiceContext.GetContext(SPServiceApplicationProxyGroup.Default, spsiteSubscriptionIdentifier);
						using (new SPServiceContextScope(context))
						{
							AppManagementServiceApplicationProxy proxy = SPSiteSubscriptionAutoHostedAppLicence.GetProxy(SPServiceContext.Current);
							SPSiteSubscriptionAutoHostedAppLicenseInfo siteSubscriptionAppSeatData = proxy.GetSiteSubscriptionAppSeatData();
							if (siteSubscriptionAppSeatData != null && siteSubscriptionAppSeatData.CurrentAutohostedAppInstanceCount != keyValuePair.Value)
							{
								try
								{
									proxy.SetSiteSubscriptionAppInstanceCounter(keyValuePair.Key, keyValuePair.Value);
									ULS.SendTraceTag(2144391U, ULSCat.msoulscat_WSS_AppHostingQuotaManagement, ULSTraceLevel.Verbose, "Updating auto hosted app instance counter for {0} from {1} to {2}", new object[]
									{
										keyValuePair.Key.ToString(),
										siteSubscriptionAppSeatData.CurrentAutohostedAppInstanceCount,
										keyValuePair.Value
									});
								}
								catch (Exception ex)
								{
									ULS.SendTraceTag(2144392U, ULSCat.msoulscat_WSS_AppHostingQuotaManagement, ULSTraceLevel.Unexpected, "Exception in setting AppInstanceCounter", new object[] { ex.Message });
								}
							}
						}
					}
					return;
				}
			}
			throw new SecurityException(SPResource.GetString("AccessDenied", new object[0]));
		}

		// Token: 0x06021AD3 RID: 137939 RVA: 0x00BBDE58 File Offset: 0x00BBC058
		private static AppManagementServiceApplicationProxy GetProxy(SPServiceContext context)
		{
			AppManagementServiceApplicationProxy proxy = AppManagementServiceApplicationProxy.GetProxy(context);
			if (proxy == null)
			{
				throw new InvalidOperationException(SPResource.GetString(CultureInfo.CurrentUICulture, "AppManagementServiceProxyNotAvailable", new object[0]));
			}
			return proxy;
		}

		// Token: 0x0401B155 RID: 110933
		private SPServiceContext serviceContext;
	}
}
