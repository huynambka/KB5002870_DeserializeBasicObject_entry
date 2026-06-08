using System;
using System.Globalization;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Sharing.UrlUtility
{
	// Token: 0x02001E07 RID: 7687
	internal static class ShortDomainLinkConverter
	{
		// Token: 0x06012F42 RID: 77634 RVA: 0x0074A084 File Offset: 0x00748284
		internal static Uri ToSharingLink(Uri url)
		{
			if (url == null)
			{
				ULS.SendTraceTag(20789142U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "ShortDomainLinkConverter.ToSharingLink(): url is null.");
				throw new ArgumentNullException("url");
			}
			if (!url.IsAbsoluteUri)
			{
				ULS.SendTraceTag(20789143U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "ShortDomainLinkConverter.ToSharingLink(): url.IsAbsoluteUri is false.");
				throw new FormatException("url");
			}
			ShortDomainLinkType shortDomainLinkType = ShortDomainLinkConverter.GetShortDomainLinkType(url);
			switch (shortDomainLinkType)
			{
			case ShortDomainLinkType.DirectLinkInShortDomainUrl:
				return ShortDomainLinkConverter.ToDirectLink(url);
			case ShortDomainLinkType.SharingLinkInShortDomainUrl:
				return ShortDomainLinkConverter.ToGuestAccessLink(url);
			case ShortDomainLinkType.DirectLinkInCompressedShortDomainUrl:
			case ShortDomainLinkType.DirectLinkInCompressedShortDomainUrl2:
				return ShortDomainLinkConverter.DecompressToDirectLink(url, shortDomainLinkType);
			case ShortDomainLinkType.SharingLinkInCompressedShortDomainUrl:
			case ShortDomainLinkType.SharingLinkInCompressedShortDomainUrl2:
				return ShortDomainLinkConverter.DecompressToGuestAccessLink(url, shortDomainLinkType);
			default:
				ULS.SendTraceTag(21803803U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "ShortDomainLinkConverter.ToSharingLink(): Unknown short domain url type.");
				throw new FormatException(url.OriginalString);
			}
		}

		// Token: 0x06012F43 RID: 77635 RVA: 0x0074A150 File Offset: 0x00748350
		private static Uri ToDirectLink(Uri url)
		{
			string text = string.Empty;
			for (int i = 3; i < url.Segments.Length; i++)
			{
				text += url.Segments[i];
			}
			return new UriBuilder(string.Format(CultureInfo.InvariantCulture, "{0}://{1}", new object[] { url.Scheme, text }))
			{
				Query = url.Query.TrimStart(new char[] { '?' }),
				Fragment = url.Fragment.TrimStart(new char[] { '#' })
			}.Uri;
		}

		// Token: 0x06012F44 RID: 77636 RVA: 0x0074A1F8 File Offset: 0x007483F8
		private static Uri DecompressToDirectLink(Uri url, ShortDomainLinkType shortDomainLinkType)
		{
			string text = url.Segments[2].Substring("z!d".Length);
			for (int i = 3; i < url.Segments.Length; i++)
			{
				text += url.Segments[i];
			}
			text = PatternCompression.Decompress(text, shortDomainLinkType);
			return new UriBuilder(string.Format(CultureInfo.InvariantCulture, "{0}://{1}", new object[] { url.Scheme, text }))
			{
				Query = url.Query.TrimStart(new char[] { '?' }),
				Fragment = url.Fragment.TrimStart(new char[] { '#' })
			}.Uri;
		}

		// Token: 0x06012F45 RID: 77637 RVA: 0x0074A2BC File Offset: 0x007484BC
		private static Uri ToGuestAccessLink(Uri url)
		{
			string text = url.Segments[url.Segments.Length - 1];
			UriBuilder uriBuilder = new UriBuilder();
			uriBuilder.Scheme = url.Scheme;
			uriBuilder.Host = url.Segments[3].TrimEnd(new char[] { '/' });
			string text2 = string.Empty;
			for (int i = 4; i < url.Segments.Length - 1; i++)
			{
				text2 += url.Segments[i];
			}
			uriBuilder.Path = "/" + text2 + "_layouts/15/guestaccess.aspx";
			if (string.IsNullOrEmpty(url.Query))
			{
				uriBuilder.Query = string.Format(CultureInfo.InvariantCulture, "{0}={1}", new object[] { "share", text });
			}
			else
			{
				uriBuilder.Query = url.Query.TrimStart(new char[] { '?' }) + string.Format(CultureInfo.InvariantCulture, "&{0}={1}", new object[] { "share", text });
			}
			uriBuilder.Fragment = url.Fragment.TrimStart(new char[] { '#' });
			return uriBuilder.Uri;
		}

		// Token: 0x06012F46 RID: 77638 RVA: 0x0074A400 File Offset: 0x00748600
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
				uriBuilder.Query = string.Format(CultureInfo.InvariantCulture, "{0}={1}", new object[] { "share", text });
			}
			else
			{
				uriBuilder.Query = url.Query.TrimStart(new char[] { '?' }) + string.Format(CultureInfo.InvariantCulture, "&{0}={1}", new object[] { "share", text });
			}
			uriBuilder.Fragment = url.Fragment.TrimStart(new char[] { '#' });
			return uriBuilder.Uri;
		}

		// Token: 0x06012F47 RID: 77639 RVA: 0x0074A568 File Offset: 0x00748768
		internal static ShortDomainLinkType GetShortDomainLinkType(Uri url)
		{
			if (url.Segments.Length < 3)
			{
				ULS.SendTraceTag(21803804U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "ShortDomainLinkConverter.GetShortDomainLinkType(): Less than 3 segments in this short domain URL.");
				throw new FormatException(url.OriginalString);
			}
			string text = url.Segments[2].TrimEnd(new char[] { '/' });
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
					break;
				case 1:
					if (text[i] != '!')
					{
						return ShortDomainLinkType.Unknown;
					}
					break;
				case 2:
					if (text[i] == 's')
					{
						shortDomainLinkType = ShortDomainLinkType.SharingLinkInShortDomainUrl;
					}
					else if (text[i] == 'd')
					{
						shortDomainLinkType = ShortDomainLinkType.DirectLinkInShortDomainUrl;
					}
					else if (text[i] == 'h')
					{
						shortDomainLinkType = ShortDomainLinkType.SharingLinkInCompressedShortDomainUrl2;
					}
					else
					{
						if (text[i] != 'i')
						{
							return ShortDomainLinkType.Unknown;
						}
						shortDomainLinkType = ShortDomainLinkType.DirectLinkInCompressedShortDomainUrl2;
					}
					break;
				default:
					if (i < 3)
					{
						return ShortDomainLinkType.Unknown;
					}
					if (text[i] < '0' || text[i] > '9')
					{
						return ShortDomainLinkType.Unknown;
					}
					if (shortDomainLinkType == ShortDomainLinkType.DirectLinkInShortDomainUrl)
					{
						shortDomainLinkType = ShortDomainLinkType.DirectLinkInCompressedShortDomainUrl;
					}
					else if (shortDomainLinkType == ShortDomainLinkType.SharingLinkInShortDomainUrl)
					{
						shortDomainLinkType = ShortDomainLinkType.SharingLinkInCompressedShortDomainUrl;
					}
					break;
				}
			}
			return shortDomainLinkType;
		}
	}
}
