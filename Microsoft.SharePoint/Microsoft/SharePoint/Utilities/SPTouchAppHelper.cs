using System;
using System.Collections.Generic;
using System.Globalization;
using System.Web;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x020020FF RID: 8447
	internal static class SPTouchAppHelper
	{
		// Token: 0x1700638C RID: 25484
		// (get) Token: 0x06014BE9 RID: 84969 RVA: 0x007FFE4C File Offset: 0x007FE04C
		internal static bool IsDocLibsEverywhereFlightEnabled
		{
			get
			{
				return VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.TouchAppDocLibsMode);
			}
		}

		// Token: 0x1700638D RID: 25485
		// (get) Token: 0x06014BEA RID: 84970 RVA: 0x007FFE5D File Offset: 0x007FE05D
		internal static bool IsTeamSiteTouchAppFlightEnabled
		{
			get
			{
				return VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.TouchAppTeamSiteMode);
			}
		}

		// Token: 0x06014BEB RID: 84971 RVA: 0x007FFE70 File Offset: 0x007FE070
		internal static bool IsMobileFeatureTurnedOn(SPWeb web)
		{
			return web != null && SPMobileUtility.IsAutoMobileBrowserRedirectActive(web);
		}

		// Token: 0x1700638E RID: 25486
		// (get) Token: 0x06014BEC RID: 84972 RVA: 0x007FFE8D File Offset: 0x007FE08D
		internal static bool IsListModeFlightEnabled
		{
			get
			{
				return VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.TouchAppListMode);
			}
		}

		// Token: 0x1700638F RID: 25487
		// (get) Token: 0x06014BED RID: 84973 RVA: 0x007FFE9E File Offset: 0x007FE09E
		internal static bool IsDocCreationFlightEnabled
		{
			get
			{
				return VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.TouchAppDocCreation);
			}
		}

		// Token: 0x17006390 RID: 25488
		// (get) Token: 0x06014BEE RID: 84974 RVA: 0x007FFEAF File Offset: 0x007FE0AF
		internal static bool IsSLVFlightEnabled
		{
			get
			{
				return VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.TouchAppSLV);
			}
		}

		// Token: 0x17006391 RID: 25489
		// (get) Token: 0x06014BEF RID: 84975 RVA: 0x007FFEC0 File Offset: 0x007FE0C0
		internal static bool IsOneDriveSortingFlightEnabled
		{
			get
			{
				return VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.TouchAppOneDriveSorting);
			}
		}

		// Token: 0x17006392 RID: 25490
		// (get) Token: 0x06014BF0 RID: 84976 RVA: 0x007FFED1 File Offset: 0x007FE0D1
		internal static bool IsOneDriveSearchFlightEnabled
		{
			get
			{
				return VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.TouchAppOneDriveSearch);
			}
		}

		// Token: 0x17006393 RID: 25491
		// (get) Token: 0x06014BF1 RID: 84977 RVA: 0x007FFEE2 File Offset: 0x007FE0E2
		internal static bool IsFolderCreationFlightEnabled
		{
			get
			{
				return SPTouchAppHelper.IsDocCreationFlightEnabled && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.TouchAppFolderCreation);
			}
		}

		// Token: 0x17006394 RID: 25492
		// (get) Token: 0x06014BF2 RID: 84978 RVA: 0x007FFEFC File Offset: 0x007FE0FC
		internal static bool IsUploadFileFlightEnabled
		{
			get
			{
				return SPTouchAppHelper.IsDocCreationFlightEnabled && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.TouchAppUploadFile);
			}
		}

		// Token: 0x17006395 RID: 25493
		// (get) Token: 0x06014BF3 RID: 84979 RVA: 0x007FFF16 File Offset: 0x007FE116
		internal static bool IsDisableRecentPivotFlightEnabled
		{
			get
			{
				return VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.TouchAppDisableRecentPivot);
			}
		}

		// Token: 0x06014BF4 RID: 84980 RVA: 0x007FFF28 File Offset: 0x007FE128
		internal static string GetTouchAppUrl(SPWeb web, HttpRequest request)
		{
			string text = null;
			if (web != null && SPTouchAppHelper.DoesCurrentUserHavePermissionsForTouchApp(web))
			{
				SPTouchAppHelper.RedirectorVarCache redirectorVarCache = new SPTouchAppHelper.RedirectorVarCache(web, request);
				Uri contextUri = redirectorVarCache.ContextUri;
				if (contextUri.AbsolutePath.EndsWith("touchapp.aspx", StringComparison.OrdinalIgnoreCase))
				{
					return contextUri.ToString();
				}
				for (int i = 0; i < SPTouchAppHelper.TouchAppRedirectors.Count; i++)
				{
					if (SPTouchAppHelper.TouchAppRedirectors[i].IsActive(web))
					{
						text = SPTouchAppHelper.TouchAppRedirectors[i].GetTouchAppUrl(redirectorVarCache);
						if (!string.IsNullOrEmpty(text))
						{
							break;
						}
					}
				}
			}
			return text;
		}

		// Token: 0x06014BF5 RID: 84981 RVA: 0x007FFFB0 File Offset: 0x007FE1B0
		internal static string GetDesktopUrlFromTouchAppPage(SPWeb web, SPTouchAppHelper.TouchAppMode touchAppMode, string touchAppPage, string touchAppPath)
		{
			if (touchAppMode != SPTouchAppHelper.TouchAppMode.None)
			{
				foreach (SPTouchAppHelper.ITouchAppRedirector touchAppRedirector in SPTouchAppHelper.TouchAppRedirectors)
				{
					if (touchAppRedirector.Mode == touchAppMode)
					{
						return touchAppRedirector.GetDesktopUrl(web, touchAppPage, touchAppPath);
					}
				}
			}
			return web.Url;
		}

		// Token: 0x06014BF6 RID: 84982 RVA: 0x0080001C File Offset: 0x007FE21C
		internal static bool IsTouchAppModeActive(SPTouchAppHelper.TouchAppMode touchAppMode, SPWeb web)
		{
			if (touchAppMode != SPTouchAppHelper.TouchAppMode.None)
			{
				foreach (SPTouchAppHelper.ITouchAppRedirector touchAppRedirector in SPTouchAppHelper.TouchAppRedirectors)
				{
					if (touchAppRedirector.Mode == touchAppMode)
					{
						return touchAppRedirector.IsActive(web);
					}
				}
				return false;
			}
			return false;
		}

		// Token: 0x06014BF7 RID: 84983 RVA: 0x00800080 File Offset: 0x007FE280
		internal static bool IsListViewSupportedByTouchApp(SPView view)
		{
			return view != null && view.ParentList != null && Array.IndexOf<SPListTemplateType>(SPTouchAppHelper.SupportedListTypes, view.ParentList.BaseTemplate) != -1 && !view.Hidden && !(view.JSLink != "clienttemplates.js") && string.IsNullOrEmpty(view.JS) && !view.IsGroupRender;
		}

		// Token: 0x06014BF8 RID: 84984 RVA: 0x008000EC File Offset: 0x007FE2EC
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
				if (text != "0" && SPTouchAppHelper.IsUserAgentSupportedByTouchApp(context))
				{
					flag = true;
				}
			}
			return flag;
		}

		// Token: 0x06014BF9 RID: 84985 RVA: 0x0080014C File Offset: 0x007FE34C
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

		// Token: 0x06014BFA RID: 84986 RVA: 0x008001E4 File Offset: 0x007FE3E4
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

		// Token: 0x06014BFB RID: 84987 RVA: 0x00800228 File Offset: 0x007FE428
		internal static bool TryParseListModePageValue(string pageValue, out Guid listID, out Guid viewID)
		{
			bool flag = false;
			listID = Guid.Empty;
			viewID = Guid.Empty;
			if (!string.IsNullOrEmpty(pageValue))
			{
				string[] array = pageValue.Split(new char[] { '|' });
				if (array.Length == 1)
				{
					if (Guid.TryParse(array[0], out listID))
					{
						flag = true;
					}
				}
				else if (array.Length == 2 && Guid.TryParse(array[0], out listID) && Guid.TryParse(array[1], out viewID))
				{
					flag = true;
				}
			}
			return flag;
		}

		// Token: 0x06014BFC RID: 84988 RVA: 0x008002A0 File Offset: 0x007FE4A0
		private static string GetTouchAppUrlForWebAndMode(SPWeb web, SPTouchAppHelper.TouchAppMode mode)
		{
			string text = web.GetFullUrlFromUrl(SPUtility.GetLayoutsFolder(web) + "/touchapp.aspx").ToString();
			return SPMobileUtility.AppendQueryString(text, SPTouchAppHelper.ModeQueryParamKey, mode.ToString());
		}

		// Token: 0x06014BFD RID: 84989 RVA: 0x008002E4 File Offset: 0x007FE4E4
		private static SPView GetViewFromUri(SPWeb web, Uri contextUri)
		{
			SPView spview = null;
			try
			{
				spview = web.GetViewFromUrl(contextUri.AbsolutePath);
			}
			catch (SPException)
			{
			}
			catch (ArgumentException)
			{
			}
			return spview;
		}

		// Token: 0x06014BFE RID: 84990 RVA: 0x00800328 File Offset: 0x007FE528
		private static string AppendPathQueryString(string result, HttpRequest request, SPView view)
		{
			string text = SPRequestParameterUtility.GetValue<string>(request, "RootFolder");
			if (!string.IsNullOrEmpty(text))
			{
				string rootFolderUrl = view.ParentList.RootFolderUrl;
				if (text.Length > rootFolderUrl.Length && text.StartsWith(rootFolderUrl, StringComparison.OrdinalIgnoreCase))
				{
					text = text.Substring(rootFolderUrl.Length + 1);
					if (!string.IsNullOrEmpty(text))
					{
						result = SPMobileUtility.AppendQueryString(result, SPTouchAppHelper.PathQueryParamKey, text);
					}
				}
			}
			return result;
		}

		// Token: 0x06014BFF RID: 84991 RVA: 0x00800394 File Offset: 0x007FE594
		private static bool IsContextUriOnHomePage(SPTouchAppHelper.RedirectorVarCache vars)
		{
			bool flag = SPContext.Current != null && SPContext.Current.IsWebWelcomePage;
			Uri uri = new Uri(vars.Web.Url);
			Uri uri2 = new Uri(vars.Web.Url + "/");
			Uri fullUrlFromUrl = vars.Web.GetFullUrlFromUrl("default.aspx");
			return flag || Uri.Compare(vars.ContextUri, uri, UriComponents.Path, UriFormat.Unescaped, StringComparison.OrdinalIgnoreCase) == 0 || Uri.Compare(vars.ContextUri, uri2, UriComponents.Path, UriFormat.Unescaped, StringComparison.OrdinalIgnoreCase) == 0 || Uri.Compare(vars.ContextUri, fullUrlFromUrl, UriComponents.Path, UriFormat.Unescaped, StringComparison.OrdinalIgnoreCase) == 0;
		}

		// Token: 0x06014C00 RID: 84992 RVA: 0x00800430 File Offset: 0x007FE630
		private static bool DoesMySiteWebBelongToCurrentUser(SPWeb web)
		{
			if (web == null)
			{
				return false;
			}
			bool flag = web.WebTemplate == "SPSPERS";
			bool flag2 = web.CurrentUser != null && web.CurrentUser.IsSiteAdmin;
			return flag && flag2;
		}

		// Token: 0x06014C01 RID: 84993 RVA: 0x00800470 File Offset: 0x007FE670
		private static bool DoesCurrentUserHavePermissionsForTouchApp(SPWeb web)
		{
			if (web == null)
			{
				return false;
			}
			bool flag;
			using (new SPSecurity.GrantAdditionalPermissionsInScope(SPBasePermissions.EnumeratePermissions))
			{
				flag = web.DoesUserHavePermissions(LayoutsPageBase.DefaultLayoutsRights);
			}
			return flag;
		}

		// Token: 0x0400D7ED RID: 55277
		private static readonly List<SPTouchAppHelper.ITouchAppRedirector> TouchAppRedirectors = new List<SPTouchAppHelper.ITouchAppRedirector>
		{
			new SPTouchAppHelper.OneDriveModeRedirector(),
			new SPTouchAppHelper.SitesModeRedirector(),
			new SPTouchAppHelper.DocLibsModeRedirector(),
			new SPTouchAppHelper.TeamSiteModeRedirector(),
			new SPTouchAppHelper.ListModeRedirector(),
			new SPTouchAppHelper.SharingModeRedirector()
		};

		// Token: 0x0400D7EE RID: 55278
		internal static readonly string ModeQueryParamKey = "Mode";

		// Token: 0x0400D7EF RID: 55279
		internal static readonly string PageQueryParamKey = "Page";

		// Token: 0x0400D7F0 RID: 55280
		internal static readonly string PathQueryParamKey = "Path";

		// Token: 0x0400D7F1 RID: 55281
		private static readonly SPListTemplateType[] SupportedListTypes = new SPListTemplateType[]
		{
			SPListTemplateType.GenericList,
			SPListTemplateType.Tasks,
			SPListTemplateType.TasksWithTimelineAndHierarchy
		};

		// Token: 0x02002100 RID: 8448
		internal enum TouchAppMode
		{
			// Token: 0x0400D7F3 RID: 55283
			None,
			// Token: 0x0400D7F4 RID: 55284
			OneDrive,
			// Token: 0x0400D7F5 RID: 55285
			Sites,
			// Token: 0x0400D7F6 RID: 55286
			DocLibs,
			// Token: 0x0400D7F7 RID: 55287
			TeamSite,
			// Token: 0x0400D7F8 RID: 55288
			List,
			// Token: 0x0400D7F9 RID: 55289
			Sharing
		}

		// Token: 0x02002101 RID: 8449
		internal static class TouchAppModeResolver
		{
			// Token: 0x06014C03 RID: 84995 RVA: 0x00800554 File Offset: 0x007FE754
			public static SPTouchAppHelper.TouchAppMode ResolveMode(HttpRequest request)
			{
				if (SPRequestParameterUtility.IsNotNull(request))
				{
					string value = SPRequestParameterUtility.GetValue<string>(request, SPTouchAppHelper.ModeQueryParamKey);
					SPTouchAppHelper.TouchAppMode touchAppMode;
					if (!string.IsNullOrEmpty(value) && Enum.TryParse<SPTouchAppHelper.TouchAppMode>(value, true, out touchAppMode))
					{
						return touchAppMode;
					}
					string value2 = SPRequestParameterUtility.GetValue<string>(request, SPTouchAppHelper.PageQueryParamKey);
					if (!string.IsNullOrEmpty(value2) && SPTouchAppHelper.TouchAppModeResolver.PageToModeMap.ContainsKey(value2))
					{
						return SPTouchAppHelper.TouchAppModeResolver.PageToModeMap[value2];
					}
					ULS.SendTraceTag(4772486U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "TouchApp: Unable to resolve Mode for request, URL was '{0}'", new object[] { SPAlternateUrl.ContextUri });
				}
				else
				{
					ULS.SendTraceTag(4772487U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "TouchApp: Unable to resolve Mode for request. Request or QueryString was null");
				}
				return SPTouchAppHelper.TouchAppMode.None;
			}

			// Token: 0x0400D7FA RID: 55290
			private static readonly Dictionary<string, SPTouchAppHelper.TouchAppMode> PageToModeMap = new Dictionary<string, SPTouchAppHelper.TouchAppMode>
			{
				{
					"MyDocs",
					SPTouchAppHelper.TouchAppMode.OneDrive
				},
				{
					"RecentDocs",
					SPTouchAppHelper.TouchAppMode.OneDrive
				},
				{
					"SiteDocs",
					SPTouchAppHelper.TouchAppMode.OneDrive
				},
				{
					"SharedWithMeDocs",
					SPTouchAppHelper.TouchAppMode.OneDrive
				},
				{
					"FollowedDocs",
					SPTouchAppHelper.TouchAppMode.OneDrive
				},
				{
					"PromotedSites",
					SPTouchAppHelper.TouchAppMode.Sites
				},
				{
					"FollowedSites",
					SPTouchAppHelper.TouchAppMode.Sites
				}
			};
		}

		// Token: 0x02002102 RID: 8450
		private class RedirectorVarCache
		{
			// Token: 0x17006396 RID: 25494
			// (get) Token: 0x06014C05 RID: 84997 RVA: 0x00800665 File Offset: 0x007FE865
			public SPWeb Web
			{
				get
				{
					return this.m_web;
				}
			}

			// Token: 0x17006397 RID: 25495
			// (get) Token: 0x06014C06 RID: 84998 RVA: 0x0080066D File Offset: 0x007FE86D
			public HttpRequest Request
			{
				get
				{
					return this.m_request;
				}
			}

			// Token: 0x17006398 RID: 25496
			// (get) Token: 0x06014C07 RID: 84999 RVA: 0x00800675 File Offset: 0x007FE875
			public Uri ContextUri
			{
				get
				{
					if (this.m_contextUri == null)
					{
						this.m_contextUri = SPAlternateUrl.ContextUri;
					}
					return this.m_contextUri;
				}
			}

			// Token: 0x17006399 RID: 25497
			// (get) Token: 0x06014C08 RID: 85000 RVA: 0x00800696 File Offset: 0x007FE896
			public SPView ViewFromContextUri
			{
				get
				{
					if (!this.m_viewFromContextUriInit)
					{
						this.m_viewFromContextUri = SPTouchAppHelper.GetViewFromUri(this.Web, this.ContextUri);
						this.m_viewFromContextUriInit = true;
					}
					return this.m_viewFromContextUri;
				}
			}

			// Token: 0x06014C09 RID: 85001 RVA: 0x008006C4 File Offset: 0x007FE8C4
			public RedirectorVarCache(SPWeb web, HttpRequest request)
			{
				this.m_web = web;
				this.m_request = request;
			}

			// Token: 0x0400D7FB RID: 55291
			private SPWeb m_web;

			// Token: 0x0400D7FC RID: 55292
			private HttpRequest m_request;

			// Token: 0x0400D7FD RID: 55293
			private Uri m_contextUri;

			// Token: 0x0400D7FE RID: 55294
			private SPView m_viewFromContextUri;

			// Token: 0x0400D7FF RID: 55295
			private bool m_viewFromContextUriInit;
		}

		// Token: 0x02002103 RID: 8451
		private interface ITouchAppRedirector
		{
			// Token: 0x1700639A RID: 25498
			// (get) Token: 0x06014C0A RID: 85002
			SPTouchAppHelper.TouchAppMode Mode { get; }

			// Token: 0x06014C0B RID: 85003
			bool IsActive(SPWeb web);

			// Token: 0x06014C0C RID: 85004
			string GetTouchAppUrl(SPTouchAppHelper.RedirectorVarCache vars);

			// Token: 0x06014C0D RID: 85005
			string GetDesktopUrl(SPWeb web, string touchAppPage, string touchAppPath);
		}

		// Token: 0x02002104 RID: 8452
		private class OneDriveModeRedirector : SPTouchAppHelper.ITouchAppRedirector
		{
			// Token: 0x1700639B RID: 25499
			// (get) Token: 0x06014C0E RID: 85006 RVA: 0x008006DA File Offset: 0x007FE8DA
			public SPTouchAppHelper.TouchAppMode Mode
			{
				get
				{
					return SPTouchAppHelper.TouchAppMode.OneDrive;
				}
			}

			// Token: 0x06014C0F RID: 85007 RVA: 0x008006DD File Offset: 0x007FE8DD
			public bool IsActive(SPWeb web)
			{
				return SPTouchAppHelper.DoesMySiteWebBelongToCurrentUser(web);
			}

			// Token: 0x06014C10 RID: 85008 RVA: 0x008006E8 File Offset: 0x007FE8E8
			public string GetTouchAppUrl(SPTouchAppHelper.RedirectorVarCache vars)
			{
				string text = null;
				if (vars.Web.WebTemplate == "SPSPERS")
				{
					SPView viewFromContextUri = vars.ViewFromContextUri;
					if (viewFromContextUri != null)
					{
						Tuple<SPListTemplateType, string> tuple = Tuple.Create<SPListTemplateType, string>(viewFromContextUri.ParentList.BaseTemplate, viewFromContextUri.BaseViewID);
						this.ensureSiteDocsSupportedBucket();
						if (SPTouchAppHelper.OneDriveModeRedirector.SupportedBuckets.ContainsKey(tuple))
						{
							string text2 = SPTouchAppHelper.OneDriveModeRedirector.SupportedBuckets[tuple];
							text = SPTouchAppHelper.GetTouchAppUrlForWebAndMode(vars.Web, this.Mode);
							text = SPMobileUtility.AppendQueryString(text, SPTouchAppHelper.PageQueryParamKey, text2);
							text = SPTouchAppHelper.AppendPathQueryString(text, vars.Request, viewFromContextUri);
							ULS.SendTraceTag(3978763U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "Redirected a mobile client to TouchApp.aspx, landing page is '{0}'", new object[] { text2 });
						}
					}
				}
				return text;
			}

			// Token: 0x06014C11 RID: 85009 RVA: 0x008007A8 File Offset: 0x007FE9A8
			public string GetDesktopUrl(SPWeb web, string touchAppPage, string touchAppPath)
			{
				if (string.IsNullOrEmpty(touchAppPage))
				{
					touchAppPage = "MyDocs";
				}
				string text2;
				if (touchAppPage == "MyDocs" && !string.IsNullOrEmpty(touchAppPath))
				{
					string text = string.Format(CultureInfo.InvariantCulture, "{0}/Documents/{1}", new object[] { web.ServerRelativeUrl, touchAppPath });
					text2 = string.Format(CultureInfo.InvariantCulture, "{0}/Documents/Forms/All.aspx?RootFolder={1}", new object[]
					{
						web.ServerRelativeUrl,
						SPEncode.UrlEncodeAsUrl(text)
					});
				}
				else if (SPTouchAppHelper.OneDriveModeRedirector.TouchAppPageToOneDrivePage.ContainsKey(touchAppPage))
				{
					string text3 = SPTouchAppHelper.OneDriveModeRedirector.TouchAppPageToOneDrivePage[touchAppPage];
					if (touchAppPage == "SiteDocs")
					{
						text2 = web.GetFullUrlFromUrl(text3).ToString();
					}
					else
					{
						text2 = this.getUrlFromMySiteRedirector(web, text3);
					}
				}
				else
				{
					text2 = web.Url;
				}
				return text2;
			}

			// Token: 0x06014C12 RID: 85010 RVA: 0x00800878 File Offset: 0x007FEA78
			private void ensureSiteDocsSupportedBucket()
			{
				Tuple<SPListTemplateType, string> tuple = Tuple.Create<SPListTemplateType, string>((SPListTemplateType)550, "3");
				if (SPTouchAppHelper.IsDocLibsEverywhereFlightEnabled && !SPTouchAppHelper.OneDriveModeRedirector.SupportedBuckets.ContainsKey(tuple))
				{
					SPTouchAppHelper.OneDriveModeRedirector.SupportedBuckets.Add(tuple, "SiteDocs");
				}
			}

			// Token: 0x06014C13 RID: 85011 RVA: 0x008008BC File Offset: 0x007FEABC
			private string getUrlFromMySiteRedirector(SPWeb web, string mySitePage)
			{
				string text = web.GetFullUrlFromUrl(SPUtility.GetLayoutsFolder(web) + "/mysite.aspx").ToString();
				return SPMobileUtility.AppendQueryString(text, "MySiteRedirect", mySitePage);
			}

			// Token: 0x0400D800 RID: 55296
			private const string MyDocsPage = "MyDocs";

			// Token: 0x0400D801 RID: 55297
			private const string SiteDocsPage = "SiteDocs";

			// Token: 0x0400D802 RID: 55298
			private const string DefaultTouchAppPage = "MyDocs";

			// Token: 0x0400D803 RID: 55299
			private static readonly Dictionary<Tuple<SPListTemplateType, string>, string> SupportedBuckets = new Dictionary<Tuple<SPListTemplateType, string>, string>
			{
				{
					Tuple.Create<SPListTemplateType, string>(SPListTemplateType.MySiteDocumentLibrary, "51"),
					"MyDocs"
				},
				{
					Tuple.Create<SPListTemplateType, string>(SPListTemplateType.MySiteDocumentLibrary, "54"),
					"SharedWithMeDocs"
				},
				{
					Tuple.Create<SPListTemplateType, string>((SPListTemplateType)550, "1"),
					"FollowedDocs"
				}
			};

			// Token: 0x0400D804 RID: 55300
			private static readonly Dictionary<string, string> TouchAppPageToOneDrivePage = new Dictionary<string, string>
			{
				{ "MyDocs", "AllDocuments" },
				{ "RecentDocs", "AllDocuments" },
				{ "SiteDocs", "Social/SitesDocuments.aspx" },
				{ "SharedWithMeDocs", "SharedDocuments" },
				{ "FollowedDocs", "FollowedDocuments" }
			};
		}

		// Token: 0x02002105 RID: 8453
		private class SitesModeRedirector : SPTouchAppHelper.ITouchAppRedirector
		{
			// Token: 0x1700639C RID: 25500
			// (get) Token: 0x06014C16 RID: 85014 RVA: 0x008009BF File Offset: 0x007FEBBF
			public SPTouchAppHelper.TouchAppMode Mode
			{
				get
				{
					return SPTouchAppHelper.TouchAppMode.Sites;
				}
			}

			// Token: 0x06014C17 RID: 85015 RVA: 0x008009C2 File Offset: 0x007FEBC2
			public bool IsActive(SPWeb web)
			{
				return SPTouchAppHelper.DoesMySiteWebBelongToCurrentUser(web);
			}

			// Token: 0x06014C18 RID: 85016 RVA: 0x008009CC File Offset: 0x007FEBCC
			public string GetTouchAppUrl(SPTouchAppHelper.RedirectorVarCache vars)
			{
				string text = null;
				if (vars.Web.WebTemplate == "SPSPERS")
				{
					SPView viewFromContextUri = vars.ViewFromContextUri;
					if (viewFromContextUri != null)
					{
						Tuple<SPListTemplateType, string> tuple = Tuple.Create<SPListTemplateType, string>(viewFromContextUri.ParentList.BaseTemplate, viewFromContextUri.BaseViewID);
						if (SPTouchAppHelper.SitesModeRedirector.SupportedBuckets.ContainsKey(tuple))
						{
							string text2 = SPTouchAppHelper.SitesModeRedirector.SupportedBuckets[tuple];
							text = SPTouchAppHelper.GetTouchAppUrlForWebAndMode(vars.Web, this.Mode);
							text = SPMobileUtility.AppendQueryString(text, SPTouchAppHelper.PageQueryParamKey, text2);
							ULS.SendTraceTag(4772488U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "Redirected a mobile client to TouchApp.aspx, landing page is '{0}'", new object[] { text2 });
						}
					}
				}
				return text;
			}

			// Token: 0x06014C19 RID: 85017 RVA: 0x00800A74 File Offset: 0x007FEC74
			public string GetDesktopUrl(SPWeb web, string touchAppPage, string touchAppPath)
			{
				string text = web.GetFullUrlFromUrl(SPUtility.GetLayoutsFolder(web) + "/mysite.aspx").ToString();
				return SPMobileUtility.AppendQueryString(text, "MySiteRedirect", "AllSites");
			}

			// Token: 0x0400D805 RID: 55301
			private static readonly Dictionary<Tuple<SPListTemplateType, string>, string> SupportedBuckets = new Dictionary<Tuple<SPListTemplateType, string>, string> { 
			{
				Tuple.Create<SPListTemplateType, string>((SPListTemplateType)550, "2"),
				"FollowedSites"
			} };
		}

		// Token: 0x02002106 RID: 8454
		private class DocLibsModeRedirector : SPTouchAppHelper.ITouchAppRedirector
		{
			// Token: 0x1700639D RID: 25501
			// (get) Token: 0x06014C1C RID: 85020 RVA: 0x00800AEF File Offset: 0x007FECEF
			public SPTouchAppHelper.TouchAppMode Mode
			{
				get
				{
					return SPTouchAppHelper.TouchAppMode.DocLibs;
				}
			}

			// Token: 0x06014C1D RID: 85021 RVA: 0x00800AF2 File Offset: 0x007FECF2
			public bool IsActive(SPWeb web)
			{
				return SPTouchAppHelper.IsDocLibsEverywhereFlightEnabled && SPTouchAppHelper.IsMobileFeatureTurnedOn(web);
			}

			// Token: 0x06014C1E RID: 85022 RVA: 0x00800B08 File Offset: 0x007FED08
			public string GetTouchAppUrl(SPTouchAppHelper.RedirectorVarCache vars)
			{
				string text = null;
				SPView viewFromContextUri = vars.ViewFromContextUri;
				if (viewFromContextUri != null && viewFromContextUri.ParentList.BaseTemplate == SPListTemplateType.DocumentLibrary && !SPTouchAppHelper.IsContextUriOnHomePage(vars))
				{
					text = SPTouchAppHelper.GetTouchAppUrlForWebAndMode(vars.Web, this.Mode);
					text = SPMobileUtility.AppendQueryString(text, SPTouchAppHelper.PageQueryParamKey, viewFromContextUri.ParentList.InternalName);
					text = SPTouchAppHelper.AppendPathQueryString(text, vars.Request, viewFromContextUri);
					ULS.SendTraceTag(4772489U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "Redirected a mobile client to TouchApp.aspx, Mode: {0}", new object[] { this.Mode.ToString() });
				}
				return text;
			}

			// Token: 0x06014C1F RID: 85023 RVA: 0x00800BA4 File Offset: 0x007FEDA4
			public string GetDesktopUrl(SPWeb web, string touchAppPage, string touchAppPath)
			{
				string text = null;
				if (!string.IsNullOrEmpty(touchAppPage))
				{
					try
					{
						SPList splist = web.Lists[new Guid(touchAppPage)];
						text = splist.DefaultViewUrl;
						if (!string.IsNullOrEmpty(touchAppPath))
						{
							string text2 = string.Format(CultureInfo.InvariantCulture, "{0}/{1}", new object[]
							{
								splist.RootFolder.ServerRelativeUrl,
								touchAppPath
							});
							text = string.Format(CultureInfo.InvariantCulture, "{0}?RootFolder={1}", new object[]
							{
								text,
								SPEncode.UrlEncodeAsUrl(text2)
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

		// Token: 0x02002107 RID: 8455
		private class TeamSiteModeRedirector : SPTouchAppHelper.ITouchAppRedirector
		{
			// Token: 0x1700639E RID: 25502
			// (get) Token: 0x06014C21 RID: 85025 RVA: 0x00800C7C File Offset: 0x007FEE7C
			public SPTouchAppHelper.TouchAppMode Mode
			{
				get
				{
					return SPTouchAppHelper.TouchAppMode.TeamSite;
				}
			}

			// Token: 0x06014C22 RID: 85026 RVA: 0x00800C7F File Offset: 0x007FEE7F
			public bool IsActive(SPWeb web)
			{
				return SPTouchAppHelper.IsTeamSiteTouchAppFlightEnabled && SPTouchAppHelper.IsMobileFeatureTurnedOn(web) && (web.WebTemplate == "STS" || web.WebTemplate == "GROUP");
			}

			// Token: 0x06014C23 RID: 85027 RVA: 0x00800CB8 File Offset: 0x007FEEB8
			public string GetTouchAppUrl(SPTouchAppHelper.RedirectorVarCache vars)
			{
				string text = null;
				if ((vars.Web.WebTemplate == "STS" || vars.Web.WebTemplate == "GROUP") && SPTouchAppHelper.IsContextUriOnHomePage(vars))
				{
					text = SPTouchAppHelper.GetTouchAppUrlForWebAndMode(vars.Web, this.Mode);
					text = SPMobileUtility.AppendQueryString(text, "Page", "ListOfLists");
					ULS.SendTraceTag(4839497U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "Redirected a mobile client to TouchApp.aspx, landing page is teamsite homepage");
				}
				return text;
			}

			// Token: 0x06014C24 RID: 85028 RVA: 0x00800D38 File Offset: 0x007FEF38
			public string GetDesktopUrl(SPWeb web, string touchAppPage, string touchAppPath)
			{
				return web.Url;
			}
		}

		// Token: 0x02002108 RID: 8456
		private class ListModeRedirector : SPTouchAppHelper.ITouchAppRedirector
		{
			// Token: 0x1700639F RID: 25503
			// (get) Token: 0x06014C26 RID: 85030 RVA: 0x00800D57 File Offset: 0x007FEF57
			public SPTouchAppHelper.TouchAppMode Mode
			{
				get
				{
					return SPTouchAppHelper.TouchAppMode.List;
				}
			}

			// Token: 0x06014C27 RID: 85031 RVA: 0x00800D5A File Offset: 0x007FEF5A
			public bool IsActive(SPWeb web)
			{
				return SPTouchAppHelper.IsListModeFlightEnabled && SPTouchAppHelper.IsMobileFeatureTurnedOn(web);
			}

			// Token: 0x06014C28 RID: 85032 RVA: 0x00800D70 File Offset: 0x007FEF70
			public string GetTouchAppUrl(SPTouchAppHelper.RedirectorVarCache vars)
			{
				string text = null;
				SPView viewFromContextUri = vars.ViewFromContextUri;
				if (SPTouchAppHelper.IsListViewSupportedByTouchApp(viewFromContextUri))
				{
					string text2 = viewFromContextUri.ParentList.InternalName + "|" + viewFromContextUri.ID.ToString("B");
					text = SPTouchAppHelper.GetTouchAppUrlForWebAndMode(vars.Web, this.Mode);
					text = SPMobileUtility.AppendQueryString(text, SPTouchAppHelper.PageQueryParamKey, text2);
					text = SPTouchAppHelper.AppendPathQueryString(text, vars.Request, viewFromContextUri);
					ULS.SendTraceTag(5646026U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "Redirected a mobile client to TouchApp.aspx, Mode: {0}", new object[] { this.Mode.ToString() });
				}
				return text;
			}

			// Token: 0x06014C29 RID: 85033 RVA: 0x00800E1C File Offset: 0x007FF01C
			public string GetDesktopUrl(SPWeb web, string touchAppPage, string touchAppPath)
			{
				string text = null;
				if (!string.IsNullOrEmpty(touchAppPage))
				{
					try
					{
						Guid guid;
						Guid guid2;
						if (SPTouchAppHelper.TryParseListModePageValue(touchAppPage, out guid, out guid2))
						{
							SPList splist = web.Lists[guid];
							SPView spview = ((guid2 == Guid.Empty) ? splist.DefaultView : splist.Views[guid2]);
							text = spview.ServerRelativeUrl;
							if (!string.IsNullOrEmpty(touchAppPath))
							{
								string text2 = string.Format(CultureInfo.InvariantCulture, "{0}/{1}", new object[]
								{
									splist.RootFolder.ServerRelativeUrl,
									touchAppPath
								});
								text = string.Format(CultureInfo.InvariantCulture, "{0}?RootFolder={1}", new object[]
								{
									text,
									SPEncode.UrlEncodeAsUrl(text2)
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

		// Token: 0x02002109 RID: 8457
		private class SharingModeRedirector : SPTouchAppHelper.ITouchAppRedirector
		{
			// Token: 0x170063A0 RID: 25504
			// (get) Token: 0x06014C2B RID: 85035 RVA: 0x00800F2C File Offset: 0x007FF12C
			public SPTouchAppHelper.TouchAppMode Mode
			{
				get
				{
					return SPTouchAppHelper.TouchAppMode.Sharing;
				}
			}

			// Token: 0x06014C2C RID: 85036 RVA: 0x00800F2F File Offset: 0x007FF12F
			public bool IsActive(SPWeb web)
			{
				return true;
			}

			// Token: 0x06014C2D RID: 85037 RVA: 0x00800F32 File Offset: 0x007FF132
			public string GetTouchAppUrl(SPTouchAppHelper.RedirectorVarCache vars)
			{
				return null;
			}

			// Token: 0x06014C2E RID: 85038 RVA: 0x00800F35 File Offset: 0x007FF135
			public string GetDesktopUrl(SPWeb web, string touchAppPage, string touchAppPath)
			{
				return null;
			}
		}
	}
}
