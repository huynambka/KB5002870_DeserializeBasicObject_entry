using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Web;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Sharing.UrlUtility
{
	// Token: 0x02001E0B RID: 7691
	internal class ShortFriendlyUrlCompressionV1
	{
		// Token: 0x06012F5A RID: 77658 RVA: 0x0074B8A8 File Offset: 0x00749AA8
		static ShortFriendlyUrlCompressionV1()
		{
			foreach (KeyValuePair<string, string> keyValuePair in ShortFriendlyUrlCompressionV1.compressionDictForMySiteOnly)
			{
				ShortFriendlyUrlCompressionV1.decompressDict.Add(keyValuePair.Value, keyValuePair.Key);
			}
			foreach (KeyValuePair<string, string> keyValuePair2 in ShortFriendlyUrlCompressionV1.compressionDictForAll)
			{
				ShortFriendlyUrlCompressionV1.decompressDict.Add(keyValuePair2.Value, keyValuePair2.Key);
			}
		}

		// Token: 0x06012F5B RID: 77659 RVA: 0x0074B9D0 File Offset: 0x00749BD0
		internal static bool IsCompressedUrl(Uri url)
		{
			return ShortFriendlyUrlCompressionV1.decompressDict.ContainsKey(url.Segments[2]);
		}

		// Token: 0x06012F5C RID: 77660 RVA: 0x0074B9E4 File Offset: 0x00749BE4
		internal static bool Compress(Uri url, string hint, out Uri compressedUrl)
		{
			compressedUrl = url;
			if (url == null)
			{
				ULS.SendTraceTag(24446403U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "ShortFriendlyUrlCompressionV1.Compress(): url is null");
				return false;
			}
			string[] segments = url.Segments;
			if (segments.Length < 4)
			{
				ULS.SendTraceTag(24446404U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "ShortFriendlyUrlCompressionV1.Compress(): url.Segments.Length < 4");
				return false;
			}
			if (!url.AbsolutePath.EndsWith("/_layouts/15/guestaccess.aspx", StringComparison.OrdinalIgnoreCase))
			{
				ULS.SendTraceTag(24446405U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "ShortFriendlyUrlCompressionV1.Compress(): url is not end with guest access pattern.");
				return false;
			}
			NameValueCollection nameValueCollection = HttpUtility.ParseQueryString(url.Query);
			string text = nameValueCollection.Get("share");
			if (string.IsNullOrEmpty(text))
			{
				ULS.SendTraceTag(24446406U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "ShortFriendlyUrlCompressionV1.Compress(): url does not have share query parameter.");
				return false;
			}
			nameValueCollection.Remove("share");
			UriBuilder uriBuilder = new UriBuilder();
			uriBuilder.Scheme = url.Scheme;
			uriBuilder.Host = url.Host;
			string empty = string.Empty;
			if (ShortFriendlyUrlCompressionV1.TryCompressMySitePath(url, segments, out empty))
			{
				uriBuilder.Path = string.Concat(new string[] { "/:", hint, ":", empty, text });
			}
			else
			{
				if (!ShortFriendlyUrlCompressionV1.TryCompress(url, segments, out empty))
				{
					ULS.SendTraceTag(24446407U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "ShortFriendlyUrlCompressionV1.Compress(): Compression fail.");
					return false;
				}
				uriBuilder.Path = string.Concat(new string[] { "/:", hint, ":", empty, text });
			}
			if (nameValueCollection.Count != 0)
			{
				uriBuilder.Query = nameValueCollection.ToString();
			}
			uriBuilder.Fragment = url.Fragment.TrimStart(new char[] { '#' });
			compressedUrl = uriBuilder.Uri;
			return true;
		}

		// Token: 0x06012F5D RID: 77661 RVA: 0x0074BBAC File Offset: 0x00749DAC
		internal static bool Decompress(Uri url, out Uri decompressedUrl)
		{
			decompressedUrl = url;
			if (url == null)
			{
				ULS.SendTraceTag(24446408U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "ShortFriendlyUrlCompressionV1.Deompress(): url is null.");
				return false;
			}
			string[] segments = url.Segments;
			if (segments.Length < 4)
			{
				ULS.SendTraceTag(24446409U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "ShortFriendlyUrlCompressionV1.Deompress(): url.Segments.Length < 4.");
				return false;
			}
			NameValueCollection nameValueCollection = HttpUtility.ParseQueryString(url.Query);
			UriBuilder uriBuilder = new UriBuilder();
			uriBuilder.Scheme = url.Scheme;
			uriBuilder.Host = url.Host;
			string text = "/";
			bool flag = false;
			int i = 2;
			while (i < segments.Length)
			{
				switch (i)
				{
				case 2:
					if (!ShortFriendlyUrlCompressionV1.decompressDict.ContainsKey(segments[i]))
					{
						ULS.SendTraceTag(24446410U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "ShortFriendlyUrlCompressionV1.Deompress(): url.Segments[{0}] is not valid character for decompression.", new object[] { i });
						return false;
					}
					text += ShortFriendlyUrlCompressionV1.decompressDict[segments[i]];
					if (ShortFriendlyUrlCompressionV1.compressionDictForMySiteOnly.ContainsValue(segments[i].ToLower()))
					{
						flag = true;
					}
					break;
				case 3:
					goto IL_010D;
				default:
					goto IL_010D;
				}
				IL_021C:
				i++;
				continue;
				IL_010D:
				if (i == 3 && flag)
				{
					string[] array = url.Host.Split(new char[] { '.' }, StringSplitOptions.RemoveEmptyEntries);
					if (!array[0].EndsWith("-my", StringComparison.OrdinalIgnoreCase) || array.Length != 3)
					{
						ULS.SendTraceTag(24446411U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "ShortFriendlyUrlCompressionV1.Deompress(): Host name is invalid.");
						return false;
					}
					string text2 = text;
					text = string.Concat(new string[]
					{
						text2,
						segments[i].TrimEnd(new char[] { '/' }),
						"_",
						array[0].Substring(0, array[0].Length - "-my".Length),
						"_",
						array[2],
						"/"
					});
					goto IL_021C;
				}
				else
				{
					if (i == segments.Length - 1)
					{
						string text3 = segments[i];
						nameValueCollection.Add("share", text3);
						text += "_layouts/15/guestaccess.aspx";
						goto IL_021C;
					}
					text += segments[i];
					goto IL_021C;
				}
			}
			uriBuilder.Path = text;
			if (nameValueCollection.Count == 0)
			{
				ULS.SendTraceTag(24446412U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "ShortFriendlyUrlCompressionV1.Deompress(): nameValues count should not be 0.");
				return false;
			}
			uriBuilder.Query = nameValueCollection.ToString();
			uriBuilder.Fragment = url.Fragment.TrimStart(new char[] { '#' });
			decompressedUrl = uriBuilder.Uri;
			return true;
		}

		// Token: 0x06012F5E RID: 77662 RVA: 0x0074BE44 File Offset: 0x0074A044
		private static bool TryCompressMySitePath(Uri url, string[] segments, out string newPath)
		{
			newPath = string.Empty;
			if (segments.Length < 6)
			{
				ULS.SendTraceTag(24446413U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Verbose, "ShortFriendlyUrlCompressionV1.TryCompressMySitePath(): url.Segments.Length < 6.");
				return false;
			}
			string[] array = url.Host.Split(new char[] { Constant.HostNameDelimiter });
			if (!array[0].EndsWith("-my", StringComparison.OrdinalIgnoreCase) || array.Length != 3)
			{
				ULS.SendTraceTag(24446414U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Verbose, "ShortFriendlyUrlCompressionV1.TryCompressMySitePath(): Host name is not valid.");
				return false;
			}
			for (int i = 0; i < segments.Length - 3; i++)
			{
				switch (i)
				{
				case 0:
					if (segments[i] != "/")
					{
						ULS.SendTraceTag(24446415U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "ShortFriendlyUrlCompressionV1.TryCompressMySitePath(): First segment is not /.");
						return false;
					}
					newPath += segments[i];
					break;
				case 1:
					if (!ShortFriendlyUrlCompressionV1.compressionDictForMySiteOnly.ContainsKey(segments[i]))
					{
						ULS.SendTraceTag(24446416U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Verbose, "ShortFriendlyUrlCompressionV1.TryCompressMySitePath(): Second segment is not supported.");
						return false;
					}
					break;
				case 2:
				{
					string text = string.Concat(new string[]
					{
						"_",
						array[0].Substring(0, array[0].Length - "-my".Length),
						"_",
						array[2],
						"/"
					});
					if (!segments[i].EndsWith(text, StringComparison.OrdinalIgnoreCase))
					{
						ULS.SendTraceTag(24446417U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Verbose, "ShortFriendlyUrlCompressionV1.TryCompressMySitePath(): Third segment is not supported.");
						return false;
					}
					newPath = newPath + ShortFriendlyUrlCompressionV1.compressionDictForMySiteOnly[segments[i - 1]] + segments[i].Substring(0, segments[i].Length - text.Length) + "/";
					break;
				}
				default:
					newPath += segments[i];
					break;
				}
			}
			return true;
		}

		// Token: 0x06012F5F RID: 77663 RVA: 0x0074C010 File Offset: 0x0074A210
		private static bool TryCompress(Uri url, string[] segments, out string newPath)
		{
			newPath = string.Empty;
			if (segments.Length < 4)
			{
				return false;
			}
			for (int i = 0; i < segments.Length - 3; i++)
			{
				switch (i)
				{
				case 0:
					if (segments[i] != "/")
					{
						ULS.SendTraceTag(24446418U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "ShortFriendlyUrlCompressionV1.TryCompress(): First segment is not /.");
						return false;
					}
					newPath += segments[i];
					if (i == segments.Length - 4)
					{
						newPath += "g/";
					}
					break;
				case 1:
				{
					string text;
					if (ShortFriendlyUrlCompressionV1.compressionDictForAll.TryGetValue(segments[i], out text))
					{
						newPath += text;
					}
					else
					{
						newPath = newPath + ShortFriendlyUrlCompressionV1.compressionDictForAll[string.Empty] + segments[i];
					}
					break;
				}
				default:
					newPath += segments[i];
					break;
				}
			}
			return true;
		}

		// Token: 0x0400C6BD RID: 50877
		internal static Dictionary<string, string> compressionDictForMySiteOnly = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase) { { "personal/", "p/" } };

		// Token: 0x0400C6BE RID: 50878
		internal static Dictionary<string, string> compressionDictForAll = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
		{
			{ "teams/", "t/" },
			{ "sites/", "s/" },
			{
				string.Empty,
				"g/"
			}
		};

		// Token: 0x0400C6BF RID: 50879
		internal static Dictionary<string, string> decompressDict = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
	}
}
