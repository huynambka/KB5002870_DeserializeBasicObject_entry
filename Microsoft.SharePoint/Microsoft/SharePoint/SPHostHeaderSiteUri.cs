using System;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint
{
	// Token: 0x020014B2 RID: 5298
	internal static class SPHostHeaderSiteUri
	{
		// Token: 0x0600D6BE RID: 54974 RVA: 0x0054E08C File Offset: 0x0054C28C
		internal static SPHostHeaderSiteUriScheme SchemeFromUri(Uri siteUri)
		{
			if (null == siteUri)
			{
				throw new ArgumentNullException("siteUri");
			}
			SPHostHeaderSiteUriScheme sphostHeaderSiteUriScheme = SPHostHeaderSiteUriScheme.Http;
			if (string.Equals(Uri.UriSchemeHttps, siteUri.Scheme, StringComparison.OrdinalIgnoreCase))
			{
				sphostHeaderSiteUriScheme = SPHostHeaderSiteUriScheme.Https;
			}
			return sphostHeaderSiteUriScheme;
		}

		// Token: 0x0600D6BF RID: 54975 RVA: 0x0054E0C8 File Offset: 0x0054C2C8
		internal static Uri SwapScheme(Uri siteUri)
		{
			if (null == siteUri)
			{
				throw new ArgumentNullException("siteUri");
			}
			string text;
			if (string.Equals(Uri.UriSchemeHttps, siteUri.Scheme, StringComparison.OrdinalIgnoreCase))
			{
				text = Uri.UriSchemeHttp;
			}
			else
			{
				text = Uri.UriSchemeHttps;
			}
			return new Uri(text + Uri.SchemeDelimiter + siteUri.Authority + siteUri.PathAndQuery);
		}

		// Token: 0x0600D6C0 RID: 54976 RVA: 0x0054E128 File Offset: 0x0054C328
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
			SPAppSiteLookupInfoRequestContainer spappSiteLookupInfoRequestContainer = siteLookupInfo as SPAppSiteLookupInfoRequestContainer;
			string text;
			if (spappSiteLookupInfoRequestContainer != null && !spappSiteLookupInfoRequestContainer.ContainedSiteInfo.HostHeaderIsSiteName)
			{
				ULS.SendTraceTag(2482697U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "GetSchemeStringFromSiteInfo has been called in the app context for a non Host Header site. Returning data using the response url.");
				text = webApplication.GetResponseUri(SPUrlZone.Default).Scheme;
			}
			else if (contentService.RequestRoutingMode == SPRequestRoutingMode.HostHeaderSiteBasedMultiUrl || contentService.RequestRoutingMode == SPRequestRoutingMode.HostHeaderSiteBasedSchemeSelection)
			{
				text = SPHostHeaderSiteUri.GetSchemeString(siteLookupInfo.HostHeaderSiteUriScheme);
			}
			else
			{
				text = webApplication.GetResponseUri(SPUrlZone.Default).Scheme;
			}
			return text;
		}

		// Token: 0x0600D6C1 RID: 54977 RVA: 0x0054E1D8 File Offset: 0x0054C3D8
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
			SPAppSiteLookupInfoRequestContainer spappSiteLookupInfoRequestContainer = siteLookupInfo as SPAppSiteLookupInfoRequestContainer;
			if (spappSiteLookupInfoRequestContainer != null && !spappSiteLookupInfoRequestContainer.ContainedSiteInfo.HostHeaderIsSiteName)
			{
				ULS.SendTraceTag(2482698U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "GetSchemeHostHeaderZoneForSiteCreation has been called in the app context for a non Host Header site. Returning data using the response url.");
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
				scheme = SPHostHeaderSiteUri.GetSchemeString(siteLookupInfo.HostHeaderSiteUriScheme);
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

		// Token: 0x0600D6C2 RID: 54978 RVA: 0x0054E318 File Offset: 0x0054C518
		internal static string GetSchemeString(SPHostHeaderSiteUriScheme inputScheme)
		{
			string text;
			if (SPHostHeaderSiteUriScheme.Http == inputScheme)
			{
				text = Uri.UriSchemeHttp;
			}
			else
			{
				if (SPHostHeaderSiteUriScheme.Https != inputScheme)
				{
					throw new InvalidOperationException("Invalid host header uri scheme.");
				}
				text = Uri.UriSchemeHttps;
			}
			return text;
		}

		// Token: 0x0600D6C3 RID: 54979 RVA: 0x0054E34C File Offset: 0x0054C54C
		internal static SPHostHeaderSiteUriScheme SchemeFromSiteFlags(uint siteFlags)
		{
			SPHostHeaderSiteUriScheme sphostHeaderSiteUriScheme = SPHostHeaderSiteUriScheme.Http;
			if (0U < (siteFlags & 536870912U))
			{
				sphostHeaderSiteUriScheme = SPHostHeaderSiteUriScheme.Https;
			}
			return sphostHeaderSiteUriScheme;
		}

		// Token: 0x0600D6C4 RID: 54980 RVA: 0x0054E36C File Offset: 0x0054C56C
		internal static SPHostHeaderSiteUriScheme DeserializeUriScheme(int inputScheme)
		{
			SPHostHeaderSiteUriScheme sphostHeaderSiteUriScheme = (SPHostHeaderSiteUriScheme)inputScheme;
			if (!SPHostHeaderSiteUri.IsValidUriScheme(sphostHeaderSiteUriScheme))
			{
				sphostHeaderSiteUriScheme = SPHostHeaderSiteUriScheme.Http;
			}
			return sphostHeaderSiteUriScheme;
		}

		// Token: 0x0600D6C5 RID: 54981 RVA: 0x0054E386 File Offset: 0x0054C586
		internal static int SerializeUriScheme(SPHostHeaderSiteUriScheme uriScheme)
		{
			SPHostHeaderSiteUri.ValidateUriScheme(uriScheme);
			return (int)uriScheme;
		}

		// Token: 0x0600D6C6 RID: 54982 RVA: 0x0054E38F File Offset: 0x0054C58F
		internal static void ValidateUriScheme(SPHostHeaderSiteUriScheme uriScheme)
		{
			if (!SPHostHeaderSiteUri.IsValidUriScheme(uriScheme))
			{
				throw new InvalidOperationException("Invalid host header uri scheme.");
			}
		}

		// Token: 0x0600D6C7 RID: 54983 RVA: 0x0054E3A4 File Offset: 0x0054C5A4
		internal static bool IsValidUriScheme(SPHostHeaderSiteUriScheme uriScheme)
		{
			return SPHostHeaderSiteUriScheme.Http == uriScheme || SPHostHeaderSiteUriScheme.Https == uriScheme;
		}
	}
}
