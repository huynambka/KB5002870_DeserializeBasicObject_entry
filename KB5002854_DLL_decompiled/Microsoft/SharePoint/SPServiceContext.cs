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

namespace Microsoft.SharePoint;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPServiceContext
{
	internal const string ServiceContextCacheKey = "Microsoft.SharePoint.SPServiceContext";

	private SPServiceApplicationProxyGroup m_ProxyGroup;

	private Guid m_SiteSubscriptionId;

	private Guid m_CorrelationId;

	public static SPServiceContext Current
	{
		get
		{
			SPServiceContext sPServiceContext = null;
			SPServiceContextScope currentScope = SPServiceContextScope.CurrentScope;
			if (currentScope != null)
			{
				ULS.SendTraceTag(19194637u, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Verbose, "Using SPServiceContextScope current scope.");
				return currentScope.Context;
			}
			ULS.SendTraceTag(19194638u, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Verbose, "Get service context from Http Context.");
			return GetContext(HttpContext.Current);
		}
	}

	internal static SPServiceContext CachedContext
	{
		get
		{
			SPServiceContext sPServiceContext = null;
			SPServiceContextScope currentScope = SPServiceContextScope.CurrentScope;
			if (currentScope != null)
			{
				return currentScope.Context;
			}
			return GetCachedContext(HttpContext.Current);
		}
	}

	public SPSiteSubscriptionIdentifier SiteSubscriptionId => new SPSiteSubscriptionIdentifier(m_SiteSubscriptionId);

	internal Guid CorrelationId => m_CorrelationId;

	private SPServiceContext(SPServiceApplicationProxyGroup proxyGroup, Guid siteSubscriptionId)
	{
		if (null == proxyGroup)
		{
			throw new ArgumentNullException("proxyGroup");
		}
		m_ProxyGroup = proxyGroup;
		m_SiteSubscriptionId = siteSubscriptionId;
		m_CorrelationId = ULS.CorrelationGet();
	}

	public static SPServiceContext GetContext(HttpContext httpContext)
	{
		SPServiceContext sPServiceContext = GetCachedContext(httpContext);
		if (null == sPServiceContext)
		{
			ULS.SendTraceTag(19194639u, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Verbose, "Service Context not found in Cache.");
			using (SPSite site = SPControl.SPSiteFromHttpContextOrProxyContextNoCache(httpContext))
			{
				ULS.SendTraceTag(19194640u, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Verbose, "Get Service Context from current site.");
				sPServiceContext = GetContext(site);
			}
			if (null != sPServiceContext)
			{
				if (httpContext != null && httpContext.Items != null)
				{
					httpContext.Items["Microsoft.SharePoint.SPServiceContext"] = sPServiceContext;
				}
				else if (HttpContext.Current == null)
				{
					SPThreadContext.Set("Microsoft.SharePoint.SPServiceContext", sPServiceContext);
				}
			}
		}
		else
		{
			ULS.SendTraceTag(19194641u, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Verbose, "Returning Service context from Cache.");
		}
		return sPServiceContext;
	}

	private static SPServiceContext GetCachedContext(HttpContext httpContext)
	{
		SPServiceContext result = null;
		if (httpContext != null && httpContext.Items != null)
		{
			result = (SPServiceContext)httpContext.Items["Microsoft.SharePoint.SPServiceContext"];
		}
		else if (HttpContext.Current == null)
		{
			result = (SPServiceContext)SPThreadContext.Get("Microsoft.SharePoint.SPServiceContext");
		}
		return result;
	}

	public static SPServiceContext GetContext(SPSite site)
	{
		if (site == null)
		{
			ULS.SendTraceTag(19194642u, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Verbose, "Site is null.");
			return null;
		}
		SPServiceApplicationProxyGroup proxyGroup = GetProxyGroup(site.WebApplication);
		if (null == proxyGroup)
		{
			ULS.SendTraceTag(19194643u, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Unexpected, "Proxy group is null.");
			return null;
		}
		Guid guid = Guid.Empty;
		SPSiteSubscription siteSubscription = site.SiteSubscription;
		if (VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.SppplatFixSiteSubscriptionEmpty) && SPGlobal.IsSPO && HttpContext.Current != null && site.HostHeaderIsSiteName)
		{
			bool flag = false;
			if (siteSubscription == null)
			{
				flag = true;
				ULS.SendTraceTag(21499904u, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Medium, "Site subscription is null, invalidating cache");
			}
			else if (siteSubscription.Id == Guid.Empty)
			{
				flag = true;
				ULS.SendTraceTag(21499905u, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Medium, "Site subscription ID is empty, invalidating cache");
			}
			if (flag)
			{
				using (new SPMonitoredScope("Invalidating SPSite Cache entry", TraceSeverity.Medium))
				{
					SPSite.InvalidateCacheEntry(new Uri(site.Url), site.ID);
					using SPSite sPSite = new SPSite(site.ID, site.UserToken);
					if (sPSite.SiteSubscription != null && sPSite.SiteSubscription.Id != Guid.Empty)
					{
						siteSubscription = sPSite.SiteSubscription;
						site.VerifySiteSubscriptionId(sPSite.SiteSubscription.Id, skipInvalidatingCache: true);
					}
					else
					{
						ULS.SendTraceTag(21499906u, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Unexpected, "Site subscription ID is null or empty after invalidating cache");
					}
				}
			}
		}
		if (siteSubscription != null)
		{
			guid = siteSubscription.Id;
			ULS.SendTraceTag(19194644u, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Verbose, "Site subscription id is '{0}'.", guid);
		}
		return new SPServiceContext(proxyGroup, guid);
	}

	public static SPServiceContext GetContext(SPWebApplication webApplication, Guid siteSubscriptionId)
	{
		if (webApplication == null)
		{
			ULS.SendTraceTag(20714639u, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Unexpected, "SPWebApplication is null.");
			return null;
		}
		SPServiceApplicationProxyGroup proxyGroup = GetProxyGroup(webApplication);
		if (null == proxyGroup)
		{
			ULS.SendTraceTag(20714640u, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Unexpected, "Proxy group is null.");
			return null;
		}
		return new SPServiceContext(proxyGroup, siteSubscriptionId);
	}

	public static SPServiceContext GetContext(SPServiceApplicationProxyGroup serviceApplicationProxyGroup, SPSiteSubscriptionIdentifier siteSubscriptionId)
	{
		if (null == serviceApplicationProxyGroup)
		{
			return null;
		}
		return new SPServiceContext(serviceApplicationProxyGroup, siteSubscriptionId);
	}

	internal static SPServiceContext GetContext(SPSiteAdministration siteAdministration)
	{
		if (siteAdministration == null)
		{
			return null;
		}
		SPServiceApplicationProxyGroup proxyGroup = GetProxyGroup(siteAdministration.WebApplication);
		if (null == proxyGroup)
		{
			return null;
		}
		Guid siteSubscriptionId = Guid.Empty;
		SPSiteSubscription siteSubscription = siteAdministration.SiteSubscription;
		if (siteSubscription != null)
		{
			siteSubscriptionId = siteSubscription.Id;
		}
		return new SPServiceContext(proxyGroup, siteSubscriptionId);
	}

	private static SPServiceApplicationProxyGroup GetProxyGroup(SPWebApplication webApplication)
	{
		SPServiceApplicationProxyGroup sPServiceApplicationProxyGroup = null;
		if (null != webApplication)
		{
			sPServiceApplicationProxyGroup = webApplication.ServiceApplicationProxyGroup;
			if (null == sPServiceApplicationProxyGroup)
			{
				sPServiceApplicationProxyGroup = SPServiceApplicationProxyGroup.GetDefault(webApplication.Farm);
			}
		}
		else
		{
			ULS.SendTraceTag(19194645u, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Verbose, "Web Application is null.");
		}
		return sPServiceApplicationProxyGroup;
	}

	public IEnumerable<SPServiceApplicationProxy> GetProxies(Type serviceApplicationProxyType)
	{
		if (null == serviceApplicationProxyType)
		{
			throw new ArgumentNullException("serviceApplicationProxyType");
		}
		return m_ProxyGroup.LookupProxies(serviceApplicationProxyType);
	}

	public SPServiceApplicationProxy GetDefaultProxy(Type serviceApplicationProxyType)
	{
		if (null == serviceApplicationProxyType)
		{
			throw new ArgumentNullException("serviceApplicationProxyType");
		}
		return m_ProxyGroup.LookupDefaultProxy(serviceApplicationProxyType);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override bool Equals(object obj)
	{
		return Equals(obj as SPServiceContext);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public bool Equals(SPServiceContext serviceContext)
	{
		if (!object.ReferenceEquals(this, serviceContext))
		{
			if ((object)serviceContext != null)
			{
				if (m_ProxyGroup == serviceContext.m_ProxyGroup)
				{
					return m_SiteSubscriptionId == serviceContext.m_SiteSubscriptionId;
				}
				return false;
			}
			return false;
		}
		return true;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override int GetHashCode()
	{
		return m_ProxyGroup.GetHashCode() ^ m_SiteSubscriptionId.GetHashCode();
	}

	public static bool operator ==(SPServiceContext serviceContextA, SPServiceContext serviceContextB)
	{
		if (!object.ReferenceEquals(serviceContextA, serviceContextB))
		{
			if ((object)serviceContextA != null && (object)serviceContextB != null)
			{
				return serviceContextA.Equals(serviceContextB);
			}
			return false;
		}
		return true;
	}

	public static bool operator !=(SPServiceContext serviceContextA, SPServiceContext serviceContextB)
	{
		return !(serviceContextA == serviceContextB);
	}
}
