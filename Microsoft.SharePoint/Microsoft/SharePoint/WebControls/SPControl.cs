using System;
using System.Collections;
using System.Collections.Specialized;
using System.ComponentModel;
using System.IO;
using System.Security.Permissions;
using System.Security.Principal;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Administration.Claims;
using Microsoft.SharePoint.ApplicationRuntime;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Library;
using Microsoft.SharePoint.Meetings;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.UserCode;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x02000D8C RID: 3468
	[Designer(typeof(SPControlDesigner))]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public class SPControl : Control, IDesignTimeHtmlProvider, IDesignerEventAccessor
	{
		// Token: 0x17002CFC RID: 11516
		// (get) Token: 0x060095AF RID: 38319 RVA: 0x00402BA0 File Offset: 0x00400DA0
		// (set) Token: 0x060095B0 RID: 38320 RVA: 0x00402C45 File Offset: 0x00400E45
		public bool InDesign
		{
			get
			{
				if (this.m_InDesignIsSet)
				{
					return this.m_InDesign;
				}
				if (base.DesignMode || (SPContext.Current != null && SPContext.Current.IsDesignTime))
				{
					this.m_InDesign = true;
					this.m_InDesignIsSet = true;
					return this.m_InDesign;
				}
				Control control = this.Parent;
				while (control != null && !(control is SPControl) && !(control is ListViewWebPart) && !(control is ListFormWebPart) && !(control is HtmlForm))
				{
					control = control.Parent;
				}
				if (control is SPControl)
				{
					this.m_InDesign = ((SPControl)control).InDesign;
					this.m_InDesignIsSet = true;
				}
				return this.m_InDesign;
			}
			set
			{
				this.m_InDesign = value;
				this.m_InDesignIsSet = true;
			}
		}

		// Token: 0x17002CFD RID: 11517
		// (get) Token: 0x060095B1 RID: 38321 RVA: 0x00402C55 File Offset: 0x00400E55
		// (set) Token: 0x060095B2 RID: 38322 RVA: 0x00402C63 File Offset: 0x00400E63
		public Uri PageUri
		{
			get
			{
				this.EnsurePageUri();
				return this.m_PageUri;
			}
			set
			{
				this.m_PageUri = value;
			}
		}

		// Token: 0x060095B3 RID: 38323 RVA: 0x00402C6C File Offset: 0x00400E6C
		internal static SPMonitoredScope NewSPMonitoredScope(string text)
		{
			return new SPMonitoredScope(text, TraceSeverity.Verbose, new ISPScopedPerformanceMonitor[]
			{
				new SPSqlQueryCounter(),
				new SPRequestUsageCounter()
			});
		}

		// Token: 0x060095B4 RID: 38324 RVA: 0x00402C9C File Offset: 0x00400E9C
		private static SPRequest EnsureSPWebRequest(SPWeb web)
		{
			SPRequest sprequest = null;
			IIdentity currentUserIdentity = SPUtilityInternal.CurrentUserIdentity;
			bool flag = currentUserIdentity is WindowsIdentity;
			bool flag2 = false;
			if (flag)
			{
				WindowsIdentity current = WindowsIdentity.GetCurrent(true);
				if (current == null)
				{
					flag2 = true;
				}
				else
				{
					current.Dispose();
				}
			}
			if (flag && flag2)
			{
				if (!currentUserIdentity.IsAuthenticated)
				{
					throw new InvalidOperationException();
				}
				try
				{
					using (((WindowsIdentity)currentUserIdentity).Impersonate())
					{
						sprequest = web.Request;
					}
					return sprequest;
				}
				catch
				{
					throw;
				}
			}
			sprequest = web.Request;
			return sprequest;
		}

		// Token: 0x060095B5 RID: 38325 RVA: 0x00402D38 File Offset: 0x00400F38
		internal static SPSite SPSiteFromContextNoCache()
		{
			if (HttpContext.Current != null)
			{
				bool flag = SPUtility.IsReadOnlyIntentRequest(HttpContext.Current.Request);
				if (flag)
				{
					ULS.SendTraceTag(24150283U, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Medium, "The SPContext site will be opened with readonly intent");
				}
				return new SPSite(SPFarm.Local, SPAlternateUrl.ContextUri, true, SPSecurity.GetDefaultUserToken(), flag);
			}
			return new SPSite(SPFarm.Local, SPAlternateUrl.ContextUri, true);
		}

		// Token: 0x060095B6 RID: 38326 RVA: 0x00402D9C File Offset: 0x00400F9C
		internal static SPSite SPSiteFromHttpContextOrProxyContextNoCache(HttpContext context)
		{
			SPSite spsite = null;
			try
			{
				if (SPProxyThreadEnabler.InProxyCall)
				{
					SPUserCodeToken userCodeToken = SPSecurity.GetUserCodeToken();
					if (userCodeToken != null)
					{
						spsite = new SPSite(userCodeToken.SiteId, userCodeToken.UserToken);
					}
				}
				else if (context != null)
				{
					spsite = SPControl.SPSiteFromContextNoCache();
				}
			}
			catch (FileNotFoundException)
			{
			}
			return spsite;
		}

		// Token: 0x060095B7 RID: 38327 RVA: 0x00402DF0 File Offset: 0x00400FF0
		private static SPWeb SPWebEnsureSPControl(HttpContext context, bool autoFolderRedirect = false, bool allowCompleteRequest = false)
		{
			SPWeb spweb = (SPWeb)context.Items["HttpHandlerSPWeb"];
			if (spweb == null && context.Items["HttpHandlerSPSiteNotFound"] == null)
			{
				ULS.SendTraceTag(20985748U, ULSCat.msoulscat_WSS_AspRuntime, ULSTraceLevel.Verbose, "SPControl.SPWebEnsureSPControl web is NOT null");
				if (context.User == null)
				{
					context.Items["HttpHandlerSPSiteNotFound"] = "1";
					throw new InvalidOperationException();
				}
				if (SPSecurity.ImpersonatingSelf || SPSecurity.RunAsUserInProgress)
				{
					throw new InvalidOperationException();
				}
				try
				{
					SPSite spsite = (context.Items["HttpHandlerSPSite"] = SPControl.SPSiteFromContextNoCache());
					if (spsite == null)
					{
						context.Items["HttpHandlerSPSiteNotFound"] = "1";
						return null;
					}
					ULS.SendTraceTag(20985749U, ULSCat.msoulscat_WSS_AspRuntime, ULSTraceLevel.Verbose, "SPControl.SPWebEnsureSPControl site is NOT null");
					spweb = spsite.OpenWeb();
					context.Items["HttpHandlerSPWeb"] = spweb;
					if (!SPRequestUsageMonitoredScope.s_FirstBrowseHasOccured)
					{
						SPRequestUsageMonitoredScope.s_FirstBrowseHasOccured = true;
					}
					if (SPSecurity.ApplicationPrincipal == null)
					{
						SPGuestUserContextProperty withoutCreating = SPThreadContext.GetWithoutCreating<SPGuestUserContextProperty>();
						if (withoutCreating != null)
						{
							spsite.InitUserToken(null);
							SPControl.EnsureSPWebRequest(spweb);
						}
						else
						{
							spsite.InitUserToken(SPControl.EnsureSPWebRequest(spweb));
						}
					}
					else
					{
						spsite.InitUserToken(null);
					}
					ULS.SendTraceTag(20985750U, ULSCat.msoulscat_WSS_AspRuntime, ULSTraceLevel.Verbose, "SPControl.SPWebEnsureSPControl before SPRequestModule.InitContextWeb");
					SPRequestModule.InitContextWeb(context, spweb, autoFolderRedirect, allowCompleteRequest);
					if (context.Items.Contains("CompleteRequestWasCalled"))
					{
						return null;
					}
					if (!SPRequestModule.PageServerRedirectFeatureEnabled || string.IsNullOrEmpty(context.Items["ServerRedirectShouldFallBack"] as string))
					{
						if (SPContext.GetShouldInitThreadCultureWhenContextWebIsInited(context))
						{
							spweb.SetThreadCultureAfterInit();
						}
						ULS.CorrelationAdd("Site", spsite.ServerRelativeUrl);
						SPAnonymousResourceTallyCache.ApplyToThread(context);
						SPSiteResourceTallyCache.ApplyToThread(context);
						SPSiteSubscriptionResourceTallyCache.ApplyToThread(context);
					}
				}
				catch (FileNotFoundException ex)
				{
					ULS.SendTraceTag(20985751U, ULSCat.msoulscat_WSS_AspRuntime, ULSTraceLevel.Verbose, "SPControl.SPWebEnsureSPControl throws {0}", new object[] { ex.ToString() });
					context.Items["HttpHandlerSPSiteNotFound"] = "1";
				}
				return spweb;
			}
			return spweb;
		}

		// Token: 0x17002CFE RID: 11518
		// (get) Token: 0x060095B9 RID: 38329 RVA: 0x00403023 File Offset: 0x00401223
		// (set) Token: 0x060095BA RID: 38330 RVA: 0x0040302B File Offset: 0x0040122B
		public virtual int Version
		{
			get
			{
				return this.m_ver;
			}
			set
			{
				this.m_ver = value;
			}
		}

		// Token: 0x060095BB RID: 38331 RVA: 0x00403034 File Offset: 0x00401234
		private void EnsurePageUri()
		{
			if (this.m_PageUri == null)
			{
				if (this.Context == null)
				{
					return;
				}
				this.m_PageUri = SPGlobal.GetVTIRequestUrl(this.Context.Request, SPControl.SPWebEnsureSPControl(this.Context, false, false).Request);
			}
		}

		// Token: 0x060095BC RID: 38332 RVA: 0x00403080 File Offset: 0x00401280
		internal static SPWeb TryGetContextWeb(HttpContext context)
		{
			SPWeb spweb = null;
			if (context != null)
			{
				spweb = context.Items["HttpHandlerSPWeb"] as SPWeb;
			}
			if (spweb == null || !spweb.PublicPropertiesInited)
			{
				return null;
			}
			return spweb;
		}

		// Token: 0x060095BD RID: 38333 RVA: 0x004030B6 File Offset: 0x004012B6
		public static SPWeb GetContextWeb(HttpContext context)
		{
			return SPControl.SPWebEnsureSPControl(context, false, false);
		}

		// Token: 0x060095BE RID: 38334 RVA: 0x004030C0 File Offset: 0x004012C0
		internal static SPWeb GetContextWeb(HttpContext context, bool autoFolderRedirect, bool allowCompleteRequest = false)
		{
			return SPControl.SPWebEnsureSPControl(context, autoFolderRedirect, allowCompleteRequest);
		}

		// Token: 0x060095BF RID: 38335 RVA: 0x004030CC File Offset: 0x004012CC
		public static SPSite GetContextSite(HttpContext context)
		{
			SPWeb contextWeb = SPControl.GetContextWeb(context);
			if (contextWeb == null)
			{
				return null;
			}
			return contextWeb.Site;
		}

		// Token: 0x060095C0 RID: 38336 RVA: 0x004030EB File Offset: 0x004012EB
		public static bool IsAccessibilityMode(HttpContext context)
		{
			return context != null && SPUtility.IsAccessibilityMode(context.Request);
		}

		// Token: 0x060095C1 RID: 38337 RVA: 0x004030FD File Offset: 0x004012FD
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		void IDesignerEventAccessor.OnDesignerLoad(EventArgs e)
		{
			this.InDesign = true;
			this.OnLoad(e);
		}

		// Token: 0x060095C2 RID: 38338 RVA: 0x0040310D File Offset: 0x0040130D
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		void IDesignerEventAccessor.OnDesignerPreRender(EventArgs e)
		{
			this.InDesign = true;
			this.EnsureChildControls();
			this.OnPreRender(e);
		}

		// Token: 0x060095C3 RID: 38339 RVA: 0x00403124 File Offset: 0x00401324
		public static SPWebApplication GetContextWebApplication(HttpContext context)
		{
			SPWebApplication spwebApplication = (SPWebApplication)context.Items["HttpHandlerSPWebApplication"];
			if (spwebApplication == null)
			{
				spwebApplication = SPWebApplication.Lookup(SPAlternateUrl.ContextUri, true);
				if (spwebApplication != null)
				{
					context.Items["HttpHandlerSPWebApplication"] = spwebApplication;
				}
			}
			return spwebApplication;
		}

		// Token: 0x060095C4 RID: 38340 RVA: 0x00403178 File Offset: 0x00401378
		[Obsolete]
		internal static SPGlobalAdmin GetContextAdmin(HttpContext context)
		{
			SPGlobalAdmin spglobalAdmin = (SPGlobalAdmin)context.Items["Microsoft.SharePoint.Admin.GlobalAdmin"];
			if (spglobalAdmin == null)
			{
				spglobalAdmin = new SPGlobalAdmin();
				context.Items["Microsoft.SharePoint.Admin.GlobalAdmin"] = spglobalAdmin;
			}
			return spglobalAdmin;
		}

		// Token: 0x060095C5 RID: 38341 RVA: 0x004031B8 File Offset: 0x004013B8
		public static SPModule GetContextModule(HttpContext context)
		{
			SPWeb contextWeb = SPControl.GetContextWeb(context);
			if (contextWeb == null)
			{
				return null;
			}
			string webRelativeUrlFromUrl = contextWeb.GetWebRelativeUrlFromUrl(SPGlobal.GetVTIRequestUrl(context.Request, contextWeb.Request).ToString(), false, true);
			if (webRelativeUrlFromUrl == null || webRelativeUrlFromUrl.Length == 0 || webRelativeUrlFromUrl[webRelativeUrlFromUrl.Length - 1] == '/')
			{
				return null;
			}
			string text;
			string text2;
			Utility.SplitUrl(webRelativeUrlFromUrl, out text, out text2);
			if (text == null)
			{
				return null;
			}
			foreach (object obj in contextWeb.Modules)
			{
				SPModule spmodule = (SPModule)obj;
				if (string.Compare(text, spmodule.Url, true) == 0)
				{
					return spmodule;
				}
			}
			return null;
		}

		// Token: 0x060095C6 RID: 38342 RVA: 0x00403288 File Offset: 0x00401488
		public static void SetContextWeb(HttpContext context, SPWeb web)
		{
			context.Items["HttpHandlerSPWeb"] = web;
			context.Items["HttpHandlerSPSiteNotFound"] = null;
			if (web != null && SPContext.GetShouldInitThreadCultureWhenContextWebIsInited(context))
			{
				web.SetThreadCultureAfterInit();
			}
		}

		// Token: 0x060095C7 RID: 38343 RVA: 0x004032BD File Offset: 0x004014BD
		public static void SetContextSite(HttpContext context, SPSite site)
		{
			context.Items["HttpHandlerSPSite"] = site;
		}

		// Token: 0x060095C8 RID: 38344 RVA: 0x004032D0 File Offset: 0x004014D0
		internal static bool FreeContextObjects(HttpContext context)
		{
			bool flag = false;
			if (context == null)
			{
				return flag;
			}
			flag = SPContext.TryFreeCachedWebs(context);
			flag &= SPContext.DisposeDisposableObjects(context);
			SPWeb spweb = context.Items["HttpHandlerSPWeb"] as SPWeb;
			if (spweb != null)
			{
				spweb.Dispose();
				context.Items["HttpHandlerSPWeb"] = null;
				flag = true;
			}
			SPSite spsite = context.Items["HttpHandlerSPSite"] as SPSite;
			if (spsite != null)
			{
				spsite.Dispose();
				context.Items["HttpHandlerSPSite"] = null;
				flag = true;
			}
			SPContext spcontext = context.Items["DefaultSPContext"] as SPContext;
			if (spcontext != null)
			{
				context.Items["DefaultSPContext"] = null;
			}
			SPContext spcontext2 = context.Items["remoteContextEntry"] as SPContext;
			if (spcontext2 != null)
			{
				context.Items["remoteContextEntry"] = null;
			}
			return flag;
		}

		// Token: 0x060095C9 RID: 38345 RVA: 0x004033B0 File Offset: 0x004015B0
		public static void SetQueryStringParameters(HttpContext context, SPWeb web)
		{
			NameValueCollection queryString = context.Request.QueryString;
			string[] allKeys = queryString.AllKeys;
			for (int i = 0; i < allKeys.Length; i++)
			{
				string[] values = queryString.GetValues(allKeys[i]);
				web.Request.SetVar(web.Url, allKeys[i], values[0]);
			}
		}

		// Token: 0x060095CA RID: 38346 RVA: 0x00403400 File Offset: 0x00401600
		internal static void SetCookieParameters(HttpContext context, SPWeb web)
		{
			HttpCookieCollection cookies = context.Request.Cookies;
			ArrayList arrayList = new ArrayList();
			for (int i = 0; i < cookies.Count; i++)
			{
				if (!arrayList.Contains(cookies[i].Name))
				{
					arrayList.Add(cookies[i].Name);
					web.Request.SetVar(web.Url, HttpUtility.UrlDecode(cookies[i].Name), HttpUtility.UrlDecode(cookies[i].Value));
				}
			}
		}

		// Token: 0x060095CB RID: 38347 RVA: 0x0040348C File Offset: 0x0040168C
		internal static void SetResponseCookies(HttpContext context, SPWeb web)
		{
			if (!context.Request.Browser.Cookies)
			{
				return;
			}
			if (SPMeeting.IsMeetingWorkspaceWeb(web))
			{
				try
				{
					string text;
					string text2;
					object obj;
					web.Request.GetMtgResponseCookie(web.Url, out text, out text2, out obj);
					if (obj != null)
					{
						SPControl.SetResponseCookie(context, text, text2, (string[])obj, true, true, 0);
					}
				}
				catch
				{
				}
			}
			if (SPUtilityInternal.IsUserAuthenticated)
			{
				using (new SPSecurity.SuppressAccessDeniedRedirectInScope())
				{
					try
					{
						if (web.DoesUserHavePermissions(SPBasePermissions.ManageSubwebs) && web.WebTemplateId != 2 && (web.WebTemplateId != 1 || web.Configuration != 2))
						{
							UTF8Encoding utf8Encoding = new UTF8Encoding();
							string[] array = new string[]
							{
								"WorkspaceSiteName",
								Convert.ToBase64String(utf8Encoding.GetBytes(web.Title)),
								"WorkspaceSiteUrl",
								Convert.ToBase64String(utf8Encoding.GetBytes(web.Url)),
								"WorkspaceSiteTime",
								Convert.ToBase64String(utf8Encoding.GetBytes(DateTime.UtcNow.ToString("s")))
							};
							SPControl.SetResponseCookie(context, "/_vti_bin/Discovery.asmx", web.Url + "/Discovery", array, false, true, 30);
						}
					}
					catch
					{
					}
				}
			}
		}

		// Token: 0x060095CC RID: 38348 RVA: 0x004035F8 File Offset: 0x004017F8
		internal static void SetResponseCookie(HttpContext context, string path, string name, string[] keyValuePairs, bool fUrlEncodeKeysValues, bool markAsShareable, int expires)
		{
			if (name == null || keyValuePairs == null)
			{
				return;
			}
			int num = keyValuePairs.Length;
			name = SPHttpUtility.UrlKeyValueEncode(name);
			if (fUrlEncodeKeysValues)
			{
				for (int i = 0; i < num; i++)
				{
					keyValuePairs[i] = SPHttpUtility.UrlKeyValueEncode(keyValuePairs[i]);
				}
			}
			HttpCookie httpCookie = new HttpCookie(name);
			if (context.Request.IsSecureConnection)
			{
				httpCookie.Secure = true;
			}
			if (num == 1)
			{
				httpCookie.Value = keyValuePairs[0];
			}
			else if (num > 1)
			{
				for (int j = 0; j < num - 1; j += 2)
				{
					httpCookie.Values[keyValuePairs[j]] = keyValuePairs[j + 1];
				}
			}
			httpCookie.Path = SPHttpUtility.UrlPathEncodeEx(path, true, true);
			if (expires != 0)
			{
				httpCookie.Expires = DateTime.Now.AddDays((double)expires);
			}
			SPUtility.MarkCookieAsShareable(httpCookie, markAsShareable);
			context.Response.Cookies.Add(httpCookie);
		}

		// Token: 0x060095CD RID: 38349 RVA: 0x004036C4 File Offset: 0x004018C4
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public virtual string GetDesignTimeHtml()
		{
			StringWriter stringWriter = new StringWriter();
			HtmlTextWriter htmlTextWriter = new HtmlTextWriter(stringWriter);
			this.InDesign = true;
			this.Render(htmlTextWriter);
			this.InDesign = false;
			return stringWriter.ToString();
		}

		// Token: 0x060095CE RID: 38350 RVA: 0x004036F9 File Offset: 0x004018F9
		internal static void PreRenderControlTree(Control control)
		{
			if (control != null)
			{
				if (HttpContext.Current.Items["PreRenderControlTree_Called"] != null)
				{
					return;
				}
				SPControl.PreRenderControlTreeInternal(control);
				HttpContext.Current.Items["PreRenderControlTree_Called"] = true;
			}
		}

		// Token: 0x060095CF RID: 38351 RVA: 0x00403738 File Offset: 0x00401938
		private static void PreRenderControlTreeInternal(Control control)
		{
			if (control != null)
			{
				IPreRenderOverride preRenderOverride = control as IPreRenderOverride;
				if (preRenderOverride != null)
				{
					preRenderOverride.OnPreRenderOverride(new EventArgs());
				}
				if (control.Controls.Count > 0)
				{
					foreach (object obj in control.Controls)
					{
						Control control2 = (Control)obj;
						SPControl.PreRenderControlTreeInternal(control2);
					}
				}
			}
		}

		// Token: 0x17002CFF RID: 11519
		// (get) Token: 0x060095D0 RID: 38352 RVA: 0x004037B8 File Offset: 0x004019B8
		protected Control RegisterAs
		{
			get
			{
				for (Control control = this; control != null; control = control.Parent)
				{
					if (control is UpdatePanel || control is Page)
					{
						return control;
					}
				}
				return this.Page;
			}
		}

		// Token: 0x0400535E RID: 21342
		private const string strHandlerSiteKey = "HttpHandlerSPSite";

		// Token: 0x0400535F RID: 21343
		private const string strHandlerSiteNotFoundKey = "HttpHandlerSPSiteNotFound";

		// Token: 0x04005360 RID: 21344
		private const string strHandlerWebKey = "HttpHandlerSPWeb";

		// Token: 0x04005361 RID: 21345
		private const string strHandlerWebApplicationKey = "HttpHandlerSPWebApplication";

		// Token: 0x04005362 RID: 21346
		private const string KEY_SPGLOBALADMIN = "Microsoft.SharePoint.Admin.GlobalAdmin";

		// Token: 0x04005363 RID: 21347
		protected const string strShowSearchFormKey = "showSPViewSearchForm";

		// Token: 0x04005364 RID: 21348
		private bool m_InDesign;

		// Token: 0x04005365 RID: 21349
		private bool m_InDesignIsSet;

		// Token: 0x04005366 RID: 21350
		private Uri m_PageUri;

		// Token: 0x04005367 RID: 21351
		private int m_ver = 3;
	}
}
