using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal sealed class SPAppDomainCollectionManager : IEnumerable<SPAppDomain>, IEnumerable
{
	private SPVolatileCache<string, List<SPAppDomain>> m_Cache;

	internal SPAppDomainCollectionManager()
	{
	}

	public List<SPAppDomain> LookupAppDomainList(string appDomain)
	{
		Initialize();
		return m_Cache[appDomain.ToUpper(CultureInfo.InvariantCulture)];
	}

	public SPAppDomain LookupAppDomain(string appDomain)
	{
		return LookupAppDomainList(appDomain)?[0];
	}

	internal void FlushCaches()
	{
		m_Cache = null;
	}

	internal bool VerifyHealth()
	{
		Initialize();
		string[] keys = m_Cache.Keys;
		foreach (string key in keys)
		{
			List<SPAppDomain> list = m_Cache[key];
			SPAppDomain sPAppDomain = list[0];
			int port = sPAppDomain.Port;
			SPUrlZone urlZone = sPAppDomain.UrlZone;
			int port2 = sPAppDomain.Collection.WebApplication.GetResponseUri(urlZone).Port;
			bool isSchemeSSL = sPAppDomain.IsSchemeSSL;
			string username = sPAppDomain.Collection.WebApplication.ApplicationPool.Username;
			SPIisSettings iisSettings;
			try
			{
				iisSettings = sPAppDomain.Collection.WebApplication.IisSettings[urlZone];
			}
			catch (KeyNotFoundException)
			{
				ULS.SendTraceTag(2885704u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Verifying App Domain Health: Could not find the IIS site corresponding to the zone. Most likely the web app has been unextended from this zone. Zone: {0}.", urlZone);
				return false;
			}
			for (int j = 1; j < list.Count; j++)
			{
				SPAppDomain sPAppDomain2 = list[j];
				SPIisSettings iisSettings2;
				try
				{
					iisSettings2 = sPAppDomain2.Collection.WebApplication.IisSettings[urlZone];
				}
				catch (KeyNotFoundException)
				{
					ULS.SendTraceTag(2885705u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Verifying App Domain Health: Could not find the IIS site corresponding to the zone. Most likely the web app has been unextended from this zone. Zone: {0}.", urlZone);
					return false;
				}
				if (port != sPAppDomain2.Port || urlZone != sPAppDomain2.UrlZone || isSchemeSSL != sPAppDomain2.IsSchemeSSL || username != sPAppDomain2.Collection.WebApplication.ApplicationPool.Username || port2 != sPAppDomain2.Collection.WebApplication.GetResponseUri(sPAppDomain2.UrlZone).Port || !SPUtility.HaveMatchingAuthSchemes(iisSettings, iisSettings2))
				{
					ULS.SendTraceTag(2885706u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Verifying App Domain Health: There is a mismatch in the properties for this app domain or the web applications where it is shared. App domain: {0}, Port - WebApp1: {1}, WebApp2: {2}; Zone - WebApp1: {3}, WebApp2: {4}; SchemeIsSSL - WebApp1: {5}, WebApp2: {6}; AppPool User - WebApp1: {7}, WebApp2: {8}; WebApp Public Url Port - WebApp1: {9}, WebApp2: {10}", sPAppDomain2.AppDomain, port, sPAppDomain2.Port, urlZone, sPAppDomain2.UrlZone, isSchemeSSL, sPAppDomain2.IsSchemeSSL, username, sPAppDomain2.Collection.WebApplication.ApplicationPool.Username, port2, sPAppDomain2.Collection.WebApplication.GetResponseUri(sPAppDomain2.UrlZone).Port);
					return false;
				}
			}
		}
		return true;
	}

	private void Initialize()
	{
		SPVolatileCache<string, List<SPAppDomain>> cache = m_Cache;
		if (cache != null)
		{
			return;
		}
		cache = new SPVolatileCache<string, List<SPAppDomain>>("App Domain Lookup Cache");
		foreach (SPWebApplication webApplication in SPWebService.ContentService.WebApplications)
		{
			foreach (SPAppDomain appDomain in webApplication.AppDomains)
			{
				string key = appDomain.AppDomain.ToUpper(CultureInfo.InvariantCulture);
				if (!cache.ContainsKey(key))
				{
					cache[key] = new List<SPAppDomain>();
				}
				cache[key].Add(appDomain);
			}
		}
		m_Cache = cache;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	IEnumerator<SPAppDomain> IEnumerable<SPAppDomain>.GetEnumerator()
	{
		foreach (SPWebApplication webApp in SPWebService.ContentService.WebApplications)
		{
			foreach (SPAppDomain appDomain in webApp.AppDomains)
			{
				yield return appDomain;
			}
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	IEnumerator IEnumerable.GetEnumerator()
	{
		foreach (SPWebApplication webApp in SPWebService.ContentService.WebApplications)
		{
			foreach (SPAppDomain appDomain in webApp.AppDomains)
			{
				yield return appDomain;
			}
		}
	}
}
