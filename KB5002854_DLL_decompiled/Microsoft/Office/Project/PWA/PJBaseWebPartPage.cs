using System;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Permissions;
using System.Web.UI;
using Microsoft.Office.Project.Conversion;
using Microsoft.Office.Project.Server.Exceptions;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.Office.Project.PWA;

[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
public abstract class PJBaseWebPartPage : WebPartPage, IPJWebPage, ICallbackEventHandler
{
	private Dictionary<string, Control> _clientIDs;

	private WebAdminDataSet.WebAdminDataTable _webAdminSettings;

	private TextConverter _pjTextConverter;

	private UserPersistence _pjUserPersistence;

	protected CallbackScriptManager _callbackScript;

	protected PJWebMasterPage _master;

	private bool _hasPJContext;

	private bool m_fPagePropertyLocked;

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

	public CallbackScriptManager CallbackScript => _callbackScript;

	public virtual Guid PageUID => Guid.Empty;

	public string PageTitle
	{
		get
		{
			if (_master == null)
			{
				return string.Empty;
			}
			return _master.PageTitle;
		}
		set
		{
			if (!m_fPagePropertyLocked && _master != null && value != null)
			{
				_master.PageTitle = value;
			}
		}
	}

	public string PageDescription
	{
		get
		{
			if (_master == null)
			{
				return string.Empty;
			}
			return _master.PageDescription;
		}
		set
		{
			if (!m_fPagePropertyLocked && _master != null && value != null)
			{
				_master.PageDescription = value;
			}
		}
	}

	public PJContext PjContext
	{
		get
		{
			if (!_hasPJContext)
			{
				throw new ProjectInstanceNotFoundException(string.Format(CultureInfo.InvariantCulture, "PJContext.Current is not available because the project instance object is not present for site ID {0}", new object[1] { SPContext.Current.Site.ID }));
			}
			return PJContext.Current;
		}
	}

	public TextConverter PjTextConverter
	{
		get
		{
			if (_pjTextConverter == null)
			{
				_pjTextConverter = new TextConverter(PjContext);
			}
			return _pjTextConverter;
		}
	}

	public virtual bool CheckPagePermission()
	{
		return SiteMapPermissions.CheckUserPagePermission(PjContext, PageUID);
	}

	public virtual object GetUserProperty(string propKey)
	{
		return _pjUserPersistence.GetProperty(propKey);
	}

	public virtual void SetUserProperty(string propKey, object propValue)
	{
		_pjUserPersistence.SetProperty(propKey, propValue);
	}

	public virtual void OnPersistUserProperty(string propKey, object propValue)
	{
	}

	public void LockPageProperties()
	{
		m_fPagePropertyLocked = true;
	}

	protected PJBaseWebPartPage()
	{
		PJContext.Reset();
		_hasPJContext = true;
		try
		{
			PJContext.GetContext(isWebServiceCall: false, ignoreCachedContext: false);
		}
		catch (ProjectInstanceNotFoundException)
		{
			_hasPJContext = false;
		}
		catch (ProjectServerUnauthorizedAccessException)
		{
			_hasPJContext = false;
		}
		_webAdminSettings = null;
		_clientIDs = new Dictionary<string, Control>();
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected sealed override void OnPreInit(EventArgs e)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Expected O, but got Unknown
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		SPMonitoredScope val = new SPMonitoredScope("PJBaseWebPartPage - OnPreInit");
		try
		{
			DetermineMasterPage();
			if (_hasPJContext)
			{
				if (((Page)this).IsPostBack)
				{
					try
					{
						SPUtility.ValidateFormDigest();
					}
					catch (SPException)
					{
						throw new SPException(PJUtility.GetLocalizedString("GENERIC_SERVER_FORM_DIGEST_ERROR"));
					}
				}
				if (!PjContext.IsCentralAdmin)
				{
					PJUtility.PerformGregorianCalendarCheck(PjContext);
				}
				if (!CheckPagePermission())
				{
					throw new ProjectServerUnauthorizedAccessException();
				}
				_master = ((Page)this).Master as PJWebMasterPage;
				_pjUserPersistence = new UserPersistence((Page)(object)this);
			}
			((DeltaPage)this).OnPreInit(e);
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnLoad(EventArgs e)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Expected O, but got Unknown
		SPMonitoredScope val = new SPMonitoredScope("PJBaseWebPartPage - OnLoad");
		try
		{
			((Control)this).OnLoad(e);
			if (_hasPJContext)
			{
				_pjUserPersistence.ProcessUserProperties();
				PJUtility.SetNoCacheHttpResponse(((Page)this).Response);
				PjContext.SetExtraCookies();
				PJUtility.RegisterPWAClientGlobalVariables((Page)(object)this, PjContext);
				PJUtility.RegisterWCAlertScript((Page)(object)this, PjContext);
				PJUtility.RegisterCallbackScripts((Page)(object)this);
				PJUtility.RegisterDelegateScripts((Page)(object)this, PjContext);
				PJUtility.RegisterReadOnlyStatusBarScripts((Page)(object)this, PjContext);
			}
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
		SPMonitoredScope val = new SPMonitoredScope("PJBaseWebPartPage - OnPreRender");
		try
		{
			if (_hasPJContext)
			{
				PJUtility.SetShortcutIcon(((Control)(object)this).Page);
				PJUtility.SetBrowserPinnedTiles(((Control)(object)this).Page);
				CssRegistration.Register($"/{SPUtility.ContextLayoutsFolder}/styles/Themable/PWAStyle.css", true);
				JsApiManager.RegisterJsApiScript(((Control)(object)this).Page, ((Control)(object)this).Context);
				DisableSPRibbonImagePrefetch();
			}
			((WebPartPage)this).OnPreRender(e);
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	private void DisableSPRibbonImagePrefetch()
	{
		SPPageContentManager.RegisterStartupScript(((Control)(object)this).Page, ((Control)(object)this).Page.GetType(), "DisableSPRibbonImageCluster", "SP.SOD.set_ribbonImagePrefetchEnabled(false);");
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnPreRenderComplete(EventArgs e)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Expected O, but got Unknown
		SPMonitoredScope val = new SPMonitoredScope("PJBaseWebPartPage - PnPreRenderComplete");
		try
		{
			if (_hasPJContext)
			{
				PJUtility.WriteClientIDMap((Page)(object)this, _clientIDs);
			}
			((Page)this).OnPreRenderComplete(e);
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
		SPMonitoredScope val = new SPMonitoredScope("PJBaseWebPartPage - Render");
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
				((WebPartPage)this).Render(writer);
			}
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void RenderChildren(HtmlTextWriter writer)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Expected O, but got Unknown
		SPMonitoredScope val = new SPMonitoredScope("PJBaseWebPartPage - RenderChildren");
		try
		{
			((Control)this).RenderChildren(writer);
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
		SPMonitoredScope val = new SPMonitoredScope("PJBaseWebPartPAge - OnUnload");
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
	protected override void OnError(EventArgs e)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Expected O, but got Unknown
		SPMonitoredScope val = new SPMonitoredScope("PJBaseWebPartPage - OnError");
		try
		{
			PJUtility.HandlePageError();
			((TemplateControl)this).OnError(e);
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	public void AddClientIDReference(Control control)
	{
		PJUtility.AddClientIDReference(_clientIDs, control);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public string GetClientIDMapCallbackScript()
	{
		return PJUtility.GetClientIDMapCallbackScript((Page)(object)this, _clientIDs);
	}

	public string GetLocalizedString(string stringID, params object[] rgParams)
	{
		return PJUtility.GetLocalizedString(stringID, rgParams);
	}

	public object GetWebAdminSettings(string fieldName)
	{
		if (_webAdminSettings == null)
		{
			_webAdminSettings = PjContext.PSI.PWAWebService.AdminReadServerConfigSettings().WebAdmin;
		}
		return PJUtility.GetWebAdminSettings(_webAdminSettings, fieldName);
	}

	public string SetGB18030()
	{
		return PJUtility.SetGB18030(PjContext);
	}

	public void LeavePage()
	{
		PJUtility.LeavePage((Page)(object)this);
	}

	public void LeavePage(string retUrl)
	{
		PJUtility.LeavePage(retUrl, PjContext);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public void RaiseCallbackEvent(string eventArgument)
	{
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public string GetCallbackResult()
	{
		return null;
	}

	private void DetermineMasterPage()
	{
		((Page)(object)this).MasterPageFile = string.Format(CultureInfo.InvariantCulture, "~/{0}/pwa/{1}", new object[2]
		{
			SPUtility.ContextLayoutsFolder,
			"pwa.master"
		});
		((Page)this).Master.MasterPageFile = SPControl.GetContextWeb(((Control)(object)this).Context).MasterUrl;
	}
}
