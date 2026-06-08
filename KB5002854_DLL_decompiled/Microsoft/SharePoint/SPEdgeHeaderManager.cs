using System;
using System.Web;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;

namespace Microsoft.SharePoint;

internal class SPEdgeHeaderManager
{
	internal const string HttpHeaderHostHeader = "Host";

	internal const string HttpsPrefix = "https://";

	internal const string RootSite = "/";

	internal const string HttpHeaderEdgeEnvironmentHeader = "x-fd-edgeenvironment";

	internal const string HttpHeaderEdgeRefHeader = "x-fd-ref";

	internal const string HttpHeaderEdgeRouteKey = "X-AS-Routekey";

	internal const string HttpHeaderEdgeRouteKeyApplicationEndpointList = "X-AS-RouteKeyApplicationEndpointList";

	private static readonly string[] acceptableDomainEnumerations = new string[3] { "sharepoint.com", "spoppe.com", "spgrid.com" };

	private static readonly Guid Edge_MTE_CacheFlush_KillSwitchId = new Guid("a5d7cf85-0c41-47ca-9571-dbf88d969c8d");

	internal SPEdgeHeaderManager()
	{
	}

	internal static void HandleEdgeCacheFlushHeader(HttpContext context, Uri siteMapLookupUri = null)
	{
		SPEdgeHeaderContext edgeContext = new SPEdgeHeaderContext(context);
		HandleEdgeCacheFlushHeaderInternal(edgeContext, siteMapLookupUri);
	}

	internal static bool HandleEdgeCacheFlushHeaderInternal(SPEdgeHeaderContext edgeContext, Uri siteMapLookupUri)
	{
		bool result = false;
		bool flag = false;
		try
		{
			if (edgeContext != null && IsRequestFromEdge(edgeContext) && !IsRequestHasEdgeFlushHeader(edgeContext) && IsHostHeaderAcceptableEdgeDomains(edgeContext))
			{
				if (null != siteMapLookupUri)
				{
					if (IsTenantAbsentInSitemap(edgeContext, siteMapLookupUri))
					{
						flag = true;
					}
				}
				else
				{
					flag = true;
				}
				if (flag)
				{
					if (!IsEdgeHeaderThrottled(edgeContext))
					{
						if (EmitHeader(edgeContext))
						{
							result = true;
							ThrottleRouteKey(edgeContext);
						}
					}
					else
					{
						ULS.SendTraceTag(20256085u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Flush Edge Cache Header is throttled for request Uri {0}.", ULSSanitizer.SanitizeAbsoluteUri(siteMapLookupUri));
					}
				}
				else
				{
					ULS.SendTraceTag(20256086u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Tenant is absent from Sitemap for request Uri {0}.", ULSSanitizer.SanitizeAbsoluteUri(siteMapLookupUri));
				}
			}
		}
		catch (PlatformNotSupportedException ex)
		{
			ULS.SendTraceTag(20256087u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Cannot check and return EdgeRouteKeyApplicationEndpointList for request Uri {0}. Exception:{1}", ULSSanitizer.SanitizeAbsoluteUri(siteMapLookupUri), ex);
		}
		catch (Exception ex2)
		{
			ULS.SendTraceTag(20256088u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Unexpected. Cannot check and return EdgeRouteKeyApplicationEndpointList for request Uri {0}. Exception:{1}", ULSSanitizer.SanitizeAbsoluteUri(siteMapLookupUri), ex2);
		}
		return result;
	}

	internal static bool IsHostHeaderAcceptableEdgeDomains(SPEdgeHeaderContext edgeContext)
	{
		bool result = false;
		if (!SPKillSwitch.IsActivated(Edge_MTE_CacheFlush_KillSwitchId, "3/12/2018", "Edge_MTE_CacheFlush"))
		{
			result = true;
		}
		else
		{
			string text = ExtractHostHeader(edgeContext);
			if (!string.IsNullOrEmpty(text))
			{
				string[] array = acceptableDomainEnumerations;
				foreach (string value in array)
				{
					if (text.EndsWith(value, StringComparison.OrdinalIgnoreCase))
					{
						result = true;
						break;
					}
				}
			}
		}
		return result;
	}

	internal static bool IsRequestFromEdge(HttpContext context)
	{
		if (context != null)
		{
			return null != context.Request.Headers["x-fd-edgeenvironment"];
		}
		return false;
	}

	internal static bool IsRequestFromEdge(SPEdgeHeaderContext edgeContext)
	{
		return null != ExtractEdgeEnvironment(edgeContext);
	}

	internal static bool IsRequestHasEdgeFlushHeader(SPEdgeHeaderContext edgeContext)
	{
		if (edgeContext != null)
		{
			if (edgeContext.GetResponseHeader("X-AS-Routekey") == null)
			{
				return null != edgeContext.GetResponseHeader("X-AS-RouteKeyApplicationEndpointList");
			}
			return true;
		}
		return false;
	}

	internal static bool IsTenantAbsentInSitemap(SPEdgeHeaderContext edgeContext, Uri requestUri)
	{
		bool result = false;
		string text = ExtractHostHeader(edgeContext);
		if (null != requestUri && !string.IsNullOrEmpty(text) && requestUri.Host.Equals(text, StringComparison.OrdinalIgnoreCase) && requestUri.Scheme == Uri.UriSchemeHttps)
		{
			string text2 = ExtractRootDomain(text);
			if (requestUri.LocalPath.Equals("/") && requestUri.Host.Equals(text2, StringComparison.OrdinalIgnoreCase))
			{
				result = true;
				ULS.SendTraceTag(20525911u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Tenant is absent. Piggy backed on existing sitemap lookup. Root Domain {0} requestUri {1}", text2, ULSSanitizer.SanitizeAbsoluteUri(requestUri));
			}
			else
			{
				try
				{
					if (!IsEdgeHeaderThrottled(edgeContext))
					{
						Uri requestUri2 = new Uri("https://" + text2 + "/");
						ISPSiteLookupInfo iSPSiteLookupInfo = SPSiteCache.LookupHostHeaderSite(requestUri2, SPFarm.Local);
						if (iSPSiteLookupInfo == null)
						{
							goto IL_00ef;
						}
						_ = iSPSiteLookupInfo.SiteId;
						if (!(iSPSiteLookupInfo.SiteId != Guid.Empty))
						{
							goto IL_00ef;
						}
					}
					goto end_IL_00a5;
					IL_00ef:
					result = true;
					ULS.SendTraceTag(20525912u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Tenant is absent. Checked by extra sitemap lookup. Root Domain {0} requestUri {1}", text2, ULSSanitizer.SanitizeAbsoluteUri(requestUri));
					end_IL_00a5:;
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(20525913u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Unexpected. Failed sitemap lookup for root domain: {0}. Exception:{1}", text2, ex);
				}
			}
		}
		return result;
	}

	internal static string ExtractRootDomain(string hostHeader)
	{
		string result = null;
		if (!string.IsNullOrEmpty(hostHeader))
		{
			int num = hostHeader.IndexOf('-');
			int num2 = hostHeader.IndexOf('.');
			result = ((-1 == num || -1 == num2 || num >= num2) ? hostHeader : (hostHeader.Substring(0, num) + hostHeader.Substring(num2, hostHeader.Length - num2)));
		}
		return result;
	}

	internal static string ExtractRouteKey(string hostHeader)
	{
		string result = null;
		if (!string.IsNullOrEmpty(hostHeader))
		{
			if (!SPKillSwitch.IsActivated(Edge_MTE_CacheFlush_KillSwitchId, "3/12/2018", "Edge_MTE_CacheFlush"))
			{
				bool flag = false;
				string[] array = acceptableDomainEnumerations;
				foreach (string value in array)
				{
					if (hostHeader.EndsWith(value, StringComparison.OrdinalIgnoreCase))
					{
						flag = true;
						break;
					}
				}
				if (!flag)
				{
					return hostHeader;
				}
			}
			int num = hostHeader.IndexOf('-');
			if (-1 != num)
			{
				result = hostHeader.Substring(0, num);
			}
			else
			{
				int num2 = hostHeader.IndexOf('.');
				if (-1 != num2)
				{
					result = hostHeader.Substring(0, num2);
				}
			}
		}
		return result;
	}

	internal static string ExtractRouteKey(SPEdgeHeaderContext edgeContext)
	{
		string result = null;
		string text = ExtractHostHeader(edgeContext);
		if (!string.IsNullOrEmpty(text))
		{
			result = ExtractRouteKey(text);
		}
		return result;
	}

	internal static string ExtractEdgeEnvironment(SPEdgeHeaderContext edgeContext)
	{
		string result = null;
		if (edgeContext != null)
		{
			result = edgeContext.GetRequestHeader("x-fd-edgeenvironment");
		}
		return result;
	}

	internal static string ExtractHostHeader(SPEdgeHeaderContext edgeContext)
	{
		return edgeContext?.GetRequestHeader("Host");
	}

	internal static string ExtractCacheKey(SPEdgeHeaderContext edgeContext)
	{
		string result = null;
		string text = ExtractRouteKey(edgeContext);
		string text2 = ExtractEdgeEnvironment(edgeContext);
		if (!string.IsNullOrEmpty(text) && !string.IsNullOrEmpty(text2))
		{
			result = text.ToLower() + "," + text2.ToLower();
		}
		return result;
	}

	internal static void ThrottleRouteKey(SPEdgeHeaderContext edgeContext)
	{
		string text = ExtractCacheKey(edgeContext);
		DateTimeOffset dateTimeOffset = DateTimeOffset.Now.AddSeconds(SPEdgeHeaderManagerSettings.ExpirationSeconds);
		if (!SPEdgeHeaderCacheManager.TryExtendExpiration(text, dateTimeOffset))
		{
			ULS.SendTraceTag(20256090u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "ThrottleRouteKey cannot add key {0} value {1} to both in memory cache", text, dateTimeOffset);
		}
	}

	internal static bool EmitHeader(SPEdgeHeaderContext edgeContext)
	{
		bool result = false;
		try
		{
			string text = ExtractRouteKey(edgeContext);
			if (!string.IsNullOrEmpty(text))
			{
				if (!IsRequestHasEdgeFlushHeader(edgeContext))
				{
					edgeContext.AddResponseHeader("X-AS-Routekey", text);
					edgeContext.AddResponseHeader("X-AS-RouteKeyApplicationEndpointList", "{clear}");
					result = true;
					ULS.SendTraceTag(20256091u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Flush Edge Cache Header returned for RouteKey {0} URL {1}.", text, ULSSanitizer.SanitizeAbsoluteUri(edgeContext.GetRequestUrl()));
				}
			}
			else
			{
				ULS.SendTraceTag(20256092u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "RouteKey not recognied and edge cache not flushed for request url {0}.", ULSSanitizer.SanitizeAbsoluteUri(edgeContext.GetRequestUrl()));
			}
		}
		catch (PlatformNotSupportedException ex)
		{
			ULS.SendTraceTag(20256093u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Cannot emit X-AS-Routekey header to flush Edge cache for request url {0}. Exception:{1}", ULSSanitizer.SanitizeAbsoluteUri(edgeContext.GetRequestUrl()), ex);
		}
		catch (Exception ex2)
		{
			ULS.SendTraceTag(20256094u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Unexpected. Cannot emit X-AS-Routekey header to flush Edge cache for request url {0}. Exception:{1}", ULSSanitizer.SanitizeAbsoluteUri(edgeContext.GetRequestUrl()), ex2);
		}
		return result;
	}

	internal static bool IsEdgeHeaderThrottled(SPEdgeHeaderContext edgeContext)
	{
		bool result = false;
		try
		{
			string text = ExtractCacheKey(edgeContext);
			if (!string.IsNullOrEmpty(text) && !SPEdgeHeaderCacheManager.TryIsExpired(text))
			{
				result = true;
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(20256095u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Unexpected exception. Default to not flush Edge cache. Cannot determine whether to flush Edge cache for request url {0}. Exception:{1}", ULSSanitizer.SanitizeAbsoluteUri(edgeContext.GetRequestUrl()), ex);
		}
		return result;
	}
}
