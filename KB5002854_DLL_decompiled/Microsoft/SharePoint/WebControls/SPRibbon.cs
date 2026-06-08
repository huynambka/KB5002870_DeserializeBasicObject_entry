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

namespace Microsoft.SharePoint.WebControls;

[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[ParseChildren(ChildrenAsProperties = false)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPRibbon : Ribbon
{
	private class HiddenTitleStyle : Style
	{
		private string _type;

		internal HiddenTitleStyle(string type)
		{
			_type = type;
		}

		protected override void FillStyleAttributes(CssStyleCollection attributes, IUrlResolutionService urlResolver)
		{
			base.FillStyleAttributes(attributes, urlResolver);
			if (_type == "ribbonrow")
			{
				attributes["height"] = "126px";
			}
			else if (_type == "titlerow")
			{
				attributes["display"] = "none";
			}
			else if (_type == "skipribbonshortcut")
			{
				attributes["display"] = "none";
			}
		}
	}

	private struct PerListTemplateRibbonInfo
	{
		internal SPListTemplateType m_listType;

		internal string m_contextualGroupId;

		internal string m_contextualGroupCmd;

		internal string[] m_tabIds;

		internal string m_initialTabId;

		internal PerListTemplateRibbonInfo(SPListTemplateType listTemplateType, string contextualGroupId, string contextualGroupCmd, string[] tabIds, string initialTabId)
		{
			m_listType = listTemplateType;
			m_contextualGroupId = contextualGroupId;
			m_contextualGroupCmd = contextualGroupCmd;
			m_tabIds = tabIds;
			m_initialTabId = initialTabId;
		}
	}

	private sealed class DisplayNoneStyle : Style
	{
		protected override void FillStyleAttributes(CssStyleCollection attributes, IUrlResolutionService urlResolver)
		{
			base.FillStyleAttributes(attributes, urlResolver);
			attributes[HtmlTextWriterStyle.Display] = "none";
		}
	}

	private const string MinimizedRibbonHeight = "35px";

	private const string MaximizedRibbonHeight = "126px";

	public const string AccessRequestsContextualGroupId = "Ribbon.AccessRequestsContextualGroup";

	public const string AccessRequestsContextualGroupCommand = "AccessRequestsContextualGroup";

	public const string AccessRequestsEditTabId = "Ribbon.AccessRequestsContextualGroup.Edit";

	public const string CalendarContextualGroupId = "Ribbon.Calendar";

	public const string CalendarContextualGroupCommand = "CalendarContextualGroup";

	public const string CalendarEventTabId = "Ribbon.Calendar.Events";

	public const string CalendarTabId = "Ribbon.Calendar.Calendar";

	public const string DiscussionModerationTabId = "Ribbon.DiscussionModerationTab";

	public const string DocumentContextualGroupId = "Ribbon.DocumentContextualGroup";

	public const string DocumentContextualGroupCommand = "DocumentContextualGroup";

	public const string DocumentTabId = "Ribbon.Document";

	public const string EditTabId = "Ribbon.EditingTools.CPEditTab";

	public const string EditingToolsContextualGroupId = "Ribbon.EditingTools";

	public const string FormatTextTabId = "Ribbon.FormatText";

	public const string ImageContextualGroupId = "Ribbon.Image";

	public const string ImageImageTabId = "Ribbon.Image.Image";

	public const string LibraryContextualGroupId = "Ribbon.LibraryContextualGroup";

	public const string LibraryContextualGroupCommand = "LibraryContextualGroup";

	public const string LibraryPermissionsButtonId = "Ribbon.Library.Settings.LibraryPermissions";

	public const string LibraryTabId = "Ribbon.Library";

	public const string ListContextualGroupId = "Ribbon.ListContextualGroup";

	public const string ListContextualGroupCommand = "ListContextualGroup";

	public const string ListItemContextualGroupCommand = "ListItemContextualGroup";

	public const string ListItemContextualGroupId = "Ribbon.ListItemContextualGroup";

	public const string ListItemTabId = "Ribbon.ListItem";

	public const string ListTabId = "Ribbon.List";

	public const string LinkContextualGroupId = "Ribbon.Link";

	public const string LinkLinkTabId = "Ribbon.Link.Link";

	public const string PageInsertTabId = "Ribbon.EditingTools.CPInsert";

	public const string ReadTabId = "Ribbon.Read";

	public const string CustomCommandsId = "Ribbon.CustomCommands";

	public const string SolutionTabId = "Ribbon.Solution";

	public const string TableContextualGroupId = "Ribbon.Table";

	public const string TableDesignTabId = "Ribbon.Table.Design";

	public const string TableLayoutTabId = "Ribbon.Table.Layout";

	public const string TasksContextualGroupId = "Ribbon.TasksContextualGroup";

	public const string TasksContextualGroupCommand = "TasksContextualGroup";

	public const string TasksListTabId = "Ribbon.TasksList";

	public const string TasksTabId = "Ribbon.Tasks";

	public const string TimelineTabId = "Ribbon.Timeline";

	public const string TestTabId = "Ribbon.Test";

	public const string TimecardTabId = "Ribbon.Timecard";

	public const string WebPartInsertRelatedListTabId = "Ribbon.WebPartInsert.InsertRelatedDataToListForm";

	public const string WikiEditTabId = "Ribbon.EditingTools.CPEditTab";

	public const string WikiInsertTabId = "Ribbon.EditingTools.CPInsert";

	public const string WikiPageTabId = "Ribbon.WikiPageTab";

	public const string PublishTabId = "Ribbon.PublishTab";

	public const string WebApplicationManagementTabId = "Ribbon.WebApp";

	public const string WebPartPageTabId = "Ribbon.WebPartPage";

	public const string WebPartContextualGroupId = "Ribbon.WebPartCtx";

	public const string WebPartContextualGroupCommand = "WebPartContextualGroup";

	public const string BlogListsTabId = "Ribbon.Blog.Lists";

	public const string CategoriesTabId = "Ribbon.Blog.Categories";

	public const string CommentsTabId = "Ribbon.Blog.Comments";

	public const string DocLibListFormRibbonTabId = "Ribbon.DocLibListForm.Edit";

	public const string ListFormRibbonTabId = "Ribbon.ListForm.Edit";

	public const string ListFormRibbonDispTabId = "Ribbon.ListForm.Display";

	public const string PermissionsTabId = "Ribbon.Permission";

	public const string PermissionContextualGroupId = "Ribbon.PermissionContextualGroup";

	public const string PermissionContextualGroupCommand = "PermissionContextualGroup";

	public const string PostFormRibbonTabId = "Ribbon.PostListForm.Edit";

	public const string PostsTabId = "Ribbon.Blog.Posts";

	public const string WebPartTabId = "Ribbon.WebPartOption";

	public const string WebPartInsertContextualGroupId = "Ribbon.WebPartInsert";

	public const string WebPartInsertContextualGroupCommand = "WebPartInsertContextualGroup";

	public const string WebPartInsertTabId = "Ribbon.WebPartInsert.Tab";

	public const string WebPartPageVisibilityContext = "WSSWebPartPage";

	public const string RTEVisibilityContext = "WSSRTE";

	public const string EditFormVisibilityContext = "WSSEditForm";

	public const string WikiPageVisibilityContext = "WSSWikiPage";

	public const string ListAndLibraryVisibilityContext = "WSSListAndLibrary";

	public const string DiscussionBoardVisibilityContext = "WSSDiscussionBoardVisibilityContext";

	public const string PageStateVisibilityContext = "WSSPageStateVisibilityContext";

	public const string PermissionVisibilityContext = "WSSPermission";

	public const string SpecialFormVisibilityContext = "WSSSpecialFormVisibilityContext";

	public const string NonSpecialFormVisibilityContext = "WSSNonSpecialFormVisibilityContext";

	public const string NonLinksListVisibilityContext = "WSSNonLinksList";

	public const string VirtualListVisibilityContext = "WSSVirtualList";

	public const string GeneralVisibilityContext = "WSSGeneral";

	public const string TabPersistenceVisibilityContext = "WSSTabPersistence";

	public const string NonEventsListVisiblityContext = "WSSNonEventsList";

	public const string ExtensibilityVisibilityContext = "WSSExtensibility";

	public const string FullPageVisibilityContext = "WSSFullPage";

	internal const string ChangeItemOrderButtonId = "Ribbon.ListItem.Actions.ChangeItemOrder";

	internal const string ConnectToClientButtonId = "Ribbon.List.Actions.ConnectToClient";

	internal const string TakeOfflineToClientButtonId = "Ribbon.List.Actions.TakeOfflineToClient";

	private const string KEY_ToolbarRibbonAdapterDataRenderingOnly = "_spToolbarRibbonAdapterDataRenderingOnly";

	private ArrayList commandUIHandlers;

	private List<string> commandUIExtensionIds;

	private Hashtable v3CommandUIExtensionCommandIds;

	private bool m_IgnoreActiveTabOnPostBack;

	private bool? setCommandUIVisibleValue = null;

	private string m_cssFile = "cui.css";

	private static PerListTemplateRibbonInfo[] ListTemplateRibbonInfo = new PerListTemplateRibbonInfo[4]
	{
		new PerListTemplateRibbonInfo(SPListTemplateType.UserInformation, null, null, null, null),
		new PerListTemplateRibbonInfo(SPListTemplateType.AccessRequest, "Ribbon.AccessRequestsContextualGroup", "AccessRequestsContextualGroup", new string[1] { "Ribbon.AccessRequestsContextualGroup.Edit" }, "Ribbon.AccessRequestsContextualGroup.Edit"),
		new PerListTemplateRibbonInfo(SPListTemplateType.Timecard, null, null, new string[1] { "Ribbon.Timecard" }, "Ribbon.Read"),
		new PerListTemplateRibbonInfo(SPListTemplateType.TasksWithTimelineAndHierarchy, "Ribbon.TasksContextualGroup", "TasksContextualGroup", new string[3] { "Ribbon.Tasks", "Ribbon.TasksList", "Ribbon.Timeline" }, "Ribbon.Read")
	};

	private bool m_applyPermissionsToRibbonOnly = true;

	private bool? m_shouldRender = null;

	private bool _checkForInitializationReadiness = true;

	internal bool IgnoreActiveTabOnPostBack
	{
		get
		{
			return m_IgnoreActiveTabOnPostBack;
		}
		set
		{
			m_IgnoreActiveTabOnPostBack = value;
		}
	}

	protected override string RootBuildClientScript => "SP.Ribbon.PageManager.get_instance()";

	protected override string InitializationScript
	{
		get
		{
			if (InV4UI())
			{
				return O14InitScript();
			}
			string text = "EnsureScriptParams(\"core.js\", \"RibbonControlInitWrapped\");";
			if (SPUtility.ContextCompatibilityLevel < 15)
			{
				text = "function _registerCommonComponents(){SP.Ribbon.HelpPageComponent.registerWithPageManager(); SP.Ribbon.UserInterfacePageComponent.registerWithPageManager();}" + text;
			}
			string format = "EnsureScriptFunc(\"ribbon\", \"SP.Ribbon.PageManager\", function () {{ _registerCUIEComponentWrapped( \"{0}\", \"{1}\", \"{2}\");}});";
			text += string.Format(CultureInfo.InvariantCulture, format, new object[3]
			{
				SPHttpUtility.EcmaScriptStringLiteralEncode(base.DataUrl),
				Thread.CurrentThread.CurrentUICulture.LCID,
				SPHttpUtility.EcmaScriptStringLiteralEncode(base.DataVersion)
			});
			return text + "EnsureScriptFunc(\"ribbon\", \"SP.Ribbon.PageManager\", _ribbonInitFunc1);";
		}
	}

	protected override string InitializationStartScript => InV4UI() ? "_spBodyOnLoadFunctionNames.push(\"_ribbonStartInit\");" : "_ribbonStartInit();";

	public override bool CommandUIVisible
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			if (!setCommandUIVisibleValue.HasValue)
			{
				if (SPContext.Current != null && SPContext.Current.Web != null && SPContext.Current.Web.UIVersion < 4)
				{
					return false;
				}
				return SPContext.Current.ShowRibbon(Page);
			}
			return setCommandUIVisibleValue.Value;
		}
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		set
		{
			if (SPContext.Current == null || SPContext.Current.Web == null || SPContext.Current.Web.UIVersion >= 4)
			{
				setCommandUIVisibleValue = value;
			}
		}
	}

	public string CssFile
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			return m_cssFile;
		}
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		set
		{
			m_cssFile = value;
		}
	}

	internal Hashtable V3CommandUIExtensionCommands
	{
		get
		{
			if (v3CommandUIExtensionCommandIds == null)
			{
				v3CommandUIExtensionCommandIds = new Hashtable();
			}
			return v3CommandUIExtensionCommandIds;
		}
	}

	private List<string> CommandUIExtensions
	{
		get
		{
			if (commandUIExtensionIds == null)
			{
				commandUIExtensionIds = new List<string>();
			}
			return commandUIExtensionIds;
		}
	}

	internal static bool ToolbarRibbonAdapterDataRenderingOnly
	{
		get
		{
			bool result = false;
			if (HttpContext.Current != null)
			{
				object obj = HttpContext.Current.Items["_spToolbarRibbonAdapterDataRenderingOnly"];
				if (obj is bool)
				{
					result = (bool)obj;
				}
			}
			return result;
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

	internal static string OriginalServerRelativeRequestUrl
	{
		get
		{
			if (ToolbarRibbonAdapterDataRenderingOnly)
			{
				string fileUrl = FileUrl;
				if (!string.IsNullOrEmpty(fileUrl))
				{
					return fileUrl;
				}
			}
			return SPUtility.OriginalServerRelativeRequestUrl;
		}
	}

	internal static string OriginalServerRelativeRequestPath
	{
		get
		{
			if (ToolbarRibbonAdapterDataRenderingOnly)
			{
				string fileUrl = FileUrl;
				if (!string.IsNullOrEmpty(fileUrl))
				{
					return fileUrl;
				}
			}
			return SPUtility.OriginalServerRelativeRequestPath;
		}
	}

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

	[Category("Behavior")]
	[DefaultValue(true)]
	public bool ApplyPermissionsToRibbonOnly
	{
		get
		{
			return m_applyPermissionsToRibbonOnly;
		}
		set
		{
			m_applyPermissionsToRibbonOnly = value;
		}
	}

	private bool ShouldRender
	{
		get
		{
			if (!m_shouldRender.HasValue)
			{
				m_shouldRender = RightsSensitiveVisibilityHelper.ShouldBeVisible(PermissionContext, Permissions, PermissionMode, PageModes, AuthenticationRestrictions, RenderContext, null);
				if (m_shouldRender.Value)
				{
					HttpContext current = HttpContext.Current;
					if (current != null)
					{
						string text = current.Request.Headers["x-noribbon"];
						if (text != null && (text[0] == 'T' || text[0] == 't'))
						{
							m_shouldRender = false;
						}
					}
				}
			}
			return m_shouldRender.Value;
		}
	}

	[Category("Behavior")]
	[DefaultValue("AuthenticationRestrictions.AllUsers")]
	public AuthenticationRestrictions AuthenticationRestrictions
	{
		get
		{
			return RightsSensitiveVisibilityHelper.GetAuthenticationRestrictions(ViewState, AuthenticationRestrictions.AllUsers);
		}
		set
		{
			RightsSensitiveVisibilityHelper.SetAuthenticationRestrictions(ViewState, value);
			m_shouldRender = null;
		}
	}

	[Category("Behavior")]
	[DefaultValue("PageModes.All")]
	public PageModes PageModes
	{
		get
		{
			return RightsSensitiveVisibilityHelper.GetPageModes(ViewState, PageModes.All);
		}
		set
		{
			RightsSensitiveVisibilityHelper.SetPageModes(ViewState, value);
			m_shouldRender = null;
		}
	}

	[Category("Behavior")]
	[DefaultValue("PermissionContext.CurrentSite")]
	public PermissionContext PermissionContext
	{
		get
		{
			return RightsSensitiveVisibilityHelper.GetPermissionContext(ViewState, PermissionContext.CurrentSite);
		}
		set
		{
			RightsSensitiveVisibilityHelper.SetPermissionContext(ViewState, value);
			m_shouldRender = null;
		}
	}

	[Category("Behavior")]
	[DefaultValue("PermissionMode.All")]
	public PermissionMode PermissionMode
	{
		get
		{
			return RightsSensitiveVisibilityHelper.GetPermissionMode(ViewState, PermissionMode.All);
		}
		set
		{
			RightsSensitiveVisibilityHelper.SetPermissionMode(ViewState, value);
			m_shouldRender = null;
		}
	}

	[Category("Behavior")]
	[DefaultValue("SPBasePermissions.EmptyMask")]
	public SPBasePermissions Permissions
	{
		get
		{
			return RightsSensitiveVisibilityHelper.GetPermissions(ViewState, SPBasePermissions.EmptyMask);
		}
		set
		{
			RightsSensitiveVisibilityHelper.SetPermissions(ViewState, value);
			m_shouldRender = null;
		}
	}

	[Category("Behavior")]
	[DefaultValue("")]
	public string PermissionsString
	{
		get
		{
			return Permissions.ToString();
		}
		set
		{
			Permissions = SPUtility.ParsePermissions(value);
			m_shouldRender = null;
		}
	}

	[Category("Behavior")]
	[DefaultValue(null)]
	public SPContext RenderContext { get; set; }

	[Category("Behavior")]
	[DefaultValue(true)]
	public override bool CheckForInitializationReadiness
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			return _checkForInitializationReadiness;
		}
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		set
		{
			_checkForInitializationReadiness = value;
		}
	}

	public SPRibbon()
	{
		int hashCodeForActiveFeatures = SPUtility.GetHashCodeForActiveFeatures(SPContext.Current.Web);
		hashCodeForActiveFeatures ^= SPVersion.FullBuildVersion.GetHashCode();
		base.DataVersion = Convert.ToString(hashCodeForActiveFeatures);
		string text = SPContext.Current.Web.ServerRelativeUrl;
		if (text != "/")
		{
			text += "/";
		}
		base.DataUrl = SPEncode.UrlEncodeAsUrl(text, encodeUnicodeCharacters: true) + SPUtility.ContextLayoutsFolder + "/commandui.ashx";
		DataSource = new SPUIProcessor();
		HeaderScalingEnabled = true;
		EmbedJavascriptInHTML = InV4UI();
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnInit(EventArgs e)
	{
		base.OnInit(e);
		if (!DeltaPage.IsStartPage)
		{
			Page.Items[typeof(SPRibbon)] = this;
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnPreRender(EventArgs e)
	{
		base.OnPreRender(e);
		if (!ShouldRender)
		{
			if (ApplyPermissionsToRibbonOnly)
			{
				CommandUIVisible = false;
			}
			else
			{
				CommandUIVisible = false;
				Visible = false;
			}
		}
		if (Visible)
		{
			if (!string.IsNullOrEmpty(m_cssFile))
			{
				CssRegistration.Register(this, m_cssFile);
			}
			if (!SPContext.Current.IsPopUI)
			{
				MakeTabAvailable("Ribbon.Read", "WSSFullPage");
			}
			ScriptLink.RegisterOnDemand(Page, "SP.Ribbon.js", localizable: false);
			if (SPRequestParameterUtility.HasParameter(HttpContext.Current.Request, "HideRibbon"))
			{
				CommandUIVisible = false;
			}
			HandleInitialTab();
			SetUpMaintainScrollPosition();
			if (CommandUIVisible && !base.Minimized)
			{
				SPPageContentManager.RegisterInlineStyle(Page, new HiddenTitleStyle("titlerow"), ".s4-titlerowhidetitle");
				SPPageContentManager.RegisterInlineStyle(Page, new HiddenTitleStyle("ribbonrow"), ".s4-ribbonrowhidetitle");
			}
			if (!CommandUIVisible)
			{
				SPPageContentManager.RegisterInlineStyle(Page, new HiddenTitleStyle("skipribbonshortcut"), ".s4-skipribbonshortcut");
			}
		}
	}

	private void SetUpMaintainScrollPosition()
	{
		ScriptManager current = ScriptManager.GetCurrent(Page);
		if (current == null || !current.IsInAsyncPostBack)
		{
			Page.MaintainScrollPositionOnPostBack = true;
			int num = 0;
			if (Page.IsPostBack)
			{
				num = SPRequestParameterUtility.TryGetValue<int>(Page.Request, "_maintainWorkspaceScrollPosition", SPRequestParameterSource.Form);
			}
			SPPageContentManager.RegisterHiddenField(Page, "_maintainWorkspaceScrollPosition", num.ToString(CultureInfo.InvariantCulture));
			if (!SPPageContentManager.IsOnSubmitStatementRegistered(Page, "SPRibbonMaintainScrollPositionOnSubmit"))
			{
				SPPageContentManager.RegisterOnSubmitStatement(Page, typeof(SPRibbon), "SPRibbonMaintainScrollPositionOnSubmit", "\r\n                    var workspaceElem = GetCachedElement(\"s4-workspace\");\r\n                    if (workspaceElem != null)\r\n                    {\r\n                        var scrollElem = GetCachedElement(\"_maintainWorkspaceScrollPosition\");\r\n                        if (scrollElem != null)\r\n                        {\r\n                            scrollElem.value = workspaceElem.scrollTop;\r\n                        }\r\n                    }\r\n                ");
			}
		}
	}

	private void HandleInitialTab()
	{
		string text = SPRequestParameterUtility.GetValue<string>(HttpContext.Current.Request, "InitialTabId");
		string visibilityContext = SPRequestParameterUtility.GetValue<string>(HttpContext.Current.Request, "VisibilityContext");
		if (!string.IsNullOrEmpty(base.ActiveTabId) && !IgnoreActiveTabOnPostBack)
		{
			text = base.ActiveTabId;
			visibilityContext = "WSSTabPersistence";
		}
		if (InitialTabId == null && string.IsNullOrEmpty(text))
		{
			text = "Ribbon.Read";
			visibilityContext = "WSSGeneral";
		}
		if (text != null && !IsTabAvailable(text))
		{
			text = ((text == "Ribbon.Calendar.Calendar" && IsTabAvailable("Ribbon.List")) ? (IsTabAvailable("Ribbon.List") ? "Ribbon.List" : null) : ((!(text == "Ribbon.List") || !IsTabAvailable("Ribbon.Calendar.Calendar")) ? null : (IsTabAvailable("Ribbon.Calendar.Calendar") ? "Ribbon.Calendar.Calendar" : null)));
		}
		if (text != null)
		{
			SetInitialTabId(text, visibilityContext);
			MakeTabAvailable(text, visibilityContext);
			base.Minimized = text == "Ribbon.Read";
			MakeAppropriateContextualGroupsInitiallyVisible(text, visibilityContext);
		}
		RegisterDocLibAspxPageComponentIfNecessary();
		RegisterRibbonScripts();
	}

	private void RegisterDocLibAspxPageComponentIfNecessary()
	{
		if (SPContext.Current != null && SPContext.Current.ContextPageInfo != null && SPContext.Current.ContextPageInfo.ItemId != 0 && SPContext.IsPageDoclibItem)
		{
			string format = "\r\nExecuteOrDelayUntilScriptLoaded(\r\nfunction()\r\n{{\r\nvar initInfo = \r\n{{\r\nitemPermMasks: {0},\r\nlistPermMasks: {1},\r\nlistId: \"{2}\",\r\nitemId: {3},\r\nworkflowsAssociated: {4},\r\neditable: {5},\r\ndoNotShowProperties: {6},\r\nenableVersioning: {7}\r\n}};\r\nSP.Ribbon.DocLibAspxPageComponent.registerWithPageManager(initInfo);\r\n}},\r\n\"sp.ribbon.js\");\r\nvar g_disableCheckoutInEditMode = {8};\r\n";
			bool flag = Page is WikiEditPage wikiEditPage && !wikiEditPage.WikiHasOtherProperties;
			bool flag2 = SPContext.Current.FormContext != null && SPContext.Current.FormContext.FormMode == SPControlMode.Edit;
			format = string.Format(CultureInfo.InvariantCulture, format, SPUtility.BasePermissionsToJson(SPContext.Current.ContextPageInfo.BasePermissions.Value), SPUtility.BasePermissionsToJson(SPContext.Current.List.EffectiveBasePermissionsForUI), SPContext.Current.ContextPageInfo.ListId.ToString("D"), SPContext.Current.ContextPageInfo.ItemId, SPContext.Current.List.WorkflowsAssociated ? "true" : "false", SiteActions.ShouldShowEditPageMenuItem(Page) ? "true" : "false", flag ? "true" : "false", SPContext.Current.List.EnableVersioning ? "true" : "false", flag2 ? "true" : "false");
			SPPageContentManager.RegisterStartupScript(Page, typeof(SPRibbon), "DocLibAspxPageComponent", format);
		}
	}

	private void RegisterRibbonScripts()
	{
		string format = "var _spWebPermMasks = {0};";
		if (SPContext.Current != null && SPContext.Current.Web != null)
		{
			format = string.Format(CultureInfo.InvariantCulture, format, new object[1] { SPUtility.BasePermissionsToJson(SPContext.Current.Web.EffectiveBasePermissions) });
			SPPageContentManager.RegisterStartupScript(Page, typeof(SPRibbon), "RibbonScripts", format);
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void Render(HtmlTextWriter writer)
	{
		using (new SPMonitoredScope(SPResource.GetString("SPRenderRibbon"), TraceSeverity.Medium))
		{
			if (SPContext.Current.IsDesignTime)
			{
				CommandUIVisible = true;
				MakeTabAvailable("Ribbon.Read", "WSSFullPage");
				InitialTabId = "Ribbon.Read";
				if (!string.IsNullOrEmpty(m_cssFile))
				{
					CssLink.RenderSingleCssLinkFromCssRef(writer, SPContext.Current.Web, m_cssFile, bInDesign: true);
				}
			}
			if (InitialTabId == null)
			{
				base.Minimized = true;
			}
			try
			{
				SPReliabilityMonitorBase.WriteStartTag(4530515u, "Rendering ribbon from server side.");
				base.IsCompatibilityMode = InV4UI();
				base.Render(writer);
				SPReliabilityMonitorBase.WriteSuccessTag(4530516u, "Rendering ribbon from server side.");
			}
			catch (Exception ex)
			{
				HandleRibbonRenderingExceptions(ex);
				throw;
			}
			string scriptForExtensibilityPageComponent = GetScriptForExtensibilityPageComponent();
			string format = "\r\nvar g_commandUIHandlers = {0};\r\n";
			format = string.Format(CultureInfo.InvariantCulture, format, new object[1] { scriptForExtensibilityPageComponent });
			SPPageContentManager.RegisterStartupScript(Page, typeof(SPRibbon), "g_commandUIHandlers", format);
		}
	}

	private void HandleRibbonRenderingExceptions(Exception ex)
	{
		if ((ex is ThreadAbortException || ex.InnerException is ThreadAbortException) && ex.StackTrace != null && (ex.StackTrace.IndexOf("Microsoft.SharePoint.WebControls.DelegateControl.RenderChildrenResilient", StringComparison.OrdinalIgnoreCase) > 0 || ex.StackTrace.IndexOf("StopProcessingRequestIfNotNeeded", StringComparison.OrdinalIgnoreCase) > 0))
		{
			SPReliabilityMonitorBase.WriteFailureTag(4530517u, "Expected failure occurred while rendering Ribbon : ThreadAbortException");
			ULS.SendTraceTag(4530518u, ULSCatBase.msoulscat_Unknown, ULSTraceLevel.Medium, "An expected ThreadAbortException occurred while rendering Ribbon : {0} ", ex.StackTrace);
		}
		else
		{
			SPReliabilityMonitorBase.WriteFailureTag(4530519u, "Unexpected failure occurred while rendering Ribbon");
			ULS.SendTraceTag(3441435u, ULSCatBase.msoulscat_Unknown, ULSTraceLevel.Unexpected, "An exception occurred while rendering the Ribbon on the SharePoint Page.The following exception was thrown : {0} at {1}", ex.ToString(), ex.StackTrace);
		}
	}

	private void MakeAppropriateContextualGroupsInitiallyVisible(string initialTabId, string visibilityContext)
	{
		switch (initialTabId)
		{
		case "Ribbon.EditingTools.CPEditTab":
			MakeContextualGroupInitiallyVisible("Ribbon.EditingTools", visibilityContext);
			break;
		case "Ribbon.WebPartInsert.Tab":
			MakeContextualGroupInitiallyVisible("Ribbon.WebPartInsert", visibilityContext);
			break;
		case "Ribbon.Calendar.Calendar":
			MakeContextualGroupInitiallyVisible("Ribbon.Calendar", visibilityContext);
			break;
		case "Ribbon.AccessRequestsContextualGroup.Edit":
			MakeContextualGroupInitiallyVisible("Ribbon.AccessRequestsContextualGroup", visibilityContext);
			break;
		}
	}

	private string GetScriptForExtensibilityPageComponent()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("{\"name\":\"CommandHandlers\",\"attrs\":{},\"children\":[");
		bool flag = true;
		if (commandUIHandlers != null && commandUIHandlers.Count != 0)
		{
			foreach (XmlNode commandUIHandler in commandUIHandlers)
			{
				string text = null;
				string scriptLiteralToEncode = null;
				string text2 = null;
				string text3 = null;
				XmlAttributeCollection xmlAttributeCollection = null;
				if (!flag)
				{
					stringBuilder.Append(",");
				}
				xmlAttributeCollection = commandUIHandler.Attributes;
				if (xmlAttributeCollection == null)
				{
					continue;
				}
				if (xmlAttributeCollection["Command"] != null)
				{
					text = xmlAttributeCollection["Command"].Value;
				}
				if (xmlAttributeCollection["CommandAction"] != null)
				{
					scriptLiteralToEncode = xmlAttributeCollection["CommandAction"].Value;
				}
				if (xmlAttributeCollection["EnabledScript"] != null)
				{
					text2 = xmlAttributeCollection["EnabledScript"].Value;
				}
				if (xmlAttributeCollection["WebPartId"] != null)
				{
					text3 = xmlAttributeCollection["WebPartId"].Value;
				}
				if (!string.IsNullOrEmpty(text) && !string.IsNullOrEmpty(text))
				{
					stringBuilder.Append("{\"name\":\"CommandUIHandler\",\"attrs\":{");
					stringBuilder.Append("\"Command\":\"");
					stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(text));
					stringBuilder.Append("\"");
					stringBuilder.Append(", \"CommandAction\": \"");
					stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(scriptLiteralToEncode));
					stringBuilder.Append("\"");
					if (text2 != null)
					{
						stringBuilder.Append(", \"EnabledScript\": \"");
						stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(text2));
						stringBuilder.Append("\"");
					}
					if (text3 != null)
					{
						stringBuilder.Append(", \"WebPartId\": \"");
						stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(text3));
						stringBuilder.Append("\"");
					}
					stringBuilder.Append("}}");
					flag = false;
				}
			}
		}
		stringBuilder.Append("]}");
		return stringBuilder.ToString();
	}

	private string O14InitScript()
	{
		string text = null;
		text = "\r\n\r\n        var _spRibbonInstantiateByRibbonControl = true;\r\n        ExecuteOrDelayUntilScriptLoaded(_registerCommonComponents, \"sp.ribbon.js\");\r\n";
		if (SPUtility.ContextCompatibilityLevel < 15)
		{
			text = "\r\n                        \r\n        function _registerCommonComponents()\r\n        {  \r\n            SP.Ribbon.HelpPageComponent.registerWithPageManager();\r\n            SP.Ribbon.UserInterfacePageComponent.registerWithPageManager();\r\n        }" + text;
		}
		string format = "\r\n        \r\n        function _registerCUIEComponent()\r\n        {{  \r\n            var instance = SP.Ribbon.CommandUIExtensionPageComponent.get_instance();\r\n            instance.set_dataUrl('{0}');\r\n            instance.set_dataLCID('{1}');\r\n            instance.set_dataVersion('{2}');\r\n            SP.Ribbon.CommandUIExtensionPageComponent.registerWithPageManager();\r\n        }}\r\n        ExecuteOrDelayUntilScriptLoaded(_registerCUIEComponent, \"sp.ribbon.js\");\r\n";
		text += string.Format(CultureInfo.InvariantCulture, format, new object[3]
		{
			SPHttpUtility.EcmaScriptStringLiteralEncode(base.DataUrl),
			Thread.CurrentThread.CurrentUICulture.LCID,
			SPHttpUtility.EcmaScriptStringLiteralEncode(base.DataVersion)
		});
		return text + "\r\n        var defd;\r\n        try\r\n        {\r\n            defd = typeof(SP.Ribbon.PageManager);\r\n        }\r\n        catch (e)\r\n        {\r\n            defd = \"undefined\";\r\n        }\r\n        EnsureScript(\"ribbon\", defd, _ribbonInitFunc1);\r\n";
	}

	private bool InV4UI()
	{
		if (SPContext.Current != null && SPContext.Current.Web != null)
		{
			return SPContext.Current.Web.UIVersion == 4;
		}
		return false;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public static SPRibbon GetCurrent(Page page)
	{
		if (page == null)
		{
			return null;
		}
		return page.Items[typeof(SPRibbon)] as SPRibbon;
	}

	public static string GetWebPartPageComponentId(System.Web.UI.WebControls.WebParts.WebPart webPart)
	{
		if (webPart == null)
		{
			ULS.SendTraceTag(3441436u, ULSCatBase.msoulscat_Unknown, ULSTraceLevel.Medium, "The webpart used for rendering page component id through the Ribbon is null.");
			throw new ArgumentNullException("webPart");
		}
		return SPWebPartManager.GetDomObjectID(webPart);
	}

	private bool HasCommandUIExtension(string id)
	{
		if (commandUIExtensionIds == null)
		{
			return false;
		}
		if (string.IsNullOrEmpty(id))
		{
			return false;
		}
		return CommandUIExtensions.Contains(id.ToUpperInvariant());
	}

	internal string GetCommandIdFromV3CommandUIExtensionId(string id)
	{
		if (v3CommandUIExtensionCommandIds == null)
		{
			return null;
		}
		if (string.IsNullOrEmpty(id))
		{
			return null;
		}
		return (string)v3CommandUIExtensionCommandIds[id.ToUpperInvariant()];
	}

	private void AddCommandUIExtension(string id)
	{
		if (!string.IsNullOrEmpty(id))
		{
			CommandUIExtensions.Add(id.ToUpperInvariant());
		}
	}

	internal void MakeRTETabsAvailable()
	{
		MakeRTEContextualTabsAvailable("WSSRTE");
		EnableVisibilityContext("WSSRTE");
		TrimRTEWikiControls();
	}

	public void MakeRTEContextualTabsAvailable(string visibilityContext)
	{
		MakeTabAvailable("Ribbon.EditingTools.CPEditTab", visibilityContext);
		MakeTabAvailable("Ribbon.EditingTools.CPInsert", visibilityContext);
		MakeTabAvailable("Ribbon.Image.Image", visibilityContext);
		MakeTabAvailable("Ribbon.Link.Link", visibilityContext);
		MakeTabAvailable("Ribbon.Table.Layout", visibilityContext);
		MakeTabAvailable("Ribbon.Table.Design", visibilityContext);
	}

	internal void TrimRTEWikiControls()
	{
		TrimById("Ribbon.EditingTools.CPEditTab.Layout");
		TrimById("Ribbon.EditingTools.CPEditTab.EditAndCheckout");
	}

	internal void TrimHierarchyControls()
	{
		TrimById("Ribbon.ListItem.Hierarchy");
	}

	internal void RegisterCommandUIHandler(XmlNode xnHandler)
	{
		if (commandUIHandlers == null)
		{
			commandUIHandlers = new ArrayList();
		}
		commandUIHandlers.Add(xnHandler);
	}

	internal void RegisterV3CommandUIExtension(string commandUIExtensionId, string commandId, XmlDocument xmlCommandUIExtension)
	{
		RegisterCommandUIExtension(null, null, null, shouldTokenize: false, null, commandUIExtensionId, xmlCommandUIExtension);
		if (!string.IsNullOrEmpty(commandUIExtensionId) && !string.IsNullOrEmpty(commandId))
		{
			V3CommandUIExtensionCommands[commandUIExtensionId.ToUpperInvariant()] = commandId;
		}
	}

	internal void RegisterCommandUIExtension(SPWeb web, SPList list, SPListItem item, bool shouldTokenize, string webPartId, string id, XmlDocument xmlCommandUIExtension)
	{
		bool flag = !string.IsNullOrEmpty(webPartId);
		string xpath = "//wss:CommandUIHandlers//wss:CommandUIHandler";
		string xpath2 = "//wss:CommandUIDefinitions//wss:CommandUIDefinition";
		XmlNamespaceManager xmlNamespaceManager = new XmlNamespaceManager(new NameTable());
		xmlNamespaceManager.AddNamespace("wss", "http://schemas.microsoft.com/sharepoint/");
		XmlNodeList xmlNodeList = xmlCommandUIExtension.SelectNodes(xpath, xmlNamespaceManager);
		XmlNodeList xmlNodeList2 = xmlCommandUIExtension.SelectNodes(xpath2, xmlNamespaceManager);
		bool autoTabOptIn = false;
		if (xmlNodeList != null && xmlNodeList.Count != 0)
		{
			autoTabOptIn = true;
			foreach (XmlNode item2 in xmlNodeList)
			{
				XmlAttributeCollection attributes = item2.Attributes;
				if (attributes == null)
				{
					continue;
				}
				XmlAttribute xmlAttribute = (XmlAttribute)attributes.GetNamedItem("CommandAction");
				if (xmlAttribute != null)
				{
					string value = xmlAttribute.Value;
					if (!string.IsNullOrEmpty(value) && shouldTokenize)
					{
						if (value.StartsWith("javascript:", StringComparison.Ordinal))
						{
							xmlAttribute.Value = SPCustomActionElement.ReplaceUrlTokens(value, web, list, item);
						}
						else
						{
							xmlAttribute.Value = SPCustomActionElement.ServerRelativeUrlFromTokenizedUrl(value, web, list, item);
						}
					}
				}
				if (flag)
				{
					XmlAttribute xmlAttribute2 = xmlCommandUIExtension.CreateAttribute("WebPartId");
					xmlAttribute2.Value = webPartId;
					attributes.Append(xmlAttribute2);
				}
				RegisterCommandUIHandler(item2);
			}
		}
		if (xmlNodeList2 == null || xmlNodeList2.Count == 0 || HasCommandUIExtension(id))
		{
			return;
		}
		bool flag2 = false;
		foreach (XmlNode item3 in xmlNodeList2)
		{
			string text = null;
			XmlAttributeCollection attributes2 = item3.Attributes;
			if (attributes2 == null)
			{
				continue;
			}
			XmlAttribute xmlAttribute3 = attributes2["Location"];
			if (xmlAttribute3 != null)
			{
				text = xmlAttribute3.Value;
				if (!string.IsNullOrEmpty(text))
				{
					RegisterCommandUIDefinition(item3, text, autoTabOptIn);
					flag2 = true;
				}
			}
		}
		if (flag2)
		{
			AddCommandUIExtension(id);
		}
	}

	private void RegisterCommandUIDefinition(XmlNode xnCUD, string location, bool autoTabOptIn)
	{
		if (location.StartsWith("Ribbon.CustomCommands", StringComparison.OrdinalIgnoreCase))
		{
			MakeTabAvailable("Ribbon.CustomCommands", "WSSExtensibility");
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
					MakeTabAvailable(value, "WSSExtensibility");
				}
			}
		}
		RegisterDataExtension(xmlNode, location);
	}

	public void MakeWikiTabsAvailable()
	{
		if (base.Minimized && string.IsNullOrEmpty(base.ActiveTabId))
		{
			SetInitialTabId("Ribbon.Read", "WSSWikiPage");
			base.IsRenderedInWiki = true;
		}
		MakeTabAvailable("Ribbon.WikiPageTab", "WSSWikiPage");
		MakeTabAvailable("Ribbon.PublishTab", "WSSWikiPage");
		MakeTabAvailable("Ribbon.EditingTools.CPEditTab", "WSSWikiPage");
		MakeTabAvailable("Ribbon.EditingTools.CPInsert", "WSSWikiPage");
		MakeRTEContextualTabsAvailable("WSSWikiPage");
		EnableVisibilityContext("WSSWikiPage");
	}

	internal void MakeListViewTabsAvailable(SPList listWP)
	{
		SPList sPList = ((listWP != null) ? listWP : SPContext.Current.List);
		SPView view = null;
		int itemId = SPContext.Current.ItemId;
		if (sPList != null && itemId == 0 && SPContext.Current.FormContext.FormMode == SPControlMode.Invalid)
		{
			try
			{
				string originalServerRelativeRequestPath = SPUtility.OriginalServerRelativeRequestPath;
				foreach (SPView lightweightView in sPList.LightweightViews)
				{
					if (SPUtility.StsCompareStrings(lightweightView.ServerRelativeUrl, originalServerRelativeRequestPath))
					{
						view = lightweightView;
						break;
					}
				}
			}
			catch (ArgumentException)
			{
			}
		}
		MakeListViewTabsAvailable(sPList, view);
	}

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
		PerListTemplateRibbonInfo[] listTemplateRibbonInfo = ListTemplateRibbonInfo;
		for (int i = 0; i < listTemplateRibbonInfo.Length; i++)
		{
			PerListTemplateRibbonInfo perListTemplateRibbonInfo = listTemplateRibbonInfo[i];
			if (list.BaseTemplate != perListTemplateRibbonInfo.m_listType)
			{
				continue;
			}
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
				string[] tabIds = perListTemplateRibbonInfo.m_tabIds;
				foreach (string item in tabIds)
				{
					listViewRibbonTabInfo.TabIds.Add(item);
				}
			}
			if (perListTemplateRibbonInfo.m_initialTabId != null)
			{
				listViewRibbonTabInfo.InitialTabId = perListTemplateRibbonInfo.m_initialTabId;
			}
			return listViewRibbonTabInfo;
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

	internal void MakeListViewTabsAvailable(SPList list, SPView view)
	{
		if (list != null)
		{
			ListViewRibbonTabInfo listViewRibbonTabs = GetListViewRibbonTabs(list, view);
			foreach (string tabId in listViewRibbonTabs.TabIds)
			{
				MakeTabAvailable(tabId, "WSSListAndLibrary");
			}
			if (!SPMeeting.IsMeetingWorkspaceWeb(list.ParentWeb) || list.ParentWeb.MeetingCount == 1 || list.ParentWeb.MeetingCount == 0)
			{
				TrimById("Ribbon.List.Actions.AllMeetings");
				TrimById("Ribbon.Library.Actions.AllMeetings");
			}
			if (list.BaseTemplate == SPListTemplateType.TextBox && list.ItemCount > 0)
			{
				TrimById("Ribbon.ListItem.New.NewListItem");
			}
			if (list.BaseTemplate == SPListTemplateType.ThemeCatalog)
			{
				TrimById("Ribbon.Documents.New.NewDocument");
			}
			if (list.BaseTemplate == SPListTemplateType.HealthRules || list.BaseTemplate == SPListTemplateType.HealthReports)
			{
				TrimById("Ribbon.ListItem.New.NewListItem");
				TrimById("Ribbon.ListItem.New.NewFolder");
			}
			if (list.BaseTemplate == SPListTemplateType.DiscussionBoard)
			{
				if (view != null && view.BaseViewID == "5")
				{
					MakeTabAvailable("Ribbon.DiscussionModerationTab");
				}
				bool flag = true;
				foreach (SPContentType contentType in list.ContentTypes)
				{
					if (!NewMenu.HideInDiscussion(view, contentType))
					{
						flag = false;
						break;
					}
				}
				if (flag)
				{
					TrimById("Ribbon.ListItem", "WSSDiscussionBoardVisibilityContext");
				}
				else
				{
					DisableVisibilityContext("WSSDiscussionBoardVisibilityContext");
				}
			}
			else
			{
				DisableVisibilityContext("WSSDiscussionBoardVisibilityContext");
			}
			if (list.BaseTemplate == SPListTemplateType.Links || list.BaseTemplate == SPListTemplateType.Agenda || list.BaseTemplate == SPListTemplateType.Decision || list.BaseTemplate == SPListTemplateType.MeetingObjective || list.BaseTemplate == SPListTemplateType.ThingsToBring)
			{
				DisableVisibilityContext("WSSNonLinksList");
			}
			else
			{
				TrimById("Ribbon.ListItem.Actions.ChangeItemOrder", "WSSNonLinksList");
			}
			string text = string.Empty;
			if (list.BaseType == SPBaseType.DocumentLibrary && view != null)
			{
				text = view.BaseViewID;
			}
			if ((list.BaseTemplate == SPListTemplateType.XMLForm || list.BaseTemplate == SPListTemplateType.DocumentLibrary) && (text == "9" || text == "7"))
			{
				TrimById("Ribbon.Documents.EditCheckout", "WSSSpecialFormVisibilityContext");
				TrimById("Ribbon.Documents.Manage", "WSSSpecialFormVisibilityContext");
				TrimById("Ribbon.Documents.Copies", "WSSSpecialFormVisibilityContext");
				TrimById("Ribbon.Documents.Publishing", "WSSSpecialFormVisibilityContext");
				TrimById("Ribbon.Documents.Workflow", "WSSSpecialFormVisibilityContext");
				DisableVisibilityContext("WSSNonSpecialFormVisibilityContext");
			}
			else
			{
				TrimById("Ribbon.Documents.FormActions", "WSSNonSpecialFormVisibilityContext");
				DisableVisibilityContext("WSSSpecialFormVisibilityContext");
			}
			if (list.HasExternalDataSource)
			{
				TrimById("Ribbon.List.Actions.ConnectToClient", "WSSVirtualList");
				if (InV4UI() && !SPExternalList.IsSimpleSolutionFeatureActive(list.ParentWeb))
				{
					TrimById("Ribbon.List.Actions.TakeOfflineToClient", "WSSVirtualList");
				}
			}
			else
			{
				DisableVisibilityContext("WSSVirtualList");
			}
			if (view != null && SPUtility.StsCompareStrings(view.Type, "CALENDAR"))
			{
				if (SPContext.Current != null && SPContext.Current.Web != null && SPContext.Current.Web.UIVersion > 4)
				{
					TrimById("Ribbon.Calendar.Calendar.Settings.ListPermissions");
				}
				if (SPListTemplateType.Events != list.BaseTemplate)
				{
					TrimById("Ribbon.Calendar.Calendar.CustomViews", "WSSNonEventsList");
					TrimById("Ribbon.Calendar.Calendar.Actions", "WSSNonEventsList");
					TrimById("Ribbon.Calendar.Calendar.Settings", "WSSNonEventsList");
				}
				else
				{
					DisableVisibilityContext("WSSNonEventsList");
				}
			}
		}
		if (!SPPageManager.BrowserAlertsEnabled())
		{
			TrimById("Ribbon.List.Share.AlertMe");
			TrimById("Ribbon.Library.Share.AlertMe");
			TrimById("Ribbon.Documents.Share.AlertMe");
			TrimById("Ribbon.WebPartPage.Share.AlertMe");
			TrimById("Ribbon.ListItem.Share.AlertMe");
			TrimById("Ribbon.Calendar.Calendar.Share.AlertMe");
			TrimById("Ribbon.Calendar.Events.Share.AlertMe");
		}
		EnableVisibilityContext("WSSListAndLibrary");
	}

	internal void HideRibbonRow(Page page)
	{
		SPPageContentManager.RegisterInlineStyle(page, new DisplayNoneStyle(), "#s4-ribbonrow");
	}
}
