using System;
using System.Collections.Generic;
using System.Globalization;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration;

internal class SPAppSiteLookupInfoRequestContainer : ISPSiteLookupInfo
{
	private SPSiteLookupInfo m_siteLookupInfo;

	private string m_appPath;

	public string Path
	{
		get
		{
			return m_appPath;
		}
		set
		{
			throw new NotImplementedException();
		}
	}

	public Guid SiteId
	{
		get
		{
			return m_siteLookupInfo.SiteId;
		}
		set
		{
			throw new NotImplementedException();
		}
	}

	public Guid DatabaseId
	{
		get
		{
			return m_siteLookupInfo.DatabaseId;
		}
		set
		{
			throw new NotImplementedException();
		}
	}

	public Guid ApplicationId
	{
		get
		{
			return m_siteLookupInfo.ApplicationId;
		}
		set
		{
			throw new NotImplementedException();
		}
	}

	public Guid SiteSubscriptionId
	{
		get
		{
			return m_siteLookupInfo.SiteSubscriptionId;
		}
		set
		{
			throw new NotImplementedException();
		}
	}

	public bool HostHeaderIsSiteName
	{
		get
		{
			return m_siteLookupInfo.HostHeaderIsSiteName;
		}
		set
		{
			throw new NotImplementedException();
		}
	}

	public List<SPSiteUrl> SiteUrls
	{
		get
		{
			throw new NotImplementedException();
		}
		set
		{
			throw new NotImplementedException();
		}
	}

	public string RedirectUrl
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	SPHostHeaderSiteUriScheme ISPSiteLookupInfo.HostHeaderSiteUriScheme
	{
		get
		{
			return ((ISPSiteLookupInfo)m_siteLookupInfo).HostHeaderSiteUriScheme;
		}
		set
		{
			throw new NotImplementedException();
		}
	}

	SPSiteCollectionPropertyCache ISPSiteLookupInfo.Cache => ((ISPSiteLookupInfo)m_siteLookupInfo).Cache;

	internal SPSiteLookupInfo ContainedSiteInfo => m_siteLookupInfo;

	string ISPSiteLookupInfo.SubscriptionName
	{
		get
		{
			return ((ISPSiteLookupInfo)m_siteLookupInfo).SubscriptionName;
		}
		set
		{
			throw new NotImplementedException();
		}
	}

	string ISPSiteLookupInfo.AppSiteDomainId
	{
		get
		{
			return ((ISPSiteLookupInfo)m_siteLookupInfo).AppSiteDomainId;
		}
		set
		{
			throw new NotImplementedException();
		}
	}

	string ISPSiteLookupInfo.AppSiteDomainPrefix
	{
		get
		{
			return ((ISPSiteLookupInfo)m_siteLookupInfo).AppSiteDomainPrefix;
		}
		set
		{
			throw new NotImplementedException();
		}
	}

	public static SPAppSiteLookupInfoRequestContainer Create(SPFarm farm, SPSiteLookupInfo siteLookupInfo, SPSiteMultiUrlLookupInfo multiUrlLookupInfo, string subscriptionName, Uri requestUri)
	{
		if (siteLookupInfo == null)
		{
			SPUtility.ThrowArgumentExceptionWithTraceTag(1872328u, ULSCat.msoulscat_WSS_General, "siteLookupInfo", typeof(ArgumentNullException));
		}
		if (multiUrlLookupInfo == null)
		{
			SPUtility.ThrowArgumentExceptionWithTraceTag(2201315u, ULSCat.msoulscat_WSS_General, "multiUrlLookupInfo", typeof(ArgumentNullException));
		}
		if (null == requestUri)
		{
			SPUtility.ThrowArgumentExceptionWithTraceTag(1872329u, ULSCat.msoulscat_WSS_General, "requestUri", typeof(ArgumentNullException));
		}
		ISPSiteLookupInfo iSPSiteLookupInfo = siteLookupInfo;
		if (string.IsNullOrEmpty(iSPSiteLookupInfo.AppSiteDomainPrefix))
		{
			ULS.SendTraceTag(1872330u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "AppSiteDomainPrefix for SPSiteLookupInfo is null. Request Uri: {0} Site collection path: {1}.", requestUri.OriginalString, iSPSiteLookupInfo.Path);
			return null;
		}
		if (!SPUtility.StsCompareStrings(iSPSiteLookupInfo.SubscriptionName, subscriptionName))
		{
			ULS.SendTraceTag(1872331u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "SubscriptionName for SPSiteLookupInfo and subscriptionName from request do not match. Request Uri: {0} Site collection SubscriptionName: {1} SubscriptionName from request {2} site collection path {3}.", requestUri.OriginalString, iSPSiteLookupInfo.SubscriptionName, subscriptionName, iSPSiteLookupInfo.Path);
			return null;
		}
		string text = null;
		if (iSPSiteLookupInfo.HostHeaderIsSiteName)
		{
			int num = multiUrlLookupInfo.SiteUrl.IndexOf(":", StringComparison.OrdinalIgnoreCase);
			if (-1 != num)
			{
				text = requestUri.Host + multiUrlLookupInfo.SiteUrl.Substring(num);
			}
			else
			{
				int num2 = multiUrlLookupInfo.SiteUrl.IndexOf("/", StringComparison.OrdinalIgnoreCase);
				text = ((-1 == num2) ? requestUri.Host : (requestUri.Host + multiUrlLookupInfo.SiteUrl.Substring(num2)));
			}
		}
		else if (!(SPWebService.ContentService != null) || !SPWebService.ContentService.SupportMultipleAppDomains)
		{
			text = (requestUri.IsDefaultPort ? (requestUri.Host + iSPSiteLookupInfo.Path) : (requestUri.Host + ":" + requestUri.Port.ToString(CultureInfo.InvariantCulture) + iSPSiteLookupInfo.Path));
		}
		else
		{
			SPUrlZone zone = SPSiteCache.LookupZoneForAppIsolatedDomainForPathBasedSites(requestUri);
			SPWebApplication sPWebApplication = (SPWebApplication)farm.GetObject(iSPSiteLookupInfo.ApplicationId);
			Uri responseUri = sPWebApplication.GetResponseUri(zone);
			text = (responseUri.IsDefaultPort ? (requestUri.Host + iSPSiteLookupInfo.Path) : (requestUri.Host + ":" + responseUri.Port.ToString(CultureInfo.InvariantCulture) + iSPSiteLookupInfo.Path));
		}
		Uri uri = new Uri(requestUri.Scheme + Uri.SchemeDelimiter + text);
		if (((SPWebService.ContentService != null && !SPWebService.ContentService.SupportMultipleAppDomains) || iSPSiteLookupInfo.HostHeaderIsSiteName) && uri.Port != requestUri.Port)
		{
			ULS.SendTraceTag(1872332u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Request for app port does not match the site collection path port. Request Uri: {0} App Path from Site Path Uri: {1} Site collection path: {2}.", requestUri.OriginalString, uri.OriginalString, iSPSiteLookupInfo.Path);
			return null;
		}
		if (!iSPSiteLookupInfo.HostHeaderIsSiteName)
		{
			if (SPWebService.ContentService != null && SPWebService.ContentService.SupportMultipleAppDomains)
			{
				SPWebApplication sPWebApplication2 = (SPWebApplication)farm.GetObject(iSPSiteLookupInfo.ApplicationId);
				if (sPWebApplication2.AppDomains.Count != 0)
				{
					string host = requestUri.Host;
					int num3 = host.IndexOf('.');
					if (-1 == num3 || num3 + 1 >= host.Length)
					{
						ULS.SendTraceTag(2885698u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Badly formed app request. Request Uri: {0}.", requestUri.OriginalString);
						return null;
					}
					string str = host.Substring(num3 + 1);
					bool flag = false;
					foreach (SPAppDomain appDomain in sPWebApplication2.AppDomains)
					{
						if (SPUtility.StsCompareStrings(str, appDomain.AppDomain))
						{
							flag = true;
							break;
						}
					}
					if (!flag)
					{
						ULS.SendTraceTag(2885699u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Request for app does not use a valid app domain for this web application. Request Uri: {0}, Web Application: {1}", requestUri.OriginalString, sPWebApplication2.GetResponseUri(SPUrlZone.Default).ToString());
						return null;
					}
				}
			}
			else
			{
				SPWebApplication sPWebApplication3 = (SPWebApplication)farm.GetObject(iSPSiteLookupInfo.ApplicationId);
				Uri responseUri2 = sPWebApplication3.GetResponseUri(SPUrlZone.Default);
				if (requestUri.Scheme != responseUri2.Scheme)
				{
					ULS.SendTraceTag(2201344u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Request for app scheme does not match the webapp's scheme for this zone. Request Uri: {0}  Zone Response Uri: {1} Site collection path: {2}.", requestUri.OriginalString, responseUri2.OriginalString, iSPSiteLookupInfo.Path);
					return null;
				}
			}
		}
		if (!SPUtility.StsStartsWith(requestUri.AbsolutePath, uri.AbsolutePath))
		{
			ULS.SendTraceTag(1910997u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Request for app port does not match the site collection path port. Trying to fallback to the requested site collection based on the path. Request Uri: {0} App Path from Site Path Uri: {1} Site collection path: {2}.", requestUri.OriginalString, uri.OriginalString, iSPSiteLookupInfo.Path);
			if (!FallbackToRequestUriSiteCollection(farm, requestUri, iSPSiteLookupInfo, out var fallbackSiteLookupInfo))
			{
				return null;
			}
			siteLookupInfo = fallbackSiteLookupInfo;
		}
		return new SPAppSiteLookupInfoRequestContainer(siteLookupInfo, text);
	}

	private static bool FallbackToRequestUriSiteCollection(SPFarm farm, Uri requestUri, ISPSiteLookupInfo lookupInfo, out SPSiteLookupInfo fallbackSiteLookupInfo)
	{
		bool result = false;
		fallbackSiteLookupInfo = new SPSiteLookupInfo();
		string serverRelativeRequestPath = SPHttpUtility.UrlPathDecode(requestUri.AbsolutePath, allowHashParameter: false);
		string text = null;
		SPWebApplication sPWebApplication = (SPWebApplication)farm.GetObject(lookupInfo.ApplicationId);
		text = sPWebApplication.Prefixes.FindSiteRoot(serverRelativeRequestPath);
		if (text == null || text != "/")
		{
			ULS.SendTraceTag(1910998u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Fallback aborted. Site lookup fallback is only allowed to the root site collection. Request Uri: {0} Site collection path: {1}.", requestUri.OriginalString, lookupInfo.Path);
			return false;
		}
		if (lookupInfo.HostHeaderIsSiteName)
		{
			int num = lookupInfo.Path.IndexOf("/", StringComparison.OrdinalIgnoreCase);
			if (-1 != num)
			{
				Uri uri = new Uri(requestUri.Scheme + Uri.SchemeDelimiter + lookupInfo.Path.Substring(0, num) + requestUri.AbsolutePath);
				ISPSiteLookupInfo iSPSiteLookupInfo = SPSiteCache.LookupHostHeaderSite(uri, farm);
				if (iSPSiteLookupInfo != null)
				{
					fallbackSiteLookupInfo = iSPSiteLookupInfo as SPSiteLookupInfo;
					if (fallbackSiteLookupInfo != null)
					{
						if (fallbackSiteLookupInfo.SiteSubscriptionId == lookupInfo.SiteSubscriptionId)
						{
							ULS.SendTraceTag(1910999u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Fallback succeeded. Request Uri: {0} Fallback site collection path: {1}.", requestUri.OriginalString, fallbackSiteLookupInfo.Path);
							result = true;
						}
						else
						{
							ULS.SendTraceTag(1911000u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Site lookup fallback pointed to a site that belonged to a different tenant. Request Uri: {0} Fallback site collection path: {1} Fallback SiteSubscriptionId {2}.", requestUri.OriginalString, fallbackSiteLookupInfo.Path, fallbackSiteLookupInfo.SiteSubscriptionId);
						}
					}
					else
					{
						ULS.SendTraceTag(1911001u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Site lookup fallback returned a result that is not SPSiteLookupInfo. Type of object returned: {0} Request Uri: {1} Site collection path: {2} Fallback Lookup URI {3}", iSPSiteLookupInfo.GetType().ToString(), requestUri.OriginalString, lookupInfo.Path, uri);
					}
				}
				else
				{
					ULS.SendTraceTag(1911002u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Site lookup fallback failed because the corresponding root hostheader site could not be found. This could be because the caller is using HTTPContext.Current.Url instead of SPAlternateUrl.ContextUri. Request Uri: {0} Site collection path: {1} Fallback Lookup URi {2}. Stack trace - {3}", requestUri.OriginalString, lookupInfo.Path, uri, Environment.StackTrace);
				}
			}
			else
			{
				ULS.SendTraceTag(1911003u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Fallback aborted. Original lookupInfo was already pointing to the root site. Request Uri: {0} Site collection path: {1}.", requestUri.OriginalString, lookupInfo.Path);
			}
		}
		else
		{
			SPSiteLookupInfo result2 = new SPSiteLookupInfo();
			if (SPSiteCache.LookupInCacheAndDatabase(sPWebApplication, text, ref result2))
			{
				fallbackSiteLookupInfo = result2;
				if (fallbackSiteLookupInfo != null)
				{
					if (fallbackSiteLookupInfo.SiteSubscriptionId == lookupInfo.SiteSubscriptionId)
					{
						ULS.SendTraceTag(1911004u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Fallback succeeded. Request Uri: {0} Fallback site collection path: {1}.", requestUri.OriginalString, fallbackSiteLookupInfo.Path);
						result = true;
					}
					else
					{
						ULS.SendTraceTag(1912965u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Site lookup fallback pointed to a site that belonged to a different tenant. Request Uri: {0} Fallback site collection path: {1} Fallback SiteSubscriptionId {2}.", requestUri.OriginalString, fallbackSiteLookupInfo.Path, fallbackSiteLookupInfo.SiteSubscriptionId);
					}
				}
			}
			else
			{
				ULS.SendTraceTag(1912966u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Fallback failed. The corresponding root site is probably missing. Request Uri: {0} Site collection path: {1}.", requestUri.OriginalString, lookupInfo.Path);
			}
		}
		return result;
	}

	private SPAppSiteLookupInfoRequestContainer(SPSiteLookupInfo siteLookupInfo, string appPath)
	{
		m_siteLookupInfo = siteLookupInfo;
		m_appPath = appPath;
	}
}
