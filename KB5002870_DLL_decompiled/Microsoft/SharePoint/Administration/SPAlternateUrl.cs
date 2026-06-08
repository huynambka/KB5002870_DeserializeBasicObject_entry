using System;
using System.Collections.Generic;
using System.IO;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.ApplicationRuntime;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPAlternateUrl : SPAutoSerializingObject
{
	private const string KEY_SPCONTEXTURI = "Microsoft.SharePoint.Administrtion.ContextUri";

	private const string KEY_FRONTENDHTTPS = "FRONT-END-HTTPS";

	private const string FRONTENDHTTPS_ON = "on";

	private const string FRONTENDHTTPS_OFF = "off";

	[Persisted]
	private Uri m_RequestUri;

	[Persisted]
	private SPUrlZone m_Zone;

	private SPAlternateUrlCollection m_Collection;

	public string IncomingUrl => m_RequestUri.OriginalString;

	public Uri Uri => m_RequestUri;

	public SPUrlZone UrlZone => m_Zone;

	public SPAlternateUrlCollection Collection => m_Collection;

	public static Uri ContextUri => GetContextUri(HttpContext.Current);

	public SPAlternateUrl()
	{
	}

	public SPAlternateUrl(string incomingUrl, SPUrlZone urlZone)
		: this(new Uri(incomingUrl), urlZone)
	{
	}

	public SPAlternateUrl(Uri requestUri, SPUrlZone zone)
	{
		if (!IsValidUrl(requestUri) || !IsValidUrlZone(zone))
		{
			throw new ArgumentException(SPResource.GetString("AlternateUrlInvalidFormat"));
		}
		m_RequestUri = Canonicalize(requestUri);
		m_Zone = zone;
	}

	public static SPAlternateUrl Lookup(Uri uri)
	{
		if (SPFarm.Local == null)
		{
			return null;
		}
		return LookupCore(uri, SPFarm.Local);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override bool Equals(object obj)
	{
		if (!(obj is SPAlternateUrl sPAlternateUrl))
		{
			return false;
		}
		return Uri.Equals(sPAlternateUrl.Uri);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override int GetHashCode()
	{
		return IncomingUrl.GetHashCode();
	}

	internal void SetAsContextUri()
	{
		HttpContext current = HttpContext.Current;
		if (current != null)
		{
			current.Items["Microsoft.SharePoint.Administrtion.ContextUri"] = Uri;
		}
	}

	internal static void SetContextUri(Uri newRequestUri)
	{
		HttpContext current = HttpContext.Current;
		Uri value = SPUtility.AlternateServerUrlFromHttpRequestUrl(newRequestUri);
		if (current != null)
		{
			current.Items["Microsoft.SharePoint.Administrtion.ContextUri"] = value;
		}
		SPRequestModuleData requestData = SPRequestModuleData.GetRequestData(current, allowCreate: false);
		if (requestData != null)
		{
			requestData.SiteUrl = newRequestUri;
		}
	}

	internal static void ResetContextUri()
	{
		HttpContext current = HttpContext.Current;
		if (current != null)
		{
			current.Items["Microsoft.SharePoint.Administrtion.ContextUri"] = null;
		}
	}

	internal static Uri GetContextUri(HttpContext ctx)
	{
		Uri uri = null;
		if (ctx != null)
		{
			uri = (Uri)ctx.Items["Microsoft.SharePoint.Administrtion.ContextUri"];
			if (uri == null)
			{
				SPSite sPSite = null;
				Uri uri2 = null;
				try
				{
					HttpRequest request = ctx.Request;
					if (request != null)
					{
						uri2 = GetOriginalUriFromRequest(request);
						bool swapSchemeForPathBasedSites = uri2.Scheme != request.Url.Scheme;
						sPSite = new SPSite(SPFarm.Local, uri2, contextSite: true, swapSchemeForPathBasedSites);
					}
				}
				catch (FileNotFoundException)
				{
				}
				catch (DirectoryNotFoundException)
				{
				}
				catch (Exception ex3)
				{
					ULS.SendTraceTag(2388450u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Error during creation of context Uri failed for site {0} - creating new SPSite threw exception:{1}", (uri2 == null) ? "<unknown>" : uri2.ToString(), ex3.ToString());
					throw;
				}
				if (sPSite == null || !sPSite.HostHeaderIsSiteName)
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
			ULS.SendTraceTag(2401734u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "No HttpContext given to be used to create an ContextUri.");
		}
		return uri;
	}

	internal static Uri PeekContextUri(HttpContext ctx)
	{
		if (ctx != null)
		{
			return (Uri)ctx.Items["Microsoft.SharePoint.Administrtion.ContextUri"];
		}
		return null;
	}

	internal static SPAlternateUrl LookupCore(Uri uri, SPFarm farm)
	{
		Uri canonicalRequestUri = Canonicalize(uri);
		return farm.AlternateUrlCollections.LookupAlternateUrl(canonicalRequestUri);
	}

	internal static Uri Canonicalize(Uri uri)
	{
		string leftPart = uri.GetLeftPart(UriPartial.Authority);
		if (string.IsNullOrEmpty(leftPart))
		{
			return uri;
		}
		return new Uri(leftPart);
	}

	internal static bool IsValidUrl(Uri uri)
	{
		if (uri.PathAndQuery != "/")
		{
			return false;
		}
		return true;
	}

	internal static bool IsValidUrlZone(SPUrlZone urlZone)
	{
		if (urlZone < SPUrlZone.Default || urlZone > SPUrlZone.Extranet)
		{
			return false;
		}
		return true;
	}

	internal void SetCollection(SPAlternateUrlCollection value)
	{
		m_Collection = value;
	}

	internal static string GetZoneName(SPUrlZone zone)
	{
		return zone switch
		{
			SPUrlZone.Default => SPResource.GetString("DefaultZoneName"), 
			SPUrlZone.Custom => SPResource.GetString("CustomZoneName"), 
			SPUrlZone.Extranet => SPResource.GetString("ExtranetZoneName"), 
			SPUrlZone.Internet => SPResource.GetString("InternetZoneName"), 
			SPUrlZone.Intranet => SPResource.GetString("IntranetZoneName"), 
			_ => SPResource.GetString("DefaultZoneName"), 
		};
	}

	internal static SPUrlZone GetZoneFromName(string zonename)
	{
		if (zonename.Equals(SPResource.GetString("DefaultZoneName"), StringComparison.InvariantCultureIgnoreCase))
		{
			return SPUrlZone.Default;
		}
		if (zonename.Equals(SPResource.GetString("CustomZoneName"), StringComparison.InvariantCultureIgnoreCase))
		{
			return SPUrlZone.Custom;
		}
		if (zonename.Equals(SPResource.GetString("ExtranetZoneName"), StringComparison.InvariantCultureIgnoreCase))
		{
			return SPUrlZone.Extranet;
		}
		if (zonename.Equals(SPResource.GetString("InternetZoneName"), StringComparison.InvariantCultureIgnoreCase))
		{
			return SPUrlZone.Internet;
		}
		if (zonename.Equals(SPResource.GetString("IntranetZoneName"), StringComparison.InvariantCultureIgnoreCase))
		{
			return SPUrlZone.Intranet;
		}
		return SPUrlZone.Default;
	}

	internal static Uri GetOriginalUriFromRequest(HttpRequest request)
	{
		return FixupScheme(request.Url, request);
	}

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

	internal static Uri GetHostNamedSiteUrl(Guid siteId, SPUrlZone zone, SPFarm farm)
	{
		Uri uri = null;
		List<SPSiteUrl> urlsForHostHeaderSite = farm.ConfigurationDatabase.GetUrlsForHostHeaderSite(siteId);
		if (urlsForHostHeaderSite != null)
		{
			foreach (SPSiteUrl item in urlsForHostHeaderSite)
			{
				if (item.Zone == zone)
				{
					uri = item.Url;
					break;
				}
			}
		}
		ULS.SendTraceTag(2487187u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Performed site url SQL lookup for site {0} and zone {1}. Result: {2}", siteId.ToString(), zone.ToString(), (uri == null) ? "null" : uri.AbsoluteUri);
		return uri;
	}
}
