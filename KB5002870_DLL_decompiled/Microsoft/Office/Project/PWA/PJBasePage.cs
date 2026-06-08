using System;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.Office.Project.Conversion;
using Microsoft.Office.Project.PWA.CommonControls;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Exceptions;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.Project.PWA;

[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
public abstract class PJBasePage : LayoutsPageBase, IPJWebPage, ICallbackEventHandler
{
	protected enum PWAMasterPageType
	{
		None,
		PWA,
		PWADlg
	}

	private string _callbackArgument;

	private Dictionary<string, Control> _clientIDs;

	private WebAdminDataSet.WebAdminDataTable _webAdminSettings;

	private bool _failedAuth;

	private bool _hasPWAInstance = true;

	private UserPersistence _pjUserPersistence;

	protected CallbackScriptManager _callbackScript;

	protected PJWebMasterPage _master;

	private WorkFormatType _tsActualsUnit = WorkFormatType.Invalid;

	private TextConverter _pjTextConverter;

	public WorkFormatType TSActualsUnit
	{
		get
		{
			if (_tsActualsUnit == WorkFormatType.Invalid)
			{
				if ((byte)GetWebAdminSettings("WADMIN_TS_REPORT_UNIT_ENUM") == 0)
				{
					_tsActualsUnit = WorkFormatType.Hours;
				}
				else
				{
					_tsActualsUnit = WorkFormatType.Days;
				}
			}
			return _tsActualsUnit;
		}
	}

	internal virtual ClientApi? JsApiType => null;

	protected bool IsPWACallback
	{
		get
		{
			if (((Page)this).Request.HttpMethod == "POST")
			{
				return ((Page)this).Request.Headers["PJ_SERVER_CALLBACK"] == "1";
			}
			return false;
		}
	}

	protected bool IsPWAUpdate
	{
		get
		{
			if (((Page)this).Request.HttpMethod == "POST")
			{
				return ((Page)this).Request.Headers["PJ_SERVER_UPDATE"] == "1";
			}
			return false;
		}
	}

	public CallbackScriptManager CallbackScript
	{
		get
		{
			if (_callbackScript == null)
			{
				_callbackScript = new CallbackScriptManager((Page)(object)this);
			}
			return _callbackScript;
		}
	}

	protected string EVENTTARGET => ((Page)this).Request["__EVENTTARGET"];

	protected string EVENTARGUMENT => ((Page)this).Request["__EVENTARGUMENT"];

	protected virtual string AccessDeniedErrorMessage => PJUtility.GetLocalizedString("GENERAL_ERROR_GENERIC_ACCESS_DENIED_PAGE");

	protected override SPBasePermissions RightsRequired => (SPBasePermissions)131072;

	public PJContext PjContext
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			return PJContext.Current;
		}
	}

	public TextConverter PjTextConverter
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			if (_pjTextConverter == null)
			{
				_pjTextConverter = new TextConverter(PJContext.Current);
			}
			return _pjTextConverter;
		}
	}

	public virtual Guid PageUID
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			return Guid.Empty;
		}
	}

	public virtual bool DisabledInSharePointPermissionMode
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			return false;
		}
	}

	public virtual string PageTitle
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			return string.Empty;
		}
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		set
		{
		}
	}

	public virtual string PageDescription
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			return string.Empty;
		}
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		set
		{
		}
	}

	protected virtual PWAMasterPageType PWAMasterPage => PWAMasterPageType.PWA;

	protected PJBasePage()
		: this(null)
	{
	}

	protected PJBasePage(string pwaUrl)
	{
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		((LayoutsPageBase)this).RightsCheckMode = (RightsCheckModes)1;
		PJContext.Reset();
		if (!HttpContext.Current.User.Identity.IsAuthenticated)
		{
			ULS.SendTraceTag(17043597u, ULSCat.msoulscat_PS_ProjectSecurity, ULSTraceLevel.Medium, "User should be authenticated");
			_failedAuth = true;
			return;
		}
		try
		{
			if (pwaUrl == null)
			{
				if (SPContext.Current.Site.WebApplication.IsAdministrationWebApplication)
				{
					Guid siteIdForCurrentRequest = PWASiteInstanceSelector.GetSiteIdForCurrentRequest();
					if (siteIdForCurrentRequest == Guid.Empty)
					{
						throw new SPException(PJUtility.GetLocalizedString("GENERAL_ERROR_NO_PWA_INSTANCES"));
					}
					PJContext.GetContextForCentralAdmin(isWebServiceCall: false, siteIdForCurrentRequest);
				}
				else
				{
					PJContext.GetContext(isWebServiceCall: false, ignoreCachedContext: false);
				}
			}
			else
			{
				PJContext.GetContext(isWebServiceCall: false, pwaUrl);
			}
		}
		catch (ProjectInstanceNotFoundException)
		{
			_hasPWAInstance = false;
		}
		catch (ProjectServerUnauthorizedAccessException)
		{
			_failedAuth = true;
		}
		_webAdminSettings = null;
		_clientIDs = new Dictionary<string, Control>();
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnLoad(EventArgs e)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Expected O, but got Unknown
		SPMonitoredScope val = new SPMonitoredScope("PJBasePage - OnLoad");
		try
		{
			((LayoutsPageBase)this).OnLoad(e);
			_pjUserPersistence.ProcessUserProperties();
			PJUtility.SetNoCacheHttpResponse(((Page)this).Response);
			PjContext.SetExtraCookies();
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnPreRender(EventArgs e)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Expected O, but got Unknown
		SPMonitoredScope val = new SPMonitoredScope("PJBasePage - OnPreRender");
		try
		{
			PJUtility.SetShortcutIcon(((Control)(object)this).Page);
			PJUtility.SetBrowserPinnedTiles(((Control)(object)this).Page);
			if (IsPWAUpdate)
			{
				((Page)this).Response.Clear();
				((Page)this).Response.Write("s");
				((Page)this).Response.Write(CallbackScript.GetScript());
				((Page)this).Response.End();
				return;
			}
			((UnsecuredLayoutsPageBase)this).OnPreRender(e);
			string script = PJUtility.FormatString("var pwaRelativeUrl = unescape('{0}');", PJUtility.PJEscape(PjContext.ServerRelativeUrlForRedirect));
			((Control)(object)this).Page.ClientScript.RegisterStartupScript(((Control)(object)this).Page.GetType(), "pwasite", script, addScriptTags: true);
			SPPageContentManager.RegisterStartupScript(((Control)(object)this).Page, ((Control)(object)this).Page.GetType(), "PJ_PreFetch", "var g_PJPrefetch = 1;");
			CssRegistration.Register($"/{SPUtility.ContextLayoutsFolder}/styles/Themable/PWAStyle.css", true);
			ScriptLink.RegisterScriptAfterUI(((Control)(object)this).Page, PJUtility.PWAResxFile(new string[1] { "Utility" }), false);
			ScriptLink.RegisterOnDemand(((Control)(object)this).Page, "SP.UI.Dialog.js", false);
			ScriptLink.RegisterOnDemand(((Control)(object)this).Page, PJUtility.PWALibraryPath("shell.js"), false);
			JsApiManager.RegisterJsApiScript(((Control)(object)this).Page, ((Control)(object)this).Context);
			if (JsApiType.HasValue)
			{
				JsApiManager.RegisterApiOfType(JsApiType.Value, ((Control)(object)this).Page);
			}
			if (WizardControl.IsWizardPage(((Control)(object)this).Page))
			{
				WizardControl.RegisterWizardIntegrationScript(((Control)(object)this).Page, ((Control)(object)this).ClientID);
			}
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnPreRenderComplete(EventArgs e)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Expected O, but got Unknown
		SPMonitoredScope val = new SPMonitoredScope("PJBasePage - OnPreRenderComplete");
		try
		{
			PJUtility.WriteClientIDMap((Page)(object)this, _clientIDs);
			((Page)this).OnPreRenderComplete(e);
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected sealed override void OnPreInit(EventArgs e)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Expected O, but got Unknown
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		SPMonitoredScope val = new SPMonitoredScope("PJbasePage - OnPreInit");
		try
		{
			((LayoutsPageBase)this).OnPreInit(e);
			DetermineMasterPage();
			if (!_hasPWAInstance)
			{
				PJUtility.HandleInstanceNotFound();
				return;
			}
			if (_failedAuth)
			{
				PJUtility.HandleFailedPwaAuth();
				return;
			}
			if (!PJUtility.CheckLicense(PjContext, "[Page]:" + ((Control)(object)this).Page.GetType().Name))
			{
				PJUtility.HandleFailedProjectLicenseCheck();
				return;
			}
			if (!PjContext.IsCentralAdmin)
			{
				PJUtility.PerformGregorianCalendarCheck(PjContext);
			}
			if (DisabledInSharePointPermissionMode && PjContext.Security.PermissionMode == Security.PermissionMode.SharePoint)
			{
				throw new SPException(PJUtility.GetLocalizedString("GENERAL_ERROR_PAGE_DOES_NOT_SUPPORT_SHAREPOINT_PERMISSION_MODE"), 16908293);
			}
			if (!IsPWACallback && !CheckPagePermission())
			{
				throw new ProjectServerUnauthorizedAccessException();
			}
			_master = ((Page)this).Master as PJWebMasterPage;
			_pjUserPersistence = new UserPersistence((Page)(object)this);
			if (((Page)this).IsPostBack && !((UnsecuredLayoutsPageBase)this).IsDialogMode)
			{
				SPUtility.ValidateFormDigest();
			}
			if (IsPWACallback)
			{
				((Page)this).Response.Cache.SetNoStore();
				string text = ((Page)this).Request.Form["PWAXMLData"];
				if (text != null)
				{
					RaiseCallbackEvent(text);
					((Page)this).Response.Clear();
					((Page)this).Response.Write(GetCallbackResult());
					((Page)this).Response.End();
				}
			}
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnUnload(EventArgs e)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Expected O, but got Unknown
		SPMonitoredScope val = new SPMonitoredScope("PJBasePage - OnUnload");
		try
		{
			((Control)this).OnUnload(e);
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void Render(HtmlTextWriter writer)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Expected O, but got Unknown
		SPMonitoredScope val = new SPMonitoredScope("PJBasePage - Render");
		try
		{
			if (IsPWAUpdate)
			{
				((Page)this).Response.Clear();
				((Page)this).Response.Write("s");
				((Page)this).Response.Write(CallbackScript.GetScript());
				((Page)this).Response.End();
			}
			else
			{
				((UnsecuredLayoutsPageBase)this).Render(writer);
			}
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	protected void LogUserEngagement(string pageName)
	{
		SPUserEngagement.WriteLog("PJO_PWA_" + pageName + "_PageLoad", (Dictionary<string, object>)null);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void RenderChildren(HtmlTextWriter writer)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Expected O, but got Unknown
		SPMonitoredScope val = new SPMonitoredScope("PJBasePage - RenderChildren");
		try
		{
			((UnsecuredLayoutsPageBase)this).RenderChildren(writer);
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnError(EventArgs e)
	{
		PJUtility.HandlePageError();
		((TemplateControl)this).OnError(e);
	}

	public string PJEscape(string str)
	{
		return PJUtility.PJEscape(str);
	}

	public string PJUnescape(string str)
	{
		return PJUtility.PJUnescape(str);
	}

	public Guid GetQSGuid(string propertyName)
	{
		return PJUtility.GetQSGuid(((Control)(object)this).Context.Request, propertyName);
	}

	public int GetQSNumber(string propertyName)
	{
		return PJUtility.GetQSNumber(((Control)(object)this).Context.Request, propertyName);
	}

	public string GetQS(string propertyName)
	{
		return PJUtility.GetQS(((Control)(object)this).Context.Request, propertyName);
	}

	public int GetFormNumber(string propertyName)
	{
		return PJUtility.GetFormNumber(((Control)(object)this).Context.Request, propertyName);
	}

	public string GetForm(string propertyName)
	{
		return PJUtility.GetForm(((Control)(object)this).Context.Request, propertyName);
	}

	public void SetTSHoursPerDay(TextConverter textConv)
	{
		if (textConv != null)
		{
			textConv.MinutesPerDay = (int)((double)(decimal)GetWebAdminSettings("WADMIN_TS_HOURS_PER_DAY") / 1000.0);
			textConv.MinutesPerWeek = (int)((double)(decimal)GetWebAdminSettings("WADMIN_TS_HOURS_PER_WEEK") / 1000.0);
		}
	}

	public bool InitRibbon(RibbonTab initialTab, RibbonTab[] visibleTabs, RibbonContextualGroup[] contextualGroups)
	{
		return InitRibbon(initialTab, visibleTabs, contextualGroups, null);
	}

	public bool InitRibbon(RibbonTab initialTab, RibbonTab[] visibleTabs, RibbonContextualGroup[] contextualGroups, RibbonItem[] trimmedItems)
	{
		RibbonInitializer ribbonInitializer = new RibbonInitializer(((Control)(object)this).Page);
		ribbonInitializer.InitialTab = initialTab;
		ribbonInitializer.VisibleTabs = visibleTabs;
		ribbonInitializer.ContextualGroups = contextualGroups;
		ribbonInitializer.TrimmedItems = trimmedItems;
		return ribbonInitializer.Initialize(PjContext);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public string SetGB18030()
	{
		return PJUtility.SetGB18030(PJContext.Current);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public object GetWebAdminSettings(string fieldName)
	{
		if (_webAdminSettings == null)
		{
			if (!PjContext.IsCentralAdmin)
			{
				_webAdminSettings = PJContext.Current.PSI.PWAWebService.AdminReadServerConfigSettings().WebAdmin;
			}
			else
			{
				_webAdminSettings = PJContext.Current.InProc.PWA.ElevatedAdminReadServerConfigSettings().WebAdmin;
			}
		}
		return PJUtility.GetWebAdminSettings(_webAdminSettings, fieldName);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public string GetLocalizedString(string stringID, params object[] rgParams)
	{
		return PJUtility.GetLocalizedString(stringID, rgParams);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public void AddClientIDReference(Control control)
	{
		PJUtility.AddClientIDReference(_clientIDs, control);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public string GetClientIDMapCallbackScript()
	{
		return PJUtility.GetClientIDMapCallbackScript((Page)(object)this, _clientIDs);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public void LeavePage()
	{
		PJUtility.LeavePage((Page)(object)this);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public void LeavePage(string retUrl)
	{
		PJUtility.LeavePage(retUrl, PjContext);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public virtual bool CheckPagePermission()
	{
		return SiteMapPermissions.CheckUserPagePermission(PjContext, PageUID);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public virtual object GetUserProperty(string propKey)
	{
		return _pjUserPersistence.GetProperty(propKey);
	}

	public virtual void SetUserProperty(string propKey, object propValue)
	{
		_pjUserPersistence.SetProperty(propKey, propValue);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public virtual void OnPersistUserProperty(string propKey, object propValue)
	{
	}

	public virtual void LockPageProperties()
	{
	}

	protected virtual string ProcessCallback(string arg)
	{
		return string.Empty;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public virtual void RaiseCallbackEvent(string eventArgument)
	{
		_callbackArgument = eventArgument;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public virtual string GetCallbackResult()
	{
		//IL_0019: Expected O, but got Unknown
		try
		{
			SPUtility.ValidateFormDigest();
			return ProcessCallback(_callbackArgument);
		}
		catch (SPException ex)
		{
			SPException ex2 = ex;
			if (ex2.ErrorCode == -2130575251 || ex2.ErrorCode == -2130575252)
			{
				ULS.SendTraceTag(19931585u, ULSCat.msoulscat_PS_ProjectWebAccess, ULSTraceLevel.Medium, GeneralExceptionHandler.GetExceptionLoggingMessage((Exception)(object)ex2, "Canary token Validation failed for page : {0}", PageTitle));
				return PJUtility.FormatString("<PWARETURN><DATA ID=\"idError\">{0}</DATA><DATA ID=\"idMessage\">{1}</DATA></PWARETURN>", 26031, PJUtility.GetLocalizedString("GENERIC_SERVER_FORM_DIGEST_ERROR"));
			}
			ULS.SendTraceTag(19931586u, ULSCat.msoulscat_PS_ProjectWebAccess, ULSTraceLevel.Medium, GeneralExceptionHandler.GetExceptionLoggingMessage((Exception)(object)ex2, "SPException occurred loading page : {0}", PageTitle));
			return "<PWARETURN><DATA ID=\"idError\">-1</DATA><DATA ID=\"idMessage\">Error</DATA></PWARETURN>";
		}
		catch (Exception ex3)
		{
			ULS.SendTraceTag(19931587u, ULSCat.msoulscat_PS_ProjectWebAccess, ULSTraceLevel.Medium, GeneralExceptionHandler.GetExceptionLoggingMessage(ex3, "Exception occurred loading page : {0}", PageTitle));
			return "<PWARETURN><DATA ID=\"idError\">-1</DATA><DATA ID=\"idMessage\">Error</DATA></PWARETURN>";
		}
	}

	private void DetermineMasterPage()
	{
		if (PWAMasterPage != PWAMasterPageType.None)
		{
			((Page)(object)this).MasterPageFile = string.Format(CultureInfo.InvariantCulture, "~/{0}/pwa/{1}.master", new object[2]
			{
				SPUtility.ContextLayoutsFolder,
				PWAMasterPage.ToString()
			});
			((Page)this).Master.MasterPageFile = SPControl.GetContextWeb(((Control)(object)this).Context).MasterUrl;
		}
	}
}
