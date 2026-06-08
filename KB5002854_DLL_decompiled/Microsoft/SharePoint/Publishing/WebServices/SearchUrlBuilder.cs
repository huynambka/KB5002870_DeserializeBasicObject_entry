using System;
using System.Globalization;
using System.Text;

namespace Microsoft.SharePoint.Publishing.WebServices;

internal class SearchUrlBuilder
{
	private enum UrlTokenType
	{
		Servername,
		ServerRelativeSiteUrl,
		SiteId,
		SiteCollectionRelativeWebUrl,
		WebId,
		ListId,
		ListRelativeFolderUrl,
		ItemId
	}

	private const string SecureSearchUrlToken = "sts4s://";

	private static string[] searchUrlTokens = new string[8] { "sts4://", "siteurl=", "siteid=", "weburl=", "webid=", "listid=", "folderurl=", "itemid=" };

	private SPListItem listItem;

	private bool isSecure;

	public SearchUrlBuilder(SPListItem item)
	{
		listItem = item;
		Uri uri = new Uri(item.ParentList.ParentWeb.Site.Url);
		if (string.Compare(uri.Scheme, "https", StringComparison.OrdinalIgnoreCase) == 0)
		{
			isSecure = true;
		}
	}

	public string GetSearchUrl(ref string uniqueId)
	{
		string result = string.Empty;
		if (listItem != null)
		{
			StringBuilder stringBuilder = new StringBuilder(listItem.Url.Length);
			for (int i = 0; i < searchUrlTokens.Length; i = checked(i + 1))
			{
				if (i == 0 && isSecure)
				{
					stringBuilder.Append("sts4s://");
				}
				else
				{
					stringBuilder.Append(searchUrlTokens[i]);
				}
				string stringForCurrentToken = GetStringForCurrentToken((UrlTokenType)i, ref uniqueId);
				stringBuilder.Append(stringForCurrentToken);
				if (i < checked(searchUrlTokens.Length - 1))
				{
					stringBuilder.Append("/");
				}
			}
			result = stringBuilder.ToString();
		}
		return result;
	}

	private string GetStringForCurrentToken(UrlTokenType tokenType, ref string uniqueId)
	{
		string result = string.Empty;
		switch (tokenType)
		{
		case UrlTokenType.Servername:
			result = GetHostNameWithPort(listItem);
			break;
		case UrlTokenType.ServerRelativeSiteUrl:
			result = listItem.Web.Site.ServerRelativeUrl.TrimStart('/');
			break;
		case UrlTokenType.SiteId:
			result = listItem.Web.Site.ID.ToString("B");
			break;
		case UrlTokenType.SiteCollectionRelativeWebUrl:
			result = GetSiteCollectionRelativeWebUrl(listItem.Web);
			break;
		case UrlTokenType.WebId:
			result = listItem.Web.ID.ToString("B");
			break;
		case UrlTokenType.ListId:
			result = listItem.ParentList.ID.ToString("B");
			break;
		case UrlTokenType.ListRelativeFolderUrl:
			result = GetListRelativeFolderUrl(listItem.File.ParentFolder);
			uniqueId = listItem.UniqueId.ToString("B");
			break;
		case UrlTokenType.ItemId:
			result = ((SPItem)listItem).ID.ToString(CultureInfo.InvariantCulture);
			uniqueId = listItem.UniqueId.ToString("B");
			break;
		}
		return result;
	}

	private static string GetHostNameWithPort(SPListItem item)
	{
		string empty = string.Empty;
		string url = item.Web.Site.Url;
		Uri uri = new Uri(url);
		return uri.Authority;
	}

	private static string GetSiteCollectionRelativeWebUrl(SPWeb web)
	{
		Uri uri = new Uri(CommonUtilities.ConcatUrls(web.Site.Url, "/"));
		Uri uri2 = new Uri(CommonUtilities.ConcatUrls(web.Url, "/"));
		Uri uri3 = uri.MakeRelativeUri(uri2);
		return uri3.ToString().TrimEnd('/');
	}

	private static string GetListRelativeFolderUrl(SPFolder folder)
	{
		string firstPart = CommonUtilities.ConcatUrls(folder.ParentWeb.Url, ((SPList)folder.DocumentLibrary).RootFolder.Url);
		firstPart = CommonUtilities.ConcatUrls(firstPart, "/");
		Uri uri = new Uri(firstPart);
		string firstPart2 = CommonUtilities.ConcatUrls(folder.ParentWeb.Url, folder.Url);
		firstPart2 = CommonUtilities.ConcatUrls(firstPart2, "/");
		Uri uri2 = new Uri(firstPart2);
		Uri uri3 = uri.MakeRelativeUri(uri2);
		return uri3.ToString().TrimEnd('/');
	}
}
