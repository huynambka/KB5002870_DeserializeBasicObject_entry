using System;
using System.Security.Permissions;
using System.Web;
using Microsoft.Office.Server.Administration;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.Server;

[Obsolete("ServerContext is obsolete. Use SPServiceContext.", false)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class ServerContext
{
	private const string ServerContextCacheKey = "Microsoft.Office.ServerContext";

	private SPServiceContext m_ServiceContext;

	public static ServerContext Current => GetContext(HttpContext.Current);

	[Obsolete("ServerContext is obsolete. Use SPServiceContext.", true)]
	public static ServerContext Default
	{
		get
		{
			SPServiceContext context = SPServiceContext.GetContext(SPServiceApplicationProxyGroup.Default, SPSiteSubscriptionIdentifier.Default);
			return new ServerContext(context);
		}
	}

	internal SPServiceContext ServiceContext => m_ServiceContext;

	public SPObjectStatus Status => (SPObjectStatus)0;

	internal bool HasExpired => Licensing.HasExpired;

	private ServerContext(SPServiceContext serviceContext)
	{
		if ((SPServiceContext)null == serviceContext)
		{
			ULS.SendTraceTag(896558188u, ULSCat.msoulscat_OSRV_SharedServices, ULSTraceLevel.High, "Acquired a ServerContext object with a null SPServiceContext reference");
		}
		m_ServiceContext = serviceContext;
	}

	public static ServerContext GetContext(HttpContext httpContext)
	{
		if (httpContext == null)
		{
			return null;
		}
		ServerContext serverContext = (ServerContext)httpContext.Items["Microsoft.Office.ServerContext"];
		if (serverContext == null)
		{
			SPSite contextSite = SPControl.GetContextSite(httpContext);
			if (contextSite != null)
			{
				serverContext = GetContext(contextSite);
			}
		}
		httpContext.Items["Microsoft.Office.ServerContext"] = serverContext;
		return serverContext;
	}

	public static ServerContext GetContext(SPSite site)
	{
		if (site == null)
		{
			return null;
		}
		SPWebApplication webApplication = site.WebApplication;
		if ((SPPersistedObject)null == (SPPersistedObject)(object)webApplication)
		{
			return null;
		}
		return GetContext(SPServiceContext.GetContext(site));
	}

	[Obsolete("ServerContext is obsolete. Use SPServiceContext.", true)]
	public static ServerContext GetContext(SPWebApplication webApplication)
	{
		if ((SPPersistedObject)null == (SPPersistedObject)(object)webApplication)
		{
			return null;
		}
		SPServiceContext context = SPServiceContext.GetContext(webApplication.ServiceApplicationProxyGroup, SPSiteSubscriptionIdentifier.Default);
		return new ServerContext(context);
	}

	[Obsolete("ServerContext is obsolete. Use SPServiceContext.", true)]
	public static ServerContext GetContext(string sharedResourceProviderName)
	{
		if (sharedResourceProviderName == null)
		{
			return null;
		}
		SPFarm local = SPFarm.Local;
		if ((SPPersistedObject)null == (SPPersistedObject)(object)local)
		{
			return null;
		}
		SPServiceApplicationProxyGroup child = ((SPPersistedObject)local).GetChild<SPServiceApplicationProxyGroup>(sharedResourceProviderName);
		if ((SPPersistedObject)null == (SPPersistedObject)(object)child)
		{
			return null;
		}
		SPServiceContext context = SPServiceContext.GetContext(child, SPSiteSubscriptionIdentifier.Default);
		return new ServerContext(context);
	}

	private static ServerContext GetContext(SPServiceContext serviceContext)
	{
		return new ServerContext(serviceContext);
	}
}
