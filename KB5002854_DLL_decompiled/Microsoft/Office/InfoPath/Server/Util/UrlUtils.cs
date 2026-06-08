using System;
using Microsoft.Office.InfoPath.Server.DocumentLifetime;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.InfoPath.Server.Util;

internal static class UrlUtils
{
	internal static string GetAlternateUrl(string url)
	{
		Uri uri = null;
		Uri uri2;
		try
		{
			uri2 = new Uri(url);
		}
		catch (UriFormatException)
		{
			return url;
		}
		uri = GetAlternateUri(uri2);
		if (!(uri != null))
		{
			return url;
		}
		return uri.AbsoluteUri;
	}

	internal static Uri GetAlternateUri(Uri uri)
	{
		if (PartialTrustExecutorHelper.IsPartialTrustAppDomain)
		{
			return SPUtility.AlternateServerUrlFromHttpRequestUrl(uri);
		}
		return GetAlternateUriFromMainProcess(uri);
	}

	private static Uri GetAlternateUriFromMainProcess(Uri uri)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		if ((SPPersistedObject)(object)SPFarm.Local == (SPPersistedObject)null)
		{
			return uri;
		}
		try
		{
			SPAlternateUrl val = SPAlternateUrl.Lookup(SPAlternateUrl.ContextUri);
			return SPFarm.Local.AlternateUrlCollections.RebaseUriWithAlternateUri(uri, (SPUrlZone?)val.UrlZone);
		}
		catch (UriFormatException)
		{
			return uri;
		}
		catch (NullReferenceException)
		{
			return uri;
		}
	}

	internal static string GetAbsoluteUrl(string contextUrl, string relativeUrl)
	{
		Uri result = null;
		if (!Uri.TryCreate(relativeUrl, UriKind.RelativeOrAbsolute, out result))
		{
			return relativeUrl;
		}
		Uri uri = null;
		try
		{
			uri = new Uri(contextUrl, UriKind.Absolute);
		}
		catch (UriFormatException)
		{
			throw;
		}
		return GetAbsoluteUri(uri, result).AbsoluteUri;
	}

	internal static Uri GetAbsoluteUri(Uri contextUri, Uri relativeUri)
	{
		if (relativeUri.IsAbsoluteUri)
		{
			return relativeUri;
		}
		try
		{
			return new Uri(contextUri, relativeUri);
		}
		catch (UriFormatException)
		{
			throw;
		}
	}

	internal static string EnsureTrailingSlash(string url)
	{
		if (!url.EndsWith("/", StringComparison.Ordinal))
		{
			return url + "/";
		}
		return url;
	}

	internal static bool TryCreateSiteCollectionPrefixedUrl(SPSite site, string serverRelativeUrl, out string siteCollectionPrefixedUrl)
	{
		string serverRelativeUrl2 = site.ServerRelativeUrl;
		string text;
		if (serverRelativeUrl2.Equals(serverRelativeUrl, StringComparison.OrdinalIgnoreCase))
		{
			text = string.Empty;
		}
		else
		{
			if (!serverRelativeUrl.StartsWith(serverRelativeUrl2, StringComparison.OrdinalIgnoreCase))
			{
				ULS.SendTraceTag(1831958385u, ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.Medium, "Expecting Site Url ({0}) to be shorter then Web Url ({1}) for non-root Web", serverRelativeUrl2, serverRelativeUrl);
				siteCollectionPrefixedUrl = null;
				return false;
			}
			text = serverRelativeUrl.Substring(serverRelativeUrl2.Length);
			if (text[0] == '/')
			{
				text = text.Substring(1);
			}
		}
		siteCollectionPrefixedUrl = SiteAndWebCache.SiteCollectionUrlPrefix + text;
		return true;
	}
}
