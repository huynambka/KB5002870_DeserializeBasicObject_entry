using System;
using System.Collections.Generic;
using System.Globalization;
using System.Web;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Utilities;

internal static class SPTouchAppHelper
{
	internal enum TouchAppMode
	{
		None,
		OneDrive,
		Sites,
		DocLibs,
		TeamSite,
		List,
		Sharing
	}

	internal static class TouchAppModeResolver
	{
		private static readonly Dictionary<string, TouchAppMode> PageToModeMap = new Dictionary<string, TouchAppMode>
		{
			{
				"MyDocs",
				TouchAppMode.OneDrive
			},
			{
				"RecentDocs",
				TouchAppMode.OneDrive
			},
			{
				"SiteDocs",
				TouchAppMode.OneDrive
			},
			{
				"SharedWithMeDocs",
				TouchAppMode.OneDrive
			},
			{
				"FollowedDocs",
				TouchAppMode.OneDrive
			},
			{
				"PromotedSites",
				TouchAppMode.Sites
			},
			{
				"FollowedSites",
				TouchAppMode.Sites
			}
		};

		public static TouchAppMode ResolveMode(HttpRequest request)
		{
			if (SPRequestParameterUtility.IsNotNull(request))
			{
				string value = SPRequestParameterUtility.GetValue<string>(request, ModeQueryParamKey);
				if (!string.IsNullOrEmpty(value) && Enum.TryParse<TouchAppMode>(value, ignoreCase: true, out var result))
				{
					return result;
				}
				string value2 = SPRequestParameterUtility.GetValue<string>(request, PageQueryParamKey);
				if (!string.IsNullOrEmpty(value2) && PageToModeMap.ContainsKey(value2))
				{
					return PageToModeMap[value2];
				}
				ULS.SendTraceTag(4772486u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "TouchApp: Unable to resolve Mode for request, URL was '{0}'", SPAlternateUrl.ContextUri);
			}
			else
			{
				ULS.SendTraceTag(4772487u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "TouchApp: Unable to resolve Mode for request. Request or QueryString was null");
			}
			return TouchAppMode.None;
		}
	}

	private class RedirectorVarCache
	{
		private SPWeb m_web;

		private HttpRequest m_request;

		private Uri m_contextUri;

		private SPView m_viewFromContextUri;

		private bool m_viewFromContextUriInit;

		public SPWeb Web => m_web;

		public HttpRequest Request => m_request;

		public Uri ContextUri
		{
			get
			{
				if (m_contextUri == null)
				{
					m_contextUri = SPAlternateUrl.ContextUri;
				}
				return m_contextUri;
			}
		}

		public SPView ViewFromContextUri
		{
			get
			{
				if (!m_viewFromContextUriInit)
				{
					m_viewFromContextUri = GetViewFromUri(Web, ContextUri);
					m_viewFromContextUriInit = true;
				}
				return m_viewFromContextUri;
			}
		}

		public RedirectorVarCache(SPWeb web, HttpRequest request)
		{
			m_web = web;
			m_request = request;
		}
	}

	private interface ITouchAppRedirector
	{
		TouchAppMode Mode { get; }

		bool IsActive(SPWeb web);

		string GetTouchAppUrl(RedirectorVarCache vars);

		string GetDesktopUrl(SPWeb web, string touchAppPage, string touchAppPath);
	}

	private class OneDriveModeRedirector : ITouchAppRedirector
	{
		private const string MyDocsPage = "MyDocs";

		private const string SiteDocsPage = "SiteDocs";

		private const string DefaultTouchAppPage = "MyDocs";

		private static readonly Dictionary<Tuple<SPListTemplateType, string>, string> SupportedBuckets = new Dictionary<Tuple<SPListTemplateType, string>, string>
		{
			{
				Tuple.Create(SPListTemplateType.MySiteDocumentLibrary, "51"),
				"MyDocs"
			},
			{
				Tuple.Create(SPListTemplateType.MySiteDocumentLibrary, "54"),
				"SharedWithMeDocs"
			},
			{
				Tuple.Create((SPListTemplateType)550, "1"),
				"FollowedDocs"
			}
		};

		private static readonly Dictionary<string, string> TouchAppPageToOneDrivePage = new Dictionary<string, string>
		{
			{ "MyDocs", "AllDocuments" },
			{ "RecentDocs", "AllDocuments" },
			{ "SiteDocs", "Social/SitesDocuments.aspx" },
			{ "SharedWithMeDocs", "SharedDocuments" },
			{ "FollowedDocs", "FollowedDocuments" }
		};

		public TouchAppMode Mode => TouchAppMode.OneDrive;

		public bool IsActive(SPWeb web)
		{
			return DoesMySiteWebBelongToCurrentUser(web);
		}

		public string GetTouchAppUrl(RedirectorVarCache vars)
		{
			string result = null;
			if (vars.Web.WebTemplate == "SPSPERS")
			{
				SPView viewFromContextUri = vars.ViewFromContextUri;
				if (viewFromContextUri != null)
				{
					Tuple<SPListTemplateType, string> key = Tuple.Create(viewFromContextUri.ParentList.BaseTemplate, viewFromContextUri.BaseViewID);
					ensureSiteDocsSupportedBucket();
					if (SupportedBuckets.ContainsKey(key))
					{
						string text = SupportedBuckets[key];
						result = GetTouchAppUrlForWebAndMode(vars.Web, Mode);
						result = SPMobileUtility.AppendQueryString(result, PageQueryParamKey, text);
						result = AppendPathQueryString(result, vars.Request, viewFromContextUri);
						ULS.SendTraceTag(3978763u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "Redirected a mobile client to TouchApp.aspx, landing page is '{0}'", text);
					}
				}
			}
			return result;
		}

		public string GetDesktopUrl(SPWeb web, string touchAppPage, string touchAppPath)
		{
			string text = null;
			if (string.IsNullOrEmpty(touchAppPage))
			{
				touchAppPage = "MyDocs";
			}
			if (touchAppPage == "MyDocs" && !string.IsNullOrEmpty(touchAppPath))
			{
				string str = string.Format(CultureInfo.InvariantCulture, "{0}/Documents/{1}", new object[2] { web.ServerRelativeUrl, touchAppPath });
				return string.Format(CultureInfo.InvariantCulture, "{0}/Documents/Forms/All.aspx?RootFolder={1}", new object[2]
				{
					web.ServerRelativeUrl,
					SPEncode.UrlEncodeAsUrl(str)
				});
			}
			if (TouchAppPageToOneDrivePage.ContainsKey(touchAppPage))
			{
				string text2 = TouchAppPageToOneDrivePage[touchAppPage];
				if (touchAppPage == "SiteDocs")
				{
					return web.GetFullUrlFromUrl(text2).ToString();
				}
				return getUrlFromMySiteRedirector(web, text2);
			}
			return web.Url;
		}

		private void ensureSiteDocsSupportedBucket()
		{
			Tuple<SPListTemplateType, string> key = Tuple.Create((SPListTemplateType)550, "3");
			if (IsDocLibsEverywhereFlightEnabled && !SupportedBuckets.ContainsKey(key))
			{
				SupportedBuckets.Add(key, "SiteDocs");
			}
		}

		private string getUrlFromMySiteRedirector(SPWeb web, string mySitePage)
		{
			string url = web.GetFullUrlFromUrl(SPUtility.GetLayoutsFolder(web) + "/mysite.aspx").ToString();
			return SPMobileUtility.AppendQueryString(url, "MySiteRedirect", mySitePage);
		}
	}

	private class SitesModeRedirector : ITouchAppRedirector
	{
		private static readonly Dictionary<Tuple<SPListTemplateType, string>, string> SupportedBuckets = new Dictionary<Tuple<SPListTemplateType, string>, string> { 
		{
			Tuple.Create((SPListTemplateType)550, "2"),
			"FollowedSites"
		} };

		public TouchAppMode Mode => TouchAppMode.Sites;

		public bool IsActive(SPWeb web)
		{
			return DoesMySiteWebBelongToCurrentUser(web);
		}

		public string GetTouchAppUrl(RedirectorVarCache vars)
		{
			string result = null;
			if (vars.Web.WebTemplate == "SPSPERS")
			{
				SPView viewFromContextUri = vars.ViewFromContextUri;
				if (viewFromContextUri != null)
				{
					Tuple<SPListTemplateType, string> key = Tuple.Create(viewFromContextUri.ParentList.BaseTemplate, viewFromContextUri.BaseViewID);
					if (SupportedBuckets.ContainsKey(key))
					{
						string text = SupportedBuckets[key];
						result = GetTouchAppUrlForWebAndMode(vars.Web, Mode);
						result = SPMobileUtility.AppendQueryString(result, PageQueryParamKey, text);
						ULS.SendTraceTag(4772488u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "Redirected a mobile client to TouchApp.aspx, landing page is '{0}'", text);
					}
				}
			}
			return result;
		}

		public string GetDesktopUrl(SPWeb web, string touchAppPage, string touchAppPath)
		{
			string text = null;
			text = web.GetFullUrlFromUrl(SPUtility.GetLayoutsFolder(web) + "/mysite.aspx").ToString();
			return SPMobileUtility.AppendQueryString(text, "MySiteRedirect", "AllSites");
		}
	}

	private class DocLibsModeRedirector : ITouchAppRedirector
	{
		public TouchAppMode Mode => TouchAppMode.DocLibs;

		public bool IsActive(SPWeb web)
		{
			if (!IsDocLibsEverywhereFlightEnabled)
			{
				return false;
			}
			if (!IsMobileFeatureTurnedOn(web))
			{
				return false;
			}
			return true;
		}

		public string GetTouchAppUrl(RedirectorVarCache vars)
		{
			string result = null;
			SPView viewFromContextUri = vars.ViewFromContextUri;
			if (viewFromContextUri != null && viewFromContextUri.ParentList.BaseTemplate == SPListTemplateType.DocumentLibrary && !IsContextUriOnHomePage(vars))
			{
				result = GetTouchAppUrlForWebAndMode(vars.Web, Mode);
				result = SPMobileUtility.AppendQueryString(result, PageQueryParamKey, viewFromContextUri.ParentList.InternalName);
				result = AppendPathQueryString(result, vars.Request, viewFromContextUri);
				ULS.SendTraceTag(4772489u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "Redirected a mobile client to TouchApp.aspx, Mode: {0}", Mode.ToString());
			}
			return result;
		}

		public string GetDesktopUrl(SPWeb web, string touchAppPage, string touchAppPath)
		{
			string text = null;
			if (!string.IsNullOrEmpty(touchAppPage))
			{
				try
				{
					SPList sPList = web.Lists[new Guid(touchAppPage)];
					text = sPList.DefaultViewUrl;
					if (!string.IsNullOrEmpty(touchAppPath))
					{
						string str = string.Format(CultureInfo.InvariantCulture, "{0}/{1}", new object[2]
						{
							sPList.RootFolder.ServerRelativeUrl,
							touchAppPath
						});
						text = string.Format(CultureInfo.InvariantCulture, "{0}?RootFolder={1}", new object[2]
						{
							text,
							SPEncode.UrlEncodeAsUrl(str)
						});
					}
				}
				catch (SPException)
				{
				}
				catch (ArgumentException)
				{
				}
				catch (Exception)
				{
				}
			}
			if (string.IsNullOrEmpty(text))
			{
				text = web.Url;
			}
			return text;
		}
	}

	private class TeamSiteModeRedirector : ITouchAppRedirector
	{
		public TouchAppMode Mode => TouchAppMode.TeamSite;

		public bool IsActive(SPWeb web)
		{
			if (!IsTeamSiteTouchAppFlightEnabled)
			{
				return false;
			}
			if (!IsMobileFeatureTurnedOn(web))
			{
				return false;
			}
			if (!(web.WebTemplate == "STS"))
			{
				return web.WebTemplate == "GROUP";
			}
			return true;
		}

		public string GetTouchAppUrl(RedirectorVarCache vars)
		{
			string result = null;
			if ((vars.Web.WebTemplate == "STS" || vars.Web.WebTemplate == "GROUP") && IsContextUriOnHomePage(vars))
			{
				result = GetTouchAppUrlForWebAndMode(vars.Web, Mode);
				result = SPMobileUtility.AppendQueryString(result, "Page", "ListOfLists");
				ULS.SendTraceTag(4839497u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "Redirected a mobile client to TouchApp.aspx, landing page is teamsite homepage");
			}
			return result;
		}

		public string GetDesktopUrl(SPWeb web, string touchAppPage, string touchAppPath)
		{
			string text = null;
			return web.Url;
		}
	}

	private class ListModeRedirector : ITouchAppRedirector
	{
		public TouchAppMode Mode => TouchAppMode.List;

		public bool IsActive(SPWeb web)
		{
			if (!IsListModeFlightEnabled)
			{
				return false;
			}
			if (!IsMobileFeatureTurnedOn(web))
			{
				return false;
			}
			return true;
		}

		public string GetTouchAppUrl(RedirectorVarCache vars)
		{
			string result = null;
			SPView viewFromContextUri = vars.ViewFromContextUri;
			if (IsListViewSupportedByTouchApp(viewFromContextUri))
			{
				string keyValue = viewFromContextUri.ParentList.InternalName + "|" + viewFromContextUri.ID.ToString("B");
				result = GetTouchAppUrlForWebAndMode(vars.Web, Mode);
				result = SPMobileUtility.AppendQueryString(result, PageQueryParamKey, keyValue);
				result = AppendPathQueryString(result, vars.Request, viewFromContextUri);
				ULS.SendTraceTag(5646026u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "Redirected a mobile client to TouchApp.aspx, Mode: {0}", Mode.ToString());
			}
			return result;
		}

		public string GetDesktopUrl(SPWeb web, string touchAppPage, string touchAppPath)
		{
			string text = null;
			if (!string.IsNullOrEmpty(touchAppPage))
			{
				try
				{
					if (TryParseListModePageValue(touchAppPage, out var listID, out var viewID))
					{
						SPList sPList = web.Lists[listID];
						SPView sPView = ((viewID == Guid.Empty) ? sPList.DefaultView : sPList.Views[viewID]);
						text = sPView.ServerRelativeUrl;
						if (!string.IsNullOrEmpty(touchAppPath))
						{
							string str = string.Format(CultureInfo.InvariantCulture, "{0}/{1}", new object[2]
							{
								sPList.RootFolder.ServerRelativeUrl,
								touchAppPath
							});
							text = string.Format(CultureInfo.InvariantCulture, "{0}?RootFolder={1}", new object[2]
							{
								text,
								SPEncode.UrlEncodeAsUrl(str)
							});
						}
					}
				}
				catch (SPException)
				{
				}
				catch (ArgumentException)
				{
				}
				catch (Exception)
				{
				}
			}
			if (string.IsNullOrEmpty(text))
			{
				text = web.Url;
			}
			return text;
		}
	}

	private class SharingModeRedirector : ITouchAppRedirector
	{
		public TouchAppMode Mode => TouchAppMode.Sharing;

		public bool IsActive(SPWeb web)
		{
			return true;
		}

		public string GetTouchAppUrl(RedirectorVarCache vars)
		{
			return null;
		}

		public string GetDesktopUrl(SPWeb web, string touchAppPage, string touchAppPath)
		{
			return null;
		}
	}

	private static readonly List<ITouchAppRedirector> TouchAppRedirectors = new List<ITouchAppRedirector>
	{
		new OneDriveModeRedirector(),
		new SitesModeRedirector(),
		new DocLibsModeRedirector(),
		new TeamSiteModeRedirector(),
		new ListModeRedirector(),
		new SharingModeRedirector()
	};

	internal static readonly string ModeQueryParamKey = "Mode";

	internal static readonly string PageQueryParamKey = "Page";

	internal static readonly string PathQueryParamKey = "Path";

	private static readonly SPListTemplateType[] SupportedListTypes = new SPListTemplateType[3]
	{
		SPListTemplateType.GenericList,
		SPListTemplateType.Tasks,
		SPListTemplateType.TasksWithTimelineAndHierarchy
	};

	internal static bool IsDocLibsEverywhereFlightEnabled => VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.TouchAppDocLibsMode);

	internal static bool IsTeamSiteTouchAppFlightEnabled => VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.TouchAppTeamSiteMode);

	internal static bool IsListModeFlightEnabled => VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.TouchAppListMode);

	internal static bool IsDocCreationFlightEnabled => VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.TouchAppDocCreation);

	internal static bool IsSLVFlightEnabled => VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.TouchAppSLV);

	internal static bool IsOneDriveSortingFlightEnabled => VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.TouchAppOneDriveSorting);

	internal static bool IsOneDriveSearchFlightEnabled => VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.TouchAppOneDriveSearch);

	internal static bool IsFolderCreationFlightEnabled
	{
		get
		{
			if (IsDocCreationFlightEnabled)
			{
				return VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.TouchAppFolderCreation);
			}
			return false;
		}
	}

	internal static bool IsUploadFileFlightEnabled
	{
		get
		{
			if (IsDocCreationFlightEnabled)
			{
				return VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.TouchAppUploadFile);
			}
			return false;
		}
	}

	internal static bool IsDisableRecentPivotFlightEnabled => VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.TouchAppDisableRecentPivot);

	internal static bool IsMobileFeatureTurnedOn(SPWeb web)
	{
		bool flag = false;
		return web != null && SPMobileUtility.IsAutoMobileBrowserRedirectActive(web);
	}

	internal static string GetTouchAppUrl(SPWeb web, HttpRequest request)
	{
		string text = null;
		if (web != null && DoesCurrentUserHavePermissionsForTouchApp(web))
		{
			RedirectorVarCache redirectorVarCache = new RedirectorVarCache(web, request);
			Uri contextUri = redirectorVarCache.ContextUri;
			if (contextUri.AbsolutePath.EndsWith("touchapp.aspx", StringComparison.OrdinalIgnoreCase))
			{
				return contextUri.ToString();
			}
			for (int i = 0; i < TouchAppRedirectors.Count; i++)
			{
				if (TouchAppRedirectors[i].IsActive(web))
				{
					text = TouchAppRedirectors[i].GetTouchAppUrl(redirectorVarCache);
					if (!string.IsNullOrEmpty(text))
					{
						break;
					}
				}
			}
		}
		return text;
	}

	internal static string GetDesktopUrlFromTouchAppPage(SPWeb web, TouchAppMode touchAppMode, string touchAppPage, string touchAppPath)
	{
		if (touchAppMode != TouchAppMode.None)
		{
			foreach (ITouchAppRedirector touchAppRedirector in TouchAppRedirectors)
			{
				if (touchAppRedirector.Mode == touchAppMode)
				{
					return touchAppRedirector.GetDesktopUrl(web, touchAppPage, touchAppPath);
				}
			}
		}
		return web.Url;
	}

	internal static bool IsTouchAppModeActive(TouchAppMode touchAppMode, SPWeb web)
	{
		if (touchAppMode != TouchAppMode.None)
		{
			foreach (ITouchAppRedirector touchAppRedirector in TouchAppRedirectors)
			{
				if (touchAppRedirector.Mode == touchAppMode)
				{
					return touchAppRedirector.IsActive(web);
				}
			}
		}
		return false;
	}

	internal static bool IsListViewSupportedByTouchApp(SPView view)
	{
		if (view == null || view.ParentList == null)
		{
			return false;
		}
		if (Array.IndexOf(SupportedListTypes, view.ParentList.BaseTemplate) == -1)
		{
			return false;
		}
		if (view.Hidden)
		{
			return false;
		}
		if (view.JSLink != "clienttemplates.js" || !string.IsNullOrEmpty(view.JS))
		{
			return false;
		}
		if (view.IsGroupRender)
		{
			return false;
		}
		return true;
	}

	internal static bool IsClientSupportedByTouchApp(HttpContext context, SPWeb web)
	{
		if (web == null)
		{
			return false;
		}
		bool flag = SPMobileUtility.IsMobilePageRequest(context, context.Request.Browser);
		if (!flag)
		{
			string text = SPRequestParameterUtility.GetValue<string>(context.Request, "Mobile");
			if (text == null)
			{
				text = SPMobileUtility.GetSPMobileCookieValue(context, "mobile");
			}
			if (text != "0" && IsUserAgentSupportedByTouchApp(context))
			{
				flag = true;
			}
		}
		return flag;
	}

	internal static bool IsUserAgentSupportedByTouchApp(HttpContext context)
	{
		if (context == null || context.Request == null || context.Request.UserAgent == null || context.Request.Browser == null)
		{
			return false;
		}
		bool flag = SPMobileUtility.AutoRedirectionEnabled(context.Request.Browser);
		if (!flag)
		{
			string userAgent = context.Request.UserAgent;
			if (userAgent.Contains("iPad") || userAgent.Contains("Android") || (userAgent.Contains("Trident") && userAgent.Contains("ARM") && !userAgent.Contains("WPDesktop")))
			{
				flag = true;
			}
		}
		return flag;
	}

	internal static string EncodeListModePageValue(SPList list, SPView view = null)
	{
		if (list == null)
		{
			throw new ArgumentNullException("list");
		}
		string text = list.InternalName;
		if (view != null)
		{
			text += "|";
			text += view.ID;
		}
		return text;
	}

	internal static bool TryParseListModePageValue(string pageValue, out Guid listID, out Guid viewID)
	{
		bool result = false;
		listID = Guid.Empty;
		viewID = Guid.Empty;
		if (!string.IsNullOrEmpty(pageValue))
		{
			string[] array = pageValue.Split('|');
			if (array.Length == 1)
			{
				if (Guid.TryParse(array[0], out listID))
				{
					result = true;
				}
			}
			else if (array.Length == 2 && Guid.TryParse(array[0], out listID) && Guid.TryParse(array[1], out viewID))
			{
				result = true;
			}
		}
		return result;
	}

	private static string GetTouchAppUrlForWebAndMode(SPWeb web, TouchAppMode mode)
	{
		string url = web.GetFullUrlFromUrl(SPUtility.GetLayoutsFolder(web) + "/touchapp.aspx").ToString();
		return SPMobileUtility.AppendQueryString(url, ModeQueryParamKey, mode.ToString());
	}

	private static SPView GetViewFromUri(SPWeb web, Uri contextUri)
	{
		SPView result = null;
		try
		{
			result = web.GetViewFromUrl(contextUri.AbsolutePath);
		}
		catch (SPException)
		{
		}
		catch (ArgumentException)
		{
		}
		return result;
	}

	private static string AppendPathQueryString(string result, HttpRequest request, SPView view)
	{
		string value = SPRequestParameterUtility.GetValue<string>(request, "RootFolder");
		if (!string.IsNullOrEmpty(value))
		{
			string rootFolderUrl = view.ParentList.RootFolderUrl;
			if (value.Length > rootFolderUrl.Length && value.StartsWith(rootFolderUrl, StringComparison.OrdinalIgnoreCase))
			{
				value = value.Substring(rootFolderUrl.Length + 1);
				if (!string.IsNullOrEmpty(value))
				{
					result = SPMobileUtility.AppendQueryString(result, PathQueryParamKey, value);
				}
			}
		}
		return result;
	}

	private static bool IsContextUriOnHomePage(RedirectorVarCache vars)
	{
		bool flag = SPContext.Current != null && SPContext.Current.IsWebWelcomePage;
		Uri uri = new Uri(vars.Web.Url);
		Uri uri2 = new Uri(vars.Web.Url + "/");
		Uri fullUrlFromUrl = vars.Web.GetFullUrlFromUrl("default.aspx");
		if (!flag && Uri.Compare(vars.ContextUri, uri, UriComponents.Path, UriFormat.Unescaped, StringComparison.OrdinalIgnoreCase) != 0 && Uri.Compare(vars.ContextUri, uri2, UriComponents.Path, UriFormat.Unescaped, StringComparison.OrdinalIgnoreCase) != 0)
		{
			return Uri.Compare(vars.ContextUri, fullUrlFromUrl, UriComponents.Path, UriFormat.Unescaped, StringComparison.OrdinalIgnoreCase) == 0;
		}
		return true;
	}

	private static bool DoesMySiteWebBelongToCurrentUser(SPWeb web)
	{
		if (web == null)
		{
			return false;
		}
		bool flag = web.WebTemplate == "SPSPERS";
		bool result = web.CurrentUser != null && web.CurrentUser.IsSiteAdmin;
		if (flag)
		{
			return result;
		}
		return false;
	}

	private static bool DoesCurrentUserHavePermissionsForTouchApp(SPWeb web)
	{
		if (web == null)
		{
			return false;
		}
		using (new SPSecurity.GrantAdditionalPermissionsInScope(SPBasePermissions.EnumeratePermissions))
		{
			return web.DoesUserHavePermissions(LayoutsPageBase.DefaultLayoutsRights);
		}
	}
}
