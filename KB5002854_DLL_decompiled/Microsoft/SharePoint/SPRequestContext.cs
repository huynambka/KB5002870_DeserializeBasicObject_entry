using System;
using System.Collections.Generic;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class SPRequestContext
{
	private List<SPSite> m_openedSites;

	private bool m_bDisallowSiteRegistration;

	private SPElementProvider m_provider;

	internal static SPRequestContext Current => GetCurrent(HttpContext.Current);

	internal bool DisallowSiteRegistration
	{
		get
		{
			return m_bDisallowSiteRegistration;
		}
		set
		{
			m_bDisallowSiteRegistration = value;
		}
	}

	internal SPElementProvider ElementProvider
	{
		get
		{
			if (m_provider == null)
			{
				m_provider = new SPElementProvider();
			}
			return m_provider;
		}
	}

	private SPRequestContext(HttpContext context)
	{
	}

	internal static SPRequestContext GetCurrent(HttpContext context)
	{
		if (context == null)
		{
			return null;
		}
		string key = "HttpHandlerSPRequestContext";
		SPRequestContext sPRequestContext = (SPRequestContext)context.Items[key];
		if (sPRequestContext == null)
		{
			sPRequestContext = new SPRequestContext(context);
			context.Items[key] = sPRequestContext;
		}
		return sPRequestContext;
	}

	internal static void RegisterSite(SPSite site)
	{
		Current?.AddToOpenedSites(site);
	}

	internal static void UnregisterSite(SPSite site)
	{
		Current?.RemoveFromOpenedSites(site);
	}

	private void AddToOpenedSites(SPSite site)
	{
		if (!m_bDisallowSiteRegistration)
		{
			if (m_openedSites == null)
			{
				m_openedSites = new List<SPSite>();
			}
			m_openedSites.Add(site);
		}
	}

	private bool RemoveFromOpenedSites(SPSite site)
	{
		bool result = false;
		if (m_openedSites != null)
		{
			result = m_openedSites.Remove(site);
		}
		return result;
	}

	private SPSite FindSiteInOpenedSitesInternal(ref SPUserToken userToken, Guid siteId)
	{
		SPSite result = null;
		if (m_openedSites != null)
		{
			foreach (SPSite openedSite in m_openedSites)
			{
				if (openedSite.ID == siteId && openedSite.UserToken.CompareUser(userToken))
				{
					result = openedSite;
					break;
				}
			}
		}
		return result;
	}

	internal SPSite FindSiteInOpenedSites(Guid siteId)
	{
		SPUserToken userToken = SPSecurity.GetDefaultUserToken();
		if (userToken != null)
		{
			return FindSiteInOpenedSitesInternal(ref userToken, siteId);
		}
		return null;
	}
}
