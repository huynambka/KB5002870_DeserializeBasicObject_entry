using System;
using System.Text;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Sharing.UrlUtility
{
	// Token: 0x02001E06 RID: 7686
	internal static class ShortFriendlyLinkV1Converter
	{
		// Token: 0x06012F41 RID: 77633 RVA: 0x00749F14 File Offset: 0x00748114
		internal static Uri ToSharingLink(Uri url)
		{
			if (url == null)
			{
				ULS.SendTraceTag(23445589U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "ShortFriendlyLinkV1Converter.ToSharingLink(): url is null.");
				throw new ArgumentNullException("url");
			}
			if (!url.IsAbsoluteUri)
			{
				ULS.SendTraceTag(23445590U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "ShortFriendlyLinkV1Converter.ToSharingLink(): url.IsAbsoluteUri is false.");
				throw new FormatException("url");
			}
			string[] segments = url.Segments;
			if (segments.Length < 4 || !segments[1].StartsWith(":") || (!segments[2].StartsWith("r", StringComparison.OrdinalIgnoreCase) && !ShortFriendlyUrlCompressionV1.IsCompressedUrl(url)))
			{
				ULS.SendTraceTag(23445591U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "ShortFriendlyLinkV1Converter.ToSharingLink(): url is not valid short url v1.");
				throw new FormatException("url");
			}
			Uri uri;
			if (ShortFriendlyUrlCompressionV1.Decompress(url, out uri))
			{
				return uri;
			}
			UriBuilder uriBuilder = new UriBuilder();
			uriBuilder.Scheme = url.Scheme;
			uriBuilder.Host = url.Host;
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(url.Segments[0]);
			for (int i = 3; i < url.Segments.Length; i++)
			{
				stringBuilder.Append(url.Segments[i]);
			}
			uriBuilder.Path = stringBuilder.ToString();
			uriBuilder.Query = url.Query.TrimStart(new char[] { '?' });
			uriBuilder.Fragment = url.Fragment.TrimStart(new char[] { '#' });
			return uriBuilder.Uri;
		}
	}
}
