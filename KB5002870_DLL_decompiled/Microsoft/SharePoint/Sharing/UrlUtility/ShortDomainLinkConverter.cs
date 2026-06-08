using System;
using System.Globalization;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Sharing.UrlUtility;

internal static class ShortDomainLinkConverter
{
	internal static Uri ToSharingLink(Uri url)
	{
		if (url == null)
		{
			ULS.SendTraceTag(20789142u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "ShortDomainLinkConverter.ToSharingLink(): url is null.");
			throw new ArgumentNullException("url");
		}
		if (!url.IsAbsoluteUri)
		{
			ULS.SendTraceTag(20789143u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "ShortDomainLinkConverter.ToSharingLink(): url.IsAbsoluteUri is false.");
			throw new FormatException("url");
		}
		ShortDomainLinkType shortDomainLinkType = GetShortDomainLinkType(url);
		switch (shortDomainLinkType)
		{
		case ShortDomainLinkType.DirectLinkInShortDomainUrl:
			return ToDirectLink(url);
		case ShortDomainLinkType.DirectLinkInCompressedShortDomainUrl:
		case ShortDomainLinkType.DirectLinkInCompressedShortDomainUrl2:
			return DecompressToDirectLink(url, shortDomainLinkType);
		case ShortDomainLinkType.SharingLinkInShortDomainUrl:
			return ToGuestAccessLink(url);
		case ShortDomainLinkType.SharingLinkInCompressedShortDomainUrl:
		case ShortDomainLinkType.SharingLinkInCompressedShortDomainUrl2:
			return DecompressToGuestAccessLink(url, shortDomainLinkType);
		default:
			ULS.SendTraceTag(21803803u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "ShortDomainLinkConverter.ToSharingLink(): Unknown short domain url type.");
			throw new FormatException(url.OriginalString);
		}
	}

	private static Uri ToDirectLink(Uri url)
	{
		string text = string.Empty;
		for (int i = 3; i < url.Segments.Length; i++)
		{
			text += url.Segments[i];
		}
		UriBuilder uriBuilder = new UriBuilder(string.Format(CultureInfo.InvariantCulture, "{0}://{1}", new object[2] { url.Scheme, text }));
		uriBuilder.Query = url.Query.TrimStart('?');
		uriBuilder.Fragment = url.Fragment.TrimStart('#');
		return uriBuilder.Uri;
	}

	private static Uri DecompressToDirectLink(Uri url, ShortDomainLinkType shortDomainLinkType)
	{
		string text = url.Segments[2].Substring("z!d".Length);
		for (int i = 3; i < url.Segments.Length; i++)
		{
			text += url.Segments[i];
		}
		text = PatternCompression.Decompress(text, shortDomainLinkType);
		UriBuilder uriBuilder = new UriBuilder(string.Format(CultureInfo.InvariantCulture, "{0}://{1}", new object[2] { url.Scheme, text }));
		uriBuilder.Query = url.Query.TrimStart('?');
		uriBuilder.Fragment = url.Fragment.TrimStart('#');
		return uriBuilder.Uri;
	}

	private static Uri ToGuestAccessLink(Uri url)
	{
		string text = url.Segments[url.Segments.Length - 1];
		UriBuilder uriBuilder = new UriBuilder();
		uriBuilder.Scheme = url.Scheme;
		uriBuilder.Host = url.Segments[3].TrimEnd('/');
		string text2 = string.Empty;
		for (int i = 4; i < url.Segments.Length - 1; i++)
		{
			text2 += url.Segments[i];
		}
		uriBuilder.Path = "/" + text2 + "_layouts/15/guestaccess.aspx";
		if (string.IsNullOrEmpty(url.Query))
		{
			uriBuilder.Query = string.Format(CultureInfo.InvariantCulture, "{0}={1}", new object[2] { "share", text });
		}
		else
		{
			uriBuilder.Query = url.Query.TrimStart('?') + string.Format(CultureInfo.InvariantCulture, "&{0}={1}", new object[2] { "share", text });
		}
		uriBuilder.Fragment = url.Fragment.TrimStart('#');
		return uriBuilder.Uri;
	}

	private static Uri DecompressToGuestAccessLink(Uri url, ShortDomainLinkType shortDomainLinkType)
	{
		string text = url.Segments[url.Segments.Length - 1];
		string text2 = url.Segments[2].Substring("z!s".Length);
		for (int i = 3; i < url.Segments.Length - 1; i++)
		{
			text2 += url.Segments[i];
		}
		text2 = PatternCompression.Decompress(text2, shortDomainLinkType);
		int num = text2.IndexOf("/");
		UriBuilder uriBuilder = new UriBuilder();
		uriBuilder.Scheme = url.Scheme;
		uriBuilder.Host = ((num != -1) ? text2.Substring(0, num) : text2);
		uriBuilder.Path = ((num != -1) ? text2.Substring(num) : string.Empty);
		if (string.IsNullOrEmpty(url.Query))
		{
			uriBuilder.Query = string.Format(CultureInfo.InvariantCulture, "{0}={1}", new object[2] { "share", text });
		}
		else
		{
			uriBuilder.Query = url.Query.TrimStart('?') + string.Format(CultureInfo.InvariantCulture, "&{0}={1}", new object[2] { "share", text });
		}
		uriBuilder.Fragment = url.Fragment.TrimStart('#');
		return uriBuilder.Uri;
	}

	internal static ShortDomainLinkType GetShortDomainLinkType(Uri url)
	{
		if (url.Segments.Length < 3)
		{
			ULS.SendTraceTag(21803804u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "ShortDomainLinkConverter.GetShortDomainLinkType(): Less than 3 segments in this short domain URL.");
			throw new FormatException(url.OriginalString);
		}
		string text = url.Segments[2].TrimEnd('/');
		ShortDomainLinkType shortDomainLinkType = ShortDomainLinkType.Unknown;
		for (int i = 0; i < text.Length; i++)
		{
			switch (i)
			{
			case 0:
				if (text[i] != 'z')
				{
					return ShortDomainLinkType.Unknown;
				}
				continue;
			case 1:
				if (text[i] != '!')
				{
					return ShortDomainLinkType.Unknown;
				}
				continue;
			case 2:
				if (text[i] == 's')
				{
					shortDomainLinkType = ShortDomainLinkType.SharingLinkInShortDomainUrl;
					continue;
				}
				if (text[i] == 'd')
				{
					shortDomainLinkType = ShortDomainLinkType.DirectLinkInShortDomainUrl;
					continue;
				}
				if (text[i] == 'h')
				{
					shortDomainLinkType = ShortDomainLinkType.SharingLinkInCompressedShortDomainUrl2;
					continue;
				}
				if (text[i] == 'i')
				{
					shortDomainLinkType = ShortDomainLinkType.DirectLinkInCompressedShortDomainUrl2;
					continue;
				}
				return ShortDomainLinkType.Unknown;
			}
			if (i >= 3)
			{
				if (text[i] < '0' || text[i] > '9')
				{
					return ShortDomainLinkType.Unknown;
				}
				switch (shortDomainLinkType)
				{
				case ShortDomainLinkType.DirectLinkInShortDomainUrl:
					shortDomainLinkType = ShortDomainLinkType.DirectLinkInCompressedShortDomainUrl;
					break;
				case ShortDomainLinkType.SharingLinkInShortDomainUrl:
					shortDomainLinkType = ShortDomainLinkType.SharingLinkInCompressedShortDomainUrl;
					break;
				}
				continue;
			}
			return ShortDomainLinkType.Unknown;
		}
		return shortDomainLinkType;
	}
}
