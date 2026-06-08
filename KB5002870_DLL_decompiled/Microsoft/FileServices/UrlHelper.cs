using System;
using System.Collections.Specialized;
using System.Globalization;
using System.Text;
using System.Web;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.FileServices;

internal static class UrlHelper
{
	private static readonly Guid ForceLargeUrlsToDeltaTokenKillSwitch = Guid.Parse("e8ec4128-c61f-4099-9f82-19d1b2e1334e");

	internal static string EnsureUrlNotBase64(string base64EncodedUrl)
	{
		if (base64EncodedUrl == null || !base64EncodedUrl.StartsWith("u!", StringComparison.OrdinalIgnoreCase))
		{
			return base64EncodedUrl;
		}
		base64EncodedUrl = base64EncodedUrl.Substring("u!".Length);
		byte[] bytes = SPHttpUtility.FromBase64UrlEncodeString(base64EncodedUrl);
		return Encoding.ASCII.GetString(bytes);
	}

	internal static string GenerateFileItemUrl(string hostUrl, Drive drive, string fileId)
	{
		return FileServiceHelper.GenerateFileItemUrl(hostUrl, drive.UrlPath.OriginalString, fileId, false);
	}

	internal static string GenerateChildrenNextLink(Drive drive, string skipToken, string parentItemId, bool isFilterOnFolderRequest)
	{
		StringBuilder stringBuilder = new StringBuilder();
		if (RESTfulOperationContext.Current.RequestProcessor is IRestRequestProcessor { QueryStrings: var queryStrings })
		{
			NameValueCollection nameValueCollection = new NameValueCollection();
			foreach (string key in queryStrings.Keys)
			{
				string[] array = queryStrings[key].Split(',');
				foreach (string text in array)
				{
					if (text.StartsWith("children/", StringComparison.OrdinalIgnoreCase))
					{
						nameValueCollection.Add(key, text.Substring("children/".Length));
					}
				}
			}
			if (isFilterOnFolderRequest)
			{
				nameValueCollection["$filter"] = "folder ne null";
			}
			nameValueCollection["$skiptoken"] = skipToken;
			foreach (string key2 in nameValueCollection.Keys)
			{
				if (stringBuilder.Length > 0)
				{
					stringBuilder.Append("&");
				}
				stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "{0}={1}", new object[2]
				{
					HttpUtility.UrlEncode(key2),
					HttpUtility.UrlEncode(nameValueCollection[key2])
				});
			}
		}
		return SPUrlUtility.CombineUrl(new string[5]
		{
			drive.Web.Url,
			"/_api/v2.0/",
			drive.UrlPath.OriginalString,
			"items('" + parentItemId + "')",
			"children?" + stringBuilder.ToString()
		});
	}

	internal static string GenerateDeltaUrl(string hostUrl, Drive drive, string token, bool hasDeltaToken)
	{
		string text = ((token == null) ? SPUrlUtility.CombineUrl(new string[5]
		{
			hostUrl,
			"/_api/v2.0/",
			drive.UrlPath.OriginalString,
			"root",
			"/view.delta"
		}) : SPUrlUtility.CombineUrl(new string[5]
		{
			hostUrl,
			"/_api/v2.0/",
			drive.UrlPath.OriginalString,
			"root",
			hasDeltaToken ? ("/view.delta?deltatoken=" + token) : ("/view.delta(token='" + token + "')")
		}));
		if (text.Length > 401 && !hasDeltaToken && !FeatureHelper.Instance.IsKilled(ForceLargeUrlsToDeltaTokenKillSwitch, "20180207", "ForceLargeUrlsToDeltaTokenKillSwitch"))
		{
			text = GenerateDeltaUrl(hostUrl, drive, token, hasDeltaToken: true);
		}
		return text;
	}

	internal static string GenerateRemoteItemSetUrl(string hostUrl, Drive drive, int skipToken, int top, bool doesRequestHaveTop, string api)
	{
		skipToken += top;
		if (!doesRequestHaveTop || top == 0)
		{
			return SPUrlUtility.CombineUrl(new string[4]
			{
				hostUrl,
				"/_api/v2.0/",
				drive.UrlPath.OriginalString,
				api + "?$skiptoken=" + skipToken
			});
		}
		return SPUrlUtility.CombineUrl(new string[4]
		{
			hostUrl,
			"/_api/v2.0/",
			drive.UrlPath.OriginalString,
			api + "?$skiptoken=" + skipToken + "&$top=" + top
		});
	}

	internal static string GenerateThumbnailUrl(FileSystemItem item, string size)
	{
		return SPUrlUtility.CombineUrl(new string[7]
		{
			item.List.ParentWeb.Url,
			"/_api/v2.0/",
			item.UrlPath.ToString(),
			"thumbnails",
			"0",
			size,
			"thumbnailContent"
		});
	}

	internal static Uri GenerateCopyUrl(FileSystemItem item)
	{
		string absoluteUri = item.Item.Web.Path.ToUri().AbsoluteUri;
		UriBuilder uriBuilder = new UriBuilder(SPUrlUtility.CombineUrl(new string[3]
		{
			absoluteUri,
			"/_api/v2.0/",
			item.UrlPath.OriginalString
		}));
		NameValueCollection nameValueCollection = HttpUtility.ParseQueryString(uriBuilder.Query);
		nameValueCollection.Add("force303", "1");
		uriBuilder.Port = -1;
		uriBuilder.Query = nameValueCollection.ToString();
		return uriBuilder.Uri;
	}

	internal static Uri GenerateOperationsUrl(Drive sourceDrive, string jobId, string jobContext)
	{
		UriBuilder uriBuilder = new UriBuilder(SPHttpUtility.UrlPathEncode(SPUrlUtility.CombineUrl(new string[5]
		{
			sourceDrive.WebWrapper.Url,
			"_api/v2.1",
			sourceDrive.UrlPath.OriginalString,
			"operations",
			jobId
		}), false));
		uriBuilder.Port = -1;
		UriBuilder uriBuilder2 = uriBuilder;
		NameValueCollection nameValueCollection = HttpUtility.ParseQueryString(string.Empty);
		nameValueCollection.Add("c", jobContext);
		nameValueCollection.Add("v", "2.0");
		uriBuilder2.Query = nameValueCollection.ToString();
		return uriBuilder2.Uri;
	}

	internal static string GenerateUploadUrl(string hostUrl, Drive drive, Guid parentId, Guid guid, string name, bool overwrite, bool rename, bool deferCommit)
	{
		if (parentId == drive.List.RootFolderUniqueId)
		{
			parentId = FileServiceConstants.FileItemRootIdGuid;
		}
		if (!FeatureHelper.Instance.IsKilled(FileServiceConstants.AllowDeferredCommitKillSwitch, "04/04/2018", "AllowDeferredCommitKillSwitch"))
		{
			int num = (deferCommit ? 1 : 0);
			return SPUrlUtility.CombineUrl(new string[6]
			{
				hostUrl,
				"/_api/v2.0/",
				drive.UrlPath.OriginalString,
				"items",
				FileServiceHelper.EncodeId(drive.Site.ID, drive.Web.ID, parentId),
				string.Concat("uploadSession?guid='", guid, "'&path='", Uri.EscapeDataString(name), "'&overwrite=", overwrite, "&rename=", rename, "&dc=", num)
			});
		}
		return SPUrlUtility.CombineUrl(new string[6]
		{
			hostUrl,
			"/_api/v2.0/",
			drive.UrlPath.OriginalString,
			"items",
			FileServiceHelper.EncodeId(drive.Site.ID, drive.Web.ID, parentId),
			string.Concat("uploadSession?guid='", guid, "'&path='", Uri.EscapeDataString(name), "'&overwrite=", overwrite, "&rename=", rename)
		});
	}

	internal static string GenerateItemStreamUrl(string hostUrl, Drive drive, string fileId, string versionLabel, string streamName = null)
	{
		if (string.IsNullOrWhiteSpace(streamName))
		{
			return SPUrlUtility.CombineUrl(new string[8]
			{
				hostUrl,
				"/_api/v2.0/",
				drive.UrlPath.OriginalString,
				"items",
				fileId,
				"versions",
				versionLabel,
				"streams"
			});
		}
		return SPUrlUtility.CombineUrl(new string[10]
		{
			hostUrl,
			"/_api/v2.0/",
			drive.UrlPath.OriginalString,
			"items",
			fileId,
			"versions",
			versionLabel,
			"streams",
			streamName,
			"streamContent"
		});
	}

	internal static string GenerateItemVersionUrl(string hostUrl, Drive drive, string fileId, string versionLabel)
	{
		return SPUrlUtility.CombineUrl(new string[8]
		{
			hostUrl,
			"/_api/v2.0/",
			drive.UrlPath.OriginalString,
			"items",
			fileId,
			"versions",
			versionLabel,
			"streamContent"
		});
	}
}
