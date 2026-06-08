using System;
using System.Collections.Specialized;
using System.Globalization;
using System.Web;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Sharing.UrlUtility;

internal static class SharingLinkConverter
{
	internal static Uri ToShortDomainLink(Uri url, Uri shortDomainHostUrl, string hint, bool compressed)
	{
		if (url == null)
		{
			ULS.SendTraceTag(20789134u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "SharingLinkConverter.ToShortDomainLink(): url is null.");
			throw new ArgumentNullException("url");
		}
		if (!url.IsAbsoluteUri)
		{
			ULS.SendTraceTag(20789135u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "SharingLinkConverter.ToShortDomainLink(): url.IsAbsoluteUri is false.");
			throw new FormatException("url");
		}
		if (shortDomainHostUrl == null)
		{
			ULS.SendTraceTag(20789136u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "SharingLinkConverter.ToShortDomainLink(): shortDomainHostUrl is null.");
			throw new ArgumentNullException("shortDomainHostUrl");
		}
		if (string.IsNullOrEmpty(hint))
		{
			ULS.SendTraceTag(20789137u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "SharingLinkConverter.ToShortDomainLink(): hint is null or empty.");
			throw new ArgumentNullException("hint");
		}
		if (!string.Equals(url.Scheme, shortDomainHostUrl.Scheme, StringComparison.OrdinalIgnoreCase))
		{
			ULS.SendTraceTag(20789138u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "url.Scheme and shortDomainHostUrl.Scheme cannot be different.");
			throw new NotSupportedException("url.Scheme and shortDomainHostUrl.Scheme cannot be different.");
		}
		if (shortDomainHostUrl.Segments.Length != 1 || !shortDomainHostUrl.Segments[0].Equals("/"))
		{
			ULS.SendTraceTag(20789139u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "shortDomainHostUrl should only have schema and host name.");
			throw new NotSupportedException("shortDomainHostUrl should only have schema and host name.");
		}
		if (url.Segments[url.Segments.Length - 1].Equals("guestaccess.aspx", StringComparison.OrdinalIgnoreCase) && url.Segments[url.Segments.Length - 3].Equals("_layouts/", StringComparison.OrdinalIgnoreCase))
		{
			return FromSharingLinkToShortDomainLink(url, shortDomainHostUrl, hint, compressed);
		}
		return FromDirectLinkToShortDomainLink(url, shortDomainHostUrl, hint, compressed);
	}

	internal static Uri ToShortFriendlyLinkV1(Uri url, string hint)
	{
		if (url == null)
		{
			ULS.SendTraceTag(23445586u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "SharingLinkConverter.ToShortFriendlyLinkV1(): url is null.");
			throw new ArgumentNullException("url");
		}
		if (!url.IsAbsoluteUri)
		{
			ULS.SendTraceTag(23445587u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "SharingLinkConverter.ToShortFriendlyLinkV1(): url.IsAbsoluteUri is false.");
			throw new FormatException("url");
		}
		if (string.IsNullOrEmpty(hint))
		{
			ULS.SendTraceTag(23445588u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "SharingLinkConverter.ToShortFriendlyLinkV1(): hint is null or empty.");
			throw new ArgumentNullException("hint");
		}
		if (ShortFriendlyUrlCompressionV1.Compress(url, hint, out var compressedUrl))
		{
			return compressedUrl;
		}
		UriBuilder uriBuilder = new UriBuilder(url.Scheme, url.Host, url.Port);
		uriBuilder.Path = string.Format(CultureInfo.InvariantCulture, "/:{0}:/r{1}", new object[2] { hint, url.AbsolutePath });
		uriBuilder.Query = url.Query.TrimStart('?');
		uriBuilder.Fragment = url.Fragment.TrimStart('#');
		return uriBuilder.Uri;
	}

	private static Uri FromDirectLinkToShortDomainLink(Uri url, Uri shortDomainHostUrl, string hint, bool compressed)
	{
		int num = -1;
		string empty = string.Empty;
		num = url.AbsoluteUri.IndexOf(url.Host, StringComparison.OrdinalIgnoreCase);
		empty = url.AbsoluteUri.Substring(num);
		UriBuilder uriBuilder;
		if (compressed)
		{
			string text = PatternCompression.Compress(empty);
			if (text.Length >= empty.Length)
			{
				return FromDirectLinkToShortDomainLink(url, shortDomainHostUrl, hint, compressed: false);
			}
			uriBuilder = new UriBuilder(string.Format(CultureInfo.InvariantCulture, "{0}://{1}/{2}/{3}{4}", url.Scheme, shortDomainHostUrl.Host, hint, "z!i", text));
		}
		else
		{
			uriBuilder = new UriBuilder(string.Format(CultureInfo.InvariantCulture, "{0}://{1}/{2}/{3}/{4}", url.Scheme, shortDomainHostUrl.Host, hint, "z!d", empty));
		}
		return uriBuilder.Uri;
	}

	private static Uri FromSharingLinkToShortDomainLink(Uri url, Uri shortDomainHostUrl, string hint, bool compressed)
	{
		if (!url.AbsolutePath.EndsWith("/_layouts/15/guestaccess.aspx", StringComparison.OrdinalIgnoreCase))
		{
			ULS.SendTraceTag(20789140u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, string.Format(CultureInfo.InvariantCulture, "SharingLinkConverter.FromSharingLinkToShortDomainLink(): No \"{0}\" in the end of url AbsolutePath", new object[1] { "/_layouts/15/guestaccess.aspx" }));
			throw new FormatException(url.OriginalString);
		}
		NameValueCollection nameValueCollection = HttpUtility.ParseQueryString(url.Query);
		if (nameValueCollection.Get("share") == null)
		{
			ULS.SendTraceTag(20789141u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "SharingLinkConverter.FromSharingLinkToShortDomainLink(): No share token in query parameter.");
			throw new FormatException(string.Format(CultureInfo.InvariantCulture, "No share token in query parameter."));
		}
		string text = nameValueCollection.Get("share");
		nameValueCollection.Remove("share");
		string empty = string.Empty;
		UriBuilder uriBuilder = null;
		if (compressed)
		{
			empty = url.Host;
			for (int i = 0; i < url.Segments.Length; i++)
			{
				empty += url.Segments[i];
			}
			empty = empty.Trim('/');
			string text2 = PatternCompression.Compress(empty);
			int num = (empty.Contains("/_layouts/15/guestaccess.aspx") ? (empty.Length - "/_layouts/15/guestaccess.aspx".Length) : empty.Length);
			if (text2.Length < num)
			{
				uriBuilder = new UriBuilder(string.Format(CultureInfo.InvariantCulture, "{0}://{1}/{2}/{3}{4}/{5}", url.Scheme, shortDomainHostUrl.Host, hint, "z!h", text2, text));
			}
		}
		if (uriBuilder == null)
		{
			empty = url.Host;
			for (int j = 0; j < url.Segments.Length - 3; j++)
			{
				empty += url.Segments[j];
			}
			empty = empty.Trim('/');
			uriBuilder = new UriBuilder(string.Format(CultureInfo.InvariantCulture, "{0}://{1}/{2}/{3}/{4}/{5}", url.Scheme, shortDomainHostUrl.Host, hint, "z!s", empty, text));
		}
		if (nameValueCollection.Count != 0)
		{
			uriBuilder.Query = nameValueCollection.ToString();
		}
		uriBuilder.Fragment = url.Fragment.TrimStart('#');
		return uriBuilder.Uri;
	}
}
