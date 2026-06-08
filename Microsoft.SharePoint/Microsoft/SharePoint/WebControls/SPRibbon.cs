using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.Security.Permissions;
using System.Text;
using System.Threading;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Xml;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Meetings;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebPartPages;
using Microsoft.Web.CommandUI;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x020022FB RID: 8955
	[ParseChildren(ChildrenAsProperties = false)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public sealed class SPRibbon : Ribbon
	{
		// Token: 0x06015FD0 RID: 90064 RVA: 0x00868E64 File Offset: 0x00867064
		public SPRibbon()
		{
			int num = SPUtility.GetHashCodeForActiveFeatures(SPContext.Current.Web);
			num ^= SPVersion.FullBuildVersion.GetHashCode();
			base.DataVersion = Convert.ToString(num);
			string text = SPContext.Current.Web.ServerRelativeUrl;
			if (text != "/")
			{
				text += "/";
			}
			base.DataUrl = SPEncode.UrlEncodeAsUrl(text, true) + SPUtility.ContextLayoutsFolder + "/commandui.ashx";
			this.DataSource = new SPUIProcessor();
			this.HeaderScalingEnabled = true;
			this.EmbedJavascriptInHTML = this.InV4UI();
		}

		// Token: 0x06015FD1 RID: 90065 RVA: 0x00868F34 File Offset: 0x00867134
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnInit(EventArgs e)
		{
			base.OnInit(e);
			if (!DeltaPage.IsStartPage)
			{
				this.Page.Items[typeof(SPRibbon)] = this;
			}
		}

		// Token: 0x06015FD2 RID: 90066 RVA: 0x00868F60 File Offset: 0x00867160
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnPreRender(EventArgs e)
		{
			base.OnPreRender(e);
			if (!this.ShouldRender)
			{
				if (this.ApplyPermissionsToRibbonOnly)
				{
					this.CommandUIVisible = false;
				}
				else
				{
					this.CommandUIVisible = false;
					this.Visible = false;
				}
			}
			if (!this.Visible)
			{
				return;
			}
			if (!string.IsNullOrEmpty(this.m_cssFile))
			{
				CssRegistration.Register(this, this.m_cssFile);
			}
			if (!SPContext.Current.IsPopUI)
			{
				base.MakeTabAvailable("Ribbon.Read", "WSSFullPage");
			}
			ScriptLink.RegisterOnDemand(this.Page, "SP.Ribbon.js", false);
			if (SPRequestParameterUtility.HasParameter(HttpContext.Current.Request, "HideRibbon"))
			{
				this.CommandUIVisible = false;
			}
			this.HandleInitialTab();
			this.SetUpMaintainScrollPosition();
			if (this.CommandUIVisible && !base.Minimized)
			{
				SPPageContentManager.RegisterInlineStyle(this.Page, new SPRibbon.HiddenTitleStyle("titlerow"), ".s4-titlerowhidetitle");
				SPPageContentManager.RegisterInlineStyle(this.Page, new SPRibbon.HiddenTitleStyle("ribbonrow"), ".s4-ribbonrowhidetitle");
			}
			if (!this.CommandUIVisible)
			{
				SPPageContentManager.RegisterInlineStyle(this.Page, new SPRibbon.HiddenTitleStyle("skipribbonshortcut"), ".s4-skipribbonshortcut");
			}
		}

		// Token: 0x06015FD3 RID: 90067 RVA: 0x0086907C File Offset: 0x0086727C
		private void SetUpMaintainScrollPosition()
		{
			ScriptManager current = ScriptManager.GetCurrent(this.Page);
			if (current != null && current.IsInAsyncPostBack)
			{
				return;
			}
			this.Page.MaintainScrollPositionOnPostBack = true;
			int num = 0;
			if (this.Page.IsPostBack)
			{
				num = SPRequestParameterUtility.TryGetValue<int>(this.Page.Request, "_maintainWorkspaceScrollPosition", SPRequestParameterSource.Form);
			}
			SPPageContentManager.RegisterHiddenField(this.Page, "_maintainWorkspaceScrollPosition", num.ToString(CultureInfo.InvariantCulture));
			if (!SPPageContentManager.IsOnSubmitStatementRegistered(this.Page, "SPRibbonMaintainScrollPositionOnSubmit"))
			{
				SPPageContentManager.RegisterOnSubmitStatement(this.Page, typeof(SPRibbon), "SPRibbonMaintainScrollPositionOnSubmit", "\r\n                    var workspaceElem = GetCachedElement(\"s4-workspace\");\r\n                    if (workspaceElem != null)\r\n                    {\r\n                        var scrollElem = GetCachedElement(\"_maintainWorkspaceScrollPosition\");\r\n                        if (scrollElem != null)\r\n                        {\r\n                            scrollElem.value = workspaceElem.scrollTop;\r\n                        }\r\n                    }\r\n                ");
			}
		}

		// Token: 0x06015FD4 RID: 90068 RVA: 0x00869120 File Offset: 0x00867320
		private void HandleInitialTab()
		{
			string text = SPRequestParameterUtility.GetValue<string>(HttpContext.Current.Request, "InitialTabId");
			string text2 = SPRequestParameterUtility.GetValue<string>(HttpContext.Current.Request, "VisibilityContext");
			if (!string.IsNullOrEmpty(base.ActiveTabId) && !this.IgnoreActiveTabOnPostBack)
			{
				text = base.ActiveTabId;
				text2 = "WSSTabPersistence";
			}
			if (this.InitialTabId == null && string.IsNullOrEmpty(text))
			{
				text = "Ribbon.Read";
				text2 = "WSSGeneral";
			}
			if (text != null && !base.IsTabAvailable(text))
			{
				if (text == "Ribbon.Calendar.Calendar" && base.IsTabAvailable("Ribbon.List"))
				{
					text = (base.IsTabAvailable("Ribbon.List") ? "Ribbon.List" : null);
				}
				else if (text == "Ribbon.List" && base.IsTabAvailable("Ribbon.Calendar.Calendar"))
				{
					text = (base.IsTabAvailable("Ribbon.Calendar.Calendar") ? "Ribbon.Calendar.Calendar" : null);
				}
				else
				{
					text = null;
				}
			}
			if (text != null)
			{
				this.SetInitialTabId(text, text2);
				base.MakeTabAvailable(text, text2);
				base.Minimized = text == "Ribbon.Read";
				this.MakeAppropriateContextualGroupsInitiallyVisible(text, text2);
			}
			this.RegisterDocLibAspxPageComponentIfNecessary();
			this.RegisterRibbonScripts();
		}

		// Token: 0x06015FD5 RID: 90069 RVA: 0x00869240 File Offset: 0x00867440
		private void RegisterDocLibAspxPageComponentIfNecessary()
		{
			if (SPContext.Current != null && SPContext.Current.ContextPageInfo != null && SPContext.Current.ContextPageInfo.ItemId != 0 && SPContext.IsPageDoclibItem)
			{
				string text = "\r\nExecuteOrDelayUntilScriptLoaded(\r\nfunction()\r\n{{\r\nvar initInfo = \r\n{{\r\nitemPermMasks: {0},\r\nlistPermMasks: {1},\r\nlistId: \"{2}\",\r\nitemId: {3},\r\nworkflowsAssociated: {4},\r\neditable: {5},\r\ndoNotShowProperties: {6},\r\nenableVersioning: {7}\r\n}};\r\nSP.Ribbon.DocLibAspxPageComponent.registerWithPageManager(initInfo);\r\n}},\r\n\"sp.ribbon.js\");\r\nvar g_disableCheckoutInEditMode = {8};\r\n";
				WikiEditPage wikiEditPage = this.Page as WikiEditPage;
				bool flag = wikiEditPage != null && !wikiEditPage.WikiHasOtherProperties;
				bool flag2 = SPContext.Current.FormContext != null && SPContext.Current.FormContext.FormMode == SPControlMode.Edit;
				text = string.Format(CultureInfo.InvariantCulture, text, new object[]
				{
					SPUtility.BasePermissionsToJson(SPContext.Current.ContextPageInfo.BasePermissions.Value),
					SPUtility.BasePermissionsToJson(SPContext.Current.List.EffectiveBasePermissionsForUI),
					SPContext.Current.ContextPageInfo.ListId.ToString("D"),
					SPContext.Current.ContextPageInfo.ItemId,
					SPContext.Current.List.WorkflowsAssociated ? "true" : "false",
					SiteActions.ShouldShowEditPageMenuItem(this.Page) ? "true" : "false",
					flag ? "true" : "false",
					SPContext.Current.List.EnableVersioning ? "true" : "false",
					flag2 ? "true" : "false"
				});
				SPPageContentManager.RegisterStartupScript(this.Page, typeof(SPRibbon), "DocLibAspxPageComponent", text);
			}
		}

		// Token: 0x06015FD6 RID: 90070 RVA: 0x008693F4 File Offset: 0x008675F4
		private void RegisterRibbonScripts()
		{
			string text = "var _spWebPermMasks = {0};";
			if (SPContext.Current != null && SPContext.Current.Web != null)
			{
				text = string.Format(CultureInfo.InvariantCulture, text, new object[] { SPUtility.BasePermissionsToJson(SPContext.Current.Web.EffectiveBasePermissions) });
				SPPageContentManager.RegisterStartupScript(this.Page, typeof(SPRibbon), "RibbonScripts", text);
			}
		}

		// Token: 0x06015FD7 RID: 90071 RVA: 0x00869460 File Offset: 0x00867660
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void Render(HtmlTextWriter writer)
		{
			using (new SPMonitoredScope(SPResource.GetString("SPRenderRibbon", new object[0]), TraceSeverity.Medium, new ISPScopedPerformanceMonitor[0]))
			{
				if (SPContext.Current.IsDesignTime)
				{
					this.CommandUIVisible = true;
					base.MakeTabAvailable("Ribbon.Read", "WSSFullPage");
					this.InitialTabId = "Ribbon.Read";
					if (!string.IsNullOrEmpty(this.m_cssFile))
					{
						CssLink.RenderSingleCssLinkFromCssRef(writer, SPContext.Current.Web, this.m_cssFile, true);
					}
				}
				if (this.InitialTabId == null)
				{
					base.Minimized = true;
				}
				try
				{
					SPReliabilityMonitorBase.WriteStartTag(4530515U, "Rendering ribbon from server side.", null, default(Guid), SPLogType.Engagement, null, null);
					base.IsCompatibilityMode = this.InV4UI();
					base.Render(writer);
					SPReliabilityMonitorBase.WriteSuccessTag(4530516U, "Rendering ribbon from server side.", null, default(Guid), SPLogType.Engagement, null, null, null, null, null);
				}
				catch (Exception ex)
				{
					this.HandleRibbonRenderingExceptions(ex);
					throw;
				}
				string scriptForExtensibilityPageComponent = this.GetScriptForExtensibilityPageComponent();
				string text = "\r\nvar g_commandUIHandlers = {0};\r\n";
				text = string.Format(CultureInfo.InvariantCulture, text, new object[] { scriptForExtensibilityPageComponent });
				SPPageContentManager.RegisterStartupScript(this.Page, typeof(SPRibbon), "g_commandUIHandlers", text);
			}
		}

		// Token: 0x06015FD8 RID: 90072 RVA: 0x008695CC File Offset: 0x008677CC
		private void HandleRibbonRenderingExceptions(Exception ex)
		{
			if ((ex is ThreadAbortException || ex.InnerException is ThreadAbortException) && ex.StackTrace != null && (ex.StackTrace.IndexOf("Microsoft.SharePoint.WebControls.DelegateControl.RenderChildrenResilient", StringComparison.OrdinalIgnoreCase) > 0 || ex.StackTrace.IndexOf("StopProcessingRequestIfNotNeeded", StringComparison.OrdinalIgnoreCase) > 0))
			{
				SPReliabilityMonitorBase.WriteFailureTag(4530517U, "Expected failure occurred while rendering Ribbon : ThreadAbortException", null, default(Guid), SPLogType.Engagement, null, null, null, null, null);
				ULS.SendTraceTag(4530518U, ULSCatBase.msoulscat_Unknown, ULSTraceLevel.Medium, "An expected ThreadAbortException occurred while rendering Ribbon : {0} ", new object[] { ex.StackTrace });
				return;
			}
			SPReliabilityMonitorBase.WriteFailureTag(4530519U, "Unexpected failure occurred while rendering Ribbon", null, default(Guid), SPLogType.Engagement, null, null, null, null, null);
			ULS.SendTraceTag(3441435U, ULSCatBase.msoulscat_Unknown, ULSTraceLevel.Unexpected, "An exception occurred while rendering the Ribbon on the SharePoint Page.The following exception was thrown : {0} at {1}", new object[]
			{
				ex.ToString(),
				ex.StackTrace
			});
		}

		// Token: 0x06015FD9 RID: 90073 RVA: 0x008696B4 File Offset: 0x008678B4
		private void MakeAppropriateContextualGroupsInitiallyVisible(string initialTabId, string visibilityContext)
		{
			if (initialTabId != null)
			{
				if (initialTabId == "Ribbon.EditingTools.CPEditTab")
				{
					base.MakeContextualGroupInitiallyVisible("Ribbon.EditingTools", visibilityContext);
					return;
				}
				if (initialTabId == "Ribbon.WebPartInsert.Tab")
				{
					base.MakeContextualGroupInitiallyVisible("Ribbon.WebPartInsert", visibilityContext);
					return;
				}
				if (initialTabId == "Ribbon.Calendar.Calendar")
				{
					base.MakeContextualGroupInitiallyVisible("Ribbon.Calendar", visibilityContext);
					return;
				}
				if (!(initialTabId == "Ribbon.AccessRequestsContextualGroup.Edit"))
				{
					return;
				}
				base.MakeContextualGroupInitiallyVisible("Ribbon.AccessRequestsContextualGroup", visibilityContext);
			}
		}

		// Token: 0x170068EB RID: 26859
		// (get) Token: 0x06015FDA RID: 90074 RVA: 0x0086972E File Offset: 0x0086792E
		// (set) Token: 0x06015FDB RID: 90075 RVA: 0x00869736 File Offset: 0x00867936
		internal bool IgnoreActiveTabOnPostBack
		{
			get
			{
				return this.m_IgnoreActiveTabOnPostBack;
			}
			set
			{
				this.m_IgnoreActiveTabOnPostBack = value;
			}
		}

		// Token: 0x170068EC RID: 26860
		// (get) Token: 0x06015FDC RID: 90076 RVA: 0x0086973F File Offset: 0x0086793F
		protected override string RootBuildClientScript
		{
			get
			{
				return "SP.Ribbon.PageManager.get_instance()";
			}
		}

		// Token: 0x06015FDD RID: 90077 RVA: 0x00869748 File Offset: 0x00867948
		private string GetScriptForExtensibilityPageComponent()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("{\"name\":\"CommandHandlers\",\"attrs\":{},\"children\":[");
			bool flag = true;
			if (this.commandUIHandlers != null && this.commandUIHandlers.Count != 0)
			{
				foreach (object obj in this.commandUIHandlers)
				{
					XmlNode xmlNode = (XmlNode)obj;
					string text = null;
					string text2 = null;
					string text3 = null;
					string text4 = null;
					if (!flag)
					{
						stringBuilder.Append(",");
					}
					XmlAttributeCollection attributes = xmlNode.Attributes;
					if (attributes != null)
					{
						if (attributes["Command"] != null)
						{
							text = attributes["Command"].Value;
						}
						if (attributes["CommandAction"] != null)
						{
							text2 = attributes["CommandAction"].Value;
						}
						if (attributes["EnabledScript"] != null)
						{
							text3 = attributes["EnabledScript"].Value;
						}
						if (attributes["WebPartId"] != null)
						{
							text4 = attributes["WebPartId"].Value;
						}
						if (!string.IsNullOrEmpty(text) && !string.IsNullOrEmpty(text))
						{
							stringBuilder.Append("{\"name\":\"CommandUIHandler\",\"attrs\":{");
							stringBuilder.Append("\"Command\":\"");
							stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(text));
							stringBuilder.Append("\"");
							stringBuilder.Append(", \"CommandAction\": \"");
							stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(text2));
							stringBuilder.Append("\"");
							if (text3 != null)
							{
								stringBuilder.Append(", \"EnabledScript\": \"");
								stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(text3));
								stringBuilder.Append("\"");
							}
							if (text4 != null)
							{
								stringBuilder.Append(", \"WebPartId\": \"");
								stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(text4));
								stringBuilder.Append("\"");
							}
							stringBuilder.Append("}}");
							flag = false;
						}
					}
				}
			}
			stringBuilder.Append("]}");
			return stringBuilder.ToString();
		}

		// Token: 0x06015FDE RID: 90078 RVA: 0x00869974 File Offset: 0x00867B74
		private string O14InitScript()
		{
			string text = "\r\n\r\n        var _spRibbonInstantiateByRibbonControl = true;\r\n        ExecuteOrDelayUntilScriptLoaded(_registerCommonComponents, \"sp.ribbon.js\");\r\n";
			if (SPUtility.ContextCompatibilityLevel < 15)
			{
				text = "\r\n                        \r\n        function _registerCommonComponents()\r\n        {  \r\n            SP.Ribbon.HelpPageComponent.registerWithPageManager();\r\n            SP.Ribbon.UserInterfacePageComponent.registerWithPageManager();\r\n        }" + text;
			}
			string text2 = "\r\n        \r\n        function _registerCUIEComponent()\r\n        {{  \r\n            var instance = SP.Ribbon.CommandUIExtensionPageComponent.get_instance();\r\n            instance.set_dataUrl('{0}');\r\n            instance.set_dataLCID('{1}');\r\n            instance.set_dataVersion('{2}');\r\n            SP.Ribbon.CommandUIExtensionPageComponent.registerWithPageManager();\r\n        }}\r\n        ExecuteOrDelayUntilScriptLoaded(_registerCUIEComponent, \"sp.ribbon.js\");\r\n";
			text += string.Format(CultureInfo.InvariantCulture, text2, new object[]
			{
				SPHttpUtility.EcmaScriptStringLiteralEncode(base.DataUrl),
				Thread.CurrentThread.CurrentUICulture.LCID,
				SPHttpUtility.EcmaScriptStringLiteralEncode(base.DataVersion)
			});
			return text + "\r\n        var defd;\r\n        try\r\n        {\r\n            defd = typeof(SP.Ribbon.PageManager);\r\n        }\r\n        catch (e)\r\n        {\r\n            defd = \"undefined\";\r\n        }\r\n        EnsureScript(\"ribbon\", defd, _ribbonInitFunc1);\r\n";
		}

		// Token: 0x06015FDF RID: 90079 RVA: 0x008699FE File Offset: 0x00867BFE
		private bool InV4UI()
		{
			return SPContext.Current != null && SPContext.Current.Web != null && SPContext.Current.Web.UIVersion == 4;
		}

		// Token: 0x170068ED RID: 26861
		// (get) Token: 0x06015FE0 RID: 90080 RVA: 0x00869A28 File Offset: 0x00867C28
		protected override string InitializationScript
		{
			get
			{
				if (this.InV4UI())
				{
					return this.O14InitScript();
				}
				string text = "EnsureScriptParams(\"core.js\", \"RibbonControlInitWrapped\");";
				if (SPUtility.ContextCompatibilityLevel < 15)
				{
					text = "function _registerCommonComponents(){SP.Ribbon.HelpPageComponent.registerWithPageManager(); SP.Ribbon.UserInterfacePageComponent.registerWithPageManager();}" + text;
				}
				string text2 = "EnsureScriptFunc(\"ribbon\", \"SP.Ribbon.PageManager\", function () {{ _registerCUIEComponentWrapped( \"{0}\", \"{1}\", \"{2}\");}});";
				text += string.Format(CultureInfo.InvariantCulture, text2, new object[]
				{
					SPHttpUtility.EcmaScriptStringLiteralEncode(base.DataUrl),
					Thread.CurrentThread.CurrentUICulture.LCID,
					SPHttpUtility.EcmaScriptStringLiteralEncode(base.DataVersion)
				});
				return text + "EnsureScriptFunc(\"ribbon\", \"SP.Ribbon.PageManager\", _ribbonInitFunc1);";
			}
		}

		// Token: 0x170068EE RID: 26862
		// (get) Token: 0x06015FE1 RID: 90081 RVA: 0x00869AC0 File Offset: 0x00867CC0
		protected override string InitializationStartScript
		{
			get
			{
				return this.InV4UI() ? "_spBodyOnLoadFunctionNames.push(\"_ribbonStartInit\");" : "_ribbonStartInit();";
			}
		}

		// Token: 0x06015FE2 RID: 90082 RVA: 0x00869AE3 File Offset: 0x00867CE3
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public static SPRibbon GetCurrent(Page page)
		{
			if (page == null)
			{
				return null;
			}
			return page.Items[typeof(SPRibbon)] as SPRibbon;
		}

		// Token: 0x06015FE3 RID: 90083 RVA: 0x00869B04 File Offset: 0x00867D04
		public static string GetWebPartPageComponentId(global::System.Web.UI.WebControls.WebParts.WebPart webPart)
		{
			if (webPart == null)
			{
				ULS.SendTraceTag(3441436U, ULSCatBase.msoulscat_Unknown, ULSTraceLevel.Medium, "The webpart used for rendering page component id through the Ribbon is null.");
				throw new ArgumentNullException("webPart");
			}
			return SPWebPartManager.GetDomObjectID(webPart);
		}

		// Token: 0x170068EF RID: 26863
		// (get) Token: 0x06015FE4 RID: 90084 RVA: 0x00869B30 File Offset: 0x00867D30
		// (set) Token: 0x06015FE5 RID: 90085 RVA: 0x00869B8D File Offset: 0x00867D8D
		public override bool CommandUIVisible
		{
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			get
			{
				if (this.setCommandUIVisibleValue == null)
				{
					return (SPContext.Current == null || SPContext.Current.Web == null || SPContext.Current.Web.UIVersion >= 4) && SPContext.Current.ShowRibbon(this.Page);
				}
				return this.setCommandUIVisibleValue.Value;
			}
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			set
			{
				if (SPContext.Current != null && SPContext.Current.Web != null && SPContext.Current.Web.UIVersion < 4)
				{
					return;
				}
				this.setCommandUIVisibleValue = new bool?(value);
			}
		}

		// Token: 0x170068F0 RID: 26864
		// (get) Token: 0x06015FE6 RID: 90086 RVA: 0x00869BC1 File Offset: 0x00867DC1
		// (set) Token: 0x06015FE7 RID: 90087 RVA: 0x00869BC9 File Offset: 0x00867DC9
		public string CssFile
		{
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			get
			{
				return this.m_cssFile;
			}
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			set
			{
				this.m_cssFile = value;
			}
		}

		// Token: 0x170068F1 RID: 26865
		// (get) Token: 0x06015FE8 RID: 90088 RVA: 0x00869BD2 File Offset: 0x00867DD2
		internal Hashtable V3CommandUIExtensionCommands
		{
			get
			{
				if (this.v3CommandUIExtensionCommandIds == null)
				{
					this.v3CommandUIExtensionCommandIds = new Hashtable();
				}
				return this.v3CommandUIExtensionCommandIds;
			}
		}

		// Token: 0x170068F2 RID: 26866
		// (get) Token: 0x06015FE9 RID: 90089 RVA: 0x00869BED File Offset: 0x00867DED
		private List<string> CommandUIExtensions
		{
			get
			{
				if (this.commandUIExtensionIds == null)
				{
					this.commandUIExtensionIds = new List<string>();
				}
				return this.commandUIExtensionIds;
			}
		}

		// Token: 0x06015FEA RID: 90090 RVA: 0x00869C08 File Offset: 0x00867E08
		private bool HasCommandUIExtension(string id)
		{
			return this.commandUIExtensionIds != null && !string.IsNullOrEmpty(id) && this.CommandUIExtensions.Contains(id.ToUpperInvariant());
		}

		// Token: 0x06015FEB RID: 90091 RVA: 0x00869C2F File Offset: 0x00867E2F
		internal string GetCommandIdFromV3CommandUIExtensionId(string id)
		{
			if (this.v3CommandUIExtensionCommandIds == null)
			{
				return null;
			}
			if (string.IsNullOrEmpty(id))
			{
				return null;
			}
			return (string)this.v3CommandUIExtensionCommandIds[id.ToUpperInvariant()];
		}

		// Token: 0x06015FEC RID: 90092 RVA: 0x00869C5B File Offset: 0x00867E5B
		private void AddCommandUIExtension(string id)
		{
			if (!string.IsNullOrEmpty(id))
			{
				this.CommandUIExtensions.Add(id.ToUpperInvariant());
			}
		}

		// Token: 0x06015FED RID: 90093 RVA: 0x00869C76 File Offset: 0x00867E76
		internal void MakeRTETabsAvailable()
		{
			this.MakeRTEContextualTabsAvailable("WSSRTE");
			base.EnableVisibilityContext("WSSRTE");
			this.TrimRTEWikiControls();
		}

		// Token: 0x06015FEE RID: 90094 RVA: 0x00869C94 File Offset: 0x00867E94
		public void MakeRTEContextualTabsAvailable(string visibilityContext)
		{
			base.MakeTabAvailable("Ribbon.EditingTools.CPEditTab", visibilityContext);
			base.MakeTabAvailable("Ribbon.EditingTools.CPInsert", visibilityContext);
			base.MakeTabAvailable("Ribbon.Image.Image", visibilityContext);
			base.MakeTabAvailable("Ribbon.Link.Link", visibilityContext);
			base.MakeTabAvailable("Ribbon.Table.Layout", visibilityContext);
			base.MakeTabAvailable("Ribbon.Table.Design", visibilityContext);
		}

		// Token: 0x06015FEF RID: 90095 RVA: 0x00869CE9 File Offset: 0x00867EE9
		internal void TrimRTEWikiControls()
		{
			base.TrimById("Ribbon.EditingTools.CPEditTab.Layout");
			base.TrimById("Ribbon.EditingTools.CPEditTab.EditAndCheckout");
		}

		// Token: 0x06015FF0 RID: 90096 RVA: 0x00869D01 File Offset: 0x00867F01
		internal void TrimHierarchyControls()
		{
			base.TrimById("Ribbon.ListItem.Hierarchy");
		}

		// Token: 0x06015FF1 RID: 90097 RVA: 0x00869D0E File Offset: 0x00867F0E
		internal void RegisterCommandUIHandler(XmlNode xnHandler)
		{
			if (this.commandUIHandlers == null)
			{
				this.commandUIHandlers = new ArrayList();
			}
			this.commandUIHandlers.Add(xnHandler);
		}

		// Token: 0x06015FF2 RID: 90098 RVA: 0x00869D30 File Offset: 0x00867F30
		internal void RegisterV3CommandUIExtension(string commandUIExtensionId, string commandId, XmlDocument xmlCommandUIExtension)
		{
			this.RegisterCommandUIExtension(null, null, null, false, null, commandUIExtensionId, xmlCommandUIExtension);
			if (!string.IsNullOrEmpty(commandUIExtensionId) && !string.IsNullOrEmpty(commandId))
			{
				this.V3CommandUIExtensionCommands[commandUIExtensionId.ToUpperInvariant()] = commandId;
			}
		}

		// Token: 0x06015FF3 RID: 90099 RVA: 0x00869D64 File Offset: 0x00867F64
		internal void RegisterCommandUIExtension(SPWeb web, SPList list, SPListItem item, bool shouldTokenize, string webPartId, string id, XmlDocument xmlCommandUIExtension)
		{
			bool flag = !string.IsNullOrEmpty(webPartId);
			string text = "//wss:CommandUIHandlers//wss:CommandUIHandler";
			string text2 = "//wss:CommandUIDefinitions//wss:CommandUIDefinition";
			XmlNamespaceManager xmlNamespaceManager = new XmlNamespaceManager(new NameTable());
			xmlNamespaceManager.AddNamespace("wss", "http://schemas.microsoft.com/sharepoint/");
			XmlNodeList xmlNodeList = xmlCommandUIExtension.SelectNodes(text, xmlNamespaceManager);
			XmlNodeList xmlNodeList2 = xmlCommandUIExtension.SelectNodes(text2, xmlNamespaceManager);
			bool flag2 = false;
			if (xmlNodeList != null && xmlNodeList.Count != 0)
			{
				flag2 = true;
				foreach (object obj in xmlNodeList)
				{
					XmlNode xmlNode = (XmlNode)obj;
					XmlAttributeCollection attributes = xmlNode.Attributes;
					if (attributes != null)
					{
						XmlAttribute xmlAttribute = (XmlAttribute)attributes.GetNamedItem("CommandAction");
						if (xmlAttribute != null)
						{
							string value = xmlAttribute.Value;
							if (!string.IsNullOrEmpty(value) && shouldTokenize)
							{
								if (value.StartsWith("javascript:", StringComparison.Ordinal))
								{
									xmlAttribute.Value = SPCustomActionElement.ReplaceUrlTokens(value, web, list, item, false);
								}
								else
								{
									xmlAttribute.Value = SPCustomActionElement.ServerRelativeUrlFromTokenizedUrl(value, web, list, item, false);
								}
							}
						}
						if (flag)
						{
							XmlAttribute xmlAttribute2 = xmlCommandUIExtension.CreateAttribute("WebPartId");
							xmlAttribute2.Value = webPartId;
							attributes.Append(xmlAttribute2);
						}
						this.RegisterCommandUIHandler(xmlNode);
					}
				}
			}
			if (xmlNodeList2 != null && xmlNodeList2.Count != 0 && !this.HasCommandUIExtension(id))
			{
				bool flag3 = false;
				foreach (object obj2 in xmlNodeList2)
				{
					XmlNode xmlNode2 = (XmlNode)obj2;
					XmlAttributeCollection attributes2 = xmlNode2.Attributes;
					if (attributes2 != null)
					{
						XmlAttribute xmlAttribute3 = attributes2["Location"];
						if (xmlAttribute3 != null)
						{
							string value2 = xmlAttribute3.Value;
							if (!string.IsNullOrEmpty(value2))
							{
								this.RegisterCommandUIDefinition(xmlNode2, value2, flag2);
								flag3 = true;
							}
						}
					}
				}
				if (flag3)
				{
					this.AddCommandUIExtension(id);
				}
			}
		}

		// Token: 0x06015FF4 RID: 90100 RVA: 0x00869F78 File Offset: 0x00868178
		private void RegisterCommandUIDefinition(XmlNode xnCUD, string location, bool autoTabOptIn)
		{
			if (location.StartsWith("Ribbon.CustomCommands", StringComparison.OrdinalIgnoreCase))
			{
				base.MakeTabAvailable("Ribbon.CustomCommands", "WSSExtensibility");
			}
			XmlNode xmlNode = xnCUD.ChildNodes[0];
			if (xmlNode != null && autoTabOptIn && string.Compare(xmlNode.Name, "Tab", StringComparison.OrdinalIgnoreCase) == 0)
			{
				XmlAttribute xmlAttribute = xmlNode.Attributes["Id"];
				if (xmlAttribute != null)
				{
					string value = xmlAttribute.Value;
					if (value != null)
					{
						base.MakeTabAvailable(value, "WSSExtensibility");
					}
				}
			}
			this.RegisterDataExtension(xmlNode, location);
		}

		// Token: 0x06015FF5 RID: 90101 RVA: 0x00869FFC File Offset: 0x008681FC
		public void MakeWikiTabsAvailable()
		{
			if (base.Minimized && string.IsNullOrEmpty(base.ActiveTabId))
			{
				this.SetInitialTabId("Ribbon.Read", "WSSWikiPage");
				base.IsRenderedInWiki = true;
			}
			base.MakeTabAvailable("Ribbon.WikiPageTab", "WSSWikiPage");
			base.MakeTabAvailable("Ribbon.PublishTab", "WSSWikiPage");
			base.MakeTabAvailable("Ribbon.EditingTools.CPEditTab", "WSSWikiPage");
			base.MakeTabAvailable("Ribbon.EditingTools.CPInsert", "WSSWikiPage");
			this.MakeRTEContextualTabsAvailable("WSSWikiPage");
			base.EnableVisibilityContext("WSSWikiPage");
		}

		// Token: 0x06015FF6 RID: 90102 RVA: 0x0086A08C File Offset: 0x0086828C
		internal void MakeListViewTabsAvailable(SPList listWP)
		{
			SPList splist = ((listWP != null) ? listWP : SPContext.Current.List);
			SPView spview = null;
			int itemId = SPContext.Current.ItemId;
			if (splist != null && itemId == 0 && SPContext.Current.FormContext.FormMode == SPControlMode.Invalid)
			{
				try
				{
					string originalServerRelativeRequestPath = SPUtility.OriginalServerRelativeRequestPath;
					foreach (object obj in splist.LightweightViews)
					{
						SPView spview2 = (SPView)obj;
						if (SPUtility.StsCompareStrings(spview2.ServerRelativeUrl, originalServerRelativeRequestPath))
						{
							spview = spview2;
							break;
						}
					}
				}
				catch (ArgumentException)
				{
				}
			}
			this.MakeListViewTabsAvailable(splist, spview);
		}

		// Token: 0x06015FF7 RID: 90103 RVA: 0x0086A150 File Offset: 0x00868350
		internal static ListViewRibbonTabInfo GetListViewRibbonTabs(SPList list, SPView view)
		{
			ListViewRibbonTabInfo listViewRibbonTabInfo = new ListViewRibbonTabInfo();
			bool flag = view != null && SPUtility.StsCompareStrings(view.Type, "CALENDAR");
			if (flag)
			{
				listViewRibbonTabInfo.ContextualGroupIds.Add("Ribbon.Calendar");
				listViewRibbonTabInfo.ContextualGroupCommands.Add("CalendarContextualGroup");
				listViewRibbonTabInfo.TabIds.Add("Ribbon.Calendar.Calendar");
			}
			foreach (SPRibbon.PerListTemplateRibbonInfo perListTemplateRibbonInfo in SPRibbon.ListTemplateRibbonInfo)
			{
				if (list.BaseTemplate == perListTemplateRibbonInfo.m_listType)
				{
					if (perListTemplateRibbonInfo.m_contextualGroupId != null)
					{
						listViewRibbonTabInfo.ContextualGroupIds.Add(perListTemplateRibbonInfo.m_contextualGroupId);
					}
					if (perListTemplateRibbonInfo.m_contextualGroupCmd != null)
					{
						listViewRibbonTabInfo.ContextualGroupCommands.Add(perListTemplateRibbonInfo.m_contextualGroupCmd);
					}
					if (perListTemplateRibbonInfo.m_tabIds != null)
					{
						foreach (string text in perListTemplateRibbonInfo.m_tabIds)
						{
							listViewRibbonTabInfo.TabIds.Add(text);
						}
					}
					if (perListTemplateRibbonInfo.m_initialTabId != null)
					{
						listViewRibbonTabInfo.InitialTabId = perListTemplateRibbonInfo.m_initialTabId;
					}
					return listViewRibbonTabInfo;
				}
			}
			if (SPBaseType.DocumentLibrary == list.BaseType)
			{
				if (list.BaseType == SPBaseType.DocumentLibrary && view != null && view.BaseViewID == "3")
				{
					listViewRibbonTabInfo.InitialTabId = "Ribbon.Library";
				}
				else if (list.BaseTemplate == SPListTemplateType.SolutionCatalog)
				{
					listViewRibbonTabInfo.TabIds.Add("Ribbon.Solution");
					listViewRibbonTabInfo.InitialTabId = "Ribbon.Solution";
				}
				else
				{
					listViewRibbonTabInfo.TabIds.Add("Ribbon.Document");
					listViewRibbonTabInfo.InitialTabId = "Ribbon.Document";
				}
				listViewRibbonTabInfo.ContextualGroupIds.Add("Ribbon.LibraryContextualGroup");
				listViewRibbonTabInfo.ContextualGroupCommands.Add("LibraryContextualGroup");
				listViewRibbonTabInfo.TabIds.Add("Ribbon.Library");
				return listViewRibbonTabInfo;
			}
			if (SPUtility.IsBlogFreeFormListViews(list, view))
			{
				return listViewRibbonTabInfo;
			}
			if (SPListTemplateType.Events == list.BaseTemplate && flag)
			{
				listViewRibbonTabInfo.TabIds.Add("Ribbon.Calendar.Events");
				return listViewRibbonTabInfo;
			}
			if (view != null && view.BaseViewID == "3" && list.BaseTemplate == SPListTemplateType.DocumentLibrary)
			{
				listViewRibbonTabInfo.InitialTabId = "Ribbon.List";
			}
			else
			{
				listViewRibbonTabInfo.TabIds.Add("Ribbon.ListItem");
				listViewRibbonTabInfo.InitialTabId = "Ribbon.ListItem";
			}
			listViewRibbonTabInfo.ContextualGroupIds.Add("Ribbon.ListContextualGroup");
			listViewRibbonTabInfo.ContextualGroupCommands.Add("ListContextualGroup");
			listViewRibbonTabInfo.TabIds.Add("Ribbon.List");
			return listViewRibbonTabInfo;
		}

		// Token: 0x06015FF8 RID: 90104 RVA: 0x0086A3CC File Offset: 0x008685CC
		internal void MakeListViewTabsAvailable(SPList list, SPView view)
		{
			if (list != null)
			{
				ListViewRibbonTabInfo listViewRibbonTabs = SPRibbon.GetListViewRibbonTabs(list, view);
				foreach (string text in listViewRibbonTabs.TabIds)
				{
					base.MakeTabAvailable(text, "WSSListAndLibrary");
				}
				if (!SPMeeting.IsMeetingWorkspaceWeb(list.ParentWeb) || list.ParentWeb.MeetingCount == 1 || list.ParentWeb.MeetingCount == 0)
				{
					base.TrimById("Ribbon.List.Actions.AllMeetings");
					base.TrimById("Ribbon.Library.Actions.AllMeetings");
				}
				if (list.BaseTemplate == SPListTemplateType.TextBox && list.ItemCount > 0)
				{
					base.TrimById("Ribbon.ListItem.New.NewListItem");
				}
				if (list.BaseTemplate == SPListTemplateType.ThemeCatalog)
				{
					base.TrimById("Ribbon.Documents.New.NewDocument");
				}
				if (list.BaseTemplate == SPListTemplateType.HealthRules || list.BaseTemplate == SPListTemplateType.HealthReports)
				{
					base.TrimById("Ribbon.ListItem.New.NewListItem");
					base.TrimById("Ribbon.ListItem.New.NewFolder");
				}
				if (list.BaseTemplate == SPListTemplateType.DiscussionBoard)
				{
					if (view != null && view.BaseViewID == "5")
					{
						base.MakeTabAvailable("Ribbon.DiscussionModerationTab");
					}
					bool flag = true;
					foreach (object obj in list.ContentTypes)
					{
						SPContentType spcontentType = (SPContentType)obj;
						if (!NewMenu.HideInDiscussion(view, spcontentType))
						{
							flag = false;
							break;
						}
					}
					if (flag)
					{
						base.TrimById("Ribbon.ListItem", "WSSDiscussionBoardVisibilityContext");
					}
					else
					{
						base.DisableVisibilityContext("WSSDiscussionBoardVisibilityContext");
					}
				}
				else
				{
					base.DisableVisibilityContext("WSSDiscussionBoardVisibilityContext");
				}
				if (list.BaseTemplate == SPListTemplateType.Links || list.BaseTemplate == SPListTemplateType.Agenda || list.BaseTemplate == SPListTemplateType.Decision || list.BaseTemplate == SPListTemplateType.MeetingObjective || list.BaseTemplate == SPListTemplateType.ThingsToBring)
				{
					base.DisableVisibilityContext("WSSNonLinksList");
				}
				else
				{
					base.TrimById("Ribbon.ListItem.Actions.ChangeItemOrder", "WSSNonLinksList");
				}
				string text2 = string.Empty;
				if (list.BaseType == SPBaseType.DocumentLibrary && view != null)
				{
					text2 = view.BaseViewID;
				}
				if ((list.BaseTemplate == SPListTemplateType.XMLForm || list.BaseTemplate == SPListTemplateType.DocumentLibrary) && (text2 == "9" || text2 == "7"))
				{
					base.TrimById("Ribbon.Documents.EditCheckout", "WSSSpecialFormVisibilityContext");
					base.TrimById("Ribbon.Documents.Manage", "WSSSpecialFormVisibilityContext");
					base.TrimById("Ribbon.Documents.Copies", "WSSSpecialFormVisibilityContext");
					base.TrimById("Ribbon.Documents.Publishing", "WSSSpecialFormVisibilityContext");
					base.TrimById("Ribbon.Documents.Workflow", "WSSSpecialFormVisibilityContext");
					base.DisableVisibilityContext("WSSNonSpecialFormVisibilityContext");
				}
				else
				{
					base.TrimById("Ribbon.Documents.FormActions", "WSSNonSpecialFormVisibilityContext");
					base.DisableVisibilityContext("WSSSpecialFormVisibilityContext");
				}
				if (list.HasExternalDataSource)
				{
					base.TrimById("Ribbon.List.Actions.ConnectToClient", "WSSVirtualList");
					if (this.InV4UI() && !SPExternalList.IsSimpleSolutionFeatureActive(list.ParentWeb))
					{
						base.TrimById("Ribbon.List.Actions.TakeOfflineToClient", "WSSVirtualList");
					}
				}
				else
				{
					base.DisableVisibilityContext("WSSVirtualList");
				}
				if (view != null && SPUtility.StsCompareStrings(view.Type, "CALENDAR"))
				{
					if (SPContext.Current != null && SPContext.Current.Web != null && SPContext.Current.Web.UIVersion > 4)
					{
						base.TrimById("Ribbon.Calendar.Calendar.Settings.ListPermissions");
					}
					if (SPListTemplateType.Events != list.BaseTemplate)
					{
						base.TrimById("Ribbon.Calendar.Calendar.CustomViews", "WSSNonEventsList");
						base.TrimById("Ribbon.Calendar.Calendar.Actions", "WSSNonEventsList");
						base.TrimById("Ribbon.Calendar.Calendar.Settings", "WSSNonEventsList");
					}
					else
					{
						base.DisableVisibilityContext("WSSNonEventsList");
					}
				}
			}
			if (!SPPageManager.BrowserAlertsEnabled())
			{
				base.TrimById("Ribbon.List.Share.AlertMe");
				base.TrimById("Ribbon.Library.Share.AlertMe");
				base.TrimById("Ribbon.Documents.Share.AlertMe");
				base.TrimById("Ribbon.WebPartPage.Share.AlertMe");
				base.TrimById("Ribbon.ListItem.Share.AlertMe");
				base.TrimById("Ribbon.Calendar.Calendar.Share.AlertMe");
				base.TrimById("Ribbon.Calendar.Events.Share.AlertMe");
			}
			base.EnableVisibilityContext("WSSListAndLibrary");
		}

		// Token: 0x170068F3 RID: 26867
		// (get) Token: 0x06015FF9 RID: 90105 RVA: 0x0086A7E0 File Offset: 0x008689E0
		// (set) Token: 0x06015FFA RID: 90106 RVA: 0x0086A81B File Offset: 0x00868A1B
		internal static bool ToolbarRibbonAdapterDataRenderingOnly
		{
			get
			{
				bool flag = false;
				if (HttpContext.Current != null)
				{
					object obj = HttpContext.Current.Items["_spToolbarRibbonAdapterDataRenderingOnly"];
					if (obj is bool)
					{
						flag = (bool)obj;
					}
				}
				return flag;
			}
			set
			{
				if (HttpContext.Current == null)
				{
					throw new InvalidOperationException();
				}
				HttpContext.Current.Items["_spToolbarRibbonAdapterDataRenderingOnly"] = value;
			}
		}

		// Token: 0x170068F4 RID: 26868
		// (get) Token: 0x06015FFB RID: 90107 RVA: 0x0086A844 File Offset: 0x00868A44
		internal static string OriginalServerRelativeRequestUrl
		{
			get
			{
				if (SPRibbon.ToolbarRibbonAdapterDataRenderingOnly)
				{
					string fileUrl = SPRibbon.FileUrl;
					if (!string.IsNullOrEmpty(fileUrl))
					{
						return fileUrl;
					}
				}
				return SPUtility.OriginalServerRelativeRequestUrl;
			}
		}

		// Token: 0x170068F5 RID: 26869
		// (get) Token: 0x06015FFC RID: 90108 RVA: 0x0086A870 File Offset: 0x00868A70
		internal static string OriginalServerRelativeRequestPath
		{
			get
			{
				if (SPRibbon.ToolbarRibbonAdapterDataRenderingOnly)
				{
					string fileUrl = SPRibbon.FileUrl;
					if (!string.IsNullOrEmpty(fileUrl))
					{
						return fileUrl;
					}
				}
				return SPUtility.OriginalServerRelativeRequestPath;
			}
		}

		// Token: 0x170068F6 RID: 26870
		// (get) Token: 0x06015FFD RID: 90109 RVA: 0x0086A89C File Offset: 0x00868A9C
		private static string FileUrl
		{
			get
			{
				if (SPContext.Current != null && SPContext.Current.HttpRequestContext != null && SPContext.Current.HttpRequestContext.Request != null)
				{
					return SPRequestParameterUtility.GetValue<string>(SPContext.Current.HttpRequestContext.Request, "FileUrl");
				}
				return null;
			}
		}

		// Token: 0x170068F7 RID: 26871
		// (get) Token: 0x06015FFE RID: 90110 RVA: 0x0086A8E8 File Offset: 0x00868AE8
		// (set) Token: 0x06015FFF RID: 90111 RVA: 0x0086A8F0 File Offset: 0x00868AF0
		[DefaultValue(true)]
		[Category("Behavior")]
		public bool ApplyPermissionsToRibbonOnly
		{
			get
			{
				return this.m_applyPermissionsToRibbonOnly;
			}
			set
			{
				this.m_applyPermissionsToRibbonOnly = value;
			}
		}

		// Token: 0x170068F8 RID: 26872
		// (get) Token: 0x06016000 RID: 90112 RVA: 0x0086A8FC File Offset: 0x00868AFC
		private bool ShouldRender
		{
			get
			{
				if (this.m_shouldRender == null)
				{
					this.m_shouldRender = new bool?(RightsSensitiveVisibilityHelper.ShouldBeVisible(this.PermissionContext, this.Permissions, this.PermissionMode, this.PageModes, this.AuthenticationRestrictions, this.RenderContext, null));
					if (this.m_shouldRender.Value)
					{
						HttpContext httpContext = HttpContext.Current;
						if (httpContext != null)
						{
							string text = httpContext.Request.Headers["x-noribbon"];
							if (text != null && (text[0] == 'T' || text[0] == 't'))
							{
								this.m_shouldRender = new bool?(false);
							}
						}
					}
				}
				return this.m_shouldRender.Value;
			}
		}

		// Token: 0x170068F9 RID: 26873
		// (get) Token: 0x06016001 RID: 90113 RVA: 0x0086A9AA File Offset: 0x00868BAA
		// (set) Token: 0x06016002 RID: 90114 RVA: 0x0086A9BC File Offset: 0x00868BBC
		[DefaultValue("AuthenticationRestrictions.AllUsers")]
		[Category("Behavior")]
		public AuthenticationRestrictions AuthenticationRestrictions
		{
			get
			{
				return RightsSensitiveVisibilityHelper.GetAuthenticationRestrictions(this.ViewState, AuthenticationRestrictions.AllUsers);
			}
			set
			{
				RightsSensitiveVisibilityHelper.SetAuthenticationRestrictions(this.ViewState, value);
				this.m_shouldRender = null;
			}
		}

		// Token: 0x170068FA RID: 26874
		// (get) Token: 0x06016003 RID: 90115 RVA: 0x0086A9D6 File Offset: 0x00868BD6
		// (set) Token: 0x06016004 RID: 90116 RVA: 0x0086A9E8 File Offset: 0x00868BE8
		[DefaultValue("PageModes.All")]
		[Category("Behavior")]
		public PageModes PageModes
		{
			get
			{
				return RightsSensitiveVisibilityHelper.GetPageModes(this.ViewState, PageModes.All);
			}
			set
			{
				RightsSensitiveVisibilityHelper.SetPageModes(this.ViewState, value);
				this.m_shouldRender = null;
			}
		}

		// Token: 0x170068FB RID: 26875
		// (get) Token: 0x06016005 RID: 90117 RVA: 0x0086AA02 File Offset: 0x00868C02
		// (set) Token: 0x06016006 RID: 90118 RVA: 0x0086AA10 File Offset: 0x00868C10
		[DefaultValue("PermissionContext.CurrentSite")]
		[Category("Behavior")]
		public PermissionContext PermissionContext
		{
			get
			{
				return RightsSensitiveVisibilityHelper.GetPermissionContext(this.ViewState, PermissionContext.CurrentSite);
			}
			set
			{
				RightsSensitiveVisibilityHelper.SetPermissionContext(this.ViewState, value);
				this.m_shouldRender = null;
			}
		}

		// Token: 0x170068FC RID: 26876
		// (get) Token: 0x06016007 RID: 90119 RVA: 0x0086AA2A File Offset: 0x00868C2A
		// (set) Token: 0x06016008 RID: 90120 RVA: 0x0086AA38 File Offset: 0x00868C38
		[Category("Behavior")]
		[DefaultValue("PermissionMode.All")]
		public PermissionMode PermissionMode
		{
			get
			{
				return RightsSensitiveVisibilityHelper.GetPermissionMode(this.ViewState, PermissionMode.All);
			}
			set
			{
				RightsSensitiveVisibilityHelper.SetPermissionMode(this.ViewState, value);
				this.m_shouldRender = null;
			}
		}

		// Token: 0x170068FD RID: 26877
		// (get) Token: 0x06016009 RID: 90121 RVA: 0x0086AA52 File Offset: 0x00868C52
		// (set) Token: 0x0601600A RID: 90122 RVA: 0x0086AA61 File Offset: 0x00868C61
		[DefaultValue("SPBasePermissions.EmptyMask")]
		[Category("Behavior")]
		public SPBasePermissions Permissions
		{
			get
			{
				return RightsSensitiveVisibilityHelper.GetPermissions(this.ViewState, SPBasePermissions.EmptyMask);
			}
			set
			{
				RightsSensitiveVisibilityHelper.SetPermissions(this.ViewState, value);
				this.m_shouldRender = null;
			}
		}

		// Token: 0x170068FE RID: 26878
		// (get) Token: 0x0601600B RID: 90123 RVA: 0x0086AA7B File Offset: 0x00868C7B
		// (set) Token: 0x0601600C RID: 90124 RVA: 0x0086AA8D File Offset: 0x00868C8D
		[Category("Behavior")]
		[DefaultValue("")]
		public string PermissionsString
		{
			get
			{
				return this.Permissions.ToString();
			}
			set
			{
				this.Permissions = SPUtility.ParsePermissions(value);
				this.m_shouldRender = null;
			}
		}

		// Token: 0x170068FF RID: 26879
		// (get) Token: 0x0601600D RID: 90125 RVA: 0x0086AAA7 File Offset: 0x00868CA7
		// (set) Token: 0x0601600E RID: 90126 RVA: 0x0086AAAF File Offset: 0x00868CAF
		[DefaultValue(null)]
		[Category("Behavior")]
		public SPContext RenderContext { get; set; }

		// Token: 0x17006900 RID: 26880
		// (get) Token: 0x0601600F RID: 90127 RVA: 0x0086AAB8 File Offset: 0x00868CB8
		// (set) Token: 0x06016010 RID: 90128 RVA: 0x0086AAC0 File Offset: 0x00868CC0
		[DefaultValue(true)]
		[Category("Behavior")]
		public override bool CheckForInitializationReadiness
		{
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			get
			{
				return this._checkForInitializationReadiness;
			}
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			set
			{
				this._checkForInitializationReadiness = value;
			}
		}

		// Token: 0x06016011 RID: 90129 RVA: 0x0086AAC9 File Offset: 0x00868CC9
		internal void HideRibbonRow(Page page)
		{
			SPPageContentManager.RegisterInlineStyle(page, new SPRibbon.DisplayNoneStyle(), "#s4-ribbonrow");
		}

		// Token: 0x0400E16B RID: 57707
		private const string MinimizedRibbonHeight = "35px";

		// Token: 0x0400E16C RID: 57708
		private const string MaximizedRibbonHeight = "126px";

		// Token: 0x0400E16D RID: 57709
		public const string AccessRequestsContextualGroupId = "Ribbon.AccessRequestsContextualGroup";

		// Token: 0x0400E16E RID: 57710
		public const string AccessRequestsContextualGroupCommand = "AccessRequestsContextualGroup";

		// Token: 0x0400E16F RID: 57711
		public const string AccessRequestsEditTabId = "Ribbon.AccessRequestsContextualGroup.Edit";

		// Token: 0x0400E170 RID: 57712
		public const string CalendarContextualGroupId = "Ribbon.Calendar";

		// Token: 0x0400E171 RID: 57713
		public const string CalendarContextualGroupCommand = "CalendarContextualGroup";

		// Token: 0x0400E172 RID: 57714
		public const string CalendarEventTabId = "Ribbon.Calendar.Events";

		// Token: 0x0400E173 RID: 57715
		public const string CalendarTabId = "Ribbon.Calendar.Calendar";

		// Token: 0x0400E174 RID: 57716
		public const string DiscussionModerationTabId = "Ribbon.DiscussionModerationTab";

		// Token: 0x0400E175 RID: 57717
		public const string DocumentContextualGroupId = "Ribbon.DocumentContextualGroup";

		// Token: 0x0400E176 RID: 57718
		public const string DocumentContextualGroupCommand = "DocumentContextualGroup";

		// Token: 0x0400E177 RID: 57719
		public const string DocumentTabId = "Ribbon.Document";

		// Token: 0x0400E178 RID: 57720
		public const string EditTabId = "Ribbon.EditingTools.CPEditTab";

		// Token: 0x0400E179 RID: 57721
		public const string EditingToolsContextualGroupId = "Ribbon.EditingTools";

		// Token: 0x0400E17A RID: 57722
		public const string FormatTextTabId = "Ribbon.FormatText";

		// Token: 0x0400E17B RID: 57723
		public const string ImageContextualGroupId = "Ribbon.Image";

		// Token: 0x0400E17C RID: 57724
		public const string ImageImageTabId = "Ribbon.Image.Image";

		// Token: 0x0400E17D RID: 57725
		public const string LibraryContextualGroupId = "Ribbon.LibraryContextualGroup";

		// Token: 0x0400E17E RID: 57726
		public const string LibraryContextualGroupCommand = "LibraryContextualGroup";

		// Token: 0x0400E17F RID: 57727
		public const string LibraryPermissionsButtonId = "Ribbon.Library.Settings.LibraryPermissions";

		// Token: 0x0400E180 RID: 57728
		public const string LibraryTabId = "Ribbon.Library";

		// Token: 0x0400E181 RID: 57729
		public const string ListContextualGroupId = "Ribbon.ListContextualGroup";

		// Token: 0x0400E182 RID: 57730
		public const string ListContextualGroupCommand = "ListContextualGroup";

		// Token: 0x0400E183 RID: 57731
		public const string ListItemContextualGroupCommand = "ListItemContextualGroup";

		// Token: 0x0400E184 RID: 57732
		public const string ListItemContextualGroupId = "Ribbon.ListItemContextualGroup";

		// Token: 0x0400E185 RID: 57733
		public const string ListItemTabId = "Ribbon.ListItem";

		// Token: 0x0400E186 RID: 57734
		public const string ListTabId = "Ribbon.List";

		// Token: 0x0400E187 RID: 57735
		public const string LinkContextualGroupId = "Ribbon.Link";

		// Token: 0x0400E188 RID: 57736
		public const string LinkLinkTabId = "Ribbon.Link.Link";

		// Token: 0x0400E189 RID: 57737
		public const string PageInsertTabId = "Ribbon.EditingTools.CPInsert";

		// Token: 0x0400E18A RID: 57738
		public const string ReadTabId = "Ribbon.Read";

		// Token: 0x0400E18B RID: 57739
		public const string CustomCommandsId = "Ribbon.CustomCommands";

		// Token: 0x0400E18C RID: 57740
		public const string SolutionTabId = "Ribbon.Solution";

		// Token: 0x0400E18D RID: 57741
		public const string TableContextualGroupId = "Ribbon.Table";

		// Token: 0x0400E18E RID: 57742
		public const string TableDesignTabId = "Ribbon.Table.Design";

		// Token: 0x0400E18F RID: 57743
		public const string TableLayoutTabId = "Ribbon.Table.Layout";

		// Token: 0x0400E190 RID: 57744
		public const string TasksContextualGroupId = "Ribbon.TasksContextualGroup";

		// Token: 0x0400E191 RID: 57745
		public const string TasksContextualGroupCommand = "TasksContextualGroup";

		// Token: 0x0400E192 RID: 57746
		public const string TasksListTabId = "Ribbon.TasksList";

		// Token: 0x0400E193 RID: 57747
		public const string TasksTabId = "Ribbon.Tasks";

		// Token: 0x0400E194 RID: 57748
		public const string TimelineTabId = "Ribbon.Timeline";

		// Token: 0x0400E195 RID: 57749
		public const string TestTabId = "Ribbon.Test";

		// Token: 0x0400E196 RID: 57750
		public const string TimecardTabId = "Ribbon.Timecard";

		// Token: 0x0400E197 RID: 57751
		public const string WebPartInsertRelatedListTabId = "Ribbon.WebPartInsert.InsertRelatedDataToListForm";

		// Token: 0x0400E198 RID: 57752
		public const string WikiEditTabId = "Ribbon.EditingTools.CPEditTab";

		// Token: 0x0400E199 RID: 57753
		public const string WikiInsertTabId = "Ribbon.EditingTools.CPInsert";

		// Token: 0x0400E19A RID: 57754
		public const string WikiPageTabId = "Ribbon.WikiPageTab";

		// Token: 0x0400E19B RID: 57755
		public const string PublishTabId = "Ribbon.PublishTab";

		// Token: 0x0400E19C RID: 57756
		public const string WebApplicationManagementTabId = "Ribbon.WebApp";

		// Token: 0x0400E19D RID: 57757
		public const string WebPartPageTabId = "Ribbon.WebPartPage";

		// Token: 0x0400E19E RID: 57758
		public const string WebPartContextualGroupId = "Ribbon.WebPartCtx";

		// Token: 0x0400E19F RID: 57759
		public const string WebPartContextualGroupCommand = "WebPartContextualGroup";

		// Token: 0x0400E1A0 RID: 57760
		public const string BlogListsTabId = "Ribbon.Blog.Lists";

		// Token: 0x0400E1A1 RID: 57761
		public const string CategoriesTabId = "Ribbon.Blog.Categories";

		// Token: 0x0400E1A2 RID: 57762
		public const string CommentsTabId = "Ribbon.Blog.Comments";

		// Token: 0x0400E1A3 RID: 57763
		public const string DocLibListFormRibbonTabId = "Ribbon.DocLibListForm.Edit";

		// Token: 0x0400E1A4 RID: 57764
		public const string ListFormRibbonTabId = "Ribbon.ListForm.Edit";

		// Token: 0x0400E1A5 RID: 57765
		public const string ListFormRibbonDispTabId = "Ribbon.ListForm.Display";

		// Token: 0x0400E1A6 RID: 57766
		public const string PermissionsTabId = "Ribbon.Permission";

		// Token: 0x0400E1A7 RID: 57767
		public const string PermissionContextualGroupId = "Ribbon.PermissionContextualGroup";

		// Token: 0x0400E1A8 RID: 57768
		public const string PermissionContextualGroupCommand = "PermissionContextualGroup";

		// Token: 0x0400E1A9 RID: 57769
		public const string PostFormRibbonTabId = "Ribbon.PostListForm.Edit";

		// Token: 0x0400E1AA RID: 57770
		public const string PostsTabId = "Ribbon.Blog.Posts";

		// Token: 0x0400E1AB RID: 57771
		public const string WebPartTabId = "Ribbon.WebPartOption";

		// Token: 0x0400E1AC RID: 57772
		public const string WebPartInsertContextualGroupId = "Ribbon.WebPartInsert";

		// Token: 0x0400E1AD RID: 57773
		public const string WebPartInsertContextualGroupCommand = "WebPartInsertContextualGroup";

		// Token: 0x0400E1AE RID: 57774
		public const string WebPartInsertTabId = "Ribbon.WebPartInsert.Tab";

		// Token: 0x0400E1AF RID: 57775
		public const string WebPartPageVisibilityContext = "WSSWebPartPage";

		// Token: 0x0400E1B0 RID: 57776
		public const string RTEVisibilityContext = "WSSRTE";

		// Token: 0x0400E1B1 RID: 57777
		public const string EditFormVisibilityContext = "WSSEditForm";

		// Token: 0x0400E1B2 RID: 57778
		public const string WikiPageVisibilityContext = "WSSWikiPage";

		// Token: 0x0400E1B3 RID: 57779
		public const string ListAndLibraryVisibilityContext = "WSSListAndLibrary";

		// Token: 0x0400E1B4 RID: 57780
		public const string DiscussionBoardVisibilityContext = "WSSDiscussionBoardVisibilityContext";

		// Token: 0x0400E1B5 RID: 57781
		public const string PageStateVisibilityContext = "WSSPageStateVisibilityContext";

		// Token: 0x0400E1B6 RID: 57782
		public const string PermissionVisibilityContext = "WSSPermission";

		// Token: 0x0400E1B7 RID: 57783
		public const string SpecialFormVisibilityContext = "WSSSpecialFormVisibilityContext";

		// Token: 0x0400E1B8 RID: 57784
		public const string NonSpecialFormVisibilityContext = "WSSNonSpecialFormVisibilityContext";

		// Token: 0x0400E1B9 RID: 57785
		public const string NonLinksListVisibilityContext = "WSSNonLinksList";

		// Token: 0x0400E1BA RID: 57786
		public const string VirtualListVisibilityContext = "WSSVirtualList";

		// Token: 0x0400E1BB RID: 57787
		public const string GeneralVisibilityContext = "WSSGeneral";

		// Token: 0x0400E1BC RID: 57788
		public const string TabPersistenceVisibilityContext = "WSSTabPersistence";

		// Token: 0x0400E1BD RID: 57789
		public const string NonEventsListVisiblityContext = "WSSNonEventsList";

		// Token: 0x0400E1BE RID: 57790
		public const string ExtensibilityVisibilityContext = "WSSExtensibility";

		// Token: 0x0400E1BF RID: 57791
		public const string FullPageVisibilityContext = "WSSFullPage";

		// Token: 0x0400E1C0 RID: 57792
		internal const string ChangeItemOrderButtonId = "Ribbon.ListItem.Actions.ChangeItemOrder";

		// Token: 0x0400E1C1 RID: 57793
		internal const string ConnectToClientButtonId = "Ribbon.List.Actions.ConnectToClient";

		// Token: 0x0400E1C2 RID: 57794
		internal const string TakeOfflineToClientButtonId = "Ribbon.List.Actions.TakeOfflineToClient";

		// Token: 0x0400E1C3 RID: 57795
		private const string KEY_ToolbarRibbonAdapterDataRenderingOnly = "_spToolbarRibbonAdapterDataRenderingOnly";

		// Token: 0x0400E1C4 RID: 57796
		private ArrayList commandUIHandlers;

		// Token: 0x0400E1C5 RID: 57797
		private List<string> commandUIExtensionIds;

		// Token: 0x0400E1C6 RID: 57798
		private Hashtable v3CommandUIExtensionCommandIds;

		// Token: 0x0400E1C7 RID: 57799
		private bool m_IgnoreActiveTabOnPostBack;

		// Token: 0x0400E1C8 RID: 57800
		private bool? setCommandUIVisibleValue = null;

		// Token: 0x0400E1C9 RID: 57801
		private string m_cssFile = "cui.css";

		// Token: 0x0400E1CA RID: 57802
		private static SPRibbon.PerListTemplateRibbonInfo[] ListTemplateRibbonInfo = new SPRibbon.PerListTemplateRibbonInfo[]
		{
			new SPRibbon.PerListTemplateRibbonInfo(SPListTemplateType.UserInformation, null, null, null, null),
			new SPRibbon.PerListTemplateRibbonInfo(SPListTemplateType.AccessRequest, "Ribbon.AccessRequestsContextualGroup", "AccessRequestsContextualGroup", new string[] { "Ribbon.AccessRequestsContextualGroup.Edit" }, "Ribbon.AccessRequestsContextualGroup.Edit"),
			new SPRibbon.PerListTemplateRibbonInfo(SPListTemplateType.Timecard, null, null, new string[] { "Ribbon.Timecard" }, "Ribbon.Read"),
			new SPRibbon.PerListTemplateRibbonInfo(SPListTemplateType.TasksWithTimelineAndHierarchy, "Ribbon.TasksContextualGroup", "TasksContextualGroup", new string[] { "Ribbon.Tasks", "Ribbon.TasksList", "Ribbon.Timeline" }, "Ribbon.Read")
		};

		// Token: 0x0400E1CB RID: 57803
		private bool m_applyPermissionsToRibbonOnly = true;

		// Token: 0x0400E1CC RID: 57804
		private bool? m_shouldRender = null;

		// Token: 0x0400E1CD RID: 57805
		private bool _checkForInitializationReadiness = true;

		// Token: 0x020022FC RID: 8956
		private class HiddenTitleStyle : Style
		{
			// Token: 0x06016013 RID: 90131 RVA: 0x0086ABB4 File Offset: 0x00868DB4
			internal HiddenTitleStyle(string type)
			{
				this._type = type;
			}

			// Token: 0x06016014 RID: 90132 RVA: 0x0086ABC4 File Offset: 0x00868DC4
			protected override void FillStyleAttributes(CssStyleCollection attributes, IUrlResolutionService urlResolver)
			{
				base.FillStyleAttributes(attributes, urlResolver);
				if (this._type == "ribbonrow")
				{
					attributes["height"] = "126px";
					return;
				}
				if (this._type == "titlerow")
				{
					attributes["display"] = "none";
					return;
				}
				if (this._type == "skipribbonshortcut")
				{
					attributes["display"] = "none";
				}
			}

			// Token: 0x0400E1CF RID: 57807
			private string _type;
		}

		// Token: 0x020022FD RID: 8957
		private struct PerListTemplateRibbonInfo
		{
			// Token: 0x06016015 RID: 90133 RVA: 0x0086AC41 File Offset: 0x00868E41
			internal PerListTemplateRibbonInfo(SPListTemplateType listTemplateType, string contextualGroupId, string contextualGroupCmd, string[] tabIds, string initialTabId)
			{
				this.m_listType = listTemplateType;
				this.m_contextualGroupId = contextualGroupId;
				this.m_contextualGroupCmd = contextualGroupCmd;
				this.m_tabIds = tabIds;
				this.m_initialTabId = initialTabId;
			}

			// Token: 0x0400E1D0 RID: 57808
			internal SPListTemplateType m_listType;

			// Token: 0x0400E1D1 RID: 57809
			internal string m_contextualGroupId;

			// Token: 0x0400E1D2 RID: 57810
			internal string m_contextualGroupCmd;

			// Token: 0x0400E1D3 RID: 57811
			internal string[] m_tabIds;

			// Token: 0x0400E1D4 RID: 57812
			internal string m_initialTabId;
		}

		// Token: 0x020022FE RID: 8958
		private sealed class DisplayNoneStyle : Style
		{
			// Token: 0x06016016 RID: 90134 RVA: 0x0086AC68 File Offset: 0x00868E68
			protected override void FillStyleAttributes(CssStyleCollection attributes, IUrlResolutionService urlResolver)
			{
				base.FillStyleAttributes(attributes, urlResolver);
				attributes[HtmlTextWriterStyle.Display] = "none";
			}
		}
	}
}
