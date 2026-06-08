using System;
using System.Globalization;
using System.IO;
using System.Net;
using System.Web;
using System.Xml;
using Microsoft.Office.Server;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Security;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Portal.Administration;
using Microsoft.SharePoint.Portal.SiteAdmin;
using Microsoft.SharePoint.Portal.WebControls;
using Microsoft.SharePoint.Publishing.Navigation;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Portal.SiteDirectory;

internal class SiteDirectoryUtil
{
	internal const string WebsWSUrl = "_vti_bin/webs.asmx";

	internal const string ListsWSUrl = "_vti_bin/lists.asmx";

	internal const string WebLanguageAttribute = "Language";

	internal const string ListTemplateAttribute = "ServerTemplate";

	internal const string ListTitleAttribute = "Title";

	private const string SiteDirWebLanguageKey = "SiteDirWebLanguage";

	public const string SiteDir_LocalSiteDirectorySiteId = "DefaultSiteDirectorySiteId";

	public const string SiteDir_LocalSiteDirectoryWebId = "DefaultSiteDirectoryWebId";

	internal static uint SiteDirWebLanguage
	{
		get
		{
			if (HttpContext.Current != null && HttpContext.Current.Items.Contains("SiteDirWebLanguage"))
			{
				return (uint)HttpContext.Current.Items["SiteDirWebLanguage"];
			}
			uint num = checked((uint)CultureInfo.CurrentUICulture.LCID);
			SPWeb web = SPContext.Current.Web;
			if (web != null)
			{
				SPWeb rootWeb = web;
				if (!web.IsRootWeb)
				{
					rootWeb = web.Site.RootWeb;
				}
				string localSiteDirectoryLocation = GetLocalSiteDirectoryLocation(rootWeb);
				if (!string.IsNullOrEmpty(localSiteDirectoryLocation))
				{
					SPWeb val = web.Site.OpenWeb(localSiteDirectoryLocation);
					try
					{
						num = val.Language;
					}
					finally
					{
						((IDisposable)val)?.Dispose();
					}
				}
			}
			if (HttpContext.Current != null)
			{
				HttpContext.Current.Items["SiteDirWebLanguage"] = num;
			}
			return num;
		}
	}

	internal static string CategoriesViewDisplayName => SPUtility.GetLocalizedString("$Resources:spscore,SitesList_CategoriesViewName_Text", (string)null, SiteDirWebLanguage);

	internal static string SplitLinksContentTypeUrl(object urlValue)
	{
		if (!(urlValue is string { Length: not 0 } text))
		{
			return null;
		}
		int length = text.IndexOf(',');
		string url = text.Substring(0, length).Trim();
		return ServerApplication.GetMappedUrl(ServerApplication.GetCanonicalUrl(url));
	}

	internal static SPList GetSiteDirectoryList(SPWeb currentWeb)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Expected O, but got Unknown
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Expected I4, but got Unknown
		SPListCollection lists = currentWeb.Lists;
		if (lists == null)
		{
			return null;
		}
		foreach (SPList item in (SPBaseCollection)lists)
		{
			SPList val = item;
			if (val != null)
			{
				int num = (int)val.BaseTemplate;
				if (num == 300)
				{
					return val;
				}
			}
		}
		return null;
	}

	internal static SPList GetTabsList(SPWeb currentWeb)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Expected O, but got Unknown
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Expected I4, but got Unknown
		SPListCollection lists = currentWeb.Lists;
		if (lists == null)
		{
			return null;
		}
		foreach (SPList item in (SPBaseCollection)lists)
		{
			SPList val = item;
			if (val != null)
			{
				int num = (int)val.BaseTemplate;
				if (num == 301)
				{
					return val;
				}
			}
		}
		return null;
	}

	internal static SPView GetViewHierarchy(string viewUrl, out SPWeb currentWeb, out SPList list)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Expected O, but got Unknown
		if (string.IsNullOrEmpty(viewUrl))
		{
			throw new ArgumentNullException("viewUrl");
		}
		SPSite val = new SPSite(viewUrl);
		currentWeb = val.OpenWeb();
		if (currentWeb != null)
		{
			try
			{
				SPView val2 = null;
				try
				{
					val2 = currentWeb.GetViewFromUrl(viewUrl);
				}
				catch (IndexOutOfRangeException)
				{
				}
				if (val2 == null)
				{
					list = GetSiteDirectoryList(currentWeb);
					if (list == null)
					{
						throw new LinksCheckerException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)7295), new object[1] { viewUrl }));
					}
					val2 = list.DefaultView;
					if (val2 == null)
					{
						throw new LinksCheckerException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)7296), new object[1] { viewUrl }));
					}
					ULS.SendTraceTag(926508408u, ULSCat.msoulscat_SPS_SiteDirectory, ULSTraceLevel.Verbose, "View not specified - using default view of SD list in web '{0}'", viewUrl);
				}
				else
				{
					list = val2.ParentList;
					if (list == null)
					{
						throw new LinksCheckerException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)7297), new object[1] { viewUrl }));
					}
				}
				return val2;
			}
			catch
			{
				currentWeb.Close();
				currentWeb = null;
				val.Close();
				val = null;
				throw;
			}
		}
		throw new LinksCheckerException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)7298), new object[1] { viewUrl }));
	}

	internal static string GetCaptureViewDisplayName(uint language)
	{
		return SPUtility.GetLocalizedString("$Resources:spscore,SitesList_CaptureViewName_Text;", (string)null, language);
	}

	internal static void GetSiteDirectoryListInfo(string siteDirUrl, out string listName, out string captureViewName)
	{
		XmlNode xmlNode = null;
		XmlNode xmlNode2 = null;
		listName = null;
		captureViewName = null;
		using (Microsoft.Office.Server.Security.SecurityContext.RevertToSelf())
		{
			using Lists lists = new Lists();
			lists.Credentials = CredentialCache.DefaultCredentials;
			lists.Url = StringUtils.ConcatUrls(siteDirUrl, "_vti_bin/lists.asmx");
			xmlNode2 = lists.GetListCollection();
		}
		if (xmlNode2 == null)
		{
			ULS.SendTraceTag(959934827u, ULSCat.msoulscat_SPS_SiteDirectory, ULSTraceLevel.High, "GetSiteDirectoryListInfo: Lists collection not found in site directory web: " + siteDirUrl);
			return;
		}
		string strB = 300.ToString(CultureInfo.InvariantCulture);
		XmlNodeList childNodes = xmlNode2.ChildNodes;
		foreach (XmlNode item in childNodes)
		{
			if (item.Attributes["ServerTemplate"] != null && string.Compare(item.Attributes["ServerTemplate"].Value, strB, StringComparison.OrdinalIgnoreCase) == 0)
			{
				if (item.Attributes["Title"] != null)
				{
					listName = item.Attributes["Title"].Value;
				}
				break;
			}
		}
		if (listName == null)
		{
			ULS.SendTraceTag(959934828u, ULSCat.msoulscat_SPS_SiteDirectory, ULSTraceLevel.High, "GetSiteDirectoryListInfo: site dir list not found in site directory web: " + siteDirUrl);
			return;
		}
		using (Microsoft.Office.Server.Security.SecurityContext.RevertToSelf())
		{
			using Webs webs = new Webs();
			webs.Credentials = CredentialCache.DefaultCredentials;
			webs.Url = StringUtils.ConcatUrls(siteDirUrl, "_vti_bin/webs.asmx");
			xmlNode = webs.GetWeb(siteDirUrl);
		}
		if (xmlNode == null)
		{
			ULS.SendTraceTag(959934829u, ULSCat.msoulscat_SPS_SiteDirectory, ULSTraceLevel.High, "GetSiteDirectoryListInfo: Site directory web not found: " + siteDirUrl);
			return;
		}
		if (xmlNode.Attributes["Language"] == null)
		{
			ULS.SendTraceTag(959934830u, ULSCat.msoulscat_SPS_SiteDirectory, ULSTraceLevel.High, "GetSiteDirectoryListInfo: Language attribute not found in site directory: " + siteDirUrl);
			return;
		}
		string value = xmlNode.Attributes["Language"].Value;
		if (string.IsNullOrEmpty(value))
		{
			ULS.SendTraceTag(959934831u, ULSCat.msoulscat_SPS_SiteDirectory, ULSTraceLevel.High, "GetSiteDirectoryListInfo: Language was not found for the site directory web: " + siteDirUrl);
			return;
		}
		uint language = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
		captureViewName = GetCaptureViewDisplayName(language);
		if (string.IsNullOrEmpty(captureViewName))
		{
			ULS.SendTraceTag(959934832u, ULSCat.msoulscat_SPS_SiteDirectory, ULSTraceLevel.High, "GetSiteDirectoryListInfo: Capture view not found in site directory: " + siteDirUrl);
		}
	}

	internal static string GetLocalSiteDirectoryLocation(SPWeb rootWeb)
	{
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Expected O, but got Unknown
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		if (rootWeb == null)
		{
			return string.Empty;
		}
		bool catchAccessDeniedException = SPSecurity.CatchAccessDeniedException;
		try
		{
			SPSecurity.CatchAccessDeniedException = false;
			if (!rootWeb.AllProperties.ContainsKey("DefaultSiteDirectorySiteId"))
			{
				return string.Empty;
			}
			string text = rootWeb.AllProperties["DefaultSiteDirectorySiteId"] as string;
			if (string.IsNullOrEmpty(text))
			{
				return string.Empty;
			}
			if (!rootWeb.AllProperties.ContainsKey("DefaultSiteDirectoryWebId"))
			{
				return string.Empty;
			}
			string text2 = rootWeb.AllProperties["DefaultSiteDirectoryWebId"] as string;
			if (string.IsNullOrEmpty(text2))
			{
				return string.Empty;
			}
			SPSite val = new SPSite(new Guid(text), rootWeb.Site.Zone);
			try
			{
				SPWeb val2 = val.OpenWeb(new Guid(text2));
				try
				{
					SPList siteDirectoryList = GetSiteDirectoryList(val2);
					if (siteDirectoryList == null)
					{
						return string.Empty;
					}
					SPBasePermissions val3 = (SPBasePermissions)7;
					if (!((SPSecurableObject)siteDirectoryList).DoesUserHavePermissions(val3))
					{
						return string.Empty;
					}
					return val2.ServerRelativeUrl;
				}
				finally
				{
					((IDisposable)val2)?.Dispose();
				}
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		}
		catch (FileNotFoundException)
		{
			return string.Empty;
		}
		catch (UnauthorizedAccessException)
		{
			return string.Empty;
		}
		finally
		{
			SPSecurity.CatchAccessDeniedException = catchAccessDeniedException;
		}
	}

	internal static void GetSiteDirectoryIds(string SiteDirectoryLoc, out Guid SiteId, out Guid WebId)
	{
		SiteId = Guid.Empty;
		WebId = Guid.Empty;
		if (string.IsNullOrEmpty(SiteDirectoryLoc))
		{
			return;
		}
		SPSite contextSite = SPControl.GetContextSite(HttpContext.Current);
		try
		{
			SPWeb val = contextSite.OpenWeb(HttpEncodingUtility.UrlPathDecode(SiteDirectoryLoc));
			try
			{
				SiteId = contextSite.ID;
				WebId = val.ID;
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		}
		catch (FileNotFoundException)
		{
		}
		catch (ArgumentException)
		{
		}
	}

	internal static string GetMasterSiteDirectoryLocation(PortalService PortalService)
	{
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Expected O, but got Unknown
		if ((SPPersistedObject)(object)PortalService == (SPPersistedObject)null)
		{
			return string.Empty;
		}
		if (string.IsNullOrEmpty(PortalService.MasterSiteDirectorySiteId))
		{
			return string.Empty;
		}
		string masterSiteDirectorySiteId = PortalService.MasterSiteDirectorySiteId;
		if (string.IsNullOrEmpty(masterSiteDirectorySiteId))
		{
			return string.Empty;
		}
		if (string.IsNullOrEmpty(PortalService.MasterSiteDirectoryWebId))
		{
			return string.Empty;
		}
		string masterSiteDirectoryWebId = PortalService.MasterSiteDirectoryWebId;
		if (string.IsNullOrEmpty(masterSiteDirectoryWebId))
		{
			return string.Empty;
		}
		try
		{
			SPSite contextSite = SPControl.GetContextSite(HttpContext.Current);
			SPSite val = new SPSite(new Guid(masterSiteDirectorySiteId), contextSite.Zone);
			try
			{
				SPWeb val2 = val.OpenWeb(new Guid(masterSiteDirectoryWebId));
				try
				{
					return val2.Url;
				}
				finally
				{
					((IDisposable)val2)?.Dispose();
				}
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		}
		catch (FileNotFoundException)
		{
			return string.Empty;
		}
	}

	internal static void GetCreateSiteLinkInformation(out string currentWebServerRelativeUrl, out bool allowSiteCollectionCreation, out bool enforceListingForSite, out SiteDirectoryEntryRequirements siteDirectoryEntryRequiements)
	{
		PortalSiteMapProvider webSiteMapProvider = PortalSiteMapProvider.WebSiteMapProvider;
		PortalSiteMapNode tryGetRootNode = webSiteMapProvider.TryGetRootNode;
		PortalWebSiteMapNode val = (PortalWebSiteMapNode)(object)((tryGetRootNode is PortalWebSiteMapNode) ? tryGetRootNode : null);
		SiteMapNode currentNode = ((SiteMapProvider)(object)webSiteMapProvider).CurrentNode;
		PortalWebSiteMapNode val2 = (PortalWebSiteMapNode)(object)((currentNode is PortalWebSiteMapNode) ? currentNode : null);
		SPWeb val3 = null;
		bool flag = false;
		bool flag2 = false;
		SiteDirectoryEntryRequirements siteDirectoryEntryRequirements = SiteDirectoryEntryRequirements.AllSiteDirectoryCatMandatory;
		currentWebServerRelativeUrl = string.Empty;
		if (val != null && val2 != null)
		{
			object value = null;
			flag = val.TryGetProperty((object)LocalSiteDirectoryConstants.AllowSiteCollectionCreation.ToString(), ref value) && Convert.ToBoolean(value, CultureInfo.InvariantCulture);
			object value2 = null;
			flag2 = val.TryGetProperty((object)LocalSiteDirectoryConstants.EnforceNewListingForSites.ToString(), ref value2) && Convert.ToBoolean(value2, CultureInfo.InvariantCulture);
			object obj = null;
			siteDirectoryEntryRequirements = (val.TryGetProperty((object)LocalSiteDirectoryConstants.SiteDirectoryEntryRequirements.ToString(), ref obj) ? ConvertSiteDirectoryEntryRequirementFromStringToEnum(obj as string) : SiteDirectoryEntryRequirements.AllSiteDirectoryCatMandatory);
			currentWebServerRelativeUrl = val2.ServerRelativeUrl;
		}
		else
		{
			SPSite contextSite = SPControl.GetContextSite(HttpContext.Current);
			if (contextSite != null)
			{
				val3 = contextSite.RootWeb;
			}
			if (val3 != null)
			{
				if (val3.AllProperties.ContainsKey(LocalSiteDirectoryConstants.AllowSiteCollectionCreation.ToString()))
				{
					flag = Convert.ToBoolean(val3.AllProperties[LocalSiteDirectoryConstants.AllowSiteCollectionCreation.ToString()], CultureInfo.InvariantCulture);
				}
				if (val3.AllProperties.ContainsKey(LocalSiteDirectoryConstants.EnforceNewListingForSites.ToString()))
				{
					flag2 = Convert.ToBoolean(val3.AllProperties[LocalSiteDirectoryConstants.EnforceNewListingForSites.ToString()], CultureInfo.InvariantCulture);
				}
				if (val3.AllProperties.ContainsKey(LocalSiteDirectoryConstants.SiteDirectoryEntryRequirements.ToString()))
				{
					siteDirectoryEntryRequirements = ConvertSiteDirectoryEntryRequirementFromStringToEnum(val3.AllProperties[LocalSiteDirectoryConstants.SiteDirectoryEntryRequirements.ToString()] as string);
				}
			}
			SPWeb contextWeb = SPControl.GetContextWeb(HttpContext.Current);
			if (contextWeb == null)
			{
				currentWebServerRelativeUrl = contextWeb.ServerRelativeUrl;
			}
		}
		allowSiteCollectionCreation = flag;
		enforceListingForSite = flag2;
		siteDirectoryEntryRequiements = siteDirectoryEntryRequirements;
	}

	private static SiteDirectoryEntryRequirements ConvertSiteDirectoryEntryRequirementFromStringToEnum(string EntryRequirement)
	{
		if (string.IsNullOrEmpty(EntryRequirement))
		{
			return SiteDirectoryEntryRequirements.SiteDirectoryCatsOptional;
		}
		if (EntryRequirement.Equals(SiteDirectoryEntryRequirements.AllSiteDirectoryCatMandatory.ToString(), StringComparison.OrdinalIgnoreCase))
		{
			return SiteDirectoryEntryRequirements.AllSiteDirectoryCatMandatory;
		}
		if (EntryRequirement.Equals(SiteDirectoryEntryRequirements.OneSiteDirectoryCatMandatory.ToString(), StringComparison.OrdinalIgnoreCase))
		{
			return SiteDirectoryEntryRequirements.OneSiteDirectoryCatMandatory;
		}
		return SiteDirectoryEntryRequirements.SiteDirectoryCatsOptional;
	}
}
