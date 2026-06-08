using System;
using System.Text;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Sharing.UrlUtility;

internal static class ShortFriendlyLinkV1Converter
{
	internal static Uri ToSharingLink(Uri url)
	{
		if (url == null)
		{
			ULS.SendTraceTag(23445589u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "ShortFriendlyLinkV1Converter.ToSharingLink(): url is null.");
			throw new ArgumentNullException("url");
		}
		if (!url.IsAbsoluteUri)
		{
			ULS.SendTraceTag(23445590u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "ShortFriendlyLinkV1Converter.ToSharingLink(): url.IsAbsoluteUri is false.");
			throw new FormatException("url");
		}
		string[] segments = url.Segments;
		if (segments.Length < 4 || !segments[1].StartsWith(":") || (!segments[2].StartsWith("r", StringComparison.OrdinalIgnoreCase) && !ShortFriendlyUrlCompressionV1.IsCompressedUrl(url)))
		{
			ULS.SendTraceTag(23445591u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "ShortFriendlyLinkV1Converter.ToSharingLink(): url is not valid short url v1.");
			throw new FormatException("url");
		}
		if (ShortFriendlyUrlCompressionV1.Decompress(url, out var decompressedUrl))
		{
			return decompressedUrl;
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
		uriBuilder.Query = url.Query.TrimStart('?');
		uriBuilder.Fragment = url.Fragment.TrimStart('#');
		return uriBuilder.Uri;
	}
}
