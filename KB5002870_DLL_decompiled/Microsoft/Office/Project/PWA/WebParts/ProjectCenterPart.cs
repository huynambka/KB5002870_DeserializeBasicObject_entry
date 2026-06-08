using System;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.Services.Protocols;
using System.Web.UI;
using System.Web.UI.WebControls.WebParts;
using System.Xml;
using Microsoft.Office.Project.PWA.CommonControls;
using Microsoft.Office.Project.Server;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Utility.JsGrid;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.WebControls;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.Office.Project.PWA.WebParts;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class ProjectCenterPart : PWAPart, ITimelineDataProvider, IDeferredRender
{
	private const string _undefined = "undefined";

	private PJViewJSGrid Grid { get; set; }

	internal override ClientApi? JsApiType => ClientApi.ProjectCenter;

	protected override Guid? HomePageUID => PageGuid.Projects;

	protected override RibbonTab SPRibbonInitialTab => RibbonTab.Ribbon_ContextualTabs_ProjectCenter_Home;

	protected override RibbonTab[] SPRibbonVisibleTabs => new RibbonTab[1] { RibbonTab.Ribbon_ContextualTabs_ProjectCenter_Home };

	protected override RibbonContextualGroup[] SPRibbonContextualGroups => new RibbonContextualGroup[1]
	{
		new RibbonContextualGroup(RibbonContextualGroupId.Ribbon_ContextualTabs_ProjectCenter, RibbonContextualGroupCommand.cxtProjectCenter)
		{
			NormalizeGroup = WebpartIsOnItsHome()
		}
	};

	protected override string SPRibbonScript => Grid.SPRibbonScript;

	protected override bool MinimizeRibbon => true;

	protected override bool PrefetchScript => false;

	protected override RibbonItem[] SPRibbonTrimmedItems
	{
		get
		{
			List<RibbonItem> list = new List<RibbonItem>();
			list.Add(RibbonItem.Ribbon_ContextualTabs_ProjectCenter_Home_GoTo_OpenResourcePlanInProjectPro);
			if (PjContext.PSI.PWAWebService.IsResourceEngagementsFeatureEnabled())
			{
				list.Add(RibbonItem.Ribbon_ContextualTabs_ProjectCenter_Home_GoTo_GoToResourcePlan);
			}
			if (list.Count == 0)
			{
				return null;
			}
			return list.ToArray();
		}
	}

	public bool OpenedInPublished { get; set; }

	public string TimelineType => SPTimelineWebPart.TimelineTypeConnected;

	public string DependantJSFileName => "ProjectCenterReady";

	public string DependantJSType => "undefined";

	public string JSDataSourceId => "tlds_" + ((Control)(object)Grid).ClientID;

	public string TimelineDataProviderStartupScript
	{
		get
		{
			string text = "**!**";
			int length = text.Length;
			string text2 = null;
			try
			{
				if (PjContext != null)
				{
					text2 = PjContext.PSI.PWAWebService.ProjectReadServerTimelineDataForJSON(Guid.Empty, DataStoreEnum.WorkingStore);
				}
				else
				{
					ULS.SendTraceTag(2475484u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, ULSTraceLevel.Monitorable, "PjContext was null retrieving Project Center Timeline.");
				}
			}
			catch (SoapException ex)
			{
				ULS.SendExceptionTag(2421403u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, ex, "Caught a SOAP exception retrieving Project Center Timeline");
			}
			catch (XmlException ex2)
			{
				ULS.SendExceptionTag(2421404u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, ex2, "Caught an XML exception parsing Project Center Timeline");
			}
			if (text2 != null)
			{
				int num = text2.IndexOf(text);
				if (num >= 0)
				{
					text2 = text2.Substring(num + length);
				}
			}
			string format = (KillSwitch.XSSSingleQuoteDoubleQuoteKillSwitch_IsActivated ? "{0} = PS.Timeline.ProjectCenterDataSource.GetProjectCenterDataSourceInstanceByUrl('{1}');" : "{0} = PS.Timeline.ProjectCenterDataSource.GetProjectCenterDataSourceInstanceByUrl(unescape(\"{1}\"));");
			string text3 = (KillSwitch.XSSSingleQuoteDoubleQuoteKillSwitch_IsActivated ? PsiUrl : PJUtility.PJEscape(PsiUrl));
			string text4 = string.Format(CultureInfo.InvariantCulture, format, new object[2] { JSDataSourceId, text3 });
			string text5 = ((text2 == null) ? string.Format(CultureInfo.InvariantCulture, "{0}.UpdateViewData(null);", new object[1] { JSDataSourceId }) : string.Format(CultureInfo.InvariantCulture, "var localJsonData = {0};\r\n                    {1}.UpdateViewData(localJsonData);", new object[2] { text2, JSDataSourceId }));
			return text4 + text5;
		}
	}

	public int TimelineMinHeight => 0;

	public DeferredRenderPriority Priority => (DeferredRenderPriority)1000;

	public ProjectCenterPart()
	{
		Grid = new PJViewJSGrid();
	}

	protected override void PWA_OnInit(EventArgs e)
	{
		base.PWA_OnInit(e);
		Page page = ((Control)(object)this).Page;
		((DeltaPage)((page is WebPartPage) ? page : null)).RegisterDeferredRenderControl((IDeferredRender)(object)this);
		((JSGrid)Grid).JSControllerClassName = "PJ.ProjectCenterSatelliteImpl";
		((JSGrid)Grid).IncludeGanttJavaScript = true;
		Grid.RibbonComponentFullyQualifiedClassName = "ProjectServer.Ribbon.ProjectCenterComponent";
		Grid.RibbonContextualGroup = SPRibbonContextualGroups[0];
		Grid.RibbonComponentInstanceName = "projectCenterComponent";
		Grid.WebpartComponentId = ((SPRibbon.GetCurrent(((Control)(object)this).Page) != null) ? SPRibbon.GetWebPartPageComponentId((WebPart)(object)this) : null);
		PJViewJSGrid grid = Grid;
		string iD = (Grid.ControlId = "ProjectCenterJSGridControl");
		((Control)(object)grid).ID = iD;
		Grid.ServerInReadOnlyMode = PjContext != null && PjContext.IsReadOnly;
		Grid.SatelliteImplementation = PJUtility.PWALibraryPath("ps.projectmanagers.js");
		Grid.ViewType = ViewConstants.ViewType.PORTFOLIO;
		Grid.DefaultViewId = new Guid("63D3499E-DF27-401C-AF58-EBB9607BEAE8");
		ProjectCenterPropertyGroup projectCenterPropertyGroup = new ProjectCenterPropertyGroup();
		Grid.PropertyGroup = projectCenterPropertyGroup;
		PermissionBitmask globalPermissions = PjContext.Security.GetGlobalPermissions();
		projectCenterPropertyGroup.InSharePointPermissionMode = PjContext.Security.PermissionMode == Security.PermissionMode.SharePoint;
		projectCenterPropertyGroup.HasViewResourcePlanPermission = globalPermissions[PSSecurityGlobalPermission.ViewResourcePlan];
		projectCenterPropertyGroup.HasViewTeamBuilderPermission = globalPermissions[PSSecurityGlobalPermission.ViewTeamBuilder];
		projectCenterPropertyGroup.HasNewProjectPermission = globalPermissions[PSSecurityGlobalPermission.NewProject];
		projectCenterPropertyGroup.HasChangeWorkflowPermission = globalPermissions[PSSecurityGlobalPermission.ChangeWorkflow];
		projectCenterPropertyGroup.HasManageViewsPermission = globalPermissions[PSSecurityGlobalPermission.ManageViews];
		projectCenterPropertyGroup.HasManageCheckinsPermission = globalPermissions[PSSecurityGlobalPermission.ManageCheckIns];
		projectCenterPropertyGroup.SupportsLegacyResourcePlans = !PjContext.PSI.PWAWebService.IsResourceEngagementsFeatureEnabled();
		projectCenterPropertyGroup.HasInvalidPDPURL = false;
		projectCenterPropertyGroup.PDP_DefaultEPT_Has_WF = false;
		projectCenterPropertyGroup.CurrentUserUid = PjContext.UserGuid;
		projectCenterPropertyGroup.CorrelationUid = PjContext.ContextInfo.UlsCorrelationUid.ToInvariantString();
		projectCenterPropertyGroup.SqlSecurityInstrumentationFlightEnabled = Flighting.IsFlightEnabled(PjContext, ExpFeatureId.ProjectServer_ProjectSecuritySprocInstrumentationExperiment);
		Grid.PsiUrl = PsiUrl;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void PWA_OnLoad(EventArgs e)
	{
		((Control)(object)this).Controls.Add((Control)(object)Grid);
		LogUserEngagement("ProjectCenter");
		base.PWA_OnLoad(e);
	}

	protected override void PWA_OnPreRender(EventArgs e)
	{
		ScriptLink.RegisterScriptAfterUI(((Control)(object)this).Page, PJUtility.PWAResxFile(new string[1] { "ProjectCenterWebpart" }), false);
		if (PjContext.ContextInfo.DelegateGuid.Equals(Guid.Empty))
		{
			InitAxTaskLauncherScript();
		}
		Grid.PropertyGroup.TemplateContainerClientId = ((TemplateContainer != null) ? TemplateContainer.ClientID : null);
		base.CommandHandlers["OpenInOtherMode"].Text = string.Format(CultureInfo.InvariantCulture, "Open {0}", new object[1] { OpenedInPublished ? "Draft" : "Published" });
		ScriptLink.RegisterOnDemand(((Control)(object)this).Page, PJUtility.PWALibraryPath("PS.Timeline.js"), false);
		ScriptLink.RegisterOnDemand(((Control)(object)this).Page, "callout.js", false);
		CssRegistration.Register("Themable/corev15.css");
		base.PWA_OnPreRender(e);
	}

	public string GetCallbackResult()
	{
		return string.Empty;
	}

	[LocalizableConnectionProvider("WEBPART_PROJECTCENTER_CONNECTION", "ITimelineDataProvider", AllowsMultipleConnections = false)]
	public ITimelineDataProvider GrabTimelineData()
	{
		if (Grid.PropertyGroup is ProjectCenterPropertyGroup projectCenterPropertyGroup)
		{
			projectCenterPropertyGroup.HasTimelineConnected = true;
		}
		return (ITimelineDataProvider)(object)this;
	}

	public void PostRender(HtmlTextWriter writer)
	{
		ProjectCenterPropertyGroup projectCenterPropertyGroup = Grid.PropertyGroup as ProjectCenterPropertyGroup;
		JsGridSerializerArguments jsGridSerializerArguments = new JsGridSerializerArguments();
		jsGridSerializerArguments.ShowTimeWithDates = projectCenterPropertyGroup.ShowTimeWithDates;
		jsGridSerializerArguments.ShowRollups = projectCenterPropertyGroup.ShowRollups;
		jsGridSerializerArguments.ShowGanttChart = projectCenterPropertyGroup.ShowGanttChart;
		jsGridSerializerArguments.PagingInfo = new string[1] { "FirstVisible:40" };
		jsGridSerializerArguments.utcOffsetTicks = projectCenterPropertyGroup.UtcOffsetTicks;
		JsGridSerializerArguments gridSerializerArgs = jsGridSerializerArguments;
		try
		{
			string gridJson = PjContext.PSI.PWAWebService.ProjectGetProjectCenterProjectsForGridJson(gridSerializerArgs, projectCenterPropertyGroup.ViewUid, 1, projectCenterPropertyGroup.ShowInsertedProjects, clearPersistedProperties: false);
			Grid.PostRenderInitialData(writer, gridJson);
		}
		catch (SoapException se)
		{
			string localizedErrorMessageFromSoapException = GetLocalizedErrorMessageFromSoapException(se);
			if (!string.IsNullOrEmpty(localizedErrorMessageFromSoapException))
			{
				string script = string.Format(CultureInfo.InvariantCulture, "PJAlert(unescape('{0}'), null, false, function () {{ }});", new object[1] { PJUtility.PJEscape(localizedErrorMessageFromSoapException) });
				ULS.SendTraceTag(20022357u, ULSCat.msoulscat_PS_ProjectResource, ULSTraceLevel.Medium, "Failed to load Project Center page with exception: {0}", localizedErrorMessageFromSoapException);
				Grid.PostRenderJavaScript(writer, script);
			}
		}
	}
}
