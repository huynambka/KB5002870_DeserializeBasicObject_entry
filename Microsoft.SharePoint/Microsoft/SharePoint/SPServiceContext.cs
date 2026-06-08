using System;
using System.Collections.Generic;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint
{
	// Token: 0x02000B72 RID: 2930
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public sealed class SPServiceContext
	{
		// Token: 0x06007CAF RID: 31919 RVA: 0x00392DDC File Offset: 0x00390FDC
		private SPServiceContext(SPServiceApplicationProxyGroup proxyGroup, Guid siteSubscriptionId)
		{
			if (null == proxyGroup)
			{
				throw new ArgumentNullException("proxyGroup");
			}
			this.m_ProxyGroup = proxyGroup;
			this.m_SiteSubscriptionId = siteSubscriptionId;
			this.m_CorrelationId = ULS.CorrelationGet();
		}

		// Token: 0x1700243C RID: 9276
		// (get) Token: 0x06007CB0 RID: 31920 RVA: 0x00392E14 File Offset: 0x00391014
		public static SPServiceContext Current
		{
			get
			{
				SPServiceContextScope currentScope = SPServiceContextScope.CurrentScope;
				SPServiceContext spserviceContext;
				if (currentScope != null)
				{
					ULS.SendTraceTag(19194637U, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Verbose, "Using SPServiceContextScope current scope.");
					spserviceContext = currentScope.Context;
				}
				else
				{
					ULS.SendTraceTag(19194638U, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Verbose, "Get service context from Http Context.");
					spserviceContext = SPServiceContext.GetContext(HttpContext.Current);
				}
				return spserviceContext;
			}
		}

		// Token: 0x1700243D RID: 9277
		// (get) Token: 0x06007CB1 RID: 31921 RVA: 0x00392E70 File Offset: 0x00391070
		internal static SPServiceContext CachedContext
		{
			get
			{
				SPServiceContextScope currentScope = SPServiceContextScope.CurrentScope;
				SPServiceContext spserviceContext;
				if (currentScope != null)
				{
					spserviceContext = currentScope.Context;
				}
				else
				{
					spserviceContext = SPServiceContext.GetCachedContext(HttpContext.Current);
				}
				return spserviceContext;
			}
		}

		// Token: 0x06007CB2 RID: 31922 RVA: 0x00392EA0 File Offset: 0x003910A0
		public static SPServiceContext GetContext(HttpContext httpContext)
		{
			SPServiceContext spserviceContext = SPServiceContext.GetCachedContext(httpContext);
			if (null == spserviceContext)
			{
				ULS.SendTraceTag(19194639U, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Verbose, "Service Context not found in Cache.");
				using (SPSite spsite = SPControl.SPSiteFromHttpContextOrProxyContextNoCache(httpContext))
				{
					ULS.SendTraceTag(19194640U, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Verbose, "Get Service Context from current site.");
					spserviceContext = SPServiceContext.GetContext(spsite);
				}
				if (null != spserviceContext)
				{
					if (httpContext != null && httpContext.Items != null)
					{
						httpContext.Items["Microsoft.SharePoint.SPServiceContext"] = spserviceContext;
					}
					else if (HttpContext.Current == null)
					{
						SPThreadContext.Set("Microsoft.SharePoint.SPServiceContext", spserviceContext);
					}
				}
			}
			else
			{
				ULS.SendTraceTag(19194641U, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Verbose, "Returning Service context from Cache.");
			}
			return spserviceContext;
		}

		// Token: 0x06007CB3 RID: 31923 RVA: 0x00392F68 File Offset: 0x00391168
		private static SPServiceContext GetCachedContext(HttpContext httpContext)
		{
			SPServiceContext spserviceContext = null;
			if (httpContext != null && httpContext.Items != null)
			{
				spserviceContext = (SPServiceContext)httpContext.Items["Microsoft.SharePoint.SPServiceContext"];
			}
			else if (HttpContext.Current == null)
			{
				spserviceContext = (SPServiceContext)SPThreadContext.Get("Microsoft.SharePoint.SPServiceContext");
			}
			return spserviceContext;
		}

		// Token: 0x06007CB4 RID: 31924 RVA: 0x00392FB4 File Offset: 0x003911B4
		public static SPServiceContext GetContext(SPSite site)
		{
			if (site == null)
			{
				ULS.SendTraceTag(19194642U, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Verbose, "Site is null.");
				return null;
			}
			SPServiceApplicationProxyGroup proxyGroup = SPServiceContext.GetProxyGroup(site.WebApplication);
			if (null == proxyGroup)
			{
				ULS.SendTraceTag(19194643U, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Unexpected, "Proxy group is null.");
				return null;
			}
			Guid guid = Guid.Empty;
			SPSiteSubscription spsiteSubscription = site.SiteSubscription;
			if (VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.SppplatFixSiteSubscriptionEmpty) && SPGlobal.IsSPO && HttpContext.Current != null && site.HostHeaderIsSiteName)
			{
				bool flag = false;
				if (spsiteSubscription == null)
				{
					flag = true;
					ULS.SendTraceTag(21499904U, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Medium, "Site subscription is null, invalidating cache");
				}
				else if (spsiteSubscription.Id == Guid.Empty)
				{
					flag = true;
					ULS.SendTraceTag(21499905U, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Medium, "Site subscription ID is empty, invalidating cache");
				}
				if (flag)
				{
					using (new SPMonitoredScope("Invalidating SPSite Cache entry", TraceSeverity.Medium, new ISPScopedPerformanceMonitor[0]))
					{
						SPSite.InvalidateCacheEntry(new Uri(site.Url), site.ID);
						using (SPSite spsite = new SPSite(site.ID, site.UserToken))
						{
							if (spsite.SiteSubscription != null && spsite.SiteSubscription.Id != Guid.Empty)
							{
								spsiteSubscription = spsite.SiteSubscription;
								site.VerifySiteSubscriptionId(spsite.SiteSubscription.Id, true);
							}
							else
							{
								ULS.SendTraceTag(21499906U, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Unexpected, "Site subscription ID is null or empty after invalidating cache");
							}
						}
					}
				}
			}
			if (spsiteSubscription != null)
			{
				guid = spsiteSubscription.Id;
				ULS.SendTraceTag(19194644U, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Verbose, "Site subscription id is '{0}'.", new object[] { guid });
			}
			return new SPServiceContext(proxyGroup, guid);
		}

		// Token: 0x06007CB5 RID: 31925 RVA: 0x003931AC File Offset: 0x003913AC
		public static SPServiceContext GetContext(SPWebApplication webApplication, Guid siteSubscriptionId)
		{
			if (webApplication == null)
			{
				ULS.SendTraceTag(20714639U, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Unexpected, "SPWebApplication is null.");
				return null;
			}
			SPServiceApplicationProxyGroup proxyGroup = SPServiceContext.GetProxyGroup(webApplication);
			if (null == proxyGroup)
			{
				ULS.SendTraceTag(20714640U, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Unexpected, "Proxy group is null.");
				return null;
			}
			return new SPServiceContext(proxyGroup, siteSubscriptionId);
		}

		// Token: 0x06007CB6 RID: 31926 RVA: 0x00393209 File Offset: 0x00391409
		public static SPServiceContext GetContext(SPServiceApplicationProxyGroup serviceApplicationProxyGroup, SPSiteSubscriptionIdentifier siteSubscriptionId)
		{
			if (null == serviceApplicationProxyGroup)
			{
				return null;
			}
			return new SPServiceContext(serviceApplicationProxyGroup, siteSubscriptionId);
		}

		// Token: 0x06007CB7 RID: 31927 RVA: 0x00393224 File Offset: 0x00391424
		internal static SPServiceContext GetContext(SPSiteAdministration siteAdministration)
		{
			if (siteAdministration == null)
			{
				return null;
			}
			SPServiceApplicationProxyGroup proxyGroup = SPServiceContext.GetProxyGroup(siteAdministration.WebApplication);
			if (null == proxyGroup)
			{
				return null;
			}
			Guid guid = Guid.Empty;
			SPSiteSubscription siteSubscription = siteAdministration.SiteSubscription;
			if (siteSubscription != null)
			{
				guid = siteSubscription.Id;
			}
			return new SPServiceContext(proxyGroup, guid);
		}

		// Token: 0x06007CB8 RID: 31928 RVA: 0x00393270 File Offset: 0x00391470
		private static SPServiceApplicationProxyGroup GetProxyGroup(SPWebApplication webApplication)
		{
			SPServiceApplicationProxyGroup spserviceApplicationProxyGroup = null;
			if (null != webApplication)
			{
				spserviceApplicationProxyGroup = webApplication.ServiceApplicationProxyGroup;
				if (null == spserviceApplicationProxyGroup)
				{
					spserviceApplicationProxyGroup = SPServiceApplicationProxyGroup.GetDefault(webApplication.Farm);
				}
			}
			else
			{
				ULS.SendTraceTag(19194645U, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Verbose, "Web Application is null.");
			}
			return spserviceApplicationProxyGroup;
		}

		// Token: 0x1700243E RID: 9278
		// (get) Token: 0x06007CB9 RID: 31929 RVA: 0x003932BD File Offset: 0x003914BD
		public SPSiteSubscriptionIdentifier SiteSubscriptionId
		{
			get
			{
				return new SPSiteSubscriptionIdentifier(this.m_SiteSubscriptionId);
			}
		}

		// Token: 0x1700243F RID: 9279
		// (get) Token: 0x06007CBA RID: 31930 RVA: 0x003932CA File Offset: 0x003914CA
		internal Guid CorrelationId
		{
			get
			{
				return this.m_CorrelationId;
			}
		}

		// Token: 0x06007CBB RID: 31931 RVA: 0x003932D2 File Offset: 0x003914D2
		public IEnumerable<SPServiceApplicationProxy> GetProxies(Type serviceApplicationProxyType)
		{
			if (null == serviceApplicationProxyType)
			{
				throw new ArgumentNullException("serviceApplicationProxyType");
			}
			return this.m_ProxyGroup.LookupProxies(serviceApplicationProxyType);
		}

		// Token: 0x06007CBC RID: 31932 RVA: 0x003932F4 File Offset: 0x003914F4
		public SPServiceApplicationProxy GetDefaultProxy(Type serviceApplicationProxyType)
		{
			if (null == serviceApplicationProxyType)
			{
				throw new ArgumentNullException("serviceApplicationProxyType");
			}
			return this.m_ProxyGroup.LookupDefaultProxy(serviceApplicationProxyType);
		}

		// Token: 0x06007CBD RID: 31933 RVA: 0x00393316 File Offset: 0x00391516
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public override bool Equals(object obj)
		{
			return this.Equals(obj as SPServiceContext);
		}

		// Token: 0x06007CBE RID: 31934 RVA: 0x00393324 File Offset: 0x00391524
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public bool Equals(SPServiceContext serviceContext)
		{
			return object.ReferenceEquals(this, serviceContext) || (serviceContext != null && this.m_ProxyGroup == serviceContext.m_ProxyGroup && this.m_SiteSubscriptionId == serviceContext.m_SiteSubscriptionId);
		}

		// Token: 0x06007CBF RID: 31935 RVA: 0x0039335C File Offset: 0x0039155C
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public override int GetHashCode()
		{
			return this.m_ProxyGroup.GetHashCode() ^ this.m_SiteSubscriptionId.GetHashCode();
		}

		// Token: 0x06007CC0 RID: 31936 RVA: 0x0039337B File Offset: 0x0039157B
		public static bool operator ==(SPServiceContext serviceContextA, SPServiceContext serviceContextB)
		{
			return object.ReferenceEquals(serviceContextA, serviceContextB) || (serviceContextA != null && serviceContextB != null && serviceContextA.Equals(serviceContextB));
		}

		// Token: 0x06007CC1 RID: 31937 RVA: 0x00393397 File Offset: 0x00391597
		public static bool operator !=(SPServiceContext serviceContextA, SPServiceContext serviceContextB)
		{
			return !(serviceContextA == serviceContextB);
		}

		// Token: 0x0400462C RID: 17964
		internal const string ServiceContextCacheKey = "Microsoft.SharePoint.SPServiceContext";

		// Token: 0x0400462D RID: 17965
		private SPServiceApplicationProxyGroup m_ProxyGroup;

		// Token: 0x0400462E RID: 17966
		private Guid m_SiteSubscriptionId;

		// Token: 0x0400462F RID: 17967
		private Guid m_CorrelationId;
	}
}
