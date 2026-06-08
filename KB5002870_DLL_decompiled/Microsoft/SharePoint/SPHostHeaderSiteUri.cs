using System;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint;

internal static class SPHostHeaderSiteUri
{
	internal static SPHostHeaderSiteUriScheme SchemeFromUri(Uri siteUri)
	{
		if (null == siteUri)
		{
			throw new ArgumentNullException("siteUri");
		}
		SPHostHeaderSiteUriScheme result = SPHostHeaderSiteUriScheme.Http;
		if (string.Equals(Uri.UriSchemeHttps, siteUri.Scheme, StringComparison.OrdinalIgnoreCase))
		{
			result = SPHostHeaderSiteUriScheme.Https;
		}
		return result;
	}

	internal static Uri SwapScheme(Uri siteUri)
	{
		if (null == siteUri)
		{
			throw new ArgumentNullException("siteUri");
		}
		string text = ((!string.Equals(Uri.UriSchemeHttps, siteUri.Scheme, StringComparison.OrdinalIgnoreCase)) ? Uri.UriSchemeHttps : Uri.UriSchemeHttp);
		return new Uri(text + Uri.SchemeDelimiter + siteUri.Authority + siteUri.PathAndQuery);
	}

	internal static string GetSchemeStringFromSiteInfo(SPWebApplication webApplication, ISPSiteLookupInfo siteLookupInfo)
	{
		if (null == webApplication)
		{
			throw new ArgumentNullException("webApplication");
		}
		if (siteLookupInfo == null)
		{
			throw new ArgumentNullException("siteLookupInfo");
		}
		SPWebService contentService = SPWebService.ContentService;
		if (null == contentService)
		{
			throw new InvalidOperationException();
		}
		string text = null;
		if (siteLookupInfo is SPAppSiteLookupInfoRequestContainer sPAppSiteLookupInfoRequestContainer && !sPAppSiteLookupInfoRequestContainer.ContainedSiteInfo.HostHeaderIsSiteName)
		{
			ULS.SendTraceTag(2482697u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "GetSchemeStringFromSiteInfo has been called in the app context for a non Host Header site. Returning data using the response url.");
			return webApplication.GetResponseUri(SPUrlZone.Default).Scheme;
		}
		if (contentService.RequestRoutingMode == SPRequestRoutingMode.HostHeaderSiteBasedMultiUrl || contentService.RequestRoutingMode == SPRequestRoutingMode.HostHeaderSiteBasedSchemeSelection)
		{
			return GetSchemeString(siteLookupInfo.HostHeaderSiteUriScheme);
		}
		return webApplication.GetResponseUri(SPUrlZone.Default).Scheme;
	}

	internal static bool GetSchemeHostHeaderZoneForSiteCreation(SPFarm farm, SPWebApplication webApplication, ISPSiteLookupInfo siteLookupInfo, Uri requestUri, out string scheme, out string hostHeader, out SPUrlZone zone)
	{
		if (null == webApplication)
		{
			throw new ArgumentNullException("webApplication");
		}
		if (siteLookupInfo == null)
		{
			throw new ArgumentNullException("siteLookupInfo");
		}
		if (null == requestUri)
		{
			throw new ArgumentNullException("requestUri");
		}
		SPWebService contentService = SPWebService.ContentService;
		if (null == contentService)
		{
			throw new InvalidOperationException();
		}
		if (siteLookupInfo is SPAppSiteLookupInfoRequestContainer sPAppSiteLookupInfoRequestContainer && !sPAppSiteLookupInfoRequestContainer.ContainedSiteInfo.HostHeaderIsSiteName)
		{
			ULS.SendTraceTag(2482698u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "GetSchemeHostHeaderZoneForSiteCreation has been called in the app context for a non Host Header site. Returning data using the response url.");
			if (contentService.SupportMultipleAppDomains)
			{
				zone = SPSiteCache.LookupZoneForAppIsolatedDomainForPathBasedSites(requestUri);
				scheme = webApplication.GetResponseUri(zone).Scheme;
				hostHeader = siteLookupInfo.Path;
			}
			else
			{
				scheme = webApplication.GetResponseUri(SPUrlZone.Default).Scheme;
				hostHeader = siteLookupInfo.Path;
				zone = SPUrlZone.Default;
			}
		}
		else if (contentService.RequestRoutingMode == SPRequestRoutingMode.HostHeaderSiteBasedMultiUrl)
		{
			scheme = requestUri.Scheme;
			hostHeader = SPSite.GetHostHeaderLookupKey(requestUri, farm);
			zone = SPSiteCache.LookupZoneForHostHeaderSite(requestUri, farm);
		}
		else if (contentService.RequestRoutingMode == SPRequestRoutingMode.HostHeaderSiteBasedSchemeSelection)
		{
			scheme = GetSchemeString(siteLookupInfo.HostHeaderSiteUriScheme);
			hostHeader = siteLookupInfo.Path;
			zone = SPUrlZone.Default;
		}
		else
		{
			scheme = webApplication.GetResponseUri(SPUrlZone.Default).Scheme;
			hostHeader = siteLookupInfo.Path;
			zone = SPUrlZone.Default;
		}
		return true;
	}

	internal static string GetSchemeString(SPHostHeaderSiteUriScheme inputScheme)
	{
		string text = null;
		if (SPHostHeaderSiteUriScheme.Http == inputScheme)
		{
			return Uri.UriSchemeHttp;
		}
		if (SPHostHeaderSiteUriScheme.Https == inputScheme)
		{
			return Uri.UriSchemeHttps;
		}
		throw new InvalidOperationException("Invalid host header uri scheme.");
	}

	internal static SPHostHeaderSiteUriScheme SchemeFromSiteFlags(uint siteFlags)
	{
		SPHostHeaderSiteUriScheme result = SPHostHeaderSiteUriScheme.Http;
		if (0 < (siteFlags & 0x20000000))
		{
			result = SPHostHeaderSiteUriScheme.Https;
		}
		return result;
	}

	internal static SPHostHeaderSiteUriScheme DeserializeUriScheme(int inputScheme)
	{
		SPHostHeaderSiteUriScheme sPHostHeaderSiteUriScheme = (SPHostHeaderSiteUriScheme)inputScheme;
		if (!IsValidUriScheme(sPHostHeaderSiteUriScheme))
		{
			sPHostHeaderSiteUriScheme = SPHostHeaderSiteUriScheme.Http;
		}
		return sPHostHeaderSiteUriScheme;
	}

	internal static int SerializeUriScheme(SPHostHeaderSiteUriScheme uriScheme)
	{
		ValidateUriScheme(uriScheme);
		return (int)uriScheme;
	}

	internal static void ValidateUriScheme(SPHostHeaderSiteUriScheme uriScheme)
	{
		if (!IsValidUriScheme(uriScheme))
		{
			throw new InvalidOperationException("Invalid host header uri scheme.");
		}
	}

	internal static bool IsValidUriScheme(SPHostHeaderSiteUriScheme uriScheme)
	{
		if (SPHostHeaderSiteUriScheme.Http == uriScheme || SPHostHeaderSiteUriScheme.Https == uriScheme)
		{
			return true;
		}
		return false;
	}
}
