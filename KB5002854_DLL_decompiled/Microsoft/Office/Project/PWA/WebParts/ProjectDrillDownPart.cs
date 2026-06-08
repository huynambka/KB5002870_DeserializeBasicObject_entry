using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Security.Permissions;
using System.ServiceModel;
using System.Web;
using System.Web.Services.Protocols;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Xml;
using Microsoft.Office.Project.PWA.CommonControls;
using Microsoft.Office.Project.Server.Administration;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.BusinessLayer.PcsEngine;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;
using Microsoft.Office.Project.Server.Utility;
using Microsoft.Office.Project.Server.Utility.JsGrid;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.Office.Project.PWA.WebParts;

[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class ProjectDrillDownPart : PWAPart, IPWAPDPPart, IDeferredRender
{
	private class ProjectDrilldownPropertyGroup : JSGridViewPropertyGroup
	{
		[PWAProperty(PersistenceType.Never)]
		public Guid ProjectUid { get; set; }

		[PWAProperty(PersistenceType.Never)]
		public Guid SessionUid { get; set; }

		[PWAProperty(PersistenceType.Never)]
		public bool HasViewTeamBuilderPermission { get; set; }

		[PWAProperty(PersistenceType.Never)]
		public bool HasViewResourcePlanPermission { get; set; }

		[PWAProperty(PersistenceType.Never)]
		public bool HasEditProjectPermission { get; set; }

		[PWAProperty(PersistenceType.Never)]
		public bool HasPublishProjectPermission { get; set; }

		[PWAProperty(PersistenceType.IfChanged)]
		public bool ShowProjectSummaryTask { get; set; }

		[PWAProperty(PersistenceType.Never)]
		public string SessionIdToken { get; set; }

		[PWAProperty(PersistenceType.Never)]
		public IEnumerable<ViewInfo> AvailableViews { get; set; }

		[PWAProperty(PersistenceType.Never)]
		public string CorrelationUid { get; set; }
	}

	private class DropdownToolPart : ToolPart
	{
		private Func<ListItem[]> _getItems;

		private Func<string> _getInitialValue;

		private Action<string> _onValueChanged;

		private string _dropdownTitle;

		private DropDownList _dropDownControl;

		public DropdownToolPart(Func<ListItem[]> getItems, Func<string> getInitialValue, Action<string> onValueChanged, string dropdownTitle)
		{
			((Part)(object)this).Title = PJUtility.GetLocalizedString("WEBPARTS_PWATOOLPART_PROP_PANE_TITLE_TEXT");
			_getItems = getItems;
			_getInitialValue = getInitialValue;
			_onValueChanged = onValueChanged;
			_dropdownTitle = dropdownTitle;
		}

		protected override void CreateChildControls()
		{
			_dropDownControl = new DropDownList();
			_dropDownControl.Items.AddRange(_getItems());
			_dropDownControl.SelectedValue = _getInitialValue();
			WebControl webControl = new WebControl(HtmlTextWriterTag.Div);
			webControl.CssClass = "ms-TPBody";
			webControl.Controls.Add(new LiteralControl("<div class='UserSectionHead'>" + SPHttpUtility.HtmlEncode(_dropdownTitle) + "</div>"));
			webControl.Controls.Add(new LiteralControl("<div class='UserSectionBody'><div class='UserControlGroup'><nobr>"));
			webControl.Controls.Add(_dropDownControl);
			webControl.Controls.Add(new LiteralControl("</nobr></div></div>"));
			((Control)(object)this).Controls.Add(webControl);
			((ToolPart)this).ParentToolPane.Cancel.CausesValidation = false;
			((Control)this).CreateChildControls();
		}

		public override void ApplyChanges()
		{
			if (_dropDownControl != null && _dropDownControl.SelectedItem != null)
			{
				_onValueChanged(_dropDownControl.SelectedItem.Value);
			}
		}
	}

	private class SessionIdPostRenderHelper : IDeferredRender
	{
		private ProjectDrillDownPart _drilldownPart;

		public DeferredRenderPriority Priority => (DeferredRenderPriority)5000;

		public SessionIdPostRenderHelper(ProjectDrillDownPart drillDownPart)
		{
			_drilldownPart = drillDownPart;
		}

		public void PostRender(HtmlTextWriter writer)
		{
			_drilldownPart.PostRenderWorkerSession(writer);
		}
	}

	private TimelineControl tlControl;

	private ProjectDrilldownPropertyGroup _projectDrillDownPropGroup = new ProjectDrilldownPropertyGroup();

	private Guid _sessionUid = PSUtility.NewSequentialUid();

	private bool? _inPDPContext;

	private string _existingSessionIdToken;

	private SessionIdPostRenderHelper _sessionIdPostRenderHelper;

	private bool _Editable;

	private bool? _isMasterProject;

	private PJViewJSGrid Grid { get; set; }

	public JSGrid GridInstance => (JSGrid)(object)Grid;

	internal override ClientApi? JsApiType => ClientApi.SWP;

	protected override Guid? HomePageUID => PageGuid.ProjectDrilldown;

	protected override RibbonTab SPRibbonInitialTab => RibbonTab.Ribbon_ContextualTabs_ProjectDrilldown_Tasks;

	protected override bool CanOverWriteInitialTab => true;

	protected override RibbonTab[] SPRibbonVisibleTabs => new RibbonTab[3]
	{
		RibbonTab.Ribbon_ContextualTabs_ProjectDrilldown_Tasks,
		RibbonTab.Ribbon_ContextualTabs_ProjectDrilldown_Options,
		RibbonTab.SPRibbon_TimelineTabId
	};

	protected override RibbonContextualGroup[] SPRibbonContextualGroups => new RibbonContextualGroup[1]
	{
		new RibbonContextualGroup(RibbonContextualGroupId.Ribbon_ContextualTabs_ProjectDrilldown, RibbonContextualGroupCommand.ProjectDrilldown)
		{
			NormalizeGroup = WebpartIsOnItsHome()
		}
	};

	protected override string SPRibbonScript
	{
		get
		{
			Grid.ViewReports = ViewsUtility.GetXmlForRibbon(Grid.AvailableReports, Grid.ViewType);
			return Grid.SPRibbonScript;
		}
	}

	protected override bool MinimizeRibbon => true;

	protected override bool PrefetchScript => false;

	protected override RibbonItem[] SPRibbonTrimmedItems => new RibbonItem[1] { RibbonItem.Ribbon_ContextualTabs_ProjectDrilldown_Tasks_Engagements };

	public bool OpenedInPublished { get; set; }

	[Personalizable(PersonalizationScope.Shared)]
	[WebBrowsable(false)]
	public Guid StoredProjectUid { get; set; }

	private Guid ProjectUID
	{
		get
		{
			Guid guid = Guid.Empty;
			try
			{
				if (((Control)(object)this).Page.Request["projUID"] != null)
				{
					PSUtility.TryParseGuid(((Control)(object)this).Page.Request["projUID"], out guid);
				}
				if (((Control)(object)this).Page.Request["_projectUID"] != null)
				{
					PSUtility.TryParseGuid(((Control)(object)this).Page.Request["_projectUID"], out guid);
				}
			}
			catch (HttpException ex)
			{
				ULS.SendTraceTag(4060432u, ULSCat.msoulscat_PS_ProjectServerGeneral, ULSTraceLevel.Monitorable, "We are trying to access ProjectUID before the Page has been fully initialized {0}", ex);
			}
			if (guid == Guid.Empty)
			{
				if (StoredProjectUid == Guid.Empty)
				{
					SPWeb web = SPContext.Current.Web;
					if (web.WebTemplateId >= 6000 && web.WebTemplateId <= 6220 && web.AllProperties["MSPWAPROJUID"] is string g)
					{
						StoredProjectUid = new Guid(g);
					}
				}
				return StoredProjectUid;
			}
			return guid;
		}
	}

	private ProjectDrilldownPropertyGroup PropertyGroup => _projectDrillDownPropGroup;

	public Guid SessionUid
	{
		get
		{
			return _sessionUid;
		}
		set
		{
			if (_sessionUid != value)
			{
				_sessionUid = value;
			}
		}
	}

	public bool ProjectEditable
	{
		get
		{
			if (PjContext.Security.GetProjectPermissions(ProjectUID)[PSSecurityCategoryPermission.SaveProject])
			{
				return !IsMasterProject;
			}
			return false;
		}
	}

	public bool InPDPContext
	{
		get
		{
			_inPDPContext = _inPDPContext ?? (PDPFeature.GetCurrent(((Control)(object)this).Page) != null);
			return _inPDPContext.Value;
		}
	}

	private bool Editable => ((IPWAPDPPart)this).Editable;

	private string ExistingSessionIdToken
	{
		get
		{
			if (_existingSessionIdToken == null)
			{
				_existingSessionIdToken = PjContext.PSI.PWAWebService.ProjectGetProjectActiveSession(ProjectUID);
				if (_existingSessionIdToken == null)
				{
					_existingSessionIdToken = string.Empty;
				}
			}
			return _existingSessionIdToken;
		}
	}

	private SessionIdPostRenderHelper SessionIdPostRenderer
	{
		get
		{
			if (_sessionIdPostRenderHelper == null)
			{
				_sessionIdPostRenderHelper = new SessionIdPostRenderHelper(this);
			}
			return _sessionIdPostRenderHelper;
		}
	}

	private string GridControlVariableName => "WPDP_" + ((Control)(object)this).ClientID;

	public DeferredRenderPriority Priority => (DeferredRenderPriority)1000;

	bool IPWAPDPPart.Editable
	{
		get
		{
			return _Editable;
		}
		set
		{
			_Editable = value && ProjectEditable;
		}
	}

	public DataStoreEnum DataStore
	{
		get
		{
			if (Grid.InitializationParams.ContainsKey("Store"))
			{
				return (DataStoreEnum)Grid.InitializationParams["Store"];
			}
			return DataStoreEnum.PublishedStore;
		}
		set
		{
			Grid.InitializationParams["Store"] = value;
		}
	}

	Guid IPWAPDPPart.PDPUid
	{
		get
		{
			return (Guid)(((Control)(object)this).ViewState["PDPUid"] ?? ((object)Guid.Empty));
		}
		set
		{
			((Control)(object)this).ViewState["PDPUid"] = value;
		}
	}

	bool IPWAPDPPart.SaveEnabled => ProjectEditable;

	bool IPWAPDPPart.HasRequiredFields => false;

	private bool IsMasterProject
	{
		get
		{
			_isMasterProject = _isMasterProject ?? (ProjectUID != Guid.Empty && PjContext.PSI.PWAWebService.ProjectIsMasterProject(ProjectUID));
			return _isMasterProject.Value;
		}
	}

	public ProjectDrillDownPart()
	{
		Grid = new PJViewJSGrid();
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void PWA_OnLoad(EventArgs e)
	{
		base.PWA_OnLoad(e);
		if (!Grid.InitializationParams.ContainsKey("Store"))
		{
			Grid.InitializationParams["Store"] = DataStoreEnum.PublishedStore;
		}
		if (tlControl != null)
		{
			string text = null;
			string text2 = null;
			try
			{
				text = PjContext.PSI.PWAWebService.ProjectReadServerTimelineDataForJSON(ProjectUID, DataStore);
			}
			catch (SoapException ex)
			{
				ULS.SendExceptionTag(2424983u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, ex, "Caught a SOAP exception retrieving SWP Timeline, Project {0}", ProjectUID);
				return;
			}
			catch (XmlException ex2)
			{
				ULS.SendExceptionTag(2424984u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, ex2, "Caught an XML exception parsing SWP Timeline, Project {0}", ProjectUID);
				return;
			}
			if (text != null)
			{
				string text3 = "**!**";
				int length = text3.Length;
				int num = text.IndexOf(text3);
				if (num >= 0)
				{
					text2 = text.Substring(0, num);
					text = text.Substring(num + length);
				}
			}
			if (text2 == null)
			{
				ULS.SendTraceTag(2475851u, ULSCat.msoulscat_PS_ProjectServerGeneral, ULSTraceLevel.Verbose, "Didn't find a Timeline for Project {0} - could be there are none", ProjectUID);
				return;
			}
			string text4 = PsiUrl;
			if (!KillSwitch.ProjectSiteEncodeKillSwitch_IsActivated)
			{
				text4 = PJUtility.UrlPathAndQueryStringEncode(text4, allowHashParameter: false);
			}
			string text5 = string.Format(CultureInfo.InvariantCulture, "var {0} = new PS.Timeline.SWPTimelineDatasource(); {0}.Init(\"{1}\", \"{2}\", \"{3}\", {4}, {5});", tlControl.DataSourceVariableName, text4, ProjectUID, text2, (int)DataStore, text);
			tlControl.PinnacleRequiredFile = PJUtility.PWALibraryPath("PS.Timeline.js");
			tlControl.PinnacleRequiredType = "PS.Timeline.SWPTimelineDataSource";
			tlControl.AddScriptBlockToPage(text5);
		}
		LogUserEngagement("Schedule");
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void PWA_OnInit(EventArgs e)
	{
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Expected O, but got Unknown
		base.PWA_OnInit(e);
		if (!((Control)(object)this).Page.IsPostBack)
		{
			Page page = ((Control)(object)this).Page;
			((DeltaPage)((page is WebPartPage) ? page : null)).RegisterDeferredRenderControl((IDeferredRender)(object)this);
			Page page2 = ((Control)(object)this).Page;
			((DeltaPage)((page2 is WebPartPage) ? page2 : null)).RegisterDeferredRenderControl((IDeferredRender)(object)SessionIdPostRenderer);
		}
		if (ProjectUID != Guid.Empty)
		{
			tlControl = new TimelineControl();
			((Control)(object)this).Controls.Add((Control)(object)tlControl);
		}
		((JSGrid)Grid).JSControllerClassName = "PJ.ProjectDrilldownSatelliteImpl";
		Grid.RibbonComponentInstanceName = "projectDrilldownComponent";
		Grid.WebpartComponentId = ((SPRibbon.GetCurrent(((Control)(object)this).Page) != null) ? SPRibbon.GetWebPartPageComponentId((WebPart)(object)this) : null);
		Grid.RibbonComponentFullyQualifiedClassName = "ProjectServer.Ribbon.ProjectDrilldownComponent";
		Grid.RibbonContextualGroup = SPRibbonContextualGroups[0];
		PJViewJSGrid grid = Grid;
		string iD = (Grid.ControlId = "ProjectDrillDownJSGridControl");
		((Control)(object)grid).ID = iD;
		Grid.ServerInReadOnlyMode = PjContext != null && PjContext.IsReadOnly;
		((JSGrid)Grid).IncludeGanttJavaScript = true;
		Grid.SatelliteImplementation = PJUtility.PWALibraryPath("ProjectDrilldownSatellite.js");
		Grid.SatelliteDependencies.Add(PJUtility.PWALibraryPath("ps.projectmanagers.js"));
		Grid.SatelliteDependencies.Add(PJUtility.PWALibraryPath("customfieldwidget.js"));
		Grid.ViewType = ViewConstants.ViewType.PROJECT;
		Grid.DefaultViewId = new Guid("E1C71617-F168-42CD-B01C-7225CF813F7A");
		Grid.PsiUrl = PsiUrl;
		Grid.PropertyGroup = PropertyGroup;
		((Control)(object)this).Controls.Add((Control)(object)Grid);
	}

	protected override void PWA_OnPreRender(EventArgs e)
	{
		//IL_0382: Unknown result type (might be due to invalid IL or missing references)
		TreePickerUtility.RegisterTreePickerCssAndJavaScript(((Control)(object)this).Page);
		ScriptLink.RegisterScriptAfterUI(((Control)(object)this).Page, PJUtility.PWAResxFile(new string[1] { "ProjectDrilldownWebpart" }), false);
		ScriptLink.RegisterOnDemand(((Control)(object)this).Page, PJUtility.PWALibraryPath("PS.Timeline.js"), false);
		Grid.TSProjectUid = ProjectUID;
		if (ProjectUID != Guid.Empty)
		{
			PropertyGroup.ProjectUid = ProjectUID;
			PropertyGroup.SessionUid = SessionUid;
			PropertyGroup.CorrelationUid = PjContext.ContextInfo.UlsCorrelationUid.ToInvariantString();
			PropertyGroup.HasViewResourcePlanPermission = PjContext.Security.GetGlobalPermissions()[PSSecurityGlobalPermission.ViewResourcePlan];
			PropertyGroup.HasViewTeamBuilderPermission = PjContext.Security.GetGlobalPermissions()[PSSecurityGlobalPermission.ViewTeamBuilder];
			PropertyGroup.HasEditProjectPermission = ProjectEditable;
			PropertyGroup.HasPublishProjectPermission = PjContext.Security.GetProjectPermissions(ProjectUID)[PSSecurityCategoryPermission.PublishProject];
			PropertyGroup.AvailableViews = (from dr in Grid.AvailableViews.Rows.OfType<DataRow>()
				select new ViewInfo
				{
					Uid = (Guid)dr["WVIEW_UID"],
					Name = (string)dr["WVIEW_NAME"]
				}).ToList();
			InitAxTaskLauncherScript();
			Dictionary<Guid, ProjectTableType> dictionary = new Dictionary<Guid, ProjectTableType>();
			foreach (DataRow row in Grid.AvailableViews.Rows)
			{
				Guid guid = (Guid)row["WTABLE_UID"];
				dictionary[(Guid)row["WVIEW_UID"]] = ((guid == ViewConstants.ViewTaskTableUid) ? ProjectTableType.Task : ((guid == ViewConstants.ViewAssignmentTableUid) ? ProjectTableType.Assignment : ((guid == ViewConstants.ViewResourceTableUid) ? ProjectTableType.Resource : ProjectTableType.None)));
			}
			Grid.InitializationParams["ViewTableMap"] = dictionary;
			Grid.InitializationParams["ProjectEditable"] = DataStore == DataStoreEnum.WorkingStore && ProjectEditable;
			base.CommandHandlers["OpenInOtherMode"].Text = string.Format("Open {0}", OpenedInPublished ? "Draft" : "Published");
			if (Editable)
			{
				if (!Flighting.IsFlightEnabled(PjContext, ExpFeatureId.ProjectServer_PostRenderWorkerLoad) || !string.IsNullOrEmpty(ExistingSessionIdToken))
				{
					((Control)(object)this).Page.ClientScript.RegisterStartupScript(((object)this).GetType(), "enabler" + ((Control)(object)this).ClientID, "WPDP_" + ((Control)(object)this).ClientID + ".EnablePart(true);", addScriptTags: true);
					bool projectReconnected = false;
					bool isDocumentDirty = false;
					int editingTimeout = 0;
					string lastErrorMessage = string.Empty;
					PSErrorID lastErrorId = PSErrorID.NoError;
					string errorAttributes = string.Empty;
					bool flag = false;
					if (!string.IsNullOrEmpty(ExistingSessionIdToken))
					{
						PcsSessionInfo pcsSessionInfo = new PcsSessionInfo(ExistingSessionIdToken);
						Guid serverUid = pcsSessionInfo.ServerUid;
						SPServer val = ((SPPersistedObjectCollection<SPServer>)(object)SPFarm.Local.Servers)[serverUid];
						PsiServiceInstance psiServiceInstance = (((SPPersistedObject)(object)val == (SPPersistedObject)null) ? null : ((SPPersistedObjectCollection<SPServiceInstance>)(object)val.ServiceInstances).GetValue<PsiServiceInstance>());
						if ((SPPersistedObject)(object)psiServiceInstance == (SPPersistedObject)null || (int)((SPPersistedObject)psiServiceInstance).Status != 0)
						{
							ULS.SendTraceTag(6571782u, ULSCat.msoulscat_PS_ProjectCalcService, ULSTraceLevel.Medium, "The previous attempt to open a project failed. The PSI instance is null or not online.");
							TryForceCloseProjectActiveSession(ref lastErrorMessage, ref lastErrorId);
							flag = true;
						}
						else
						{
							PropertyGroup.SessionIdToken = TryOpenProject(ref projectReconnected, ref isDocumentDirty, ref editingTimeout, ref lastErrorMessage, ref lastErrorId, ref errorAttributes, serverUid);
							if (lastErrorId == PSErrorID.ProjectCannotComunicateWithPCS)
							{
								lastErrorMessage = string.Empty;
								lastErrorId = PSErrorID.NoError;
								TryForceCloseProjectActiveSession(ref lastErrorMessage, ref lastErrorId);
								flag = true;
							}
						}
					}
					else
					{
						flag = true;
					}
					if (flag)
					{
						PropertyGroup.SessionIdToken = TryOpenProject(ref projectReconnected, ref isDocumentDirty, ref editingTimeout, ref lastErrorMessage, ref lastErrorId, ref errorAttributes, null);
					}
					if (lastErrorId != PSErrorID.NoError)
					{
						if (lastErrorId == PSErrorID.ProjectDetailPagesWorkerOpenedInAnotherServer)
						{
							lastErrorMessage = PSResourceManager.PSI.GetString("PROJ_DRILLDOWN_LOAD_FAILED_UNKNOWN_ERROR");
						}
						ULS.SendTraceTag(6571784u, ULSCat.msoulscat_PS_ProjectCalcService, ULSTraceLevel.Unexpected, "We encountered an error while trying to open the project. ErrorCode: {0}", lastErrorId);
						Grid.InitializationParams["PcsErrorMessage"] = lastErrorMessage;
						Grid.InitializationParams["PcsErrorID"] = lastErrorId;
						isDocumentDirty = false;
						projectReconnected = false;
					}
					Grid.InitializationParams["ProjectReconnectedToWorker"] = projectReconnected && isDocumentDirty;
					Grid.InitializationParams["IsDocumentDirty"] = isDocumentDirty;
					Grid.InitializationParams["EditingTimeout"] = editingTimeout;
				}
				else
				{
					Grid.InitializationParams["ProjectReconnectedToWorker"] = false;
					Grid.InitializationParams["IsDocumentDirty"] = false;
				}
			}
			else
			{
				Grid.InitializationParams["ProjectReconnectedToWorker"] = false;
				Grid.InitializationParams["IsDocumentDirty"] = false;
			}
			base.PWA_OnPreRender(e);
		}
		else
		{
			SPPageContentManager.RegisterClientScriptBlock(((Control)(object)this).Page, ((object)this).GetType(), string.Format(CultureInfo.InvariantCulture, "SchedulePDP_{0}", new object[1] { ((Control)(object)this).ClientID }), string.Format(CultureInfo.InvariantCulture, "\r\n               var WPDP_{0} = {{\r\n                  Save: function() {{ }},\r\n                  Validate: function() {{ return true}},\r\n                  EnablePart: function() {{ }}\r\n               }};\r\n            ", new object[1] { ((Control)(object)this).ClientID }));
		}
	}

	public void PostRender(HtmlTextWriter writer)
	{
		try
		{
			string gridJson = GetGridJson();
			Grid.PostRenderInitialData(writer, gridJson);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(8433860u, ULSCat.msoulscat_PS_ProjectCalcService, ULSTraceLevel.Unexpected, "We encountered an error while trying to get project drilldown json for the project. Exception: {0}", ex);
			string empty = string.Empty;
			PSErrorID errorId = PSErrorID.NoError;
			string errorAttributes = string.Empty;
			if (ex is SoapException)
			{
				empty = GetErrorMessageFromSoapException((SoapException)ex, out var _, out errorId, out errorAttributes);
			}
			else
			{
				errorId = PSErrorID.ProjectCannotComunicateWithPCS;
				empty = PSResourceManager.PSI.GetString("PROJ_DRILLDOWN_LOAD_FAILED_UNKNOWN_ERROR");
			}
			string script = string.Format(CultureInfo.InvariantCulture, "PJAlert(unescape('{0}'), null, false, function () {{ PDPInfrastructure.CloseEditingSession(); }});", new object[1] { PJUtility.PJEscape(empty) });
			Grid.PostRenderJavaScript(writer, script);
		}
	}

	internal void PostRenderWorkerSession(HtmlTextWriter writer)
	{
		if (!Editable || !string.IsNullOrEmpty(ExistingSessionIdToken) || !Flighting.IsFlightEnabled(PjContext, ExpFeatureId.ProjectServer_PostRenderWorkerLoad))
		{
			return;
		}
		bool projectReconnected = false;
		bool isDocumentDirty = false;
		int editingTimeout = 0;
		string lastErrorMessage = string.Empty;
		PSErrorID lastErrorId = PSErrorID.NoError;
		string errorAttributes = string.Empty;
		string text = TryOpenProject(ref projectReconnected, ref isDocumentDirty, ref editingTimeout, ref lastErrorMessage, ref lastErrorId, ref errorAttributes, null);
		if (lastErrorId != PSErrorID.NoError)
		{
			if (lastErrorId == PSErrorID.ProjectDetailPagesWorkerOpenedInAnotherServer)
			{
				lastErrorMessage = PSResourceManager.PSI.GetString("PROJ_DRILLDOWN_LOAD_FAILED_UNKNOWN_ERROR");
			}
			ULS.SendTraceTag(8433861u, ULSCat.msoulscat_PS_ProjectCalcService, ULSTraceLevel.Unexpected, "We encountered an error while trying to open the project. ErrorCode: {0}", lastErrorId);
			string script = string.Format(CultureInfo.InvariantCulture, "PJAlert(unescape('{0}'), null, false, function () {{ PDPInfrastructure.CloseEditingSession(); }});", new object[1] { PJUtility.PJEscape(lastErrorMessage) });
			Grid.PostRenderJavaScript(writer, script);
		}
		else
		{
			string script2 = string.Format(CultureInfo.InvariantCulture, "{0}.SetPcsSessionToken('{1}');WPDP_" + ((Control)(object)this).ClientID + ".EnablePart(true);{0}.SetEditingTimeout({2});", new object[3]
			{
				((JSGrid)Grid).JSControllerInstanceName,
				text,
				editingTimeout
			});
			Grid.PostRenderJavaScript(writer, script2);
			((Control)(object)this).Page.Response.Flush();
			ProjectDrilldownPropertyGroup projectDrilldownPropertyGroup = Grid.PropertyGroup as ProjectDrilldownPropertyGroup;
			string text2 = PjContext.PSI.PWAWebService.ProjectGetBaselineDataFromPcsWorker(text, projectDrilldownPropertyGroup.ShowTimeWithDates);
			script2 = string.Format(CultureInfo.InvariantCulture, "{0}.UpdateBaselineData('{1}');", new object[2]
			{
				((JSGrid)Grid).JSControllerInstanceName,
				text2
			});
			Grid.PostRenderJavaScript(writer, script2);
		}
	}

	private string GetGridJson()
	{
		ProjectDrilldownPropertyGroup projectDrilldownPropertyGroup = Grid.PropertyGroup as ProjectDrilldownPropertyGroup;
		JsGridSerializerArguments jsGridSerializerArguments = new JsGridSerializerArguments();
		jsGridSerializerArguments.DisableRecordKeyHash = Editable;
		jsGridSerializerArguments.ShowTimeWithDates = projectDrilldownPropertyGroup.ShowTimeWithDates;
		jsGridSerializerArguments.utcOffsetTicks = projectDrilldownPropertyGroup.UtcOffsetTicks;
		JsGridSerializerArguments gridSerializerArgs = jsGridSerializerArguments;
		Guid[] subProjUids = new Guid[0];
		string empty = string.Empty;
		int dataStore = (int)DataStore;
		Dictionary<Guid, ProjectTableType> dictionary = (Grid.InitializationParams.ContainsKey("ViewTableMap") ? (Grid.InitializationParams["ViewTableMap"] as Dictionary<Guid, ProjectTableType>) : new Dictionary<Guid, ProjectTableType>());
		bool firstTaskViewLoad = !dictionary.ContainsKey(projectDrilldownPropertyGroup.ViewUid) || dictionary[projectDrilldownPropertyGroup.ViewUid] == ProjectTableType.Task;
		bool clearPersistedProperties = false;
		string sessionIdToken = string.Empty;
		if (Editable)
		{
			sessionIdToken = ((!Flighting.IsFlightEnabled(PjContext, ExpFeatureId.ProjectServer_PostRenderWorkerLoad) || !string.IsNullOrEmpty(ExistingSessionIdToken)) ? projectDrilldownPropertyGroup.SessionIdToken : PcsSessionInfo.SessionIdForInitialView);
		}
		return PjContext.PSI.PWAWebService.ProjectGetProjectDetailsForGridJson(sessionIdToken, gridSerializerArgs, projectDrilldownPropertyGroup.ProjectUid, subProjUids, dataStore, empty, firstTaskViewLoad, projectDrilldownPropertyGroup.ShowProjectSummaryTask, projectDrilldownPropertyGroup.ViewUid, null, clearPersistedProperties);
	}

	private bool TryForceCloseProjectActiveSession(ref string errorMsg, ref PSErrorID errorId)
	{
		errorMsg = string.Empty;
		errorId = PSErrorID.NoError;
		try
		{
			PjContext.PSI.PWAWebService.ProjectForceCloseProjectActiveSession(ProjectUID);
			errorMsg = string.Empty;
			errorId = PSErrorID.NoError;
			return true;
		}
		catch (SoapException se)
		{
			errorMsg = GetErrorMessageFromSoapException(se, out var _, out errorId, out var _);
		}
		catch (EndpointNotFoundException)
		{
			errorMsg = PSResourceManager.PSI.GetString("PROJ_DRILLDOWN_LOAD_FAILED_UNKNOWN_ERROR");
		}
		return false;
	}

	private string TryOpenProject(ref bool projectReconnected, ref bool isDocumentDirty, ref int editingTimeout, ref string lastErrorMessage, ref PSErrorID lastErrorId, ref string errorAttributes, Guid? pcsServerId)
	{
		string result = string.Empty;
		try
		{
			result = ((!Flighting.IsFlightEnabled(PjContext, ExpFeatureId.ProjectServer_PostRenderWorkerLoad)) ? PjContext.PSI.PWAWebService.ProjectOpenProject(ProjectUID, pcsServerId, out var openProjectState) : PjContext.PSI.PWAWebService.ProjectOpenProjectWithViewUid(ProjectUID, PropertyGroup.ViewUid, pcsServerId, out openProjectState));
			projectReconnected = openProjectState.ReConnected;
			isDocumentDirty = openProjectState.IsDocumentDirty;
			editingTimeout = openProjectState.EditingTimeout;
			lastErrorMessage = string.Empty;
			lastErrorId = PSErrorID.NoError;
		}
		catch (SoapException se)
		{
			lastErrorMessage = GetErrorMessageFromSoapException(se, out var _, out lastErrorId, out errorAttributes);
		}
		catch (EndpointNotFoundException)
		{
			lastErrorId = PSErrorID.ProjectCannotComunicateWithPCS;
			lastErrorMessage = PSResourceManager.PSI.GetString("PROJ_DRILLDOWN_LOAD_FAILED_UNKNOWN_ERROR");
		}
		return result;
	}

	private static string GetErrorMessageFromSoapException(SoapException se, out bool retryOpen, out PSErrorID errorId, out string errorAttributes)
	{
		PSClientError pSClientError = new PSClientError(se);
		PSErrorInfo[] allErrors = pSClientError.GetAllErrors();
		errorAttributes = string.Empty;
		retryOpen = false;
		string text = string.Empty;
		if (allErrors.Length > 0)
		{
			switch (allErrors[0].ErrId)
			{
			case PSErrorID.ProjectTooLarge:
				text = PSResourceManager.PSI.GetString("PROJ_DRILLDOWN_LOAD_FAILED_PROJECT_TOO_LARGE");
				string.Format(text, 1024);
				break;
			case PSErrorID.ProjectDetailPagesUnavailableWorker:
			case PSErrorID.ProjectDetailPagesWorkerBusy:
				text = PSResourceManager.PSI.GetString("PROJ_DRILLDOWN_LOAD_FAILED_NO_WORKERS_AVAILABLE");
				retryOpen = true;
				break;
			case PSErrorID.GeneralDalDatabaseIsReadOnly:
				text = PSResourceManager.PSI.GetString("PROJ_DRILLDOWN_LOAD_FAILED_SERVER_READ_ONLY");
				break;
			case PSErrorID.CICONotCheckedOut:
				text = PSResourceManager.PSI.GetString("PROJ_DRILLDOWN_LOAD_FAILED_PROJECT_CHECKED_IN");
				break;
			case PSErrorID.ProjectDetailPagesMaxUserSessionLimitReached:
				text = PSResourceManager.PSI.GetString("PROJ_DRILLDOWN_LOAD_FAILED_MAX_USER_SESSION_LIMIT_REACHED");
				break;
			case PSErrorID.ActiveCacheUnsupportedDataFormatVersion:
				text = PSResourceManager.PSI.GetString("PROJ_DRILLDOWN_LOAD_FAILED_UNSUPPORTED_VERSION");
				break;
			case PSErrorID.ProjectDetailPagesWorkerOpenedInAnotherServer:
				retryOpen = false;
				break;
			case PSErrorID.AdminViewNotAccessibleToUser:
				text = PSResourceManager.PSI.GetString("VIEWS_MANANGEMENT_VIEW_NOT_ACCESSIBLE");
				break;
			default:
				text = PSResourceManager.PSI.GetString("PROJ_DRILLDOWN_LOAD_FAILED_UNKNOWN_ERROR");
				retryOpen = true;
				break;
			}
			if (allErrors[0].ErrorAttributes.Length > 0)
			{
				errorAttributes = allErrors[0].ErrorAttributes[0];
			}
			errorId = allErrors[0].ErrId;
		}
		else
		{
			errorId = PSErrorID.GeneralUnhandledException;
			text = PSResourceManager.PSI.GetString("PROJ_DRILLDOWN_LOAD_FAILED_UNKNOWN_ERROR");
			retryOpen = true;
		}
		return text;
	}

	protected override void PWA_Render(HtmlTextWriter writer)
	{
		if (ProjectUID != Guid.Empty)
		{
			base.PWA_Render(writer);
			return;
		}
		writer.Write(string.Format(CultureInfo.InvariantCulture, "<span style='line-height:36px;'>&nbsp;&nbsp;{0}&nbsp;&nbsp;</span>", new object[1] { PJUtility.GetLocalizedString("WEBPARTS_STRATEGICIMPACTPART_CANNOT_BE_DISPLAYED_ALERT") }));
	}

	public override ToolPart[] GetToolParts()
	{
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Expected O, but got Unknown
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Expected O, but got Unknown
		return (ToolPart[])(object)new ToolPart[3]
		{
			new DropdownToolPart(GetProjectList, GetStoredProjectUid, OnStoredProjectUidDropdownValueChanged, PJUtility.GetLocalizedString("ADMIN_SHARED_PROJECT_TYPE_PROJECT")),
			(ToolPart)new CustomPropertyToolPart(),
			(ToolPart)new WebPartToolPart()
		};
	}

	private string GetStoredProjectUid()
	{
		return StoredProjectUid.ToString();
	}

	private void OnStoredProjectUidDropdownValueChanged(string value)
	{
		if (PSUtility.TryParseGuid(value, out var guid))
		{
			StoredProjectUid = guid;
		}
	}

	private ListItem[] GetProjectList()
	{
		if (PjContext != null)
		{
			Microsoft.Office.Project.Server.Library.Project.ProjectType[] projectTypes = new Microsoft.Office.Project.Server.Library.Project.ProjectType[4]
			{
				Microsoft.Office.Project.Server.Library.Project.ProjectType.LightWeightProject,
				Microsoft.Office.Project.Server.Library.Project.ProjectType.MasterProject,
				Microsoft.Office.Project.Server.Library.Project.ProjectType.MinRequestValue,
				Microsoft.Office.Project.Server.Library.Project.ProjectType.InsertedProject
			};
			ProjectDataSet projectDataSet = PjContext.PSI.PWAWebService.ProjectReadProjectSummaries(projectTypes, DataStoreEnum.PublishedStore);
			return (from r in projectDataSet.Project.AsEnumerable()
				select new ListItem(r.Field<string>("PROJ_NAME"), r.Field<Guid>("PROJ_UID").ToString())).ToArray();
		}
		return new ListItem[0];
	}
}
