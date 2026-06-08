using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.Security.Permissions;
using System.Threading;
using System.Web;
using System.Web.Services.Protocols;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using Microsoft.Office.Project.Server.Exceptions;
using Microsoft.Office.Project.Server.Library;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.Office.Project.PWA.WebParts;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public abstract class PWAPart : PWAResiliencyPart, IDesignTimeHtmlProvider, IWebPartPageComponentProvider
{
	protected const string JSGridSerializerPagingInfo = "FirstVisible:40";

	protected ITemplate ControlTemplate;

	protected PWAPartTemplateContainer TemplateContainer;

	protected bool EnablePersonalization;

	protected WebPartUserPersistence PartPersistence;

	protected Dictionary<string, PWAPartTemplate> PWAPartTemplates;

	private PJContext _pjContext;

	private CommandHandlerGroup _commandHandlers;

	private string _PsiUrl = string.Empty;

	private bool _SPRibbonScriptRegistered;

	internal virtual ClientApi? JsApiType => null;

	protected virtual string TemplateId => ((object)this).GetType().Name;

	protected virtual string TemplateFile => PJUtility.PWALibraryPathFromRoot("PWAParts.ascx");

	protected internal sealed override PJContext PjContext
	{
		get
		{
			return _pjContext;
		}
		set
		{
			_pjContext = value;
		}
	}

	[Personalizable(PersonalizationScope.Shared)]
	[WebBrowsable(false)]
	public string WebPartSource { get; set; }

	[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
	[WebBrowsable(false)]
	public CommandHandlerGroup CommandHandlers
	{
		get
		{
			if (_commandHandlers == null)
			{
				_commandHandlers = new CommandHandlerGroup();
			}
			return _commandHandlers;
		}
		set
		{
			_commandHandlers = value;
		}
	}

	[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
	[WebBrowsable(false)]
	public SPRibbon Ribbon { get; set; }

	protected virtual RibbonTab SPRibbonInitialTab => RibbonTab.SPRibbon_ReadTabId;

	protected virtual bool CanOverWriteInitialTab => false;

	protected virtual RibbonTab[] SPRibbonVisibleTabs => new RibbonTab[1];

	protected virtual RibbonContextualGroup[] SPRibbonContextualGroups => null;

	protected virtual RibbonItem[] SPRibbonTrimmedItems => null;

	protected virtual bool HideBrowseTab => false;

	protected virtual bool MinimizeRibbon => false;

	protected virtual bool PrefetchScript => true;

	protected virtual string SPRibbonScript => null;

	protected virtual Guid? HomePageUID => null;

	public WebPartContextualInfo WebPartContextualInfo
	{
		get
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Expected O, but got Unknown
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Expected O, but got Unknown
			//IL_0081: Unknown result type (might be due to invalid IL or missing references)
			//IL_0088: Expected O, but got Unknown
			WebPartContextualInfo val = new WebPartContextualInfo();
			val.AllowFirstTabOverride = true;
			if (SPRibbonContextualGroups != null)
			{
				RibbonContextualGroup[] sPRibbonContextualGroups = SPRibbonContextualGroups;
				foreach (RibbonContextualGroup ribbonContextualGroup in sPRibbonContextualGroups)
				{
					IList<WebPartRibbonContextualGroup> contextualGroups = val.ContextualGroups;
					WebPartRibbonContextualGroup val2 = new WebPartRibbonContextualGroup();
					val2.Id = ribbonContextualGroup.GetId();
					val2.Command = ribbonContextualGroup.GetCommand();
					contextualGroups.Add(val2);
				}
			}
			if (SPRibbonVisibleTabs != null)
			{
				RibbonTab[] sPRibbonVisibleTabs = SPRibbonVisibleTabs;
				foreach (RibbonTab ribbonTab in sPRibbonVisibleTabs)
				{
					IList<WebPartRibbonTab> tabs = val.Tabs;
					WebPartRibbonTab val3 = new WebPartRibbonTab();
					val3.Id = ribbonTab.GetId();
					tabs.Add(val3);
				}
			}
			val.ConvertableToNormalTab = true;
			val.PageComponentId = SPRibbon.GetWebPartPageComponentId((WebPart)(object)this);
			return val;
		}
	}

	[Personalizable(PersonalizationScope.User)]
	[Resources("WEBPARTS_PWAPART_PSIURL_TEXT", "WEBPARTS_PWATOOLPART_PROP_PANE_TITLE_TEXT", "WEBPARTS_PWAPART_PSIURL_ALT")]
	[WebBrowsable(true)]
	public virtual string PsiUrl
	{
		get
		{
			if (!string.IsNullOrEmpty(_PsiUrl))
			{
				return _PsiUrl;
			}
			return PJUtility.GetPWASiteUrl(((Control)(object)this).Context, rebaseForCurrentZone: true);
		}
		set
		{
			//IL_0025: Unknown result type (might be due to invalid IL or missing references)
			if (!KillSwitch.ProjectSiteEncodeKillSwitch_IsActivated && !PJUtility.IsValidSPUrl(value))
			{
				throw new WebPartPageUserException(PJUtility.GetLocalizedString("ADMIN_ENTERPRISE_PROJECT_TYPE_DETAILS_ERROR_INVALID_URI", value));
			}
			_PsiUrl = (string.IsNullOrEmpty(value) ? string.Empty : value).TrimEnd('/');
			EnsurePJContextInitializedForWebPart(forceReinit: true);
		}
	}

	protected virtual string GeneralErrorCtlName => null;

	public virtual bool SetClientProperty(string sPropName, object value)
	{
		return false;
	}

	protected bool WebpartIsOnItsHome()
	{
		if (((Control)(object)this).Page is PJBaseWebPartPage && HomePageUID.HasValue)
		{
			Guid pageUID = ((PJBaseWebPartPage)(object)((Control)(object)this).Page).PageUID;
			Guid? homePageUID = HomePageUID;
			if (pageUID == homePageUID)
			{
				return true;
			}
		}
		return false;
	}

	protected void InitAxTaskLauncherScript()
	{
		ScriptLink.RegisterOnDemand(((Control)(object)this).Page, PJUtility.PWALibraryPath("ActiveXTaskLauncher.js"), false);
		((Control)(object)this).Page.ClientScript.RegisterStartupScript(((Control)(object)this).Page.GetType(), PJUtility.FormatString("{0}_AX_TASKLAUNCH_INIT", ((Control)(object)this).ID), ActiveXTaskLauncherUtil.GenerateInitializationScript(showAlerts: false, PsiUrl), addScriptTags: true);
	}

	protected PWAPart()
	{
		((Part)(object)this).ChromeType = PartChromeType.TitleOnly;
		((WebPart)(object)this).HelpMode = WebPartHelpMode.Modeless;
		((WebPart)(object)this).HelpUrl = string.Format(CultureInfo.InvariantCulture, "/{0}/help.aspx?Key={1}&lcid={2}", new object[3]
		{
			SPUtility.ContextLayoutsFolder,
			HttpUtility.UrlEncode("MS.PWA.WebPart_" + ((object)this).GetType().Name),
			Thread.CurrentThread.CurrentCulture.LCID
		});
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void PWA_OnInit(EventArgs e)
	{
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Invalid comparison between Unknown and I4
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Invalid comparison between Unknown and I4
		EnsurePJContextInitializedForWebPart(forceReinit: false);
		if (!PJUtility.CheckLicense(PjContext, "[PWAPart]:" + ((object)this).GetType().Name))
		{
			throw new UserUnlicensedException();
		}
		EnableScriptPrefetch();
		WebPartManager currentWebPartManager = WebPartManager.GetCurrentWebPartManager(((Control)(object)this).Page);
		SPWebPartManager val = (SPWebPartManager)(object)((currentWebPartManager is SPWebPartManager) ? currentWebPartManager : null);
		EnablePersonalization = val != null && ((int)val.GetPermissions((WebPart)(object)this) == 1 || (int)val.GetPermissions((WebPart)(object)this) == 0);
		PartPersistence = new WebPartUserPersistence((WebPart)(object)this);
		PartPersistence.ProcessUserProperties();
		ControlTemplate = GetWebPartTemplate();
		if (ControlTemplate != null)
		{
			((Control)(object)this).Controls.Clear();
			TemplateContainer = new PWAPartTemplateContainer(this);
			ControlTemplate.InstantiateIn(TemplateContainer);
			((Control)(object)this).Controls.Add(TemplateContainer);
			InitUITemplate();
			RegisterChildren(TemplateContainer.Controls);
		}
		((WebControl)(object)this).Attributes.Add("Name", "WPClass:" + TemplateId);
		base.PWA_OnInit(e);
		((Panel)(object)this).Direction = ((!PjContext.IsLanguageCultureRightToLeft) ? ContentDirection.LeftToRight : ContentDirection.RightToLeft);
	}

	private void EnableScriptPrefetch()
	{
		if (PrefetchScript)
		{
			SPPageContentManager.RegisterStartupScript(((Control)(object)this).Page, ((Control)(object)this).Page.GetType(), "PJ_PreFetch", "var g_PJPrefetch = 1;");
		}
		else
		{
			SPPageContentManager.RegisterStartupScript(((Control)(object)this).Page, ((Control)(object)this).Page.GetType(), "PJ_PreFetch", "var g_PJPrefetch = 0;SP.SOD.set_prefetch(0);");
		}
	}

	protected string GetLocalizedErrorMessageFromSoapException(SoapException se)
	{
		PSClientError pSClientError = new PSClientError(se);
		PSErrorInfo[] allErrors = pSClientError.GetAllErrors();
		string result = string.Empty;
		if (allErrors.Length > 0)
		{
			PSErrorID errId = allErrors[0].ErrId;
			if (errId == PSErrorID.AdminViewNotAccessibleToUser)
			{
				result = PJUtility.GetLocalizedString("ADMIN_VIEWSMAIN_VIEW_PERMISSION_ALERT");
			}
		}
		return result;
	}

	protected virtual ITemplate GetWebPartTemplate()
	{
		LoadTemplates();
		if (PWAPartTemplates != null && PWAPartTemplates.ContainsKey(TemplateId))
		{
			return PWAPartTemplates[TemplateId].Template;
		}
		return null;
	}

	protected override void PWA_OnLoad(EventArgs e)
	{
		base.PWA_OnLoad(e);
	}

	protected void LogUserEngagement(string pageName)
	{
		SPUserEngagement.WriteLog("PJO_PWA_" + pageName + "_PageLoad", (Dictionary<string, object>)null);
	}

	private void RegisterChildren(ControlCollection controls)
	{
		if (controls == null)
		{
			return;
		}
		foreach (Control control in controls)
		{
			if (control is IPWAPartChild)
			{
				((IPWAPartChild)control).PwaPart = this;
			}
			RegisterChildren(control.Controls);
		}
	}

	protected override void PWA_CreateChildControls()
	{
		base.PWA_CreateChildControls();
	}

	protected override void PWA_OnDataBinding(EventArgs e)
	{
		base.PWA_OnDataBinding(e);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override bool RequiresWebPartClientScript()
	{
		return false;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void PWA_OnPreRender(EventArgs e)
	{
		RibbonInitializer ribbonInitializer = new RibbonInitializer(((Control)(object)this).Page);
		ribbonInitializer.InitialTab = SPRibbonInitialTab;
		ribbonInitializer.CanOverWriteInitialTab = CanOverWriteInitialTab;
		ribbonInitializer.VisibleTabs = SPRibbonVisibleTabs;
		ribbonInitializer.ContextualGroups = SPRibbonContextualGroups;
		ribbonInitializer.TrimmedItems = SPRibbonTrimmedItems;
		ribbonInitializer.HideBrowseTab = HideBrowseTab;
		ribbonInitializer.MinimizeRibbon = MinimizeRibbon;
		ribbonInitializer.Initialize(PjContext);
		JsApiManager.RegisterJsApiScript(((Control)(object)this).Page, ((Control)(object)this).Context);
		if (JsApiType.HasValue)
		{
			JsApiManager.RegisterApiOfType(JsApiType.Value, ((Control)(object)this).Page);
		}
		ScriptLink.EnableScriptGlobalization = true;
		ScriptLink.RegisterScriptAfterUI(((Control)(object)this).Page, PJUtility.PWAResxFile(new string[1] { "Utility" }), false);
		ScriptLink.RegisterOnDemand(((Control)(object)this).Page, "SP.UI.Dialog.js", false);
		base.PWA_OnPreRender(e);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void PWA_Render(HtmlTextWriter writer)
	{
		InitSPRibbonScript();
		base.PWA_Render(writer);
	}

	protected void InitSPRibbonScript()
	{
		if (!_SPRibbonScriptRegistered)
		{
			string sPRibbonScript = SPRibbonScript;
			if (!string.IsNullOrEmpty(sPRibbonScript))
			{
				((Control)(object)this).Page.ClientScript.RegisterStartupScript(((object)this).GetType(), ((Control)(object)this).ID + "_SPRibbonScript", sPRibbonScript, addScriptTags: true);
				_SPRibbonScriptRegistered = true;
			}
		}
	}

	protected virtual void AddWebPartGeneralErrorMessage(string errorMessage)
	{
		if (GeneralErrorCtlName == null)
		{
			return;
		}
		Control control = TemplateContainer.FindControl(GeneralErrorCtlName);
		if (control != null)
		{
			try
			{
				string text = PJUtility.FormatString("<div style=\"padding: 10px; text-align: {0};\">{1}</div>", PjContext.LanguageDirection.left, errorMessage);
				control.Controls.AddAt(0, new LiteralControl(text));
			}
			catch (HttpException)
			{
			}
		}
	}

	protected sealed override void PWA_PageLoadComplete(object sender, EventArgs e)
	{
		if (((Control)(object)this).Page == null)
		{
			return;
		}
		if (!(((Control)(object)this).Page is IPJWebPage))
		{
			CssRegistration.Register($"/{SPUtility.ContextLayoutsFolder}/styles/Themable/PWAStyle.css", true);
			if (!string.IsNullOrEmpty(PsiUrl))
			{
				PJUtility.RegisterPWAClientGlobalVariables(((Control)(object)this).Page, PjContext);
			}
		}
		PageLoadComplete();
	}

	protected void LoadTemplates()
	{
		Control control = ((Control)(object)this).Page.LoadControl(TemplateFile);
		if (control == null)
		{
			return;
		}
		PWAPartTemplates = new Dictionary<string, PWAPartTemplate>(control.Controls.Count);
		foreach (Control control2 in control.Controls)
		{
			if (control2 is PWAPartTemplate pWAPartTemplate)
			{
				PWAPartTemplates.Add(pWAPartTemplate.ID, pWAPartTemplate);
			}
		}
	}

	public void AddClientIdReference(Control control)
	{
		if (((Control)(object)this).Page is IPJWebPage iPJWebPage)
		{
			iPJWebPage.AddClientIDReference(control);
		}
	}

	protected virtual void InitUITemplate()
	{
	}

	protected virtual void PageLoadComplete()
	{
		((Control)(object)this).DataBind(raiseOnDataBinding: true);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override string LoadResource(string id)
	{
		return PJUtility.GetLocalizedString(id);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	private void EnsurePJContextInitializedForWebPart(bool forceReinit)
	{
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_013d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		if (PjContext != null && !forceReinit)
		{
			return;
		}
		if (string.IsNullOrEmpty(PsiUrl))
		{
			base.PwaWebPartErrorMessage = PJUtility.GetLocalizedString("WEBPARTS_PWAPART_BLANKPSIURL_ERR", ((Part)(object)this).Title);
			throw new WebPartPageUserException(PJUtility.GetLocalizedString("ADMIN_ENTERPRISE_PROJECT_TYPE_DETAILS_ERROR_INVALID_URI_BAD_PROTOCOL", ((Part)(object)this).Title));
		}
		PJContext pJContext = null;
		try
		{
			pJContext = PJContext.GetContextNonCached(isWebServiceCall: false, PsiUrl);
			if (pJContext == null)
			{
				throw new WebPartPageUserException(PJUtility.GetLocalizedString("ADMIN_ENTERPRISE_PROJECT_TYPE_DETAILS_ERROR_INVALID_URI", HttpUtility.UrlEncode(PsiUrl)));
			}
			pJContext.SitePath = PsiUrl;
		}
		catch (Exception ex)
		{
			if (ex is ProjectInstanceNotFoundException)
			{
				base.PwaWebPartErrorMessage = PJUtility.GetLocalizedString("GENERAL_ERROR_NO_PWA_INSTANCES");
			}
			else if (ex is ProjectServerUnauthorizedAccessException)
			{
				base.PwaWebPartErrorMessage = SPResource.GetString(CultureInfo.CurrentUICulture, "AccessDeniedPage_SomeSiteAccess", new object[0]);
			}
			else
			{
				base.PwaWebPartErrorMessage = PJUtility.GetLocalizedString("WEBPARTS_PWAPART_INVALIDPSIURL_ERR", HttpUtility.HtmlEncode(PsiUrl));
			}
			if (!forceReinit)
			{
				throw new WebPartPageUserException(PJUtility.GetLocalizedString("ADMIN_ENTERPRISE_PROJECT_TYPE_DETAILS_ERROR_INVALID_URI", HttpUtility.UrlEncode(PsiUrl)), ex);
			}
			return;
		}
		if (PjContext != null)
		{
			PjContext.Dispose();
		}
		PjContext = pJContext;
	}

	protected virtual void Dispose(bool disposing)
	{
		if (disposing)
		{
			if (PjContext != null)
			{
				PjContext.Dispose();
				PjContext = null;
			}
			if (TemplateContainer != null)
			{
				TemplateContainer.Dispose();
			}
			((WebPart)this).Dispose();
		}
	}

	public sealed override void Dispose()
	{
		Dispose(disposing: true);
		GC.SuppressFinalize(this);
	}

	public virtual string GetDesignTimeHtml()
	{
		return string.Empty;
	}
}
