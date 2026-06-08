using System;
using System.Globalization;
using System.Web;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Publishing.Internal.WebControls;

internal class SmtUrlGenerator
{
	private const string SingleQuote = "'";

	private const string EncodedLiteral = "%27";

	internal static string UploadPageRelativeUrl => CommonUtilities.PrependContextLayoutsFolderWithoutStartSlash("upload.aspx");

	private SmtUrlGenerator()
	{
	}

	internal static bool IsPagesList(SPList list)
	{
		bool result = false;
		if (PublishingWeb.IsPublishingWeb(list.ParentWeb))
		{
			PublishingWeb publishingWeb = PublishingWeb.GetPublishingWeb(list.ParentWeb);
			if (publishingWeb.PagesListId.Equals(list.ID))
			{
				result = true;
			}
		}
		return result;
	}

	internal static bool IsPagesFolder(SPFolder folder)
	{
		bool result = false;
		if (PublishingWeb.IsPublishingWeb(folder.ParentWeb))
		{
			PublishingWeb publishingWeb = PublishingWeb.GetPublishingWeb(folder.ParentWeb);
			if (publishingWeb.PagesListId.Equals(folder.ParentListId))
			{
				result = true;
			}
		}
		return result;
	}

	internal static string GetListNewItemLink(ICachedList list, string webServerRelativeUrl, bool includeQueryString)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Invalid comparison between Unknown and I4
		string text = null;
		text = (((int)list.BaseType != 1) ? getForm(list, (PAGETYPE)8) : UploadPageRelativeUrl);
		string text2 = escapeQuote(CommonUtilities.ConcatUrls(webServerRelativeUrl, text));
		text2 += (text2.EndsWith("?", StringComparison.Ordinal) ? "" : "?");
		if (includeQueryString)
		{
			string webServerRelativeUrl2 = string.Format(CultureInfo.InvariantCulture, "RootFolder={0}&List={1}&", new object[2]
			{
				SPHttpUtility.UrlKeyValueEncode(list.RootFolderPath.DecodedUrl),
				SPHttpUtility.UrlKeyValueEncode(list.UniqueId.ToString())
			});
			text2 += escapeQuote(webServerRelativeUrl2);
		}
		return text2;
	}

	internal static string GetFolderNewItemLink(SPFolder folder)
	{
		string text = null;
		string text2 = null;
		if (!folder.ParentListId.Equals(Guid.Empty))
		{
			ICacheManager managerForContextSite = CacheManagerFactory.GetManagerForContextSite();
			ICachedObjectFactory objectFactory = managerForContextSite.ObjectFactory;
			ICachedArea cachedArea = objectFactory.CreateObject(PublishingWeb.GetPublishingWeb(folder.ParentWeb));
			ICachedList childListByGuid = cachedArea.GetChildListByGuid(folder.ParentListId);
			text = GetListNewItemLink(childListByGuid, folder.ParentWeb.ServerRelativeUrl, includeQueryString: false);
			text2 = string.Format(CultureInfo.InvariantCulture, "List={0}&RootFolder={1}&", new object[2]
			{
				SPHttpUtility.UrlKeyValueEncode(childListByGuid.UniqueId.ToString()),
				SPHttpUtility.UrlKeyValueEncode(folder.ServerRelativeUrl)
			});
		}
		else
		{
			text = CommonUtilities.ConcatUrls(escapeQuote(folder.ParentWeb.ServerRelativeUrl), UploadPageRelativeUrl);
			text2 = string.Format(CultureInfo.InvariantCulture, "RootFolder={0}&", new object[1] { SPHttpUtility.UrlKeyValueEncode(folder.ServerRelativeUrl) });
		}
		text += (text.EndsWith("?", StringComparison.Ordinal) ? "" : "?");
		return text + escapeQuote(text2);
	}

	internal static string GetFolderNewPublishingPageLink(SPFolder folder, string webServerRelativeUrl)
	{
		string text = null;
		if (!folder.ParentListId.Equals(Guid.Empty))
		{
			ICacheManager managerForContextSite = CacheManagerFactory.GetManagerForContextSite();
			ICachedObjectFactory objectFactory = managerForContextSite.ObjectFactory;
			ICachedArea cachedArea = objectFactory.CreateObject(PublishingWeb.GetPublishingWeb(folder.ParentWeb));
			ICachedList childListByGuid = cachedArea.GetChildListByGuid(folder.ParentListId);
			text = string.Format(CultureInfo.InvariantCulture, "List={0}&RootFolder={1}&", new object[2]
			{
				SPHttpUtility.UrlKeyValueEncode(childListByGuid.UniqueId.ToString()),
				SPHttpUtility.UrlKeyValueEncode(folder.ServerRelativeUrl)
			});
		}
		else
		{
			text = string.Format(CultureInfo.InvariantCulture, "RootFolder={0}&", new object[1] { SPHttpUtility.UrlKeyValueEncode(folder.ServerRelativeUrl) });
		}
		string text2 = CommonUtilities.ConcatUrls(escapeQuote(getLayoutPagesPath(webServerRelativeUrl)), "CreatePage.aspx?");
		text2 += (text2.EndsWith("?", StringComparison.Ordinal) ? "" : "?");
		return text2 + escapeQuote(text);
	}

	internal static string GetFolderNewFolderLink(SPFolder folder)
	{
		CommonUtilities.ConfirmNotNull(folder, "folder");
		if (!folder.ParentListId.Equals(Guid.Empty))
		{
			ICacheManager managerForContextSite = CacheManagerFactory.GetManagerForContextSite();
			ICachedObjectFactory objectFactory = managerForContextSite.ObjectFactory;
			ICachedArea cachedArea = objectFactory.CreateObject(PublishingWeb.GetPublishingWeb(folder.ParentWeb));
			ICachedList childListByGuid = cachedArea.GetChildListByGuid(folder.ParentListId);
			string listNewFolderLink = GetListNewFolderLink(childListByGuid, folder.ParentWeb.ServerRelativeUrl, includeQueryString: false);
			listNewFolderLink += (listNewFolderLink.EndsWith("?", StringComparison.Ordinal) ? "" : "?");
			string webServerRelativeUrl = string.Format(CultureInfo.InvariantCulture, "RootFolder={0}&Type=1&", new object[1] { SPHttpUtility.UrlKeyValueEncode(folder.ServerRelativeUrl) });
			return listNewFolderLink + escapeQuote(webServerRelativeUrl);
		}
		return GetFolderNewItemLink(folder);
	}

	internal static string GetListNewItemLink(ObjectSerializer listObj)
	{
		if (listObj == null || listObj.List == null || listObj.Web == null)
		{
			return string.Empty;
		}
		SPWeb web = listObj.Web;
		ICachedList cachedListFromObjectSerializer = GetCachedListFromObjectSerializer(listObj);
		if (cachedListFromObjectSerializer == null)
		{
			return string.Empty;
		}
		return GetListNewItemLink(cachedListFromObjectSerializer, web.ServerRelativeUrl, includeQueryString: true);
	}

	internal static string GetListNewFolderLink(ObjectSerializer listObj)
	{
		if (listObj == null || listObj.List == null || listObj.Web == null)
		{
			return string.Empty;
		}
		SPWeb web = listObj.Web;
		ICachedList cachedListFromObjectSerializer = GetCachedListFromObjectSerializer(listObj);
		if (cachedListFromObjectSerializer == null)
		{
			return string.Empty;
		}
		return GetListNewFolderLink(cachedListFromObjectSerializer, web.ServerRelativeUrl, includeQueryString: true);
	}

	internal static string GetListNewFolderLink(ICachedList list, string webServerRelativeUrl, bool includeQueryString)
	{
		string text = getForm(list, (PAGETYPE)8);
		if (text == null)
		{
			ULS.SendTraceTag(16815457u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.Unexpected, "SmtUrlGenerator.GetListNewFolderLink - formurl is null: {0}", (list == null) ? "List is null" : list.ListID.ToString());
			text = string.Empty;
		}
		string text2 = CommonUtilities.ConcatUrls(escapeQuote(webServerRelativeUrl), text);
		text2 += (text2.EndsWith("?", StringComparison.Ordinal) ? "" : "?");
		if (includeQueryString)
		{
			string webServerRelativeUrl2 = string.Format(CultureInfo.InvariantCulture, "RootFolder={0}&Type=1&", new object[1] { SPHttpUtility.UrlKeyValueEncode(list.RootFolderPath.DecodedUrl) });
			text2 += escapeQuote(webServerRelativeUrl2);
		}
		return text2;
	}

	internal static string GetFolderPropertiesLink(SPFolder folder, bool readOnlyView)
	{
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		CommonUtilities.ConfirmNotNull(folder, "folder");
		Guid parentListId = folder.ParentListId;
		string result = string.Empty;
		try
		{
			if (folder.Item != null)
			{
				return GetListItemPropertiesLink(folder.Item, readOnlyView);
			}
		}
		catch (SPException)
		{
			result = string.Empty;
		}
		if (!parentListId.Equals(Guid.Empty))
		{
			string empty = string.Empty;
			PAGETYPE formPageType = (PAGETYPE)(readOnlyView ? 4 : 6);
			string empty2 = string.Empty;
			empty2 = "?ID=" + folder.UniqueId;
			empty2 = empty2 + "&RootFolder=" + SPHttpUtility.UrlKeyValueEncode(escapeQuote(folder.ParentFolder.ServerRelativeUrl));
			SPList val = folder.ParentWeb.Lists[parentListId];
			ICacheManager managerForContextSite = CacheManagerFactory.GetManagerForContextSite();
			ICachedObjectFactory objectFactory = managerForContextSite.ObjectFactory;
			ICachedArea cachedArea = objectFactory.CreateObject(PublishingWeb.GetPublishingWeb(val.ParentWeb));
			ICachedList childListByGuid = cachedArea.GetChildListByGuid(val.ID);
			empty = getForm(childListByGuid, formPageType);
			result = CommonUtilities.ConcatUrls(escapeQuote(folder.ParentWeb.ServerRelativeUrl), empty) + empty2;
			result += (result.Contains("?") ? "&" : "?");
		}
		return result;
	}

	internal static string GetListItemPropertiesLink(SPListItem item)
	{
		return GetListItemPropertiesLink(item, readOnlyView: false);
	}

	internal static string GetListItemPropertiesLink(SPListItem item, bool readOnlyView)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		SPList parentList = item.ParentList;
		SPWeb parentWeb = parentList.ParentWeb;
		string text = "EditForm.aspx";
		if (readOnlyView)
		{
			text = "DispForm.aspx";
		}
		PAGETYPE formPageType = (PAGETYPE)(readOnlyView ? 4 : 6);
		string empty = string.Empty;
		string empty2 = string.Empty;
		if (PublishingPage.IsPublishingPage(item) && !readOnlyView)
		{
			empty = CommonUtilities.ConcatUrls(escapeQuote(parentWeb.ServerRelativeUrl), CommonUtilities.PrependContextLayoutsFolderWithStartSlash("PageSettings.aspx"));
			empty2 = "?Page=" + SPHttpUtility.UrlKeyValueEncode(((SPItem)item).ID.ToString(CultureInfo.InvariantCulture));
		}
		else
		{
			ICacheManager managerForContextSite = CacheManagerFactory.GetManagerForContextSite();
			ICachedObjectFactory objectFactory = managerForContextSite.ObjectFactory;
			ICachedArea cachedArea = objectFactory.CreateObject(PublishingWeb.GetPublishingWeb(parentWeb));
			ICachedList childListByGuid = cachedArea.GetChildListByGuid(parentList.ID);
			string form = getForm(childListByGuid, formPageType);
			empty = ((!string.IsNullOrEmpty(form)) ? CommonUtilities.ConcatUrls(escapeQuote(parentWeb.ServerRelativeUrl), form) : CommonUtilities.ConcatUrls(escapeQuote(parentList.RootFolder.ServerRelativeUrl), "/Forms/" + text));
			empty2 = "?ID=" + SPHttpUtility.UrlKeyValueEncode(((SPItem)item).ID.ToString(CultureInfo.InvariantCulture));
		}
		if (item.Folder != null)
		{
			empty2 = empty2 + "&RootFolder=" + SPHttpUtility.UrlKeyValueEncode(item.Folder.ParentFolder.ServerRelativeUrl);
		}
		else if (item.File != null)
		{
			empty2 = empty2 + "&RootFolder=" + SPHttpUtility.UrlKeyValueEncode(item.File.ParentFolder.ServerRelativeUrl);
		}
		return empty + escapeQuote(empty2);
	}

	internal static string GetListItemManagePermsLink(SPListItem item)
	{
		if (item == null)
		{
			return string.Empty;
		}
		string text = item.ParentList.ID.ToString();
		string text2 = ((item == null || string.IsNullOrEmpty(item.RecurrenceID)) ? Convert.ToString(((SPItem)item).ID, CultureInfo.InvariantCulture) : item.RecurrenceID);
		string text3 = "?obj=" + SPHttpUtility.UrlKeyValueEncode(text + "," + text2 + ",LISTITEM") + "&List=" + SPHttpUtility.UrlKeyValueEncode(text);
		string text4 = CommonUtilities.ConcatUrls(escapeQuote(item.Web.ServerRelativeUrl), CommonUtilities.PrependContextLayoutsFolderWithoutStartSlash("User.aspx"));
		return text4 + text3;
	}

	internal static string GetListItemVersionsPageLink(SPListItem item)
	{
		if (item == null)
		{
			return string.Empty;
		}
		string text = CommonUtilities.ConcatUrls(escapeQuote(item.Web.ServerRelativeUrl), CommonUtilities.PrependContextLayoutsFolderWithoutStartSlash("Versions.aspx?"));
		string webServerRelativeUrl = "list=" + SPHttpUtility.UrlKeyValueEncode(item.ParentList.ID.ToString()) + "&FileName=" + SPHttpUtility.UrlKeyValueEncode((string)item[SPBuiltInFieldId.FileRef]) + "&Id=" + SPHttpUtility.UrlKeyValueEncode(((SPItem)item).ID.ToString(CultureInfo.InvariantCulture));
		return text + escapeQuote(webServerRelativeUrl);
	}

	internal static string GetListItemNavigateUrlLink(SPListItem item, bool readOnlyView)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Invalid comparison between Unknown and I4
		SPList parentList = item.ParentList;
		string empty = string.Empty;
		if ((int)parentList.BaseType == 1)
		{
			return empty + ((item.File == null) ? escapeQuote(item.Folder.ServerRelativeUrl) : escapeQuote(item.File.ServerRelativeUrl));
		}
		return GetListItemPropertiesLink(item, readOnlyView);
	}

	internal static string GetRedirectUrlLink()
	{
		string text = "Source=";
		return text + CommonUtilities.ConcatUrls(escapeQuote(SPContext.GetContext(HttpContext.Current).Site.ServerRelativeUrl), CommonUtilities.PrependContextLayoutsFolderWithStartSlash("sitemanager.aspx"));
	}

	internal static string GetCreateSiteLink(SPWeb web)
	{
		return CommonUtilities.ConcatUrls(escapeQuote(getLayoutPagesPath(web.ServerRelativeUrl)), "newsbweb.aspx?");
	}

	internal static string GetCreateSiteVariationLink(SPWeb web)
	{
		if (web.Site.CompatibilityLevel >= 15)
		{
			return CommonUtilities.ConcatUrls(escapeQuote(SPUtility.GetWebLayoutsFolder(web)), "createvariation.aspx?mode=web&");
		}
		return CommonUtilities.ConcatUrls(escapeQuote(getLayoutPagesPath(web.ServerRelativeUrl)), "newvariationsite.aspx?");
	}

	internal static string GetCreateListVariationLink(SPWeb web)
	{
		string result = string.Empty;
		if (web.Site.CompatibilityLevel >= 15)
		{
			result = CommonUtilities.ConcatUrls(escapeQuote(SPUtility.GetWebLayoutsFolder(web)), "createvariation.aspx?mode=list&");
		}
		return result;
	}

	internal static string GetCreateListLink(SPWeb web)
	{
		return CommonUtilities.ConcatUrls(escapeQuote(getLayoutPagesPath(web.ServerRelativeUrl)), "create.aspx?");
	}

	internal static string GetWebPropertiesLink(SPWeb web)
	{
		return CommonUtilities.ConcatUrls(escapeQuote(getLayoutPagesPath(web.ServerRelativeUrl)), "Settings.aspx?");
	}

	internal static string GetWebEditTitleLink(SPWeb web)
	{
		return CommonUtilities.ConcatUrls(escapeQuote(getLayoutPagesPath(web.ServerRelativeUrl)), "prjsetng.aspx?");
	}

	internal static string GetWebPeopleSettingsLink(SPWeb web)
	{
		return CommonUtilities.ConcatUrls(escapeQuote(getLayoutPagesPath(web.ServerRelativeUrl)), "people.aspx?");
	}

	internal static string GetWebPermissionsLink(SPWeb web)
	{
		return CommonUtilities.ConcatUrls(escapeQuote(getLayoutPagesPath(web.ServerRelativeUrl)), "user.aspx?");
	}

	internal static string GetCreatePublishingWebNewPageLink(string webServerRelativeUrl)
	{
		return CommonUtilities.ConcatUrls(escapeQuote(getLayoutPagesPath(webServerRelativeUrl)), "CreatePage.aspx?");
	}

	internal static string GetListPropertiesLink(ICachedList list)
	{
		Guid uniqueId = list.UniqueId;
		ICachedArea cachedArea = list.Parent as ICachedArea;
		return CommonUtilities.ConcatUrls(escapeQuote(getLayoutPagesPath(cachedArea.Url)), "ListEdit.aspx?List=" + SPHttpUtility.UrlKeyValueEncode(string.Concat("{", uniqueId, "}")) + "&");
	}

	internal static string GetRecycleBinLink(SPWeb web)
	{
		return CommonUtilities.ConcatUrls(escapeQuote(getLayoutPagesPath(web.ServerRelativeUrl)), "RecycleBin.aspx?");
	}

	internal static string GetNavLink(ObjectSerializer currentObject)
	{
		if (currentObject == null)
		{
			return string.Empty;
		}
		string webServerRelativeUrl = string.Empty;
		switch (currentObject.Type)
		{
		case "SPWeb":
			if (currentObject.Web != null)
			{
				webServerRelativeUrl = currentObject.Web.ServerRelativeUrl;
			}
			break;
		case "Area":
			if (currentObject.Area != null && currentObject.Area.Web != null)
			{
				webServerRelativeUrl = currentObject.Area.Web.ServerRelativeUrl;
			}
			else if (currentObject.Web != null)
			{
				webServerRelativeUrl = currentObject.Web.ServerRelativeUrl;
			}
			break;
		case "SPList":
			if (currentObject.CachedList != null)
			{
				webServerRelativeUrl = currentObject.CachedList.DefaultViewPath.DecodedUrl;
			}
			break;
		case "SPFile":
			if (currentObject.File != null)
			{
				webServerRelativeUrl = currentObject.File.ServerRelativePath.DecodedUrl;
			}
			break;
		case "SPFolder":
			if (currentObject.Folder != null)
			{
				webServerRelativeUrl = currentObject.Folder.ServerRelativePath.DecodedUrl;
			}
			break;
		case "SPListItem":
			if (currentObject.ListItem != null)
			{
				webServerRelativeUrl = GetListItemNavigateUrlLink(currentObject.ListItem, readOnlyView: true);
			}
			break;
		}
		return escapeQuote(webServerRelativeUrl);
	}

	internal static ICachedList GetCachedListFromObjectSerializer(ObjectSerializer listObj)
	{
		if (listObj == null || listObj.List == null || listObj.Web == null)
		{
			return null;
		}
		return listObj.CachedList;
	}

	private static string getLayoutPagesPath(string webUrl)
	{
		return CommonUtilities.ConcatUrls(webUrl, CommonUtilities.EnsureEndsWithPathSeparator(SPUtility.ContextLayoutsFolder));
	}

	private static string escapeQuote(string webServerRelativeUrl)
	{
		if (string.IsNullOrEmpty(webServerRelativeUrl))
		{
			return string.Empty;
		}
		return webServerRelativeUrl.Replace("'", "%27");
	}

	private static string getForm(ICachedList list, PAGETYPE formPageType)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Expected I4, but got Unknown
		string empty = string.Empty;
		return (formPageType - 4) switch
		{
			0 => list.DisplayFormPath.DecodedUrl, 
			2 => list.EditFormPath.DecodedUrl, 
			4 => list.NewFormPath.DecodedUrl, 
			_ => list.NewFormPath.DecodedUrl, 
		};
	}
}
