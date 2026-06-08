using System;
using System.Collections.Generic;
using System.IO;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.ApplicationRuntime;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000722 RID: 1826
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPAlternateUrl : SPAutoSerializingObject
	{
		// Token: 0x17001384 RID: 4996
		// (get) Token: 0x06004707 RID: 18183 RVA: 0x0022FDA7 File Offset: 0x0022DFA7
		public string IncomingUrl
		{
			get
			{
				return this.m_RequestUri.OriginalString;
			}
		}

		// Token: 0x17001385 RID: 4997
		// (get) Token: 0x06004708 RID: 18184 RVA: 0x0022FDB4 File Offset: 0x0022DFB4
		public Uri Uri
		{
			get
			{
				return this.m_RequestUri;
			}
		}

		// Token: 0x17001386 RID: 4998
		// (get) Token: 0x06004709 RID: 18185 RVA: 0x0022FDBC File Offset: 0x0022DFBC
		public SPUrlZone UrlZone
		{
			get
			{
				return this.m_Zone;
			}
		}

		// Token: 0x17001387 RID: 4999
		// (get) Token: 0x0600470A RID: 18186 RVA: 0x0022FDC4 File Offset: 0x0022DFC4
		public SPAlternateUrlCollection Collection
		{
			get
			{
				return this.m_Collection;
			}
		}

		// Token: 0x17001388 RID: 5000
		// (get) Token: 0x0600470B RID: 18187 RVA: 0x0022FDCC File Offset: 0x0022DFCC
		public static Uri ContextUri
		{
			get
			{
				return SPAlternateUrl.GetContextUri(HttpContext.Current);
			}
		}

		// Token: 0x0600470C RID: 18188 RVA: 0x0022FDD8 File Offset: 0x0022DFD8
		public SPAlternateUrl()
		{
		}

		// Token: 0x0600470D RID: 18189 RVA: 0x0022FDE0 File Offset: 0x0022DFE0
		public SPAlternateUrl(string incomingUrl, SPUrlZone urlZone)
			: this(new Uri(incomingUrl), urlZone)
		{
		}

		// Token: 0x0600470E RID: 18190 RVA: 0x0022FDF0 File Offset: 0x0022DFF0
		public SPAlternateUrl(Uri requestUri, SPUrlZone zone)
		{
			if (!SPAlternateUrl.IsValidUrl(requestUri) || !SPAlternateUrl.IsValidUrlZone(zone))
			{
				throw new ArgumentException(SPResource.GetString("AlternateUrlInvalidFormat", new object[0]));
			}
			this.m_RequestUri = SPAlternateUrl.Canonicalize(requestUri);
			this.m_Zone = zone;
		}

		// Token: 0x0600470F RID: 18191 RVA: 0x0022FE3C File Offset: 0x0022E03C
		public static SPAlternateUrl Lookup(Uri uri)
		{
			if (SPFarm.Local == null)
			{
				return null;
			}
			return SPAlternateUrl.LookupCore(uri, SPFarm.Local);
		}

		// Token: 0x06004710 RID: 18192 RVA: 0x0022FE58 File Offset: 0x0022E058
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public override bool Equals(object obj)
		{
			SPAlternateUrl spalternateUrl = obj as SPAlternateUrl;
			return spalternateUrl != null && this.Uri.Equals(spalternateUrl.Uri);
		}

		// Token: 0x06004711 RID: 18193 RVA: 0x0022FE82 File Offset: 0x0022E082
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public override int GetHashCode()
		{
			return this.IncomingUrl.GetHashCode();
		}

		// Token: 0x06004712 RID: 18194 RVA: 0x0022FE90 File Offset: 0x0022E090
		internal void SetAsContextUri()
		{
			HttpContext httpContext = HttpContext.Current;
			if (httpContext != null)
			{
				httpContext.Items["Microsoft.SharePoint.Administrtion.ContextUri"] = this.Uri;
			}
		}

		// Token: 0x06004713 RID: 18195 RVA: 0x0022FEBC File Offset: 0x0022E0BC
		internal static void SetContextUri(Uri newRequestUri)
		{
			HttpContext httpContext = HttpContext.Current;
			Uri uri = SPUtility.AlternateServerUrlFromHttpRequestUrl(newRequestUri);
			if (httpContext != null)
			{
				httpContext.Items["Microsoft.SharePoint.Administrtion.ContextUri"] = uri;
			}
			SPRequestModuleData requestData = SPRequestModuleData.GetRequestData(httpContext, false);
			if (requestData != null)
			{
				requestData.SiteUrl = newRequestUri;
			}
		}

		// Token: 0x06004714 RID: 18196 RVA: 0x0022FEFC File Offset: 0x0022E0FC
		internal static void ResetContextUri()
		{
			HttpContext httpContext = HttpContext.Current;
			if (httpContext != null)
			{
				httpContext.Items["Microsoft.SharePoint.Administrtion.ContextUri"] = null;
			}
		}

		// Token: 0x06004715 RID: 18197 RVA: 0x0022FF24 File Offset: 0x0022E124
		internal static Uri GetContextUri(HttpContext ctx)
		{
			Uri uri = null;
			if (ctx != null)
			{
				uri = (Uri)ctx.Items["Microsoft.SharePoint.Administrtion.ContextUri"];
				if (uri == null)
				{
					SPSite spsite = null;
					Uri uri2 = null;
					try
					{
						HttpRequest request = ctx.Request;
						if (request != null)
						{
							uri2 = SPAlternateUrl.GetOriginalUriFromRequest(request);
							bool flag = uri2.Scheme != request.Url.Scheme;
							spsite = new SPSite(SPFarm.Local, uri2, true, flag);
						}
					}
					catch (FileNotFoundException)
					{
					}
					catch (DirectoryNotFoundException)
					{
					}
					catch (Exception ex)
					{
						ULS.SendTraceTag(2388450U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Error during creation of context Uri failed for site {0} - creating new SPSite threw exception:{1}", new object[]
						{
							(uri2 == null) ? "<unknown>" : uri2.ToString(),
							ex.ToString()
						});
						throw;
					}
					if (spsite == null || !spsite.HostHeaderIsSiteName)
					{
						HttpRequest request2 = ctx.Request;
						if (request2 != null)
						{
							uri = SPUtility.AlternateServerUrlFromHttpRequestUrl(request2.Url);
							ctx.Items["Microsoft.SharePoint.Administrtion.ContextUri"] = uri;
						}
					}
					else
					{
						uri = (Uri)ctx.Items["Microsoft.SharePoint.Administrtion.ContextUri"];
					}
				}
			}
			else
			{
				ULS.SendTraceTag(2401734U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "No HttpContext given to be used to create an ContextUri.");
			}
			return uri;
		}

		// Token: 0x06004716 RID: 18198 RVA: 0x00230078 File Offset: 0x0022E278
		internal static Uri PeekContextUri(HttpContext ctx)
		{
			if (ctx != null)
			{
				return (Uri)ctx.Items["Microsoft.SharePoint.Administrtion.ContextUri"];
			}
			return null;
		}

		// Token: 0x06004717 RID: 18199 RVA: 0x00230094 File Offset: 0x0022E294
		internal static SPAlternateUrl LookupCore(Uri uri, SPFarm farm)
		{
			Uri uri2 = SPAlternateUrl.Canonicalize(uri);
			return farm.AlternateUrlCollections.LookupAlternateUrl(uri2);
		}

		// Token: 0x06004718 RID: 18200 RVA: 0x002300B4 File Offset: 0x0022E2B4
		internal static Uri Canonicalize(Uri uri)
		{
			string leftPart = uri.GetLeftPart(UriPartial.Authority);
			if (string.IsNullOrEmpty(leftPart))
			{
				return uri;
			}
			return new Uri(leftPart);
		}

		// Token: 0x06004719 RID: 18201 RVA: 0x002300D9 File Offset: 0x0022E2D9
		internal static bool IsValidUrl(Uri uri)
		{
			return !(uri.PathAndQuery != "/");
		}

		// Token: 0x0600471A RID: 18202 RVA: 0x002300F0 File Offset: 0x0022E2F0
		internal static bool IsValidUrlZone(SPUrlZone urlZone)
		{
			return urlZone >= SPUrlZone.Default && urlZone <= SPUrlZone.Extranet;
		}

		// Token: 0x0600471B RID: 18203 RVA: 0x002300FD File Offset: 0x0022E2FD
		internal void SetCollection(SPAlternateUrlCollection value)
		{
			this.m_Collection = value;
		}

		// Token: 0x0600471C RID: 18204 RVA: 0x00230108 File Offset: 0x0022E308
		internal static string GetZoneName(SPUrlZone zone)
		{
			switch (zone)
			{
			case SPUrlZone.Default:
				return SPResource.GetString("DefaultZoneName", new object[0]);
			case SPUrlZone.Intranet:
				return SPResource.GetString("IntranetZoneName", new object[0]);
			case SPUrlZone.Internet:
				return SPResource.GetString("InternetZoneName", new object[0]);
			case SPUrlZone.Custom:
				return SPResource.GetString("CustomZoneName", new object[0]);
			case SPUrlZone.Extranet:
				return SPResource.GetString("ExtranetZoneName", new object[0]);
			default:
				return SPResource.GetString("DefaultZoneName", new object[0]);
			}
		}

		// Token: 0x0600471D RID: 18205 RVA: 0x00230198 File Offset: 0x0022E398
		internal static SPUrlZone GetZoneFromName(string zonename)
		{
			if (zonename.Equals(SPResource.GetString("DefaultZoneName", new object[0]), StringComparison.InvariantCultureIgnoreCase))
			{
				return SPUrlZone.Default;
			}
			if (zonename.Equals(SPResource.GetString("CustomZoneName", new object[0]), StringComparison.InvariantCultureIgnoreCase))
			{
				return SPUrlZone.Custom;
			}
			if (zonename.Equals(SPResource.GetString("ExtranetZoneName", new object[0]), StringComparison.InvariantCultureIgnoreCase))
			{
				return SPUrlZone.Extranet;
			}
			if (zonename.Equals(SPResource.GetString("InternetZoneName", new object[0]), StringComparison.InvariantCultureIgnoreCase))
			{
				return SPUrlZone.Internet;
			}
			if (zonename.Equals(SPResource.GetString("IntranetZoneName", new object[0]), StringComparison.InvariantCultureIgnoreCase))
			{
				return SPUrlZone.Intranet;
			}
			return SPUrlZone.Default;
		}

		// Token: 0x0600471E RID: 18206 RVA: 0x0023022D File Offset: 0x0022E42D
		internal static Uri GetOriginalUriFromRequest(HttpRequest request)
		{
			return SPAlternateUrl.FixupScheme(request.Url, request);
		}

		// Token: 0x0600471F RID: 18207 RVA: 0x0023023C File Offset: 0x0022E43C
		internal static Uri FixupScheme(Uri uriToFix, HttpRequest request)
		{
			if (string.Compare(request.Headers["FRONT-END-HTTPS"], "on", StringComparison.OrdinalIgnoreCase) == 0)
			{
				return new Uri(Uri.UriSchemeHttps + Uri.SchemeDelimiter + uriToFix.Authority + uriToFix.PathAndQuery);
			}
			if (string.Compare(request.Headers["FRONT-END-HTTPS"], "off", StringComparison.OrdinalIgnoreCase) == 0)
			{
				return new Uri(Uri.UriSchemeHttp + Uri.SchemeDelimiter + uriToFix.Authority + uriToFix.PathAndQuery);
			}
			return uriToFix;
		}

		// Token: 0x06004720 RID: 18208 RVA: 0x002302C8 File Offset: 0x0022E4C8
		internal static Uri GetHostNamedSiteUrl(Guid siteId, SPUrlZone zone, SPFarm farm)
		{
			Uri uri = null;
			List<SPSiteUrl> urlsForHostHeaderSite = farm.ConfigurationDatabase.GetUrlsForHostHeaderSite(siteId);
			if (urlsForHostHeaderSite != null)
			{
				foreach (SPSiteUrl spsiteUrl in urlsForHostHeaderSite)
				{
					if (spsiteUrl.Zone == zone)
					{
						uri = spsiteUrl.Url;
						break;
					}
				}
			}
			ULS.SendTraceTag(2487187U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Performed site url SQL lookup for site {0} and zone {1}. Result: {2}", new object[]
			{
				siteId.ToString(),
				zone.ToString(),
				(uri == null) ? "null" : uri.AbsoluteUri
			});
			return uri;
		}

		// Token: 0x04002CBE RID: 11454
		private const string KEY_SPCONTEXTURI = "Microsoft.SharePoint.Administrtion.ContextUri";

		// Token: 0x04002CBF RID: 11455
		private const string KEY_FRONTENDHTTPS = "FRONT-END-HTTPS";

		// Token: 0x04002CC0 RID: 11456
		private const string FRONTENDHTTPS_ON = "on";

		// Token: 0x04002CC1 RID: 11457
		private const string FRONTENDHTTPS_OFF = "off";

		// Token: 0x04002CC2 RID: 11458
		[Persisted]
		private Uri m_RequestUri;

		// Token: 0x04002CC3 RID: 11459
		[Persisted]
		private SPUrlZone m_Zone;

		// Token: 0x04002CC4 RID: 11460
		private SPAlternateUrlCollection m_Collection;
	}
}
