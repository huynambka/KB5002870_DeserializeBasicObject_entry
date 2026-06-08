using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Web;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Sharing.UrlUtility;

internal class ShortFriendlyUrlCompressionV1
{
	internal static Dictionary<string, string> compressionDictForMySiteOnly;

	internal static Dictionary<string, string> compressionDictForAll;

	internal static Dictionary<string, string> decompressDict;

	static ShortFriendlyUrlCompressionV1()
	{
		compressionDictForMySiteOnly = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase) { { "personal/", "p/" } };
		compressionDictForAll = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
		{
			{ "teams/", "t/" },
			{ "sites/", "s/" },
			{
				string.Empty,
				"g/"
			}
		};
		decompressDict = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
		foreach (KeyValuePair<string, string> item in compressionDictForMySiteOnly)
		{
			decompressDict.Add(item.Value, item.Key);
		}
		foreach (KeyValuePair<string, string> item2 in compressionDictForAll)
		{
			decompressDict.Add(item2.Value, item2.Key);
		}
	}

	internal static bool IsCompressedUrl(Uri url)
	{
		return decompressDict.ContainsKey(url.Segments[2]);
	}

	internal static bool Compress(Uri url, string hint, out Uri compressedUrl)
	{
		compressedUrl = url;
		if (url == null)
		{
			ULS.SendTraceTag(24446403u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "ShortFriendlyUrlCompressionV1.Compress(): url is null");
			return false;
		}
		string[] segments = url.Segments;
		if (segments.Length < 4)
		{
			ULS.SendTraceTag(24446404u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "ShortFriendlyUrlCompressionV1.Compress(): url.Segments.Length < 4");
			return false;
		}
		if (!url.AbsolutePath.EndsWith("/_layouts/15/guestaccess.aspx", StringComparison.OrdinalIgnoreCase))
		{
			ULS.SendTraceTag(24446405u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "ShortFriendlyUrlCompressionV1.Compress(): url is not end with guest access pattern.");
			return false;
		}
		NameValueCollection nameValueCollection = HttpUtility.ParseQueryString(url.Query);
		string text = nameValueCollection.Get("share");
		if (string.IsNullOrEmpty(text))
		{
			ULS.SendTraceTag(24446406u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "ShortFriendlyUrlCompressionV1.Compress(): url does not have share query parameter.");
			return false;
		}
		nameValueCollection.Remove("share");
		UriBuilder uriBuilder = new UriBuilder();
		uriBuilder.Scheme = url.Scheme;
		uriBuilder.Host = url.Host;
		string newPath = string.Empty;
		if (TryCompressMySitePath(url, segments, out newPath))
		{
			uriBuilder.Path = "/:" + hint + ":" + newPath + text;
		}
		else
		{
			if (!TryCompress(url, segments, out newPath))
			{
				ULS.SendTraceTag(24446407u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "ShortFriendlyUrlCompressionV1.Compress(): Compression fail.");
				return false;
			}
			uriBuilder.Path = "/:" + hint + ":" + newPath + text;
		}
		if (nameValueCollection.Count != 0)
		{
			uriBuilder.Query = nameValueCollection.ToString();
		}
		uriBuilder.Fragment = url.Fragment.TrimStart('#');
		compressedUrl = uriBuilder.Uri;
		return true;
	}

	internal static bool Decompress(Uri url, out Uri decompressedUrl)
	{
		decompressedUrl = url;
		if (url == null)
		{
			ULS.SendTraceTag(24446408u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "ShortFriendlyUrlCompressionV1.Deompress(): url is null.");
			return false;
		}
		string[] segments = url.Segments;
		if (segments.Length < 4)
		{
			ULS.SendTraceTag(24446409u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "ShortFriendlyUrlCompressionV1.Deompress(): url.Segments.Length < 4.");
			return false;
		}
		NameValueCollection nameValueCollection = HttpUtility.ParseQueryString(url.Query);
		UriBuilder uriBuilder = new UriBuilder();
		uriBuilder.Scheme = url.Scheme;
		uriBuilder.Host = url.Host;
		string text = "/";
		bool flag = false;
		for (int i = 2; i < segments.Length; i++)
		{
			switch (i)
			{
			case 2:
				if (decompressDict.ContainsKey(segments[i]))
				{
					text += decompressDict[segments[i]];
					if (compressionDictForMySiteOnly.ContainsValue(segments[i].ToLower()))
					{
						flag = true;
					}
					continue;
				}
				ULS.SendTraceTag(24446410u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "ShortFriendlyUrlCompressionV1.Deompress(): url.Segments[{0}] is not valid character for decompression.", i);
				return false;
			case 3:
				if (flag)
				{
					string[] array = url.Host.Split(new char[1] { '.' }, StringSplitOptions.RemoveEmptyEntries);
					if (!array[0].EndsWith("-my", StringComparison.OrdinalIgnoreCase) || array.Length != 3)
					{
						ULS.SendTraceTag(24446411u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "ShortFriendlyUrlCompressionV1.Deompress(): Host name is invalid.");
						return false;
					}
					string text2 = text;
					text = text2 + segments[i].TrimEnd('/') + "_" + array[0].Substring(0, array[0].Length - "-my".Length) + "_" + array[2] + "/";
					continue;
				}
				break;
			}
			if (i == segments.Length - 1)
			{
				string value = segments[i];
				nameValueCollection.Add("share", value);
				text += "_layouts/15/guestaccess.aspx";
			}
			else
			{
				text += segments[i];
			}
		}
		uriBuilder.Path = text;
		if (nameValueCollection.Count == 0)
		{
			ULS.SendTraceTag(24446412u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "ShortFriendlyUrlCompressionV1.Deompress(): nameValues count should not be 0.");
			return false;
		}
		uriBuilder.Query = nameValueCollection.ToString();
		uriBuilder.Fragment = url.Fragment.TrimStart('#');
		decompressedUrl = uriBuilder.Uri;
		return true;
	}

	private static bool TryCompressMySitePath(Uri url, string[] segments, out string newPath)
	{
		newPath = string.Empty;
		if (segments.Length < 6)
		{
			ULS.SendTraceTag(24446413u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Verbose, "ShortFriendlyUrlCompressionV1.TryCompressMySitePath(): url.Segments.Length < 6.");
			return false;
		}
		string[] array = url.Host.Split(Constant.HostNameDelimiter);
		if (!array[0].EndsWith("-my", StringComparison.OrdinalIgnoreCase) || array.Length != 3)
		{
			ULS.SendTraceTag(24446414u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Verbose, "ShortFriendlyUrlCompressionV1.TryCompressMySitePath(): Host name is not valid.");
			return false;
		}
		for (int i = 0; i < segments.Length - 3; i++)
		{
			switch (i)
			{
			case 0:
				if (segments[i] != "/")
				{
					ULS.SendTraceTag(24446415u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "ShortFriendlyUrlCompressionV1.TryCompressMySitePath(): First segment is not /.");
					return false;
				}
				newPath += segments[i];
				break;
			case 1:
				if (!compressionDictForMySiteOnly.ContainsKey(segments[i]))
				{
					ULS.SendTraceTag(24446416u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Verbose, "ShortFriendlyUrlCompressionV1.TryCompressMySitePath(): Second segment is not supported.");
					return false;
				}
				break;
			case 2:
			{
				string text = "_" + array[0].Substring(0, array[0].Length - "-my".Length) + "_" + array[2] + "/";
				if (!segments[i].EndsWith(text, StringComparison.OrdinalIgnoreCase))
				{
					ULS.SendTraceTag(24446417u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Verbose, "ShortFriendlyUrlCompressionV1.TryCompressMySitePath(): Third segment is not supported.");
					return false;
				}
				newPath = newPath + compressionDictForMySiteOnly[segments[i - 1]] + segments[i].Substring(0, segments[i].Length - text.Length) + "/";
				break;
			}
			default:
				newPath += segments[i];
				break;
			}
		}
		return true;
	}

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
					ULS.SendTraceTag(24446418u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "ShortFriendlyUrlCompressionV1.TryCompress(): First segment is not /.");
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
				if (compressionDictForAll.TryGetValue(segments[i], out var value))
				{
					newPath += value;
				}
				else
				{
					newPath = newPath + compressionDictForAll[string.Empty] + segments[i];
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
}
