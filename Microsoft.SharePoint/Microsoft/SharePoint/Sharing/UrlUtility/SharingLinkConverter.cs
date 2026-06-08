using System;
using System.Collections.Specialized;
using System.Globalization;
using System.Web;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Sharing.UrlUtility
{
	// Token: 0x02001E05 RID: 7685
	internal static class SharingLinkConverter
	{
		// Token: 0x06012F3D RID: 77629 RVA: 0x00749920 File Offset: 0x00747B20
		internal static Uri ToShortDomainLink(Uri url, Uri shortDomainHostUrl, string hint, bool compressed)
		{
			if (url == null)
			{
				ULS.SendTraceTag(20789134U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "SharingLinkConverter.ToShortDomainLink(): url is null.");
				throw new ArgumentNullException("url");
			}
			if (!url.IsAbsoluteUri)
			{
				ULS.SendTraceTag(20789135U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "SharingLinkConverter.ToShortDomainLink(): url.IsAbsoluteUri is false.");
				throw new FormatException("url");
			}
			if (shortDomainHostUrl == null)
			{
				ULS.SendTraceTag(20789136U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "SharingLinkConverter.ToShortDomainLink(): shortDomainHostUrl is null.");
				throw new ArgumentNullException("shortDomainHostUrl");
			}
			if (string.IsNullOrEmpty(hint))
			{
				ULS.SendTraceTag(20789137U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "SharingLinkConverter.ToShortDomainLink(): hint is null or empty.");
				throw new ArgumentNullException("hint");
			}
			if (!string.Equals(url.Scheme, shortDomainHostUrl.Scheme, StringComparison.OrdinalIgnoreCase))
			{
				ULS.SendTraceTag(20789138U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "url.Scheme and shortDomainHostUrl.Scheme cannot be different.");
				throw new NotSupportedException("url.Scheme and shortDomainHostUrl.Scheme cannot be different.");
			}
			if (shortDomainHostUrl.Segments.Length != 1 || !shortDomainHostUrl.Segments[0].Equals("/"))
			{
				ULS.SendTraceTag(20789139U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "shortDomainHostUrl should only have schema and host name.");
				throw new NotSupportedException("shortDomainHostUrl should only have schema and host name.");
			}
			if (url.Segments[url.Segments.Length - 1].Equals("guestaccess.aspx", StringComparison.OrdinalIgnoreCase) && url.Segments[url.Segments.Length - 3].Equals("_layouts/", StringComparison.OrdinalIgnoreCase))
			{
				return SharingLinkConverter.FromSharingLinkToShortDomainLink(url, shortDomainHostUrl, hint, compressed);
			}
			return SharingLinkConverter.FromDirectLinkToShortDomainLink(url, shortDomainHostUrl, hint, compressed);
		}

		// Token: 0x06012F3E RID: 77630 RVA: 0x00749A98 File Offset: 0x00747C98
		internal static Uri ToShortFriendlyLinkV1(Uri url, string hint)
		{
			if (url == null)
			{
				ULS.SendTraceTag(23445586U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "SharingLinkConverter.ToShortFriendlyLinkV1(): url is null.");
				throw new ArgumentNullException("url");
			}
			if (!url.IsAbsoluteUri)
			{
				ULS.SendTraceTag(23445587U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "SharingLinkConverter.ToShortFriendlyLinkV1(): url.IsAbsoluteUri is false.");
				throw new FormatException("url");
			}
			if (string.IsNullOrEmpty(hint))
			{
				ULS.SendTraceTag(23445588U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "SharingLinkConverter.ToShortFriendlyLinkV1(): hint is null or empty.");
				throw new ArgumentNullException("hint");
			}
			Uri uri;
			if (ShortFriendlyUrlCompressionV1.Compress(url, hint, out uri))
			{
				return uri;
			}
			return new UriBuilder(url.Scheme, url.Host, url.Port)
			{
				Path = string.Format(CultureInfo.InvariantCulture, "/:{0}:/r{1}", new object[] { hint, url.AbsolutePath }),
				Query = url.Query.TrimStart(new char[] { '?' }),
				Fragment = url.Fragment.TrimStart(new char[] { '#' })
			}.Uri;
		}

		// Token: 0x06012F3F RID: 77631 RVA: 0x00749BB8 File Offset: 0x00747DB8
		private static Uri FromDirectLinkToShortDomainLink(Uri url, Uri shortDomainHostUrl, string hint, bool compressed)
		{
			string text = string.Empty;
			int num = url.AbsoluteUri.IndexOf(url.Host, StringComparison.OrdinalIgnoreCase);
			text = url.AbsoluteUri.Substring(num);
			UriBuilder uriBuilder;
			if (compressed)
			{
				string text2 = PatternCompression.Compress(text);
				if (text2.Length >= text.Length)
				{
					return SharingLinkConverter.FromDirectLinkToShortDomainLink(url, shortDomainHostUrl, hint, false);
				}
				uriBuilder = new UriBuilder(string.Format(CultureInfo.InvariantCulture, "{0}://{1}/{2}/{3}{4}", new object[] { url.Scheme, shortDomainHostUrl.Host, hint, "z!i", text2 }));
			}
			else
			{
				uriBuilder = new UriBuilder(string.Format(CultureInfo.InvariantCulture, "{0}://{1}/{2}/{3}/{4}", new object[] { url.Scheme, shortDomainHostUrl.Host, hint, "z!d", text }));
			}
			return uriBuilder.Uri;
		}

		// Token: 0x06012F40 RID: 77632 RVA: 0x00749CA4 File Offset: 0x00747EA4
		private static Uri FromSharingLinkToShortDomainLink(Uri url, Uri shortDomainHostUrl, string hint, bool compressed)
		{
			if (!url.AbsolutePath.EndsWith("/_layouts/15/guestaccess.aspx", StringComparison.OrdinalIgnoreCase))
			{
				ULS.SendTraceTag(20789140U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, string.Format(CultureInfo.InvariantCulture, "SharingLinkConverter.FromSharingLinkToShortDomainLink(): No \"{0}\" in the end of url AbsolutePath", new object[] { "/_layouts/15/guestaccess.aspx" }));
				throw new FormatException(url.OriginalString);
			}
			NameValueCollection nameValueCollection = HttpUtility.ParseQueryString(url.Query);
			if (nameValueCollection.Get("share") == null)
			{
				ULS.SendTraceTag(20789141U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "SharingLinkConverter.FromSharingLinkToShortDomainLink(): No share token in query parameter.");
				throw new FormatException(string.Format(CultureInfo.InvariantCulture, "No share token in query parameter.", new object[0]));
			}
			string text = nameValueCollection.Get("share");
			nameValueCollection.Remove("share");
			string text2 = string.Empty;
			UriBuilder uriBuilder = null;
			if (compressed)
			{
				text2 = url.Host;
				for (int i = 0; i < url.Segments.Length; i++)
				{
					text2 += url.Segments[i];
				}
				text2 = text2.Trim(new char[] { '/' });
				string text3 = PatternCompression.Compress(text2);
				int num = (text2.Contains("/_layouts/15/guestaccess.aspx") ? (text2.Length - "/_layouts/15/guestaccess.aspx".Length) : text2.Length);
				if (text3.Length < num)
				{
					uriBuilder = new UriBuilder(string.Format(CultureInfo.InvariantCulture, "{0}://{1}/{2}/{3}{4}/{5}", new object[] { url.Scheme, shortDomainHostUrl.Host, hint, "z!h", text3, text }));
				}
			}
			if (uriBuilder == null)
			{
				text2 = url.Host;
				for (int j = 0; j < url.Segments.Length - 3; j++)
				{
					text2 += url.Segments[j];
				}
				text2 = text2.Trim(new char[] { '/' });
				uriBuilder = new UriBuilder(string.Format(CultureInfo.InvariantCulture, "{0}://{1}/{2}/{3}/{4}/{5}", new object[] { url.Scheme, shortDomainHostUrl.Host, hint, "z!s", text2, text }));
			}
			if (nameValueCollection.Count != 0)
			{
				uriBuilder.Query = nameValueCollection.ToString();
			}
			uriBuilder.Fragment = url.Fragment.TrimStart(new char[] { '#' });
			return uriBuilder.Uri;
		}
	}
}
