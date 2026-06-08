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
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x02000F61 RID: 3937
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public class WebPartPage : DeltaPage, IRequiresSessionState
	{
		// Token: 0x170030BF RID: 12479
		// (get) Token: 0x06009FFB RID: 40955 RVA: 0x0040FB44 File Offset: 0x0040DD44
		private SPWebPartManager SPWebPartManager
		{
			get
			{
				return WebPartManager.GetCurrentWebPartManager(this) as SPWebPartManager;
			}
		}

		// Token: 0x06009FFC RID: 40956 RVA: 0x0040FB54 File Offset: 0x0040DD54
		public WebPartPage()
		{
			this._exclusion = false;
			HttpContext httpContext = HttpContext.Current;
			if (httpContext != null && SPRequestModuleData.GetRequestData(httpContext, false) == null)
			{
				this._exclusion = true;
			}
			if (this._exclusion)
			{
				SPWeb contextWeb = SPControl.GetContextWeb(HttpContext.Current);
				if (contextWeb != null)
				{
					Utility.SetThreadCulture(contextWeb);
				}
			}
		}

		// Token: 0x06009FFD RID: 40957 RVA: 0x0040FBAC File Offset: 0x0040DDAC
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public override void Dispose()
		{
			base.Dispose();
		}

		// Token: 0x06009FFE RID: 40958 RVA: 0x0040FBB4 File Offset: 0x0040DDB4
		private void EmitHiddenWebPartZone()
		{
			if (ScriptManager.GetCurrent(this.Page) != null)
			{
				SPWebPartManager spwebPartManager = this.SPWebPartManager;
				WebPartZone webPartZone = new WebPartZone();
				webPartZone.ID = "wpz";
				webPartZone.PartChromeType = PartChromeType.TitleOnly;
				if (this.Context == null || this.Context.Request == null || (string.IsNullOrEmpty(SPRequestParameterUtility.GetValue<string>(this.Context.Request, "wpcmVal", SPRequestParameterSource.Form)) && string.IsNullOrEmpty(SPRequestParameterUtility.GetValue<string>(this.Context.Request, "_wpcmWpid", SPRequestParameterSource.Form))))
				{
					webPartZone.AllowLayoutChange = false;
				}
				spwebPartManager.Register(webPartZone);
				this.wpz = webPartZone;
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
				Control control = (string.IsNullOrEmpty(base.MainContentID) ? null : this.Page.Form.FindControl(base.MainContentID));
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
					this.Page.Form.Controls.Add(literal);
					this.Page.Form.Controls.Add(webPartZone);
					this.Page.Form.Controls.Add(literal2);
				}
				else
				{
					this.Page.Form.Controls.Add(updatePanel);
				}
				if (SPUtility.ContextCompatibilityLevel < 15)
				{
					this.panelZone = updatePanel;
				}
				string text = string.Empty;
				if (this.Context != null && this.Context.Request != null && this.Context.Request.Form != null)
				{
					text = SPRequestParameterUtility.GetValue<string>(this.Context.Request, "wpcmVal", SPRequestParameterSource.Form);
				}
				if (text == null)
				{
					text = string.Empty;
				}
				SPPageContentManager.RegisterHiddenField(this.Page, "_wpcmWpid", "");
				SPPageContentManager.RegisterHiddenField(this.Page, "wpcmVal", text);
			}
		}

		// Token: 0x170030C0 RID: 12480
		// (get) Token: 0x06009FFF RID: 40959 RVA: 0x0040FE2E File Offset: 0x0040E02E
		protected override bool HasJSLink
		{
			get
			{
				return this.m_hasJSLink;
			}
		}

		// Token: 0x170030C1 RID: 12481
		// (get) Token: 0x0600A000 RID: 40960 RVA: 0x0040FE36 File Offset: 0x0040E036
		protected override bool RenderScriptLink
		{
			get
			{
				return this.m_renderScriptLink;
			}
		}

		// Token: 0x170030C2 RID: 12482
		// (get) Token: 0x0600A001 RID: 40961 RVA: 0x0040FE3E File Offset: 0x0040E03E
		protected override bool ClientAllowsFraming
		{
			get
			{
				return base.IsClientRender && (DeltaPage.IsModernScenarioAndSupportsFraming() || (!SPKillSwitch.IsActivated(WebPartPage.s_allowIFrameKillSwitch, "1/10/2018", "Allow webpartpage iframing") && ClientSidePageGenerator.AllowFraming) || base.ClientAllowsFraming);
			}
		}

		// Token: 0x0600A002 RID: 40962 RVA: 0x0040FE78 File Offset: 0x0040E078
		internal static bool OptOutCookieIsOn(HttpCookie cookie)
		{
			return cookie != null && cookie.Value == "0";
		}

		// Token: 0x0600A003 RID: 40963 RVA: 0x0040FE8F File Offset: 0x0040E08F
		private static bool OptInCookieIsOn(HttpCookie cookie)
		{
			return cookie != null && cookie.Value == "1";
		}

		// Token: 0x0600A004 RID: 40964 RVA: 0x0040FEA8 File Offset: 0x0040E0A8
		private void LogModernOrClassic(bool bModern, string reasonString = null)
		{
			if (!SPKillSwitch.IsActivated(XsltListViewWebPart.s_guidLogListView, "4/12/2017", "Log ListView") && SPContext.Current != null && SPContext.Current.List != null && SPContext.Current.Web != null)
			{
				Dictionary<string, object> dictionary = new Dictionary<string, object>();
				dictionary.Add("ListTemplate", SPContext.Current.List.BaseTemplate.ToString());
				dictionary.Add("WebTemplateId", SPContext.Current.Web.WebTemplateId.ToString());
				if (string.IsNullOrEmpty(reasonString))
				{
					if (bModern)
					{
						reasonString = "ForcedIntoModern";
					}
					else
					{
						reasonString = (SPContext.Current.IsWebWelcomePage ? "WebPartPage-HomePage" : "WebPartPage");
					}
				}
				dictionary.Add("Reason", reasonString);
				dictionary.Add("IsModern", bModern);
				SPUserEngagement.WriteLog("RenderModernOrCLassic", dictionary);
				SPUtility.SetRequestUsageSharePointWorkloadAppTitle(bModern ? "ModernDoclibListPage" : reasonString.Replace("-", ""));
				if (!bModern)
				{
					ULS.SendTraceTag(23900311U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPListNext - OFF because {0}", new object[] { reasonString });
				}
			}
		}

		// Token: 0x0600A005 RID: 40965 RVA: 0x0040FFDC File Offset: 0x0040E1DC
		protected override bool ShouldClientRender(out string manifestName, out string scenarioName)
		{
			bool flag = false;
			using (new SPMonitoredScope("ShouldClientRender", TraceSeverity.High, new ISPScopedPerformanceMonitor[0]))
			{
				flag = this.ShouldClientRenderInternal(out manifestName, out scenarioName);
			}
			return flag;
		}

		// Token: 0x0600A006 RID: 40966 RVA: 0x00410024 File Offset: 0x0040E224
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
			bool? flag = WebPartPage.CheckShouldClientRenderBasedOnWeb(SPContext.Current.Web);
			if (flag != null)
			{
				return flag.Value;
			}
			HttpContext httpContext = HttpContext.Current;
			HttpCookie httpCookie = httpContext.Request.Cookies["splnu"];
			WebPartCollection webPartCollection = ((SPContext.Current.Web.WebPartManager != null) ? SPContext.Current.Web.WebPartManager.WebParts : null);
			XsltListViewWebPart xsltListViewWebPart = ((webPartCollection == null || webPartCollection.Count == 0) ? null : (webPartCollection[0] as XsltListViewWebPart));
			bool flag2 = SPRequestParameterUtility.HasParameter(HttpContext.Current.Request, "p") || (SPRequestParameterUtility.HasParameter(HttpContext.Current.Request, "id") && SPRequestParameterUtility.HasParameter(HttpContext.Current.Request, "parent"));
			bool flag3 = flag2 || SPUtility.IsShareByLinkGuestUser() || SPUtility.IsEmailAuthenticationGuestUser() || WebPartPage.OptInCookieIsOn(httpCookie);
			if (SPContext.Current.List.ListExperienceOptions == SPListExperience.ClassicExperience && !flag3)
			{
				this.LogModernOrClassic(false, "ClassicDocLibListPage");
				return false;
			}
			if ((flag3 || (SPContext.Current.List.ListExperienceOptions == SPListExperience.NewExperience && !WebPartPage.OptOutCookieIsOn(httpCookie))) && SPContext.Current.Web.FileType != SPTemplateFileType.WikiPage)
			{
				if (xsltListViewWebPart != null && (SPKillSwitch.IsActivated(WebPartPage.s_checkListSupportModernUXKillSwitch, "10/01/2017", "Check List supports Modern") || (xsltListViewWebPart.SPList != null && (xsltListViewWebPart.SPList.CanRenderNewExperience || SPContext.Current.List.ListExperienceOptions == SPListExperience.NewExperience))))
				{
					XsltListViewWebPart.SetManifest(out manifestName, out scenarioName);
					ScriptLink.GetScriptLinks().Clear();
					this.m_hasJSLink = xsltListViewWebPart.RegsterFieldJSLink();
					this._fieldClientSideComponentIds = xsltListViewWebPart.FieldClientSideComponentIds;
					this._listCustomActionClientSideComponentIds = xsltListViewWebPart.GetListClientSideExtensionCustomActions();
					this.LogModernOrClassic(true, null);
					return true;
				}
				if (!SPKillSwitch.IsActivated(WebPartPage.s_forceP12ToSPListNextUI, "08/07/2017", "Force into modern UX with 'p' parameter in query string") && (flag2 || SPUtility.IsShareByLinkGuestUser() || SPUtility.IsEmailAuthenticationGuestUser()))
				{
					XsltListViewWebPart.SetManifest(out manifestName, out scenarioName);
					ScriptLink.GetScriptLinks().Clear();
					this.LogModernOrClassic(true, null);
					return true;
				}
			}
			if (webPartCollection == null || webPartCollection.Count != 1)
			{
				if (!SPKillSwitch.IsActivated(WebPartPage.s_logDocSetKillSwitch, "7/04/2017", "Logging for docset.") && webPartCollection != null && webPartCollection.Count == 0 && httpContext.Request.Path != null && httpContext.Request.Path.EndsWith("/docsethomepage.aspx", StringComparison.OrdinalIgnoreCase))
				{
					this.LogModernOrClassic(false, "docset");
				}
				else
				{
					SPReliabilityMonitorBase.WriteUsageTag(18490531U, string.Format(CultureInfo.InvariantCulture, "There're {0} WebParts on the page. Forced into classic ListView UX.", new object[] { (webPartCollection == null) ? 0 : webPartCollection.Count }), null, default(Guid), null, null);
					SPUtility.SetRequestUsageSharePointWorkloadAppTitle("WebPartPage");
					this.LogModernOrClassic(false, null);
				}
				return false;
			}
			if (xsltListViewWebPart != null)
			{
				this.m_hasJSLink = xsltListViewWebPart.RegsterFieldJSLink();
				this._fieldClientSideComponentIds = xsltListViewWebPart.FieldClientSideComponentIds;
				this._listCustomActionClientSideComponentIds = xsltListViewWebPart.GetListClientSideExtensionCustomActions();
				SPFile.ListPageRenderType listPageRenderType;
				if (!xsltListViewWebPart.ShouldRenderNewExperience(out manifestName, out scenarioName, out listPageRenderType))
				{
					this.LogModernOrClassic(false, null);
					return false;
				}
				if (WebPartPage.OptOutCookieIsOn(httpCookie) && !SPUtility.IsShareByLinkGuestUser())
				{
					ULS.SendTraceTag(18384031U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPListNext - User OFF");
					this.LogModernOrClassic(false, "ClassicDocLibListPage");
					return false;
				}
				ULS.SendTraceTag(18384032U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPListNext - User ON");
				ScriptLink.GetScriptLinks().Clear();
				SPUtility.SetRequestUsageSharePointWorkloadAppTitle("ModernDoclibListPage");
				return true;
			}
			else
			{
				if (SPKillSwitch.IsActivated(ListFormWebPart.QueryStringParamForceModernKillSwitch, "08/31/2017", "Allow parameter to be passed to force rendering in Modern") && httpCookie != null && httpCookie.Value == "0")
				{
					ULS.SendTraceTag(18384033U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPListNext - User OFF");
					return false;
				}
				if (VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.SPListNextListForm))
				{
					ListFormWebPart listFormWebPart = webPartCollection[0] as ListFormWebPart;
					SPFile.ListPageRenderType listPageRenderType2;
					if (listFormWebPart != null && listFormWebPart.ShouldRenderNewExperience(out manifestName, out scenarioName, out listPageRenderType2, true))
					{
						ScriptLink.GetScriptLinks().Clear();
						this.m_renderScriptLink = false;
						this.LogModernOrClassic(true, "listformwebpart");
						return true;
					}
				}
				if (!SPKillSwitch.IsActivated(ListFormWebPart.QueryStringParamForceModernKillSwitch, "08/31/2017", "Allow parameter to be passed to force rendering in Modern") && httpCookie != null && httpCookie.Value == "0")
				{
					ULS.SendTraceTag(24510991U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPListNext - User OFF");
					return false;
				}
				this.LogModernOrClassic(false, null);
				SPUtility.SetRequestUsageSharePointWorkloadAppTitle("WebPartPage");
				return false;
			}
		}

		// Token: 0x0600A007 RID: 40967 RVA: 0x004104F4 File Offset: 0x0040E6F4
		internal static bool? CheckShouldClientRenderBasedOnWeb(SPWeb web)
		{
			if (web != null && web.WebTemplateId == 64 && !VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.GroupsNextInSPOApp))
			{
				return new bool?(false);
			}
			if (web != null && web.IsAppWeb)
			{
				SPReliabilityMonitorBase.WriteUsageTag(20252829U, "Inside AppWeb. Forced into classic ListView UX.", null, default(Guid), null, null);
				return new bool?(false);
			}
			if (web != null && !web.DoesUserHavePermissions(SPBasePermissions.UseRemoteAPIs))
			{
				SPReliabilityMonitorBase.WriteUsageTag(20329752U, "No Remote API permission. Forced into classic ListView UX.", null, default(Guid), null, null);
				return new bool?(false);
			}
			return null;
		}

		// Token: 0x0600A008 RID: 40968 RVA: 0x00410594 File Offset: 0x0040E794
		internal static bool CheckShouldClientRenderOnList(SPList list, out XsltListViewWebPart xlv)
		{
			string text = null;
			xlv = null;
			if (list.ListExperienceOptions == SPListExperience.ClassicExperience)
			{
				return false;
			}
			SPLimitedWebPartManager limitedWebPartManager = list.ParentWeb.GetLimitedWebPartManager(list.DefaultViewUrl, PersonalizationScope.Shared);
			SPLimitedWebPartCollection splimitedWebPartCollection = ((limitedWebPartManager != null) ? limitedWebPartManager.WebParts : null);
			if (splimitedWebPartCollection == null || splimitedWebPartCollection.Count != 1)
			{
				SPReliabilityMonitorBase.WriteUsageTag(20714826U, string.Format(CultureInfo.InvariantCulture, "There're {0} WebParts on the page. Forced into classic ListView UX.", new object[] { (splimitedWebPartCollection == null) ? 0 : splimitedWebPartCollection.Count }), null, default(Guid), null, null);
				return false;
			}
			xlv = ((splimitedWebPartCollection == null || splimitedWebPartCollection.Count == 0) ? null : (splimitedWebPartCollection[0] as XsltListViewWebPart));
			string text2;
			SPFile.ListPageRenderType listPageRenderType;
			return xlv != null && (list.ListExperienceOptions == SPListExperience.NewExperience || xlv.ShouldRenderNewExperience(out text2, out text, out listPageRenderType));
		}

		// Token: 0x0600A009 RID: 40969 RVA: 0x0041065E File Offset: 0x0040E85E
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnPreRender(EventArgs e)
		{
			base.OnPreRender(e);
		}

		// Token: 0x0600A00A RID: 40970 RVA: 0x00410668 File Offset: 0x0040E868
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnInit(EventArgs e)
		{
			base.OnInit(e);
			if (base.Form != null)
			{
				SPWebPartManager spwebPartManager = this.SPWebPartManager;
				if (spwebPartManager != null)
				{
					if (!Utility.CheckForCustomToolpane(this))
					{
						this.EmitHiddenWebPartZone();
					}
					spwebPartManager.m_pageDisplayMode = spwebPartManager.GetDisplayMode();
					if (spwebPartManager.Zones != null && spwebPartManager.Zones.Count > 0)
					{
						this.ToolPaneCreationAndInitialization(base.Form, spwebPartManager.m_pageDisplayMode);
					}
				}
				else
				{
					SPPageContentManager.RegisterClientScriptBlock(this.Page, typeof(WebPartPage), "FormNameVariable", "var MSOWebPartPageFormName = '" + base.Form.Name + "';\n");
				}
				base.Form.Load += this.FormOnLoad;
				if (base.IsClientRender)
				{
					this._pageCustomActionClientSideComponentIds = base.PageCustomActionClientSideComponentIds;
				}
				if (SPKillSwitch.IsActivated(WebPartPage.s_RegisterDeferredControlWhenRender, "3/22/2017", "call RegisterDeferredControl in render function"))
				{
					this.RegisterDeferredControl();
				}
			}
			if (this._exclusion)
			{
				SPRequestModule.SetBrowserCacheHeaders(this, this.Context);
			}
		}

		// Token: 0x0600A00B RID: 40971 RVA: 0x00410764 File Offset: 0x0040E964
		protected override void Render(HtmlTextWriter writer)
		{
			base.Render(writer);
			if (!SPKillSwitch.IsActivated(WebPartPage.s_RegisterDeferredControlWhenRender, "3/22/2017", "call RegisterDeferredControl in render function"))
			{
				this.RegisterDeferredControl();
			}
			this.RenderDeferredContent(writer);
		}

		// Token: 0x170030C3 RID: 12483
		// (get) Token: 0x0600A00C RID: 40972 RVA: 0x00410790 File Offset: 0x0040E990
		protected override bool ShouldDeferRenderModuleLink
		{
			get
			{
				bool flag = (SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.AllowUnghostedPageForOnePageNavigation)) || SPUtility.GetThreadContextValue<bool>("IsGhostedPage", true);
				return DeltaPage.ClassicToModernOnePageNavigationEnabled && SPUtility.GetThreadContextValue<bool>("ShouldDeferLoadModuleLinkControl", false) && SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.SPListNext) && this.Page != null && !this.Page.IsPostBack && !this.Page.IsCallback && !base.IsClientRender && flag && !SPUtility.IsSearchCrawlerRequest(base.Request);
			}
		}

		// Token: 0x170030C4 RID: 12484
		// (get) Token: 0x0600A00D RID: 40973 RVA: 0x0041082D File Offset: 0x0040EA2D
		protected override bool ShouldLoadSPFramework
		{
			get
			{
				return base.IsClientRender && WebPartPage.GetShouldLoadSPFramework(this._fieldClientSideComponentIds, this._listCustomActionClientSideComponentIds, base.PageCustomActionClientSideComponentIds);
			}
		}

		// Token: 0x0600A00E RID: 40974 RVA: 0x00410850 File Offset: 0x0040EA50
		protected override void RegisterDeferredControl()
		{
			if (SPContext.Current != null)
			{
				if (SPContext.Current.List != null && !SPUtility.IsSearchCrawlerRequest(base.Request) && base.ShouldDeferRenderListData)
				{
					this.RegisterDeferredRenderControl(new SPListRender(SPContext.Current.List));
				}
				if (this.ShouldDeferRenderModuleLink)
				{
					this.RegisterDeferredRenderControl(new Microsoft.SharePoint.WebControls.ModuleLink
					{
						ManifestName = "SPList",
						ScenarioName = "SPList",
						Page = this.Page
					});
				}
				if (this.ShouldRenderIdleSessionScript())
				{
					this.RegisterDeferredRenderControl(new ActivityMonitorRender());
				}
			}
			if (SPContext.Current != null && !SPUtility.IsSearchCrawlerRequest(base.Request) && base.IsClientRender)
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
				bool flag7 = flag && this._fieldClientSideComponentIds != null && this._fieldClientSideComponentIds.Length > 0;
				bool flag8 = flag2 && this._listCustomActionClientSideComponentIds != null && this._listCustomActionClientSideComponentIds.Length > 0;
				bool flag9 = flag3 && this._pageCustomActionClientSideComponentIds != null && this._pageCustomActionClientSideComponentIds.Length > 0;
				bool flag10 = flag6 || (SPContext.Current.List != null && (flag7 || flag8)) || flag9;
				int num = 0;
				if (flag10)
				{
					HashSet<Guid> hashSet = new HashSet<Guid>();
					if (flag7)
					{
						foreach (Guid guid in this._fieldClientSideComponentIds)
						{
							if (!hashSet.Add(guid))
							{
								num++;
							}
						}
					}
					if (flag8)
					{
						foreach (Guid guid2 in this._listCustomActionClientSideComponentIds)
						{
							if (!hashSet.Add(guid2))
							{
								num++;
							}
						}
					}
					if (flag9)
					{
						foreach (Guid guid3 in this._pageCustomActionClientSideComponentIds)
						{
							if (!hashSet.Add(guid3))
							{
								num++;
							}
						}
					}
					Guid[] array = hashSet.ToArray<Guid>();
					if (flag6 || array.Length > 0)
					{
						Guid listViewHostApplicationId = SPWellKnownComponentIds.ListViewHostApplicationId;
						this.RegisterDeferredRenderControl(new SPClientSideScriptRender(listViewHostApplicationId, array, flag9, true, DeferredRenderPriority.High));
						string text = string.Format(CultureInfo.InvariantCulture, "Loaded SPFramework on SmartPage, loadSpfx:{0}, loadForFieldCustomizers:{1}, loadForListCustomActions:{2}, loadForPageCustomActions:{3}. ComponentId counts for fieldCustomizer:{4}, listCustomActions:{5}, pageCustomActions:{6}, duplicate:{7}.", new object[]
						{
							flag6,
							flag7,
							flag8,
							flag9,
							flag7 ? this._fieldClientSideComponentIds.Count<Guid>() : 0,
							flag8 ? this._listCustomActionClientSideComponentIds.Count<Guid>() : 0,
							flag9 ? this._pageCustomActionClientSideComponentIds.Count<Guid>() : 0,
							num
						});
						ULS.SendTraceTag(22098050U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, text);
						SPReliabilityMonitorBase.WriteUsageTag(TaggingUtilities.ReserveTag(37042317U), text, null, default(Guid), null, null);
					}
				}
			}
		}

		// Token: 0x0600A00F RID: 40975 RVA: 0x00410BF0 File Offset: 0x0040EDF0
		internal static bool CheckShouldLoadSPFramework(SPWeb web, SPList list, XsltListViewWebPart xlv)
		{
			Guid[] array = new Guid[0];
			return WebPartPage.CheckShouldLoadSPFramework(web, list, xlv, out array);
		}

		// Token: 0x0600A010 RID: 40976 RVA: 0x00410C10 File Offset: 0x0040EE10
		internal static bool CheckShouldLoadSPFramework(SPWeb web, SPList list, XsltListViewWebPart xlv, out Guid[] clientSideComponentIds)
		{
			bool flag;
			using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("CheckShouldLoadSPFramework", TaggingUtilities.ReserveTag(24262365U), TaggingUtilities.ReserveTag(24262366U), TaggingUtilities.ReserveTag(24262367U), SPLogType.Engagement, null))
			{
				using (new SPMonitoredScope("WebPartPage.CheckShouldLoadSPFramework", TraceSeverity.High, new ISPScopedPerformanceMonitor[0]))
				{
					clientSideComponentIds = new Guid[0];
					try
					{
						if (web == null || list == null)
						{
							ULS.SendTraceTag(24262368U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "CheckShouldLoadSPFramework: Web or list is null");
							flag = false;
						}
						else
						{
							Guid[] array = null;
							Guid[] array2 = null;
							Guid[] pageCustomActions = DeltaPage.GetPageCustomActions(web, list);
							if (xlv == null)
							{
								SPLimitedWebPartManager limitedWebPartManager = list.ParentWeb.GetLimitedWebPartManager(list.DefaultViewUrl, PersonalizationScope.Shared);
								SPLimitedWebPartCollection splimitedWebPartCollection = ((limitedWebPartManager != null) ? limitedWebPartManager.WebParts : null);
								if (splimitedWebPartCollection == null || splimitedWebPartCollection.Count != 1)
								{
									SPReliabilityMonitorBase.WriteUsageTag(24262369U, string.Format(CultureInfo.InvariantCulture, "CheckShouldLoadSPFramework: There're {0} listview WebParts on the page.", new object[] { (splimitedWebPartCollection == null) ? 0 : splimitedWebPartCollection.Count }), null, default(Guid), null, null);
								}
								else
								{
									xlv = ((splimitedWebPartCollection == null || splimitedWebPartCollection.Count == 0) ? null : (splimitedWebPartCollection[0] as XsltListViewWebPart));
								}
							}
							if (xlv != null)
							{
								xlv.RegsterFieldJSLink();
								array = xlv.FieldClientSideComponentIds;
								array2 = xlv.GetListClientSideExtensionCustomActions();
							}
							bool shouldLoadSPFramework = WebPartPage.GetShouldLoadSPFramework(array, array2, pageCustomActions);
							if (!SPKillSwitch.IsActivated(SPList.IncludeSPFPageContextAndAssemblyUrl, "11/16/2017", "Include client-side pageContenxt and assembly url for inpace navigation to work for a page that has client-side extensions"))
							{
								HashSet<Guid> hashSet = new HashSet<Guid>();
								if (shouldLoadSPFramework)
								{
									hashSet.Add(SPWellKnownComponentIds.ListViewHostApplicationId);
									if (array != null)
									{
										foreach (Guid guid in array)
										{
											hashSet.Add(guid);
										}
									}
									if (array2 != null)
									{
										foreach (Guid guid2 in array2)
										{
											hashSet.Add(guid2);
										}
									}
									if (pageCustomActions != null)
									{
										foreach (Guid guid3 in pageCustomActions)
										{
											hashSet.Add(guid3);
										}
									}
								}
								clientSideComponentIds = hashSet.ToArray<Guid>();
							}
							spreliabilityMonitor.Success(null);
							flag = shouldLoadSPFramework;
						}
					}
					catch (Exception ex)
					{
						ULS.SendTraceTag(24262370U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "CheckShouldLoadSPFramework: error with exception: {0}", new object[] { ex });
						spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(24262371U), ex, null);
						flag = false;
					}
				}
			}
			return flag;
		}

		// Token: 0x0600A011 RID: 40977 RVA: 0x00410EE4 File Offset: 0x0040F0E4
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
			bool flag9 = flag3 && pageCustomActionComponentIds != null && pageCustomActionComponentIds.Length > 0;
			return flag6 || (SPContext.Current.List != null && (flag7 || flag8)) || flag9;
		}

		// Token: 0x0600A012 RID: 40978 RVA: 0x00410FD4 File Offset: 0x0040F1D4
		private void FormOnLoad(object sender, EventArgs e)
		{
			if (HttpContext.Current != null)
			{
				SPWeb contextWeb = SPControl.GetContextWeb(HttpContext.Current);
				if (contextWeb != null)
				{
					SPWebPartManager.RegisterOWSScript(this, this, contextWeb);
					if (this.Page.Items["FormDigestRegistered"] == null)
					{
						string text = SPGlobal.GetVTIRequestUrl(this.Context.Request, null).ToString();
						SPStringCallback spstringCallback = new SPStringCallback();
						contextWeb.Request.RenderFormDigest(text, spstringCallback);
						SPPageContentManager.RegisterHiddenField(this.Page, "__REQUESTDIGEST", this.ShouldStampRequestDigest ? SPHttpUtility.NoEncode(spstringCallback.StringResult) : "noDigest");
						FormDigest.RegisterDigestUpdateClientScriptBlockIfNeeded(this, this);
						this.Page.Items["FormDigestRegistered"] = true;
					}
					if (VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.WexClassicTeamSiteHomePageShowMobileAppBanner) && SPContext.Current.IsWebWelcomePage)
					{
						MobileAppBanner.InjectMobileAppBanner(this.Page);
					}
				}
			}
		}

		// Token: 0x170030C5 RID: 12485
		// (get) Token: 0x0600A013 RID: 40979 RVA: 0x004110BC File Offset: 0x0040F2BC
		internal bool ShouldStampRequestDigest
		{
			get
			{
				bool flag = true;
				if (HttpContext.Current != null && HttpContext.Current.Items != null && FormDigest.MayBeStoredInOutputCache && SPContext.Current != null && SPContext.Current.ContextPageInfo != null && SPContext.Current.ContextPageInfo.BasePermissions != null && (SPContext.Current.ContextPageInfo.BasePermissions.Value & SPBasePermissions.EditListItems) == SPBasePermissions.EmptyMask && (!HttpContext.Current.Items.Contains("DontMarkForCache") || (HttpContext.Current.Items.Contains("DontMarkForCache") && (string)HttpContext.Current.Items["DontMarkForCache"] == "false")))
				{
					flag = false;
				}
				if (flag)
				{
					ULS.SendTraceTag(0U, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Medium, "OutputCaching| shouldStampRequestDigest ?: {0}", new object[] { flag });
				}
				else
				{
					ULS.SendTraceTag(0U, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Medium, "OutputCaching| shouldStampRequestDigest ?: {0}", new object[] { flag });
				}
				return flag;
			}
		}

		// Token: 0x0600A014 RID: 40980 RVA: 0x004111E0 File Offset: 0x0040F3E0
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
			this.CreateToolPanePlaceHolders(control);
			if (displayMode != WebPartManager.BrowseDisplayMode && displayMode != WebPartManager.DesignDisplayMode)
			{
				this.CreateToolPane(control);
				this.CreatePlaceHolderCatalogZone(control);
			}
		}

		// Token: 0x0600A015 RID: 40981 RVA: 0x00411232 File Offset: 0x0040F432
		private void CreatePlaceHolderCatalogZone(Control ctrl)
		{
			ctrl.Controls.Add(new PlaceHolderCatalogZone());
		}

		// Token: 0x0600A016 RID: 40982 RVA: 0x00411244 File Offset: 0x0040F444
		private void CreateToolPane(Control ctrl)
		{
			try
			{
				if (this.SPWebPartManager != null && this.SPWebPartManager.toolPane == null)
				{
					this._middleTable = new LiteralControl();
					this._endTable = new LiteralControl();
					ctrl.Controls.Add(this._middleTable);
					this._endTable.Text = "</td></tr></table>";
					SPPageContentManager.RegisterStartupScript(DeltaPage.FilterControl(this), typeof(WebPartPage), "MSOTlPn_CheckUrl", "MSOTlPn_CheckUrl(); ");
					if (this.SPWebPartManager.IE50UpRender)
					{
						this._beginToolPaneTable.Text = "<table id='MSO_tblPageBody' cellpadding=\"0\" cellspacing=\"0\" border=\"0\" style=\"height:100%;width:100%;\"><tr><td valign=\"top\"><div id='MSOTlPn_WebPartPageDiv' style=\"width:100%;height:100%;\">";
						this._middleTable.Text = "</div></td><td id='MSOTlPn_MainTD' valign=\"top\" style=\"width:" + (Utility.CheckForCustomToolpane(this) ? "145" : "225") + "px\">";
					}
					else
					{
						this._beginToolPaneTable.Text = "<table id='MSO_tblPageBody' cellpadding=\"0\" cellspacing=\"0\" border=\"0\" style=\"height:100%;width:100%;\"><tr><td valign=\"top\"><table id='MSOTlPn_WebPartPageDiv' style=\"width:100%;height:100%;\"><tr><td valign=\"top\">";
						this._middleTable.Text = "</td></tr></table></td><td onresize='javascript:MSOTlPn_Resize(this);' id='MSOTlPn_MainTD' valign=\"top\" style=\"width:225px\">";
					}
					ctrl.Controls.Add(new ToolPane());
					ctrl.Controls.Add(this._endTable);
				}
			}
			catch (Exception ex)
			{
				ULS.ShipAssertTag(943285861U, ULSCat.msoulscat_WSS_WebParts, false, ex.Message, new object[0]);
			}
		}

		// Token: 0x0600A017 RID: 40983 RVA: 0x00411390 File Offset: 0x0040F590
		private void CreateToolPanePlaceHolders(Control ctrl)
		{
			this._beginToolPaneTable = new LiteralControl();
			ctrl.Controls.AddAt(0, this._beginToolPaneTable);
		}

		// Token: 0x0600A018 RID: 40984 RVA: 0x004113B0 File Offset: 0x0040F5B0
		internal void CleanToolPanePlaceHolders()
		{
			if (this._beginToolPaneTable != null)
			{
				this._beginToolPaneTable.Text = string.Empty;
			}
			if (this._middleTable != null)
			{
				this._middleTable.Text = string.Empty;
			}
			if (this._endTable != null)
			{
				this._endTable.Text = string.Empty;
			}
		}

		// Token: 0x0600A019 RID: 40985 RVA: 0x00411408 File Offset: 0x0040F608
		private bool ShouldRenderIdleSessionScript()
		{
			return false;
		}

		// Token: 0x04005BE2 RID: 23522
		private LiteralControl _beginToolPaneTable;

		// Token: 0x04005BE3 RID: 23523
		private LiteralControl _middleTable;

		// Token: 0x04005BE4 RID: 23524
		private LiteralControl _endTable;

		// Token: 0x04005BE5 RID: 23525
		private bool _exclusion;

		// Token: 0x04005BE6 RID: 23526
		private Guid[] _fieldClientSideComponentIds;

		// Token: 0x04005BE7 RID: 23527
		private Guid[] _listCustomActionClientSideComponentIds;

		// Token: 0x04005BE8 RID: 23528
		private Guid[] _pageCustomActionClientSideComponentIds;

		// Token: 0x04005BE9 RID: 23529
		internal UpdatePanel panelZone;

		// Token: 0x04005BEA RID: 23530
		internal WebPartZone wpz;

		// Token: 0x04005BEB RID: 23531
		private bool m_hasJSLink;

		// Token: 0x04005BEC RID: 23532
		private bool m_renderScriptLink = true;

		// Token: 0x04005BED RID: 23533
		private static readonly Guid s_forceP12ToSPListNextUI = new Guid("6B30A185-314F-41BA-AA0F-D383B825D542");

		// Token: 0x04005BEE RID: 23534
		private static readonly Guid s_logDocSetKillSwitch = new Guid("B65BF83F-6AEB-4497-97DB-89F71D833F71");

		// Token: 0x04005BEF RID: 23535
		private static readonly Guid s_checkListSupportModernUXKillSwitch = new Guid("38014149-A059-4BDE-AD31-7F7435DC5157");

		// Token: 0x04005BF0 RID: 23536
		private static readonly Guid s_allowIFrameKillSwitch = new Guid("5FBD4689-6154-4567-985F-73162899DD45");

		// Token: 0x04005BF1 RID: 23537
		private static readonly Guid s_issoScriptInjectionKillswitch = new Guid("ca8b0aca-0912-42b0-b0d0-9df5d3b39579");

		// Token: 0x04005BF2 RID: 23538
		internal static readonly Guid s_RegisterDeferredControlWhenRender = new Guid("3779A050-EA2E-4506-B25D-4E6ED6806CD2");
	}
}
