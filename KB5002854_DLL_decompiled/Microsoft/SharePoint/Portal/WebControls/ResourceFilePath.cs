using System;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Portal.WebControls;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
public sealed class ResourceFilePath
{
	public const string SiteSpecificImagePathRelativeToSite = "images/";

	public const string SiteSpecificStylePathRelativeToSite = "styles/";

	public const string SharedImagePathRelativeToSite = "_layouts/images/";

	public const string SharedLocImagePathRelativeToSiteLayouts = "images/";

	public const string SharedStylePathRelativeToSiteLayouts = "styles/";

	public const string SharedScriptPathRelativeToSiteLayouts = "";

	public const string SitePagePathRelativeToSite = "";

	public const string SiteAdminPagePathRelativeToSiteLayouts = "";

	public const string GlobalAdminPagePath = "/_admin/1033/sps";

	public const string SpsGlobalAdminScriptPath = "/_admin/1033/";

	public const string GlobalAdminStylePath = "/_admin/1033/sps/styles/";

	public const string SpsGlobalAdminImagePath = "/_admin/1033/SPS/images/";

	public const string SSOPagePath = "/_admin/SSO/";

	public const string StsGlobalAdminPath = "/_admin/";

	public const string StsGlobalAdminImagePath = "/_layouts/images/";

	public const string GlobalAdminImagePath = "/_layouts/images/";

	public const string OntFilesPath = "/_layouts/ONT/EN-US/";

	private static string SiteUrlRelativeToServer
	{
		get
		{
			SPSCategoryUtil.ConfirmNotNull(SPContext.Current, "SPContext.Current");
			SPSite site = SPContext.Current.Site;
			SPSCategoryUtil.ConfirmNotNull(site, "SPContext.Current.Site");
			return StringUtility.AppendIfNotLastChar(site.ServerRelativeUrl, '/');
		}
	}

	private static string LayoutsUrlRelativeToServer
	{
		get
		{
			SPSCategoryUtil.ConfirmNotNull(SPContext.Current, "SPContext.Current");
			SPWeb web = SPContext.Current.Web;
			SPSCategoryUtil.ConfirmNotNull(web, "SPContext.Current.Web");
			string text = web.Language.ToString(NumberFormatInfo.CurrentInfo);
			return SiteUrlRelativeToServer + "_layouts/" + text + "/";
		}
	}

	private static string LayoutsUrlRelativeToSite
	{
		get
		{
			SPSCategoryUtil.ConfirmNotNull(SPContext.Current, "SPContext.Current");
			SPWeb web = SPContext.Current.Web;
			SPSCategoryUtil.ConfirmNotNull(web, "SPContext.Current.Web");
			string text = web.Language.ToString(NumberFormatInfo.CurrentInfo);
			return "_layouts/" + text + "/";
		}
	}

	private ResourceFilePath()
	{
	}

	public static string GetResourceFileUrl(ResourceFileContext rfcFile, string strFileName)
	{
		return rfcFile switch
		{
			ResourceFileContext.Null => strFileName, 
			ResourceFileContext.SiteSpecificImage => SiteSpecificImageUrl(strFileName), 
			ResourceFileContext.SiteSpecificStyle => SiteSpecificStyleUrl(strFileName), 
			ResourceFileContext.SharedImage => SharedImageUrl(strFileName), 
			ResourceFileContext.SharedLocImage => SharedLocImageUrl(strFileName), 
			ResourceFileContext.SharedStyle => SharedStyleUrl(strFileName), 
			ResourceFileContext.SharedScript => SharedScriptUrl(strFileName), 
			ResourceFileContext.SitePage => SitePageUrl(strFileName), 
			ResourceFileContext.SiteAdminPage => SiteAdminPageUrl(strFileName), 
			ResourceFileContext.SiteAdminPageWithSubWeb => SiteAdminPageUrlWithSubWeb(strFileName), 
			ResourceFileContext.GlobalAdminPage => GlobalAdminPageUrl(strFileName), 
			ResourceFileContext.SpsGlobalAdminScript => SpsGlobalAdminScriptUrl(strFileName), 
			ResourceFileContext.GlobalAdminStyle => GlobalAdminStyleUrl(strFileName), 
			ResourceFileContext.GlobalAdminImage => GlobalAdminImageUrl(strFileName), 
			ResourceFileContext.SharedOrGlobalAdminStyle => SharedOrGlobalAdminStyleUrl(strFileName), 
			ResourceFileContext.SharedOrGlobalAdminImage => SharedOrGlobalAdminImageUrl(strFileName), 
			ResourceFileContext.SpsGlobalAdminImage => SpsGlobalAdminImageUrl(strFileName), 
			ResourceFileContext.StsGlobalAdminImage => StsGlobalAdminImageUrl(strFileName), 
			ResourceFileContext.StsGlobalAdminPage => StsGlobalAdminPageUrl(strFileName), 
			ResourceFileContext.SharedOrStsGlobalAdminImage => SharedOrStsGlobalAdminImageUrl(strFileName), 
			ResourceFileContext.SharedOrStsGlobalAdminPage => SharedOrStsGlobalAdminPageUrl(strFileName), 
			ResourceFileContext.SiteSpecificOrSpsGlobalAdminImage => SiteSpecificOrSpsGlobalAdminImageUrl(strFileName), 
			ResourceFileContext.SharedOrSpsGlobalAdminImage => SharedOrSpsGlobalAdminImageUrl(strFileName), 
			ResourceFileContext.OntFiles => OntFilesUrl(strFileName), 
			ResourceFileContext.SharedOrSpsGlobalAdminScript => SharedOrSpsGlobalAdminScriptUrl(strFileName), 
			ResourceFileContext.SiteURL => GetSiteURL(strFileName), 
			ResourceFileContext.Layouts => LayoutsUrl(strFileName), 
			ResourceFileContext.LayoutsPageWithSubWeb => LayoutsPageUrlWithSubWeb(strFileName), 
			ResourceFileContext.LayoutsPageWithSubWebAndTenantCheck => LayoutsPageUrlWithSubWebAndTenantCheck(strFileName), 
			ResourceFileContext.SSOPage => SSOUrl(strFileName), 
			_ => throw new ArgumentOutOfRangeException("rfcFile"), 
		};
	}

	public static string FixLCID(string strFilePathWithLCIDInIt)
	{
		if (strFilePathWithLCIDInIt == null)
		{
			throw new ArgumentException(StringResourceManager.GetString((LocStringId)7065), "strFilePathWithLCIDInIt");
		}
		SPSCategoryUtil.ConfirmNotNull(SPContext.Current, "SPContext.Current");
		string newValue = SPContext.Current.Web.Language.ToString(NumberFormatInfo.CurrentInfo);
		return strFilePathWithLCIDInIt.Replace("%LCID%", newValue);
	}

	public static string SiteSpecificImageUrl(string strImageFileName)
	{
		return SiteUrlRelativeToServer + "images/" + strImageFileName;
	}

	public static string SiteSpecificStyleUrl(string strStylesheetFileName)
	{
		return SiteUrlRelativeToServer + "styles/" + strStylesheetFileName;
	}

	public static string SharedImageUrl(string strImageFileName)
	{
		return UrlUtility.GetImageUrl(strImageFileName);
	}

	public static string SharedLocImageUrl(string strImageFileName)
	{
		return LayoutsUrlRelativeToServer + "images/" + strImageFileName;
	}

	public static string SharedStyleUrl(string strStylesheetFileName)
	{
		return LayoutsUrlRelativeToServer + "styles/" + strStylesheetFileName;
	}

	public static string SharedScriptUrl(string strScriptFileName)
	{
		return LayoutsUrlRelativeToServer + strScriptFileName;
	}

	public static string SitePageUrl(string strFileName)
	{
		return SiteUrlRelativeToServer + strFileName;
	}

	[Obsolete("This method is obsolete.")]
	public static string SiteAdminPageUrl(string strFileName)
	{
		return LayoutsUrlRelativeToServer + strFileName;
	}

	[Obsolete("This method is obsolete.")]
	public static string SiteAdminPageUrlWithSubWeb(string strFileName)
	{
		string serverRelativeUrl = SPContext.Current.Web.ServerRelativeUrl;
		serverRelativeUrl = StringUtility.AppendIfNotLastChar(serverRelativeUrl, '/');
		return serverRelativeUrl + LayoutsUrlRelativeToSite + strFileName;
	}

	[Obsolete("This method is obsolete.")]
	public static string GlobalAdminPageUrl(string strFileName)
	{
		return "/_admin/1033/sps" + strFileName;
	}

	public static string GlobalAdminStyleUrl(string strFileName)
	{
		return "/_admin/1033/sps/styles/" + strFileName;
	}

	public static string GlobalAdminImageUrl(string strFileName)
	{
		return "/_layouts/images/" + strFileName;
	}

	public static string SharedOrGlobalAdminStyleUrl(string strFileName)
	{
		return GetGlobalOrOtherUrl(strFileName, ResourceFileContext.GlobalAdminStyle, ResourceFileContext.SharedStyle);
	}

	public static string SiteOrSharedOrGlobalAdminStyleUrl(string strFileName)
	{
		return GetGlobalOrSharedOrSiteUrl(strFileName, ResourceFileContext.GlobalAdminStyle, ResourceFileContext.SharedStyle, ResourceFileContext.SiteSpecificStyle);
	}

	public static string SharedOrGlobalAdminImageUrl(string strFileName)
	{
		return GetGlobalOrOtherUrl(strFileName, ResourceFileContext.GlobalAdminImage, ResourceFileContext.SharedImage);
	}

	[Obsolete("This method is obsolete.")]
	public static string SpsGlobalAdminImageUrl(string strFileName)
	{
		return "/_admin/1033/SPS/images/" + strFileName;
	}

	public static string StsGlobalAdminImageUrl(string strFileName)
	{
		return "/_layouts/images/" + strFileName;
	}

	public static string StsGlobalAdminPageUrl(string strFileName)
	{
		return "/_admin/" + strFileName;
	}

	public static string SpsGlobalAdminScriptUrl(string strFileName)
	{
		return "/_admin/1033/" + strFileName;
	}

	public static string SharedOrStsGlobalAdminImageUrl(string strFileName)
	{
		return GetGlobalOrOtherUrl(strFileName, ResourceFileContext.GlobalAdminImage, ResourceFileContext.SharedImage);
	}

	public static string SharedOrStsGlobalAdminPageUrl(string strFileName)
	{
		return GetGlobalOrOtherUrl(strFileName, ResourceFileContext.StsGlobalAdminPage, ResourceFileContext.LayoutsPageWithSubWeb);
	}

	[Obsolete("This method is obsolete.")]
	public static string SiteSpecificOrSpsGlobalAdminImageUrl(string strFileName)
	{
		return GetGlobalOrOtherUrl(strFileName, ResourceFileContext.SpsGlobalAdminImage, ResourceFileContext.SiteSpecificImage);
	}

	[Obsolete("This method is obsolete.")]
	public static string SharedOrSpsGlobalAdminImageUrl(string strFileName)
	{
		return GetGlobalOrOtherUrl(strFileName, ResourceFileContext.SpsGlobalAdminImage, ResourceFileContext.SharedImage);
	}

	[Obsolete("This method is obsolete.")]
	public static string OntFilesUrl(string strFileName)
	{
		return "/_layouts/ONT/EN-US/" + strFileName;
	}

	[Obsolete("This method is obsolete.")]
	public static string LayoutsUrl()
	{
		return LayoutsUrlRelativeToServer;
	}

	public static string LayoutsPageUrlWithSubWeb(string strFileName)
	{
		string serverRelativeUrl = SPContext.Current.Web.ServerRelativeUrl;
		serverRelativeUrl = StringUtility.AppendIfNotLastChar(serverRelativeUrl, '/');
		return serverRelativeUrl + "_layouts/" + strFileName;
	}

	public static string LayoutsPageUrlWithSubWebAndTenantCheck(string strFileName)
	{
		string serverRelativeUrl = SPContext.Current.Web.ServerRelativeUrl;
		serverRelativeUrl = StringUtility.AppendIfNotLastChar(serverRelativeUrl, '/') + "_layouts/";
		if (!SPContext.Current.Site.WebApplication.IsAdministrationWebApplication)
		{
			serverRelativeUrl += "tenantprofileadmin/";
		}
		return serverRelativeUrl + strFileName;
	}

	[Obsolete("This method is obsolete.")]
	public static string LayoutsUrl(string strFileName)
	{
		return LayoutsUrl() + strFileName;
	}

	public static string SSOUrl(string strFileName)
	{
		return "/_admin/SSO/" + strFileName;
	}

	public static string SharedOrSpsGlobalAdminScriptUrl(string strFileName)
	{
		return GetGlobalOrOtherUrl(strFileName, ResourceFileContext.SpsGlobalAdminScript, ResourceFileContext.SharedScript);
	}

	public static string GetGlobalOrOtherUrl(string strFileName, ResourceFileContext rfcGlobal, ResourceFileContext rfcOther)
	{
		return GetGlobalOrSharedOrSiteUrl(strFileName, rfcGlobal, rfcOther, rfcOther);
	}

	public static string GetGlobalOrSharedOrSiteUrl(string strFileName, ResourceFileContext rfcGlobal, ResourceFileContext rfcShared, ResourceFileContext rfcSite)
	{
		if (PageInfo.GetPageInfo().PageContext == PageContext.ServerAdminPage)
		{
			return GetResourceFileUrl(rfcGlobal, strFileName);
		}
		if (PageInfo.GetPageInfo().PageContext == PageContext.SiteAdminPage)
		{
			return GetResourceFileUrl(rfcShared, strFileName);
		}
		return GetResourceFileUrl(rfcSite, strFileName);
	}

	public static string GetSiteURL(string strFileName)
	{
		return SiteUrlRelativeToServer + strFileName;
	}
}
