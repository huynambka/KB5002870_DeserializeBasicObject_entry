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

namespace Microsoft.SharePoint.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[Designer(typeof(SPControlDesigner))]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class SPControl : Control, IDesignTimeHtmlProvider, IDesignerEventAccessor
{
	private const string strHandlerSiteKey = "HttpHandlerSPSite";

	private const string strHandlerSiteNotFoundKey = "HttpHandlerSPSiteNotFound";

	private const string strHandlerWebKey = "HttpHandlerSPWeb";

	private const string strHandlerWebApplicationKey = "HttpHandlerSPWebApplication";

	private const string KEY_SPGLOBALADMIN = "Microsoft.SharePoint.Admin.GlobalAdmin";

	protected const string strShowSearchFormKey = "showSPViewSearchForm";

	private bool m_InDesign;

	private bool m_InDesignIsSet;

	private Uri m_PageUri;

	private int m_ver = 3;

	public bool InDesign
	{
		get
		{
			if (m_InDesignIsSet)
			{
				return m_InDesign;
			}
			if (base.DesignMode || (SPContext.Current != null && SPContext.Current.IsDesignTime))
			{
				m_InDesign = true;
				m_InDesignIsSet = true;
				return m_InDesign;
			}
			Control parent = Parent;
			while (parent != null && !(parent is SPControl) && !(parent is ListViewWebPart) && !(parent is ListFormWebPart) && !(parent is HtmlForm))
			{
				parent = parent.Parent;
			}
			if (parent is SPControl)
			{
				m_InDesign = ((SPControl)parent).InDesign;
				m_InDesignIsSet = true;
			}
			return m_InDesign;
		}
		set
		{
			m_InDesign = value;
			m_InDesignIsSet = true;
		}
	}

	public Uri PageUri
	{
		get
		{
			EnsurePageUri();
			return m_PageUri;
		}
		set
		{
			m_PageUri = value;
		}
	}

	public virtual int Version
	{
		get
		{
			return m_ver;
		}
		set
		{
			m_ver = value;
		}
	}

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
			return Page;
		}
	}

	internal static SPMonitoredScope NewSPMonitoredScope(string text)
	{
		return new SPMonitoredScope(text, TraceSeverity.Verbose, new SPSqlQueryCounter(), new SPRequestUsageCounter());
	}

	private static SPRequest EnsureSPWebRequest(SPWeb web)
	{
		SPRequest result = null;
		IIdentity currentUserIdentity = SPUtilityInternal.CurrentUserIdentity;
		bool flag = currentUserIdentity is WindowsIdentity;
		bool flag2 = false;
		if (flag)
		{
			WindowsIdentity current = WindowsIdentity.GetCurrent(ifImpersonating: true);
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
					result = web.Request;
				}
			}
			catch
			{
				throw;
			}
		}
		else
		{
			result = web.Request;
		}
		return result;
	}

	internal static SPSite SPSiteFromContextNoCache()
	{
		if (HttpContext.Current != null)
		{
			bool flag = SPUtility.IsReadOnlyIntentRequest(HttpContext.Current.Request);
			if (flag)
			{
				ULS.SendTraceTag(24150283u, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Medium, "The SPContext site will be opened with readonly intent");
			}
			return new SPSite(SPFarm.Local, SPAlternateUrl.ContextUri, contextSite: true, SPSecurity.GetDefaultUserToken(), flag);
		}
		return new SPSite(SPFarm.Local, SPAlternateUrl.ContextUri, contextSite: true);
	}

	internal static SPSite SPSiteFromHttpContextOrProxyContextNoCache(HttpContext context)
	{
		SPSite result = null;
		try
		{
			if (SPProxyThreadEnabler.InProxyCall)
			{
				SPUserCodeToken userCodeToken = SPSecurity.GetUserCodeToken();
				if (userCodeToken != null)
				{
					result = new SPSite(userCodeToken.SiteId, userCodeToken.UserToken);
				}
			}
			else if (context != null)
			{
				result = SPSiteFromContextNoCache();
			}
		}
		catch (FileNotFoundException)
		{
		}
		return result;
	}

	private static SPWeb SPWebEnsureSPControl(HttpContext context, bool autoFolderRedirect = false, bool allowCompleteRequest = false)
	{
		SPWeb sPWeb = (SPWeb)context.Items["HttpHandlerSPWeb"];
		if (sPWeb == null && context.Items["HttpHandlerSPSiteNotFound"] == null)
		{
			ULS.SendTraceTag(20985748u, ULSCat.msoulscat_WSS_AspRuntime, ULSTraceLevel.Verbose, "SPControl.SPWebEnsureSPControl web is NOT null");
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
				SPSite sPSite = (SPSite)(context.Items["HttpHandlerSPSite"] = SPSiteFromContextNoCache());
				if (sPSite == null)
				{
					context.Items["HttpHandlerSPSiteNotFound"] = "1";
					return null;
				}
				ULS.SendTraceTag(20985749u, ULSCat.msoulscat_WSS_AspRuntime, ULSTraceLevel.Verbose, "SPControl.SPWebEnsureSPControl site is NOT null");
				sPWeb = sPSite.OpenWeb();
				context.Items["HttpHandlerSPWeb"] = sPWeb;
				if (!SPRequestUsageMonitoredScope.s_FirstBrowseHasOccured)
				{
					SPRequestUsageMonitoredScope.s_FirstBrowseHasOccured = true;
				}
				if (SPSecurity.ApplicationPrincipal == null)
				{
					SPGuestUserContextProperty withoutCreating = SPThreadContext.GetWithoutCreating<SPGuestUserContextProperty>();
					if (withoutCreating != null)
					{
						sPSite.InitUserToken(null);
						EnsureSPWebRequest(sPWeb);
					}
					else
					{
						sPSite.InitUserToken(EnsureSPWebRequest(sPWeb));
					}
				}
				else
				{
					sPSite.InitUserToken(null);
				}
				ULS.SendTraceTag(20985750u, ULSCat.msoulscat_WSS_AspRuntime, ULSTraceLevel.Verbose, "SPControl.SPWebEnsureSPControl before SPRequestModule.InitContextWeb");
				SPRequestModule.InitContextWeb(context, sPWeb, autoFolderRedirect, allowCompleteRequest);
				if (context.Items.Contains("CompleteRequestWasCalled"))
				{
					return null;
				}
				if (!SPRequestModule.PageServerRedirectFeatureEnabled || string.IsNullOrEmpty(context.Items["ServerRedirectShouldFallBack"] as string))
				{
					if (SPContext.GetShouldInitThreadCultureWhenContextWebIsInited(context))
					{
						sPWeb.SetThreadCultureAfterInit();
					}
					ULS.CorrelationAdd("Site", sPSite.ServerRelativeUrl);
					SPAnonymousResourceTallyCache.ApplyToThread(context);
					SPSiteResourceTallyCache.ApplyToThread(context);
					SPSiteSubscriptionResourceTallyCache.ApplyToThread(context);
				}
			}
			catch (FileNotFoundException ex)
			{
				ULS.SendTraceTag(20985751u, ULSCat.msoulscat_WSS_AspRuntime, ULSTraceLevel.Verbose, "SPControl.SPWebEnsureSPControl throws {0}", ex.ToString());
				context.Items["HttpHandlerSPSiteNotFound"] = "1";
			}
		}
		return sPWeb;
	}

	private void EnsurePageUri()
	{
		if (m_PageUri == null && Context != null)
		{
			m_PageUri = SPGlobal.GetVTIRequestUrl(Context.Request, SPWebEnsureSPControl(Context).Request);
		}
	}

	internal static SPWeb TryGetContextWeb(HttpContext context)
	{
		SPWeb sPWeb = null;
		if (context != null)
		{
			sPWeb = context.Items["HttpHandlerSPWeb"] as SPWeb;
		}
		if (sPWeb == null || !sPWeb.PublicPropertiesInited)
		{
			return null;
		}
		return sPWeb;
	}

	public static SPWeb GetContextWeb(HttpContext context)
	{
		return SPWebEnsureSPControl(context);
	}

	internal static SPWeb GetContextWeb(HttpContext context, bool autoFolderRedirect, bool allowCompleteRequest = false)
	{
		return SPWebEnsureSPControl(context, autoFolderRedirect, allowCompleteRequest);
	}

	public static SPSite GetContextSite(HttpContext context)
	{
		return GetContextWeb(context)?.Site;
	}

	public static bool IsAccessibilityMode(HttpContext context)
	{
		if (context != null)
		{
			return SPUtility.IsAccessibilityMode(context.Request);
		}
		return false;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	void IDesignerEventAccessor.OnDesignerLoad(EventArgs e)
	{
		InDesign = true;
		OnLoad(e);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	void IDesignerEventAccessor.OnDesignerPreRender(EventArgs e)
	{
		InDesign = true;
		EnsureChildControls();
		OnPreRender(e);
	}

	public static SPWebApplication GetContextWebApplication(HttpContext context)
	{
		SPWebApplication sPWebApplication = (SPWebApplication)context.Items["HttpHandlerSPWebApplication"];
		if (sPWebApplication == null)
		{
			sPWebApplication = SPWebApplication.Lookup(SPAlternateUrl.ContextUri, fallbackToHttpContext: true);
			if (sPWebApplication != null)
			{
				context.Items["HttpHandlerSPWebApplication"] = sPWebApplication;
			}
		}
		return sPWebApplication;
	}

	[Obsolete]
	internal static SPGlobalAdmin GetContextAdmin(HttpContext context)
	{
		SPGlobalAdmin sPGlobalAdmin = (SPGlobalAdmin)context.Items["Microsoft.SharePoint.Admin.GlobalAdmin"];
		if (sPGlobalAdmin == null)
		{
			sPGlobalAdmin = new SPGlobalAdmin();
			context.Items["Microsoft.SharePoint.Admin.GlobalAdmin"] = sPGlobalAdmin;
		}
		return sPGlobalAdmin;
	}

	public static SPModule GetContextModule(HttpContext context)
	{
		SPWeb contextWeb = GetContextWeb(context);
		if (contextWeb == null)
		{
			return null;
		}
		string webRelativeUrlFromUrl = contextWeb.GetWebRelativeUrlFromUrl(SPGlobal.GetVTIRequestUrl(context.Request, contextWeb.Request).ToString(), includeQueryString: false, canonicalizeUrl: true);
		if (webRelativeUrlFromUrl == null || webRelativeUrlFromUrl.Length == 0 || webRelativeUrlFromUrl[webRelativeUrlFromUrl.Length - 1] == '/')
		{
			return null;
		}
		Utility.SplitUrl(webRelativeUrlFromUrl, out var dirName, out var _);
		if (dirName == null)
		{
			return null;
		}
		foreach (SPModule module in contextWeb.Modules)
		{
			if (string.Compare(dirName, module.Url, ignoreCase: true) == 0)
			{
				return module;
			}
		}
		return null;
	}

	public static void SetContextWeb(HttpContext context, SPWeb web)
	{
		context.Items["HttpHandlerSPWeb"] = web;
		context.Items["HttpHandlerSPSiteNotFound"] = null;
		if (web != null && SPContext.GetShouldInitThreadCultureWhenContextWebIsInited(context))
		{
			web.SetThreadCultureAfterInit();
		}
	}

	public static void SetContextSite(HttpContext context, SPSite site)
	{
		context.Items["HttpHandlerSPSite"] = site;
	}

	internal static bool FreeContextObjects(HttpContext context)
	{
		bool result = false;
		if (context == null)
		{
			return result;
		}
		result = SPContext.TryFreeCachedWebs(context);
		result &= SPContext.DisposeDisposableObjects(context);
		if (context.Items["HttpHandlerSPWeb"] is SPWeb sPWeb)
		{
			sPWeb.Dispose();
			context.Items["HttpHandlerSPWeb"] = null;
			result = true;
		}
		if (context.Items["HttpHandlerSPSite"] is SPSite sPSite)
		{
			sPSite.Dispose();
			context.Items["HttpHandlerSPSite"] = null;
			result = true;
		}
		if (context.Items["DefaultSPContext"] is SPContext)
		{
			context.Items["DefaultSPContext"] = null;
		}
		if (context.Items["remoteContextEntry"] is SPContext)
		{
			context.Items["remoteContextEntry"] = null;
		}
		return result;
	}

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
				web.Request.GetMtgResponseCookie(web.Url, out var bstrPath, out var bstrName, out var pKeyValuePairs);
				if (pKeyValuePairs != null)
				{
					SetResponseCookie(context, bstrPath, bstrName, (string[])pKeyValuePairs, fUrlEncodeKeysValues: true, markAsShareable: true, 0);
				}
			}
			catch
			{
			}
		}
		if (!SPUtilityInternal.IsUserAuthenticated)
		{
			return;
		}
		using (new SPSecurity.SuppressAccessDeniedRedirectInScope())
		{
			try
			{
				if (web.DoesUserHavePermissions(SPBasePermissions.ManageSubwebs) && web.WebTemplateId != 2 && (web.WebTemplateId != 1 || web.Configuration != 2))
				{
					UTF8Encoding uTF8Encoding = new UTF8Encoding();
					SetResponseCookie(keyValuePairs: new string[6]
					{
						"WorkspaceSiteName",
						Convert.ToBase64String(uTF8Encoding.GetBytes(web.Title)),
						"WorkspaceSiteUrl",
						Convert.ToBase64String(uTF8Encoding.GetBytes(web.Url)),
						"WorkspaceSiteTime",
						Convert.ToBase64String(uTF8Encoding.GetBytes(DateTime.UtcNow.ToString("s")))
					}, context: context, path: "/_vti_bin/Discovery.asmx", name: web.Url + "/Discovery", fUrlEncodeKeysValues: false, markAsShareable: true, expires: 30);
				}
			}
			catch
			{
			}
		}
	}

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
		if (!SPFarm.CheckFlag((ServerDebugFlags)114))
		{
			Uri contextUri = SPAlternateUrl.ContextUri;
			if (contextUri != null && string.Equals(Uri.UriSchemeHttps, contextUri.Scheme, StringComparison.OrdinalIgnoreCase))
			{
				httpCookie.Secure = true;
			}
		}
		else if (context.Request.IsSecureConnection)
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
		httpCookie.Path = SPHttpUtility.UrlPathEncodeEx(path, allowHashParameter: true, encodeUnicodeCharacters: true);
		if (expires != 0)
		{
			httpCookie.Expires = DateTime.Now.AddDays(expires);
		}
		SPUtility.MarkCookieAsShareable(httpCookie, markAsShareable);
		context.Response.Cookies.Add(httpCookie);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public virtual string GetDesignTimeHtml()
	{
		StringWriter stringWriter = new StringWriter();
		HtmlTextWriter writer = new HtmlTextWriter(stringWriter);
		InDesign = true;
		Render(writer);
		InDesign = false;
		return stringWriter.ToString();
	}

	internal static void PreRenderControlTree(Control control)
	{
		if (control != null && HttpContext.Current.Items["PreRenderControlTree_Called"] == null)
		{
			PreRenderControlTreeInternal(control);
			HttpContext.Current.Items["PreRenderControlTree_Called"] = true;
		}
	}

	private static void PreRenderControlTreeInternal(Control control)
	{
		if (control == null)
		{
			return;
		}
		if (control is IPreRenderOverride preRenderOverride)
		{
			preRenderOverride.OnPreRenderOverride(new EventArgs());
		}
		if (control.Controls.Count <= 0)
		{
			return;
		}
		foreach (Control control2 in control.Controls)
		{
			PreRenderControlTreeInternal(control2);
		}
	}
}
