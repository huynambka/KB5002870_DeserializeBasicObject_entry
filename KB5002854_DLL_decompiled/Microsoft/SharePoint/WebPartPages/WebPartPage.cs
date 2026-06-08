using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Security.Permissions;
using System.Web;
using System.Web.SessionState;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.ApplicationRuntime;
using Microsoft.SharePoint.ClientSideComponent;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Library;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.WebPartPages;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
public class WebPartPage : DeltaPage, IRequiresSessionState
{
	private LiteralControl _beginToolPaneTable;

	private LiteralControl _middleTable;

	private LiteralControl _endTable;

	private bool _exclusion;

	private Guid[] _fieldClientSideComponentIds;

	private Guid[] _listCustomActionClientSideComponentIds;

	private Guid[] _pageCustomActionClientSideComponentIds;

	internal UpdatePanel panelZone;

	internal WebPartZone wpz;

	private bool m_hasJSLink;

	private bool m_renderScriptLink = true;

	private static readonly Guid s_forceP12ToSPListNextUI = new Guid("6B30A185-314F-41BA-AA0F-D383B825D542");

	private static readonly Guid s_logDocSetKillSwitch = new Guid("B65BF83F-6AEB-4497-97DB-89F71D833F71");

	private static readonly Guid s_checkListSupportModernUXKillSwitch = new Guid("38014149-A059-4BDE-AD31-7F7435DC5157");

	private static readonly Guid s_allowIFrameKillSwitch = new Guid("5FBD4689-6154-4567-985F-73162899DD45");

	private static readonly Guid s_issoScriptInjectionKillswitch = new Guid("ca8b0aca-0912-42b0-b0d0-9df5d3b39579");

	internal static readonly Guid s_RegisterDeferredControlWhenRender = new Guid("3779A050-EA2E-4506-B25D-4E6ED6806CD2");

	private SPWebPartManager SPWebPartManager => WebPartManager.GetCurrentWebPartManager(this) as SPWebPartManager;

	protected override bool HasJSLink => m_hasJSLink;

	protected override bool RenderScriptLink => m_renderScriptLink;

	protected override bool ClientAllowsFraming
	{
		get
		{
			if (!base.IsClientRender)
			{
				return false;
			}
			if (DeltaPage.IsModernScenarioAndSupportsFraming())
			{
				return true;
			}
			if (!SPKillSwitch.IsActivated(s_allowIFrameKillSwitch, "1/10/2018", "Allow webpartpage iframing") && ClientSidePageGenerator.AllowFraming)
			{
				return true;
			}
			return base.ClientAllowsFraming;
		}
	}

	protected override bool ShouldDeferRenderModuleLink
	{
		get
		{
			bool flag = (SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.AllowUnghostedPageForOnePageNavigation)) || SPUtility.GetThreadContextValue("IsGhostedPage", defaultValue: true);
			return DeltaPage.ClassicToModernOnePageNavigationEnabled && SPUtility.GetThreadContextValue("ShouldDeferLoadModuleLinkControl", defaultValue: false) && SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.SPListNext) && Page != null && !Page.IsPostBack && !Page.IsCallback && !base.IsClientRender && flag && !SPUtility.IsSearchCrawlerRequest(base.Request);
		}
	}

	protected override bool ShouldLoadSPFramework
	{
		get
		{
			if (!base.IsClientRender)
			{
				return false;
			}
			return GetShouldLoadSPFramework(_fieldClientSideComponentIds, _listCustomActionClientSideComponentIds, base.PageCustomActionClientSideComponentIds);
		}
	}

	internal bool ShouldStampRequestDigest
	{
		get
		{
			bool flag = true;
			if (HttpContext.Current != null && HttpContext.Current.Items != null && FormDigest.MayBeStoredInOutputCache && SPContext.Current != null && SPContext.Current.ContextPageInfo != null && SPContext.Current.ContextPageInfo.BasePermissions.HasValue && (SPContext.Current.ContextPageInfo.BasePermissions.Value & SPBasePermissions.EditListItems) == 0 && (!HttpContext.Current.Items.Contains("DontMarkForCache") || (HttpContext.Current.Items.Contains("DontMarkForCache") && (string)HttpContext.Current.Items["DontMarkForCache"] == "false")))
			{
				flag = false;
			}
			if (flag)
			{
				ULS.SendTraceTag(0u, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Medium, "OutputCaching| shouldStampRequestDigest ?: {0}", flag);
			}
			else
			{
				ULS.SendTraceTag(0u, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Medium, "OutputCaching| shouldStampRequestDigest ?: {0}", flag);
			}
			return flag;
		}
	}

	public WebPartPage()
	{
		_exclusion = false;
		HttpContext current = HttpContext.Current;
		if (current != null)
		{
			SPRequestModuleData requestData = SPRequestModuleData.GetRequestData(current, allowCreate: false);
			if (requestData == null)
			{
				_exclusion = true;
			}
		}
		if (_exclusion)
		{
			SPWeb contextWeb = SPControl.GetContextWeb(HttpContext.Current);
			if (contextWeb != null)
			{
				Utility.SetThreadCulture(contextWeb);
			}
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override void Dispose()
	{
		base.Dispose();
	}

	private void EmitHiddenWebPartZone()
	{
		if (ScriptManager.GetCurrent(Page) == null)
		{
			return;
		}
		SPWebPartManager sPWebPartManager = SPWebPartManager;
		WebPartZone webPartZone = new WebPartZone();
		webPartZone.ID = "wpz";
		webPartZone.PartChromeType = PartChromeType.TitleOnly;
		if (Context == null || Context.Request == null || (string.IsNullOrEmpty(SPRequestParameterUtility.GetValue<string>(Context.Request, "wpcmVal", SPRequestParameterSource.Form)) && string.IsNullOrEmpty(SPRequestParameterUtility.GetValue<string>(Context.Request, "_wpcmWpid", SPRequestParameterSource.Form))))
		{
			webPartZone.AllowLayoutChange = false;
		}
		sPWebPartManager.Register(webPartZone);
		wpz = webPartZone;
		Literal literal = new Literal();
		Literal literal2 = new Literal();
		literal.Text = "<div style='display:none' id='hidZone'>";
		literal2.Text = "</div>";
		UpdatePanel updatePanel = null;
		if (SPUtility.ContextCompatibilityLevel < 15)
		{
			updatePanel = new UpdatePanel();
			updatePanel.ID = "panelZone";
			updatePanel.UpdateMode = UpdatePanelUpdateMode.Conditional;
			updatePanel.ContentTemplateContainer.Controls.Add(literal);
			updatePanel.ContentTemplateContainer.Controls.Add(webPartZone);
			updatePanel.ContentTemplateContainer.Controls.Add(literal2);
		}
		Control control = (string.IsNullOrEmpty(base.MainContentID) ? null : Page.Form.FindControl(base.MainContentID));
		if (control != null)
		{
			if (SPUtility.ContextCompatibilityLevel >= 15)
			{
				control.Controls.Add(literal);
				control.Controls.Add(webPartZone);
				control.Controls.Add(literal2);
			}
			else
			{
				control.Controls.Add(updatePanel);
			}
		}
		else if (SPUtility.ContextCompatibilityLevel >= 15)
		{
			Page.Form.Controls.Add(literal);
			Page.Form.Controls.Add(webPartZone);
			Page.Form.Controls.Add(literal2);
		}
		else
		{
			Page.Form.Controls.Add(updatePanel);
		}
		if (SPUtility.ContextCompatibilityLevel < 15)
		{
			panelZone = updatePanel;
		}
		string text = string.Empty;
		if (Context != null && Context.Request != null && Context.Request.Form != null)
		{
			text = SPRequestParameterUtility.GetValue<string>(Context.Request, "wpcmVal", SPRequestParameterSource.Form);
		}
		if (text == null)
		{
			text = string.Empty;
		}
		SPPageContentManager.RegisterHiddenField(Page, "_wpcmWpid", "");
		SPPageContentManager.RegisterHiddenField(Page, "wpcmVal", text);
	}

	internal static bool OptOutCookieIsOn(HttpCookie cookie)
	{
		if (cookie != null)
		{
			return cookie.Value == "0";
		}
		return false;
	}

	private static bool OptInCookieIsOn(HttpCookie cookie)
	{
		if (cookie != null)
		{
			return cookie.Value == "1";
		}
		return false;
	}

	private void LogModernOrClassic(bool bModern, string reasonString = null)
	{
		if (!SPKillSwitch.IsActivated(XsltListViewWebPart.s_guidLogListView, "4/12/2017", "Log ListView") && SPContext.Current != null && SPContext.Current.List != null && SPContext.Current.Web != null)
		{
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary.Add("ListTemplate", SPContext.Current.List.BaseTemplate.ToString());
			dictionary.Add("WebTemplateId", SPContext.Current.Web.WebTemplateId.ToString());
			if (string.IsNullOrEmpty(reasonString))
			{
				reasonString = ((!bModern) ? (SPContext.Current.IsWebWelcomePage ? "WebPartPage-HomePage" : "WebPartPage") : "ForcedIntoModern");
			}
			dictionary.Add("Reason", reasonString);
			dictionary.Add("IsModern", bModern);
			SPUserEngagement.WriteLog("RenderModernOrCLassic", dictionary);
			SPUtility.SetRequestUsageSharePointWorkloadAppTitle(bModern ? "ModernDoclibListPage" : reasonString.Replace("-", ""));
			if (!bModern)
			{
				ULS.SendTraceTag(23900311u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPListNext - OFF because {0}", reasonString);
			}
		}
	}

	protected override bool ShouldClientRender(out string manifestName, out string scenarioName)
	{
		bool flag = false;
		using (new SPMonitoredScope("ShouldClientRender", TraceSeverity.High))
		{
			return ShouldClientRenderInternal(out manifestName, out scenarioName);
		}
	}

	private bool ShouldClientRenderInternal(out string manifestName, out string scenarioName)
	{
		manifestName = null;
		scenarioName = null;
		if (SPContext.Current == null || SPContext.Current.List == null || SPContext.Current.Web == null || !VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.SPListNext))
		{
			return false;
		}
		if (SPRequestParameterUtility.HasParameter(HttpContext.Current.Request, "Minimized", SPRequestParameterSource.QueryString) || SPRequestParameterUtility.HasParameter(HttpContext.Current.Request, "ExplorerWindowUrl", SPRequestParameterSource.QueryString))
		{
			return false;
		}
		bool? flag = CheckShouldClientRenderBasedOnWeb(SPContext.Current.Web);
		if (flag.HasValue)
		{
			return flag.Value;
		}
		HttpContext current = HttpContext.Current;
		HttpCookie httpCookie = current.Request.Cookies["splnu"];
		WebPartCollection webPartCollection = ((SPContext.Current.Web.WebPartManager != null) ? SPContext.Current.Web.WebPartManager.WebParts : null);
		XsltListViewWebPart xsltListViewWebPart = ((webPartCollection == null || webPartCollection.Count == 0) ? null : (webPartCollection[0] as XsltListViewWebPart));
		bool flag2 = SPRequestParameterUtility.HasParameter(HttpContext.Current.Request, "p") || (SPRequestParameterUtility.HasParameter(HttpContext.Current.Request, "id") && SPRequestParameterUtility.HasParameter(HttpContext.Current.Request, "parent"));
		bool flag3 = flag2 || SPUtility.IsShareByLinkGuestUser() || SPUtility.IsEmailAuthenticationGuestUser() || OptInCookieIsOn(httpCookie);
		if (SPContext.Current.List.ListExperienceOptions == SPListExperience.ClassicExperience && !flag3)
		{
			LogModernOrClassic(bModern: false, "ClassicDocLibListPage");
			return false;
		}
		if ((flag3 || (SPContext.Current.List.ListExperienceOptions == SPListExperience.NewExperience && !OptOutCookieIsOn(httpCookie))) && SPContext.Current.Web.FileType != SPTemplateFileType.WikiPage)
		{
			if (xsltListViewWebPart != null && (SPKillSwitch.IsActivated(s_checkListSupportModernUXKillSwitch, "10/01/2017", "Check List supports Modern") || (xsltListViewWebPart.SPList != null && (xsltListViewWebPart.SPList.CanRenderNewExperience || SPContext.Current.List.ListExperienceOptions == SPListExperience.NewExperience))))
			{
				XsltListViewWebPart.SetManifest(out manifestName, out scenarioName);
				ScriptLink.GetScriptLinks().Clear();
				m_hasJSLink = xsltListViewWebPart.RegsterFieldJSLink();
				_fieldClientSideComponentIds = xsltListViewWebPart.FieldClientSideComponentIds;
				_listCustomActionClientSideComponentIds = xsltListViewWebPart.GetListClientSideExtensionCustomActions();
				LogModernOrClassic(bModern: true);
				return true;
			}
			if (!SPKillSwitch.IsActivated(s_forceP12ToSPListNextUI, "08/07/2017", "Force into modern UX with 'p' parameter in query string") && (flag2 || SPUtility.IsShareByLinkGuestUser() || SPUtility.IsEmailAuthenticationGuestUser()))
			{
				XsltListViewWebPart.SetManifest(out manifestName, out scenarioName);
				ScriptLink.GetScriptLinks().Clear();
				LogModernOrClassic(bModern: true);
				return true;
			}
		}
		if (webPartCollection == null || webPartCollection.Count != 1)
		{
			if (!SPKillSwitch.IsActivated(s_logDocSetKillSwitch, "7/04/2017", "Logging for docset.") && webPartCollection != null && webPartCollection.Count == 0 && current.Request.Path != null && current.Request.Path.EndsWith("/docsethomepage.aspx", StringComparison.OrdinalIgnoreCase))
			{
				LogModernOrClassic(bModern: false, "docset");
			}
			else
			{
				SPReliabilityMonitorBase.WriteUsageTag(18490531u, string.Format(CultureInfo.InvariantCulture, "There're {0} WebParts on the page. Forced into classic ListView UX.", new object[1] { webPartCollection?.Count ?? 0 }));
				SPUtility.SetRequestUsageSharePointWorkloadAppTitle("WebPartPage");
				LogModernOrClassic(bModern: false);
			}
			return false;
		}
		if (xsltListViewWebPart != null)
		{
			m_hasJSLink = xsltListViewWebPart.RegsterFieldJSLink();
			_fieldClientSideComponentIds = xsltListViewWebPart.FieldClientSideComponentIds;
			_listCustomActionClientSideComponentIds = xsltListViewWebPart.GetListClientSideExtensionCustomActions();
			if (!xsltListViewWebPart.ShouldRenderNewExperience(out manifestName, out scenarioName, out var _))
			{
				LogModernOrClassic(bModern: false);
				return false;
			}
			if (OptOutCookieIsOn(httpCookie) && !SPUtility.IsShareByLinkGuestUser())
			{
				ULS.SendTraceTag(18384031u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPListNext - User OFF");
				LogModernOrClassic(bModern: false, "ClassicDocLibListPage");
				return false;
			}
			ULS.SendTraceTag(18384032u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPListNext - User ON");
			ScriptLink.GetScriptLinks().Clear();
			SPUtility.SetRequestUsageSharePointWorkloadAppTitle("ModernDoclibListPage");
			return true;
		}
		if (SPKillSwitch.IsActivated(ListFormWebPart.QueryStringParamForceModernKillSwitch, "08/31/2017", "Allow parameter to be passed to force rendering in Modern") && httpCookie != null && httpCookie.Value == "0")
		{
			ULS.SendTraceTag(18384033u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPListNext - User OFF");
			return false;
		}
		if (VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.SPListNextListForm) && webPartCollection[0] is ListFormWebPart listFormWebPart && listFormWebPart.ShouldRenderNewExperience(out manifestName, out scenarioName, out var _))
		{
			ScriptLink.GetScriptLinks().Clear();
			m_renderScriptLink = false;
			LogModernOrClassic(bModern: true, "listformwebpart");
			return true;
		}
		if (!SPKillSwitch.IsActivated(ListFormWebPart.QueryStringParamForceModernKillSwitch, "08/31/2017", "Allow parameter to be passed to force rendering in Modern") && httpCookie != null && httpCookie.Value == "0")
		{
			ULS.SendTraceTag(24510991u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPListNext - User OFF");
			return false;
		}
		LogModernOrClassic(bModern: false);
		SPUtility.SetRequestUsageSharePointWorkloadAppTitle("WebPartPage");
		return false;
	}

	internal static bool? CheckShouldClientRenderBasedOnWeb(SPWeb web)
	{
		if (web != null && web.WebTemplateId == 64 && !VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.GroupsNextInSPOApp))
		{
			return false;
		}
		if (web != null && web.IsAppWeb)
		{
			SPReliabilityMonitorBase.WriteUsageTag(20252829u, "Inside AppWeb. Forced into classic ListView UX.");
			return false;
		}
		if (web != null && !web.DoesUserHavePermissions(SPBasePermissions.UseRemoteAPIs))
		{
			SPReliabilityMonitorBase.WriteUsageTag(20329752u, "No Remote API permission. Forced into classic ListView UX.");
			return false;
		}
		return null;
	}

	internal static bool CheckShouldClientRenderOnList(SPList list, out XsltListViewWebPart xlv)
	{
		string scenarioName = null;
		xlv = null;
		if (list.ListExperienceOptions == SPListExperience.ClassicExperience)
		{
			return false;
		}
		SPLimitedWebPartCollection sPLimitedWebPartCollection = list.ParentWeb.GetLimitedWebPartManager(list.DefaultViewUrl, PersonalizationScope.Shared)?.WebParts;
		if (sPLimitedWebPartCollection == null || sPLimitedWebPartCollection.Count != 1)
		{
			SPReliabilityMonitorBase.WriteUsageTag(20714826u, string.Format(CultureInfo.InvariantCulture, "There're {0} WebParts on the page. Forced into classic ListView UX.", new object[1] { sPLimitedWebPartCollection?.Count ?? 0 }));
			return false;
		}
		xlv = ((sPLimitedWebPartCollection == null || sPLimitedWebPartCollection.Count == 0) ? null : (sPLimitedWebPartCollection[0] as XsltListViewWebPart));
		if (xlv != null)
		{
			if (list.ListExperienceOptions == SPListExperience.NewExperience)
			{
				return true;
			}
			string manifestName;
			SPFile.ListPageRenderType renderType;
			return xlv.ShouldRenderNewExperience(out manifestName, out scenarioName, out renderType);
		}
		return false;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnPreRender(EventArgs e)
	{
		base.OnPreRender(e);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnInit(EventArgs e)
	{
		base.OnInit(e);
		if (base.Form != null)
		{
			SPWebPartManager sPWebPartManager = SPWebPartManager;
			if (sPWebPartManager != null)
			{
				if (!Utility.CheckForCustomToolpane(this))
				{
					EmitHiddenWebPartZone();
				}
				sPWebPartManager.m_pageDisplayMode = sPWebPartManager.GetDisplayMode();
				if (sPWebPartManager.Zones != null && sPWebPartManager.Zones.Count > 0)
				{
					ToolPaneCreationAndInitialization(base.Form, sPWebPartManager.m_pageDisplayMode);
				}
			}
			else
			{
				SPPageContentManager.RegisterClientScriptBlock(Page, typeof(WebPartPage), "FormNameVariable", "var MSOWebPartPageFormName = '" + base.Form.Name + "';\n");
			}
			base.Form.Load += FormOnLoad;
			if (base.IsClientRender)
			{
				_pageCustomActionClientSideComponentIds = base.PageCustomActionClientSideComponentIds;
			}
			if (SPKillSwitch.IsActivated(s_RegisterDeferredControlWhenRender, "3/22/2017", "call RegisterDeferredControl in render function"))
			{
				RegisterDeferredControl();
			}
		}
		if (_exclusion)
		{
			SPRequestModule.SetBrowserCacheHeaders(this, Context);
		}
	}

	protected override void Render(HtmlTextWriter writer)
	{
		base.Render(writer);
		if (!SPKillSwitch.IsActivated(s_RegisterDeferredControlWhenRender, "3/22/2017", "call RegisterDeferredControl in render function"))
		{
			RegisterDeferredControl();
		}
		RenderDeferredContent(writer);
	}

	protected override void RegisterDeferredControl()
	{
		if (SPContext.Current != null)
		{
			if (SPContext.Current.List != null && !SPUtility.IsSearchCrawlerRequest(base.Request) && base.ShouldDeferRenderListData)
			{
				RegisterDeferredRenderControl(new SPListRender(SPContext.Current.List));
			}
			if (ShouldDeferRenderModuleLink)
			{
				ModuleLink moduleLink = new ModuleLink();
				moduleLink.ManifestName = "SPList";
				moduleLink.ScenarioName = "SPList";
				moduleLink.Page = Page;
				RegisterDeferredRenderControl(moduleLink);
			}
			if (ShouldRenderIdleSessionScript())
			{
				RegisterDeferredRenderControl(new ActivityMonitorRender());
			}
		}
		if (SPContext.Current == null || SPUtility.IsSearchCrawlerRequest(base.Request) || !base.IsClientRender)
		{
			return;
		}
		bool flag = false;
		bool flag2 = false;
		bool flag3 = false;
		bool flag4 = false;
		bool flag5 = false;
		if (!SPKillSwitch.IsActivated(SPClientSideFrameworkFlights.ClientSideExtensionTenantCheckKillSwitch, "05/17/2017", "Enable client side extensions via dev tenant"))
		{
			bool flag6 = SPClientSideFrameworkFlights.IsTenantDevSite();
			flag = flag6 || VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.FieldCustomizerInListNext);
			flag2 = flag6 || VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.CustomActionsInListNext);
			flag3 = flag6 || VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.CustomActionsInModernPage);
			flag4 = flag || flag2 || flag3;
		}
		bool flag7 = flag4 && SPRequestParameterUtility.HasParameter(HttpContext.Current.Request, "loadSpfx");
		bool flag8 = flag && _fieldClientSideComponentIds != null && _fieldClientSideComponentIds.Length > 0;
		bool flag9 = flag2 && _listCustomActionClientSideComponentIds != null && _listCustomActionClientSideComponentIds.Length > 0;
		bool flag10 = flag3 && _pageCustomActionClientSideComponentIds != null && _pageCustomActionClientSideComponentIds.Length > 0;
		flag5 = flag7 || (SPContext.Current.List != null && (flag8 || flag9)) || flag10;
		int num = 0;
		if (!flag5)
		{
			return;
		}
		HashSet<Guid> hashSet = new HashSet<Guid>();
		if (flag8)
		{
			Guid[] fieldClientSideComponentIds = _fieldClientSideComponentIds;
			foreach (Guid item in fieldClientSideComponentIds)
			{
				if (!hashSet.Add(item))
				{
					num++;
				}
			}
		}
		if (flag9)
		{
			Guid[] listCustomActionClientSideComponentIds = _listCustomActionClientSideComponentIds;
			foreach (Guid item2 in listCustomActionClientSideComponentIds)
			{
				if (!hashSet.Add(item2))
				{
					num++;
				}
			}
		}
		if (flag10)
		{
			Guid[] pageCustomActionClientSideComponentIds = _pageCustomActionClientSideComponentIds;
			foreach (Guid item3 in pageCustomActionClientSideComponentIds)
			{
				if (!hashSet.Add(item3))
				{
					num++;
				}
			}
		}
		Guid[] array = hashSet.ToArray();
		if (flag7 || array.Length > 0)
		{
			Guid listViewHostApplicationId = SPWellKnownComponentIds.ListViewHostApplicationId;
			RegisterDeferredRenderControl(new SPClientSideScriptRender(listViewHostApplicationId, array, flag10, skipFlush: true, DeferredRenderPriority.High));
			string text = string.Format(CultureInfo.InvariantCulture, "Loaded SPFramework on SmartPage, loadSpfx:{0}, loadForFieldCustomizers:{1}, loadForListCustomActions:{2}, loadForPageCustomActions:{3}. ComponentId counts for fieldCustomizer:{4}, listCustomActions:{5}, pageCustomActions:{6}, duplicate:{7}.", flag7, flag8, flag9, flag10, flag8 ? _fieldClientSideComponentIds.Count() : 0, flag9 ? _listCustomActionClientSideComponentIds.Count() : 0, flag10 ? _pageCustomActionClientSideComponentIds.Count() : 0, num);
			ULS.SendTraceTag(22098050u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, text);
			SPReliabilityMonitorBase.WriteUsageTag(TaggingUtilities.ReserveTag(37042317u), text);
		}
	}

	internal static bool CheckShouldLoadSPFramework(SPWeb web, SPList list, XsltListViewWebPart xlv)
	{
		Guid[] clientSideComponentIds = new Guid[0];
		return CheckShouldLoadSPFramework(web, list, xlv, out clientSideComponentIds);
	}

	internal static bool CheckShouldLoadSPFramework(SPWeb web, SPList list, XsltListViewWebPart xlv, out Guid[] clientSideComponentIds)
	{
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("CheckShouldLoadSPFramework", TaggingUtilities.ReserveTag(24262365u), TaggingUtilities.ReserveTag(24262366u), TaggingUtilities.ReserveTag(24262367u));
		using (new SPMonitoredScope("WebPartPage.CheckShouldLoadSPFramework", TraceSeverity.High))
		{
			clientSideComponentIds = new Guid[0];
			try
			{
				if (web == null || list == null)
				{
					ULS.SendTraceTag(24262368u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "CheckShouldLoadSPFramework: Web or list is null");
					return false;
				}
				Guid[] array = null;
				Guid[] array2 = null;
				Guid[] array3 = null;
				array3 = DeltaPage.GetPageCustomActions(web, list);
				if (xlv == null)
				{
					SPLimitedWebPartCollection sPLimitedWebPartCollection = list.ParentWeb.GetLimitedWebPartManager(list.DefaultViewUrl, PersonalizationScope.Shared)?.WebParts;
					if (sPLimitedWebPartCollection == null || sPLimitedWebPartCollection.Count != 1)
					{
						SPReliabilityMonitorBase.WriteUsageTag(24262369u, string.Format(CultureInfo.InvariantCulture, "CheckShouldLoadSPFramework: There're {0} listview WebParts on the page.", new object[1] { sPLimitedWebPartCollection?.Count ?? 0 }));
					}
					else
					{
						xlv = ((sPLimitedWebPartCollection == null || sPLimitedWebPartCollection.Count == 0) ? null : (sPLimitedWebPartCollection[0] as XsltListViewWebPart));
					}
				}
				if (xlv != null)
				{
					xlv.RegsterFieldJSLink();
					array = xlv.FieldClientSideComponentIds;
					array2 = xlv.GetListClientSideExtensionCustomActions();
				}
				bool shouldLoadSPFramework = GetShouldLoadSPFramework(array, array2, array3);
				if (!SPKillSwitch.IsActivated(SPList.IncludeSPFPageContextAndAssemblyUrl, "11/16/2017", "Include client-side pageContenxt and assembly url for inpace navigation to work for a page that has client-side extensions"))
				{
					HashSet<Guid> hashSet = new HashSet<Guid>();
					if (shouldLoadSPFramework)
					{
						hashSet.Add(SPWellKnownComponentIds.ListViewHostApplicationId);
						if (array != null)
						{
							Guid[] array4 = array;
							foreach (Guid item in array4)
							{
								hashSet.Add(item);
							}
						}
						if (array2 != null)
						{
							Guid[] array5 = array2;
							foreach (Guid item2 in array5)
							{
								hashSet.Add(item2);
							}
						}
						if (array3 != null)
						{
							Guid[] array6 = array3;
							foreach (Guid item3 in array6)
							{
								hashSet.Add(item3);
							}
						}
					}
					clientSideComponentIds = hashSet.ToArray();
				}
				sPReliabilityMonitor.Success();
				return shouldLoadSPFramework;
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(24262370u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "CheckShouldLoadSPFramework: error with exception: {0}", ex);
				sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(24262371u), ex);
				return false;
			}
		}
	}

	private static bool GetShouldLoadSPFramework(Guid[] fieldClientSideComponentIds, Guid[] listCustomActionComponentIds, Guid[] pageCustomActionComponentIds)
	{
		bool flag = false;
		bool flag2 = false;
		bool flag3 = false;
		bool flag4 = false;
		if (!SPKillSwitch.IsActivated(SPClientSideFrameworkFlights.ClientSideExtensionTenantCheckKillSwitch, "05/17/2017", "Enable client side extensions via dev tenant"))
		{
			bool flag5 = SPClientSideFrameworkFlights.IsTenantDevSite();
			flag = flag5 || VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.FieldCustomizerInListNext);
			flag2 = flag5 || VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.CustomActionsInListNext);
			flag3 = flag5 || VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.CustomActionsInModernPage);
			flag4 = flag || flag2 || flag3;
		}
		bool flag6 = flag4 && SPRequestParameterUtility.HasParameter(HttpContext.Current.Request, "loadSpfx");
		bool flag7 = flag && fieldClientSideComponentIds != null && fieldClientSideComponentIds.Length > 0;
		bool flag8 = flag2 && listCustomActionComponentIds != null && listCustomActionComponentIds.Length > 0;
		bool result = flag3 && pageCustomActionComponentIds != null && pageCustomActionComponentIds.Length > 0;
		if (!flag6 && (SPContext.Current.List == null || (!flag7 && !flag8)))
		{
			return result;
		}
		return true;
	}

	private void FormOnLoad(object sender, EventArgs e)
	{
		if (HttpContext.Current == null)
		{
			return;
		}
		SPWeb contextWeb = SPControl.GetContextWeb(HttpContext.Current);
		if (contextWeb != null)
		{
			SPWebPartManager.RegisterOWSScript(this, this, contextWeb);
			if (Page.Items["FormDigestRegistered"] == null)
			{
				string bstrUrl = SPGlobal.GetVTIRequestUrl(Context.Request, null).ToString();
				SPStringCallback sPStringCallback = new SPStringCallback();
				contextWeb.Request.RenderFormDigest(bstrUrl, (ISPDataCallback)(object)sPStringCallback);
				SPPageContentManager.RegisterHiddenField(Page, "__REQUESTDIGEST", ShouldStampRequestDigest ? SPHttpUtility.NoEncode(sPStringCallback.StringResult) : "noDigest");
				FormDigest.RegisterDigestUpdateClientScriptBlockIfNeeded(this, this);
				Page.Items["FormDigestRegistered"] = true;
			}
			if (VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.WexClassicTeamSiteHomePageShowMobileAppBanner) && SPContext.Current.IsWebWelcomePage)
			{
				MobileAppBanner.InjectMobileAppBanner(Page);
			}
		}
	}

	private void ToolPaneCreationAndInitialization(HtmlForm form, WebPartDisplayMode displayMode)
	{
		Control control = form.FindControl("DeltaPlaceHolderMain");
		if (control == null)
		{
			control = form.FindControl("MSO_ContentDiv");
			if (control == null)
			{
				control = form;
			}
		}
		CreateToolPanePlaceHolders(control);
		if (displayMode != WebPartManager.BrowseDisplayMode && displayMode != WebPartManager.DesignDisplayMode)
		{
			CreateToolPane(control);
			CreatePlaceHolderCatalogZone(control);
		}
	}

	private void CreatePlaceHolderCatalogZone(Control ctrl)
	{
		ctrl.Controls.Add(new PlaceHolderCatalogZone());
	}

	private void CreateToolPane(Control ctrl)
	{
		try
		{
			if (SPWebPartManager != null && SPWebPartManager.toolPane == null)
			{
				_middleTable = new LiteralControl();
				_endTable = new LiteralControl();
				ctrl.Controls.Add(_middleTable);
				_endTable.Text = "</td></tr></table>";
				SPPageContentManager.RegisterStartupScript(DeltaPage.FilterControl(this), typeof(WebPartPage), "MSOTlPn_CheckUrl", "MSOTlPn_CheckUrl(); ");
				if (SPWebPartManager.IE50UpRender)
				{
					_beginToolPaneTable.Text = "<table id='MSO_tblPageBody' cellpadding=\"0\" cellspacing=\"0\" border=\"0\" style=\"height:100%;width:100%;\"><tr><td valign=\"top\"><div id='MSOTlPn_WebPartPageDiv' style=\"width:100%;height:100%;\">";
					_middleTable.Text = "</div></td><td id='MSOTlPn_MainTD' valign=\"top\" style=\"width:" + (Utility.CheckForCustomToolpane(this) ? "145" : "225") + "px\">";
				}
				else
				{
					_beginToolPaneTable.Text = "<table id='MSO_tblPageBody' cellpadding=\"0\" cellspacing=\"0\" border=\"0\" style=\"height:100%;width:100%;\"><tr><td valign=\"top\"><table id='MSOTlPn_WebPartPageDiv' style=\"width:100%;height:100%;\"><tr><td valign=\"top\">";
					_middleTable.Text = "</td></tr></table></td><td onresize='javascript:MSOTlPn_Resize(this);' id='MSOTlPn_MainTD' valign=\"top\" style=\"width:225px\">";
				}
				ctrl.Controls.Add(new ToolPane());
				ctrl.Controls.Add(_endTable);
			}
		}
		catch (Exception ex)
		{
			ULS.ShipAssertTag(943285861u, ULSCat.msoulscat_WSS_WebParts, false, ex.Message);
		}
	}

	private void CreateToolPanePlaceHolders(Control ctrl)
	{
		_beginToolPaneTable = new LiteralControl();
		ctrl.Controls.AddAt(0, _beginToolPaneTable);
	}

	internal void CleanToolPanePlaceHolders()
	{
		if (_beginToolPaneTable != null)
		{
			_beginToolPaneTable.Text = string.Empty;
		}
		if (_middleTable != null)
		{
			_middleTable.Text = string.Empty;
		}
		if (_endTable != null)
		{
			_endTable.Text = string.Empty;
		}
	}

	private bool ShouldRenderIdleSessionScript()
	{
		return false;
	}
}
