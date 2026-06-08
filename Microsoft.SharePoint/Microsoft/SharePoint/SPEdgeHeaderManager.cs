using System;
using System.Web;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;

namespace Microsoft.SharePoint
{
	// Token: 0x02001A61 RID: 6753
	internal class SPEdgeHeaderManager
	{
		// Token: 0x06010ECD RID: 69325 RVA: 0x0068DCD3 File Offset: 0x0068BED3
		internal SPEdgeHeaderManager()
		{
		}

		// Token: 0x06010ECE RID: 69326 RVA: 0x0068DCDC File Offset: 0x0068BEDC
		internal static void HandleEdgeCacheFlushHeader(HttpContext context, Uri siteMapLookupUri = null)
		{
			SPEdgeHeaderContext spedgeHeaderContext = new SPEdgeHeaderContext(context);
			SPEdgeHeaderManager.HandleEdgeCacheFlushHeaderInternal(spedgeHeaderContext, siteMapLookupUri);
		}

		// Token: 0x06010ECF RID: 69327 RVA: 0x0068DCF8 File Offset: 0x0068BEF8
		internal static bool HandleEdgeCacheFlushHeaderInternal(SPEdgeHeaderContext edgeContext, Uri siteMapLookupUri)
		{
			bool flag = false;
			bool flag2 = false;
			try
			{
				if (edgeContext != null && SPEdgeHeaderManager.IsRequestFromEdge(edgeContext) && !SPEdgeHeaderManager.IsRequestHasEdgeFlushHeader(edgeContext) && SPEdgeHeaderManager.IsHostHeaderAcceptableEdgeDomains(edgeContext))
				{
					if (null != siteMapLookupUri)
					{
						if (SPEdgeHeaderManager.IsTenantAbsentInSitemap(edgeContext, siteMapLookupUri))
						{
							flag2 = true;
						}
					}
					else
					{
						flag2 = true;
					}
					if (flag2)
					{
						if (!SPEdgeHeaderManager.IsEdgeHeaderThrottled(edgeContext))
						{
							if (SPEdgeHeaderManager.EmitHeader(edgeContext))
							{
								flag = true;
								SPEdgeHeaderManager.ThrottleRouteKey(edgeContext);
							}
						}
						else
						{
							ULS.SendTraceTag(20256085U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Flush Edge Cache Header is throttled for request Uri {0}.", new object[] { ULSSanitizer.SanitizeAbsoluteUri(siteMapLookupUri) });
						}
					}
					else
					{
						ULS.SendTraceTag(20256086U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Tenant is absent from Sitemap for request Uri {0}.", new object[] { ULSSanitizer.SanitizeAbsoluteUri(siteMapLookupUri) });
					}
				}
			}
			catch (PlatformNotSupportedException ex)
			{
				ULS.SendTraceTag(20256087U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Cannot check and return EdgeRouteKeyApplicationEndpointList for request Uri {0}. Exception:{1}", new object[]
				{
					ULSSanitizer.SanitizeAbsoluteUri(siteMapLookupUri),
					ex
				});
			}
			catch (Exception ex2)
			{
				ULS.SendTraceTag(20256088U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Unexpected. Cannot check and return EdgeRouteKeyApplicationEndpointList for request Uri {0}. Exception:{1}", new object[]
				{
					ULSSanitizer.SanitizeAbsoluteUri(siteMapLookupUri),
					ex2
				});
			}
			return flag;
		}

		// Token: 0x06010ED0 RID: 69328 RVA: 0x0068DE40 File Offset: 0x0068C040
		internal static bool IsHostHeaderAcceptableEdgeDomains(SPEdgeHeaderContext edgeContext)
		{
			bool flag = false;
			if (!SPKillSwitch.IsActivated(SPEdgeHeaderManager.Edge_MTE_CacheFlush_KillSwitchId, "3/12/2018", "Edge_MTE_CacheFlush"))
			{
				flag = true;
			}
			else
			{
				string text = SPEdgeHeaderManager.ExtractHostHeader(edgeContext);
				if (!string.IsNullOrEmpty(text))
				{
					foreach (string text2 in SPEdgeHeaderManager.acceptableDomainEnumerations)
					{
						if (text.EndsWith(text2, StringComparison.OrdinalIgnoreCase))
						{
							flag = true;
							break;
						}
					}
				}
			}
			return flag;
		}

		// Token: 0x06010ED1 RID: 69329 RVA: 0x0068DEA4 File Offset: 0x0068C0A4
		internal static bool IsRequestFromEdge(HttpContext context)
		{
			return context != null && null != context.Request.Headers["x-fd-edgeenvironment"];
		}

		// Token: 0x06010ED2 RID: 69330 RVA: 0x0068DEC6 File Offset: 0x0068C0C6
		internal static bool IsRequestFromEdge(SPEdgeHeaderContext edgeContext)
		{
			return null != SPEdgeHeaderManager.ExtractEdgeEnvironment(edgeContext);
		}

		// Token: 0x06010ED3 RID: 69331 RVA: 0x0068DED4 File Offset: 0x0068C0D4
		internal static bool IsRequestHasEdgeFlushHeader(SPEdgeHeaderContext edgeContext)
		{
			return edgeContext != null && (edgeContext.GetResponseHeader("X-AS-Routekey") != null || null != edgeContext.GetResponseHeader("X-AS-RouteKeyApplicationEndpointList"));
		}

		// Token: 0x06010ED4 RID: 69332 RVA: 0x0068DEFC File Offset: 0x0068C0FC
		internal static bool IsTenantAbsentInSitemap(SPEdgeHeaderContext edgeContext, Uri requestUri)
		{
			bool flag = false;
			string text = SPEdgeHeaderManager.ExtractHostHeader(edgeContext);
			if (null != requestUri && !string.IsNullOrEmpty(text) && requestUri.Host.Equals(text, StringComparison.OrdinalIgnoreCase) && requestUri.Scheme == Uri.UriSchemeHttps)
			{
				string text2 = SPEdgeHeaderManager.ExtractRootDomain(text);
				if (requestUri.LocalPath.Equals("/") && requestUri.Host.Equals(text2, StringComparison.OrdinalIgnoreCase))
				{
					flag = true;
					ULS.SendTraceTag(20525911U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Tenant is absent. Piggy backed on existing sitemap lookup. Root Domain {0} requestUri {1}", new object[]
					{
						text2,
						ULSSanitizer.SanitizeAbsoluteUri(requestUri)
					});
				}
				else
				{
					try
					{
						if (!SPEdgeHeaderManager.IsEdgeHeaderThrottled(edgeContext))
						{
							Uri uri = new Uri("https://" + text2 + "/");
							ISPSiteLookupInfo ispsiteLookupInfo = SPSiteCache.LookupHostHeaderSite(uri, SPFarm.Local);
							if (ispsiteLookupInfo != null)
							{
								Guid siteId = ispsiteLookupInfo.SiteId;
								if (ispsiteLookupInfo.SiteId != Guid.Empty)
								{
									goto IL_0120;
								}
							}
							flag = true;
							ULS.SendTraceTag(20525912U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Tenant is absent. Checked by extra sitemap lookup. Root Domain {0} requestUri {1}", new object[]
							{
								text2,
								ULSSanitizer.SanitizeAbsoluteUri(requestUri)
							});
						}
						IL_0120:;
					}
					catch (Exception ex)
					{
						ULS.SendTraceTag(20525913U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Unexpected. Failed sitemap lookup for root domain: {0}. Exception:{1}", new object[] { text2, ex });
					}
				}
			}
			return flag;
		}

		// Token: 0x06010ED5 RID: 69333 RVA: 0x0068E06C File Offset: 0x0068C26C
		internal static string ExtractRootDomain(string hostHeader)
		{
			string text = null;
			if (!string.IsNullOrEmpty(hostHeader))
			{
				int num = hostHeader.IndexOf('-');
				int num2 = hostHeader.IndexOf('.');
				if (-1 != num && -1 != num2 && num < num2)
				{
					text = hostHeader.Substring(0, num) + hostHeader.Substring(num2, hostHeader.Length - num2);
				}
				else
				{
					text = hostHeader;
				}
			}
			return text;
		}

		// Token: 0x06010ED6 RID: 69334 RVA: 0x0068E0C4 File Offset: 0x0068C2C4
		internal static string ExtractRouteKey(string hostHeader)
		{
			string text = null;
			if (!string.IsNullOrEmpty(hostHeader))
			{
				if (!SPKillSwitch.IsActivated(SPEdgeHeaderManager.Edge_MTE_CacheFlush_KillSwitchId, "3/12/2018", "Edge_MTE_CacheFlush"))
				{
					bool flag = false;
					foreach (string text2 in SPEdgeHeaderManager.acceptableDomainEnumerations)
					{
						if (hostHeader.EndsWith(text2, StringComparison.OrdinalIgnoreCase))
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
					text = hostHeader.Substring(0, num);
				}
				else
				{
					int num2 = hostHeader.IndexOf('.');
					if (-1 != num2)
					{
						text = hostHeader.Substring(0, num2);
					}
				}
			}
			return text;
		}

		// Token: 0x06010ED7 RID: 69335 RVA: 0x0068E158 File Offset: 0x0068C358
		internal static string ExtractRouteKey(SPEdgeHeaderContext edgeContext)
		{
			string text = null;
			string text2 = SPEdgeHeaderManager.ExtractHostHeader(edgeContext);
			if (!string.IsNullOrEmpty(text2))
			{
				text = SPEdgeHeaderManager.ExtractRouteKey(text2);
			}
			return text;
		}

		// Token: 0x06010ED8 RID: 69336 RVA: 0x0068E180 File Offset: 0x0068C380
		internal static string ExtractEdgeEnvironment(SPEdgeHeaderContext edgeContext)
		{
			string text = null;
			if (edgeContext != null)
			{
				text = edgeContext.GetRequestHeader("x-fd-edgeenvironment");
			}
			return text;
		}

		// Token: 0x06010ED9 RID: 69337 RVA: 0x0068E19F File Offset: 0x0068C39F
		internal static string ExtractHostHeader(SPEdgeHeaderContext edgeContext)
		{
			if (edgeContext != null)
			{
				return edgeContext.GetRequestHeader("Host");
			}
			return null;
		}

		// Token: 0x06010EDA RID: 69338 RVA: 0x0068E1B4 File Offset: 0x0068C3B4
		internal static string ExtractCacheKey(SPEdgeHeaderContext edgeContext)
		{
			string text = null;
			string text2 = SPEdgeHeaderManager.ExtractRouteKey(edgeContext);
			string text3 = SPEdgeHeaderManager.ExtractEdgeEnvironment(edgeContext);
			if (!string.IsNullOrEmpty(text2) && !string.IsNullOrEmpty(text3))
			{
				text = text2.ToLower() + "," + text3.ToLower();
			}
			return text;
		}

		// Token: 0x06010EDB RID: 69339 RVA: 0x0068E1FC File Offset: 0x0068C3FC
		internal static void ThrottleRouteKey(SPEdgeHeaderContext edgeContext)
		{
			string text = SPEdgeHeaderManager.ExtractCacheKey(edgeContext);
			DateTimeOffset dateTimeOffset = DateTimeOffset.Now.AddSeconds((double)SPEdgeHeaderManagerSettings.ExpirationSeconds);
			if (!SPEdgeHeaderCacheManager.TryExtendExpiration(text, dateTimeOffset))
			{
				ULS.SendTraceTag(20256090U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "ThrottleRouteKey cannot add key {0} value {1} to both in memory cache", new object[] { text, dateTimeOffset });
			}
		}

		// Token: 0x06010EDC RID: 69340 RVA: 0x0068E258 File Offset: 0x0068C458
		internal static bool EmitHeader(SPEdgeHeaderContext edgeContext)
		{
			bool flag = false;
			try
			{
				string text = SPEdgeHeaderManager.ExtractRouteKey(edgeContext);
				if (!string.IsNullOrEmpty(text))
				{
					if (!SPEdgeHeaderManager.IsRequestHasEdgeFlushHeader(edgeContext))
					{
						edgeContext.AddResponseHeader("X-AS-Routekey", text);
						edgeContext.AddResponseHeader("X-AS-RouteKeyApplicationEndpointList", "{clear}");
						flag = true;
						ULS.SendTraceTag(20256091U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Flush Edge Cache Header returned for RouteKey {0} URL {1}.", new object[]
						{
							text,
							ULSSanitizer.SanitizeAbsoluteUri(edgeContext.GetRequestUrl())
						});
					}
				}
				else
				{
					ULS.SendTraceTag(20256092U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "RouteKey not recognied and edge cache not flushed for request url {0}.", new object[] { ULSSanitizer.SanitizeAbsoluteUri(edgeContext.GetRequestUrl()) });
				}
			}
			catch (PlatformNotSupportedException ex)
			{
				ULS.SendTraceTag(20256093U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Cannot emit X-AS-Routekey header to flush Edge cache for request url {0}. Exception:{1}", new object[]
				{
					ULSSanitizer.SanitizeAbsoluteUri(edgeContext.GetRequestUrl()),
					ex
				});
			}
			catch (Exception ex2)
			{
				ULS.SendTraceTag(20256094U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Unexpected. Cannot emit X-AS-Routekey header to flush Edge cache for request url {0}. Exception:{1}", new object[]
				{
					ULSSanitizer.SanitizeAbsoluteUri(edgeContext.GetRequestUrl()),
					ex2
				});
			}
			return flag;
		}

		// Token: 0x06010EDD RID: 69341 RVA: 0x0068E394 File Offset: 0x0068C594
		internal static bool IsEdgeHeaderThrottled(SPEdgeHeaderContext edgeContext)
		{
			bool flag = false;
			try
			{
				string text = SPEdgeHeaderManager.ExtractCacheKey(edgeContext);
				if (!string.IsNullOrEmpty(text) && !SPEdgeHeaderCacheManager.TryIsExpired(text))
				{
					flag = true;
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(20256095U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Unexpected exception. Default to not flush Edge cache. Cannot determine whether to flush Edge cache for request url {0}. Exception:{1}", new object[]
				{
					ULSSanitizer.SanitizeAbsoluteUri(edgeContext.GetRequestUrl()),
					ex
				});
			}
			return flag;
		}

		// Token: 0x0400AD74 RID: 44404
		internal const string HttpHeaderHostHeader = "Host";

		// Token: 0x0400AD75 RID: 44405
		internal const string HttpsPrefix = "https://";

		// Token: 0x0400AD76 RID: 44406
		internal const string RootSite = "/";

		// Token: 0x0400AD77 RID: 44407
		internal const string HttpHeaderEdgeEnvironmentHeader = "x-fd-edgeenvironment";

		// Token: 0x0400AD78 RID: 44408
		internal const string HttpHeaderEdgeRefHeader = "x-fd-ref";

		// Token: 0x0400AD79 RID: 44409
		internal const string HttpHeaderEdgeRouteKey = "X-AS-Routekey";

		// Token: 0x0400AD7A RID: 44410
		internal const string HttpHeaderEdgeRouteKeyApplicationEndpointList = "X-AS-RouteKeyApplicationEndpointList";

		// Token: 0x0400AD7B RID: 44411
		private static readonly string[] acceptableDomainEnumerations = new string[] { "sharepoint.com", "spoppe.com", "spgrid.com" };

		// Token: 0x0400AD7C RID: 44412
		private static readonly Guid Edge_MTE_CacheFlush_KillSwitchId = new Guid("a5d7cf85-0c41-47ca-9571-dbf88d969c8d");
	}
}
