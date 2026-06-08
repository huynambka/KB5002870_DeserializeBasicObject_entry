using System.Collections.Generic;
using System.Globalization;
using System.Threading;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Publishing.Internal;

internal class SiteAdminUrls
{
	private static SiteAdminUrls instance;

	private Dictionary<SiteAdminPages, string> myDictionary;

	private SiteAdminUrls()
	{
		myDictionary = new Dictionary<SiteAdminPages, string>();
		myDictionary.Add(SiteAdminPages.AddFriendlyUrlDialog, "AddFriendlyUrlDialog.aspx");
		myDictionary.Add(SiteAdminPages.Approve, "Approve.aspx");
		myDictionary.Add(SiteAdminPages.CheckIn, "Checkin.aspx");
		myDictionary.Add(SiteAdminPages.CopySharedPage, "CopySharedPage.aspx");
		myDictionary.Add(SiteAdminPages.Create, "Create.aspx");
		myDictionary.Add(SiteAdminPages.CreatePage, "CreatePage.aspx");
		myDictionary.Add(SiteAdminPages.CreateVariation, "CreateVariation.aspx");
		myDictionary.Add(SiteAdminPages.CreatePageDialog, "CreatePublishingPageDialog.aspx");
		myDictionary.Add(SiteAdminPages.CreateRollupHierarchy, "CreateRollupHierarchy.aspx");
		myDictionary.Add(SiteAdminPages.CreateSite, "newsbweb.aspx");
		myDictionary.Add(SiteAdminPages.DeleteSharedPageWarningDialog, "DeleteSharedPageWarningDialog.aspx");
		myDictionary.Add(SiteAdminPages.DesignGallery, "DesignGallery.aspx");
		myDictionary.Add(SiteAdminPages.DesignImport, "DesignPackageInstall.aspx");
		myDictionary.Add(SiteAdminPages.DesignSite, "DesignSite.aspx");
		myDictionary.Add(SiteAdminPages.DeviceChannelReorderingSettings, "DeviceChannelReorderingSettings.aspx");
		myDictionary.Add(SiteAdminPages.DisplayForm, "DispForm.aspx");
		myDictionary.Add(SiteAdminPages.EditForm, "EditForm.aspx");
		myDictionary.Add(SiteAdminPages.EditPageUrls, "ViewPageUrls.aspx");
		myDictionary.Add(SiteAdminPages.EditTermProperties, "EditTermProperties.aspx");
		myDictionary.Add(SiteAdminPages.LibrarySettings, "ListEdit.aspx");
		myDictionary.Add(SiteAdminPages.ManageCatalogSources, "ManageCatalogSources.aspx");
		myDictionary.Add(SiteAdminPages.ManageContentTypes, "mngctype.aspx");
		myDictionary.Add(SiteAdminPages.ManageSiteFeatures, "ManageFeatures.aspx?scope=Site");
		myDictionary.Add(SiteAdminPages.ManageWebFeatures, "ManageFeatures.aspx");
		myDictionary.Add(SiteAdminPages.NavigationSettings, "AreaNavigationSettings.aspx");
		myDictionary.Add(SiteAdminPages.NewVariationSite, "NewVariationSite.aspx");
		myDictionary.Add(SiteAdminPages.PageSettings, "PageSettings.aspx");
		myDictionary.Add(SiteAdminPages.PageVersionInfo, "PageVersionInfo.aspx");
		myDictionary.Add(SiteAdminPages.RecycleBin, "recyclebin.aspx");
		myDictionary.Add(SiteAdminPages.RouterMessage, "routermessage.aspx");
		myDictionary.Add(SiteAdminPages.SearchSettings, "enhancedSearch.aspx?level=site");
		myDictionary.Add(SiteAdminPages.SeoProperties, "SEOProperties.aspx");
		myDictionary.Add(SiteAdminPages.SiteManager, "sitemanager.aspx");
		myDictionary.Add(SiteAdminPages.SiteSettings, "settings.aspx");
		myDictionary.Add(SiteAdminPages.TermStoreManager, "TermStoreManager.aspx");
		myDictionary.Add(SiteAdminPages.TopicPicker, "TopicPicker.aspx");
		myDictionary.Add(SiteAdminPages.UnapprovedResources, "UnapprovedResources.aspx");
		myDictionary.Add(SiteAdminPages.VariationLabels, "VariationLabels.aspx");
		myDictionary.Add(SiteAdminPages.VariationLogs, "VariationLogs.aspx");
		myDictionary.Add(SiteAdminPages.VariationSettings, "VariationSettings.aspx");
		myDictionary.Add(SiteAdminPages.VersionDiff, "VersionDiff.aspx");
		myDictionary.Add(SiteAdminPages.VersioningSettings, "LstSetng.aspx");
		myDictionary.Add(SiteAdminPages.Versions, "Versions.aspx");
		myDictionary.Add(SiteAdminPages.ViewLists, "viewlsts.aspx");
		myDictionary.Add(SiteAdminPages.WorkflowInitiation, "IniWrkflIP.aspx");
		myDictionary.Add(SiteAdminPages.WorkflowStartAndStatus, "Workflow.aspx");
		myDictionary.Add(SiteAdminPages.WorkflowStatus, "WrkStat.aspx");
		myDictionary.Add(SiteAdminPages.WorkflowTask, "WrkTaskIP.aspx");
	}

	private static SiteAdminUrls GetInstance()
	{
		if (instance != null)
		{
			return instance;
		}
		instance = new SiteAdminUrls();
		return instance;
	}

	internal static string GetUrl(SiteAdminPages page, SPSite site)
	{
		string url = GetUrl(page, (SPWeb)null);
		return CommonUtilities.ConcatUrls(site.ServerRelativeUrl, url);
	}

	public static string GetUrl(SiteAdminPages page)
	{
		return GetUrl(page, GetCurrentWeb());
	}

	public static string GetUrl(SiteAdminPages page, SPWeb parentWeb)
	{
		return GetLayoutsFileUrl(GetInstance().myDictionary[page], localized: false, parentWeb, makeAbsolute: false);
	}

	private static SPWeb GetCurrentWeb()
	{
		return SPControl.GetContextWeb(HttpContext.Current);
	}

	public static string GetServerRelativeWebUrl()
	{
		return GetServerRelativeWebUrl(GetCurrentWeb(), encodeUrlPath: false);
	}

	public static string GetServerRelativeWebUrl(bool encodeUrlPath)
	{
		return GetServerRelativeWebUrl(GetCurrentWeb(), encodeUrlPath);
	}

	public static string GetServerRelativeWebUrl(SPWeb currentWeb)
	{
		return GetServerRelativeWebUrl(currentWeb, encodeUrlPath: false);
	}

	public static string GetServerRelativeWebUrl(SPWeb currentWeb, bool encodeUrlPath)
	{
		string text = string.Empty;
		if (currentWeb != null)
		{
			text = currentWeb.ServerRelativeUrl.TrimEnd('/');
		}
		if (encodeUrlPath)
		{
			return text = SPHttpUtility.UrlPathEncode(text, false, true);
		}
		return text;
	}

	public static string GetAbsoluteWebUrl(SPWeb currentWeb)
	{
		return currentWeb.Url.TrimEnd('/');
	}

	public static uint GetCurrentWebLanguage()
	{
		SPWeb contextWeb = SPControl.GetContextWeb(HttpContext.Current);
		if (contextWeb == null)
		{
			SPSite contextSite = SPControl.GetContextSite(HttpContext.Current);
			if (contextSite == null)
			{
				return checked((uint)Thread.CurrentThread.CurrentUICulture.LCID);
			}
			return contextSite.RootWeb.Language;
		}
		return contextWeb.Language;
	}

	public static string GetLayoutsDirUrl(bool localized, bool relativeToCurrentWeb)
	{
		if (relativeToCurrentWeb)
		{
			return GetLayoutsDirUrl(localized, GetCurrentWeb(), makeAbsolute: false);
		}
		return GetLayoutsDirUrl(localized, null, makeAbsolute: false);
	}

	public static string GetLayoutsDirUrl(bool localized, SPWeb relativeToWeb, bool makeAbsolute)
	{
		string empty = string.Empty;
		empty = ((!makeAbsolute) ? GetServerRelativeWebUrl(relativeToWeb) : GetAbsoluteWebUrl(relativeToWeb));
		string text = "/" + ((relativeToWeb != null) ? SPUtility.GetLayoutsFolder(relativeToWeb) : SPUtility.ContextLayoutsFolder) + "/";
		if (localized)
		{
			if (relativeToWeb == null)
			{
				return text + GetCurrentWebLanguage().ToString(CultureInfo.InvariantCulture) + "/";
			}
			return empty + text + relativeToWeb.Language.ToString(CultureInfo.InvariantCulture) + "/";
		}
		return empty + text;
	}

	public static string GetLayoutsFileUrl(string fileName, bool localized, bool relativeToCurrentWeb)
	{
		return GetLayoutsDirUrl(localized, relativeToCurrentWeb) + fileName;
	}

	public static string GetLayoutsFileUrl(string fileName, bool localized, SPWeb relativeToWeb, bool makeAbsolute)
	{
		return GetLayoutsDirUrl(localized, relativeToWeb, makeAbsolute) + fileName;
	}

	public static void RegisterClientScriptInclude(string fileName, Page pageToRegisterWith)
	{
		ScriptLink.Register(pageToRegisterWith, fileName, SPUtility.ContextCompatibilityLevel < 15);
	}
}
