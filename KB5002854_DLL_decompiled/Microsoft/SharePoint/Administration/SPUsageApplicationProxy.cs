using System;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration;

[Guid("de60d7b3-f039-47ee-964a-5567d8acdce4")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPUsageApplicationProxy : SPServiceApplicationProxy
{
	[Persisted]
	private SPUsageApplication m_UsageApplication;

	public static SPUsageApplicationProxy Default
	{
		get
		{
			SPUsageApplicationProxy result = null;
			SPServiceApplicationProxyGroup sPServiceApplicationProxyGroup = SPServiceApplicationProxyGroup.Default;
			foreach (SPServiceApplicationProxy proxy in sPServiceApplicationProxyGroup.Proxies)
			{
				if (proxy.GetType() == typeof(SPUsageApplicationProxy))
				{
					result = proxy as SPUsageApplicationProxy;
					break;
				}
			}
			return result;
		}
	}

	public string DatabaseConnectionString => m_UsageApplication.UsageDatabase.DatabaseConnectionString;

	public override string TypeName => SPResource.GetString("SPUsageApplicationProxyType");

	internal SPUsageApplication UsageApplication => m_UsageApplication;

	internal SPUsageDataProcessor UsageDataProcessor => new SPUsageDataProcessor(UsageApplication);

	public SPUsageApplicationProxy()
	{
	}

	internal SPUsageApplicationProxy(string name, SPUsageServiceProxy serviceProxy, SPUsageApplication serviceApplication)
		: base(name, serviceProxy)
	{
		if (serviceApplication == null)
		{
			throw new ArgumentNullException("serviceApplication");
		}
		m_UsageApplication = serviceApplication;
	}

	public static SPUsageApplicationProxy GetProxy(SPServiceContext serviceContext)
	{
		if (serviceContext == null)
		{
			return null;
		}
		SPUsageApplicationProxy sPUsageApplicationProxy = serviceContext.GetDefaultProxy(typeof(SPUsageApplicationProxy)) as SPUsageApplicationProxy;
		if (sPUsageApplicationProxy == null)
		{
			return null;
		}
		return sPUsageApplicationProxy;
	}

	internal static SPUsageApplicationProxy GetProxy(SPUsageApplication application)
	{
		if (application == null)
		{
			return null;
		}
		SPServiceApplicationProxyGroup sPServiceApplicationProxyGroup = SPServiceApplicationProxyGroup.Default;
		if (sPServiceApplicationProxyGroup == null)
		{
			return null;
		}
		SPUsageApplicationProxy result = null;
		foreach (SPServiceApplicationProxy proxy in sPServiceApplicationProxyGroup.Proxies)
		{
			SPUsageApplicationProxy sPUsageApplicationProxy = proxy as SPUsageApplicationProxy;
			if (!(sPUsageApplicationProxy == null) && sPUsageApplicationProxy.UsageApplication == application)
			{
				result = sPUsageApplicationProxy;
				break;
			}
		}
		return result;
	}
}
