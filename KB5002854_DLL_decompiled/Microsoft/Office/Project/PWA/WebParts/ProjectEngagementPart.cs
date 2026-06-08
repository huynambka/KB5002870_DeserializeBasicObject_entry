using System;
using System.Globalization;
using System.Security.Permissions;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls.WebParts;
using Microsoft.Office.Project.Constants;
using Microsoft.Office.Project.Conversion;
using Microsoft.Office.Project.PWA.CommonControls;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;
using Microsoft.Office.Project.Server.Utility;
using Microsoft.Office.Project.Server.Utility.JsGrid;
using Microsoft.SharePoint.JsonUtilities;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.WebControls;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.Office.Project.PWA.WebParts;

[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
public class ProjectEngagementPart : PWAPart, IDeferredRender
{
	private class ProjectEngagementProperties : JSGridViewPropertyGroup
	{
		[PWAProperty(PersistenceType.Always)]
		public ResourcePlan.WorkUnits GridTimeScaleUnits { get; set; }

		[PWAProperty(PersistenceType.Never)]
		public bool HasManageResourcePlanPermission { get; set; }

		[PWAProperty(PersistenceType.Never)]
		public bool CanSubmit { get; set; }

		[PWAProperty(PersistenceType.Never)]
		public Guid ProjectUid { get; set; }

		[PWAProperty(PersistenceType.Never)]
		public string ProjectName { get; set; }

		[PWAProperty(PersistenceType.Always)]
		public string DateRangeFrom { get; set; }

		[PWAProperty(PersistenceType.Always)]
		public string DateRangeTo { get; set; }

		[PWAProperty(PersistenceType.Always)]
		public RscConst.RateScale DateRangeUnits { get; set; }

		[PWAProperty(PersistenceType.Never)]
		public string ProjCurrency { get; set; }

		[PWAProperty(PersistenceType.Never)]
		public string DateFormat => DateTimeFormatInfo.CurrentInfo.ShortDatePattern;

		[PWAProperty(PersistenceType.Never)]
		public int MinutesPerDay { get; set; }

		[PWAProperty(PersistenceType.Never)]
		public int MinutesPerWeek { get; set; }

		[PWAProperty(PersistenceType.Never)]
		public int DaysPerMonth { get; set; }

		[PWAProperty(PersistenceType.Never)]
		public string CorrelationUid { get; set; }

		[PWAProperty(PersistenceType.IfChanged)]
		public int JSGridWidth { get; set; }

		public ProjectEngagementProperties(PJContext pjContext)
		{
			DateTime todaysLocalDate = PJUtility.GetTodaysLocalDate();
			DateTime localDate = todaysLocalDate.AddDays(7.0);
			TimeSpan currentTimeZoneOffset = PJUtility.CurrentTimeZoneOffset;
			DateRangeTo = JsonUtility.SerializeDateTime(PJUtility.ConvertLocalToUtc(localDate, currentTimeZoneOffset));
			DateRangeFrom = JsonUtility.SerializeDateTime(PJUtility.ConvertLocalToUtc(todaysLocalDate, currentTimeZoneOffset));
			DateRangeUnits = RscConst.RateScale.s_rid_tdays;
			GridTimeScaleUnits = ResourcePlan.WorkUnits.Days;
			JSGridWidth = -1;
		}
	}

	protected PJViewJSGrid ProjectEngagement_MainGrid;

	private Guid _ProjectUid;

	private bool projQueried;

	private bool _ProjectDeleted;

	private bool _permGranted;

	private HtmlControl OwnerDiv { get; set; }

	public Guid ProjectUid
	{
		get
		{
			if (!projQueried)
			{
				string text = ((Control)(object)this).Page.Request["_projectUID"];
				if (!string.IsNullOrEmpty(text))
				{
					PSUtility.TryParseGuid(text, out _ProjectUid);
				}
				projQueried = true;
			}
			return _ProjectUid;
		}
	}

	private ProjectEngagementProperties pageProperties { get; set; }

	protected override Guid? HomePageUID => PageGuid.Resource_Plan;

	internal override ClientApi? JsApiType => ClientApi.ProjectEngagement;

	protected override string SPRibbonScript => ProjectEngagement_MainGrid.SPRibbonScript;

	protected override RibbonTab SPRibbonInitialTab => RibbonTab.Ribbon_ContextualTabs_ProjectEngagements_Home;

	protected override RibbonTab[] SPRibbonVisibleTabs => new RibbonTab[2]
	{
		RibbonTab.Ribbon_ContextualTabs_ProjectEngagements_Home,
		RibbonTab.Ribbon_ContextualTabs_ProjectEngagements_Options
	};

	protected override RibbonContextualGroup[] SPRibbonContextualGroups => new RibbonContextualGroup[1]
	{
		new RibbonContextualGroup(RibbonContextualGroupId.Ribbon_ContextualTabs_ProjectEngagements, RibbonContextualGroupCommand.cxtProjectEngagementsPart)
		{
			NormalizeGroup = WebpartIsOnItsHome()
		}
	};

	protected override bool MinimizeRibbon => true;

	protected override bool PrefetchScript => false;

	public DeferredRenderPriority Priority => (DeferredRenderPriority)1000;

	public ProjectEngagementPart()
	{
		ProjectEngagement_MainGrid = new PJViewJSGrid();
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	private void GetPagePermissions()
	{
		_permGranted = PjContext.Security.AccessCheckGlobal(PSSecurityGlobalPermission.ViewResourcePlan) && PjContext.Security.AccessCheckProject(PSSecurityCategoryPermission.ViewProjectDetailsInProjectCenter, ProjectUid);
		_ProjectDeleted = !PjContext.PSI.PWAWebService.ProjectCheckProjectExistsInWorkingStore(ProjectUid);
	}

	protected override void PWA_OnInit(EventArgs e)
	{
		base.PWA_OnInit(e);
		if (ProjectUid.Equals(Guid.Empty))
		{
			return;
		}
		Page page = ((Control)(object)this).Page;
		((DeltaPage)((page is WebPartPage) ? page : null)).RegisterDeferredRenderControl((IDeferredRender)(object)this);
		pageProperties = new ProjectEngagementProperties(PjContext);
		pageProperties.HasManageResourcePlanPermission = PjContext.Security.GetProjectPermissions(ProjectUid)[PSSecurityCategoryPermission.ManageResourcePlan];
		pageProperties.CanSubmit = pageProperties.HasManageResourcePlanPermission && PjContext.PSI.PWAWebService.ProjectGetProjectIsPublished(ProjectUid) == 1;
		pageProperties.ProjectUid = ProjectUid;
		pageProperties.CorrelationUid = PjContext.ContextInfo.UlsCorrelationUid.ToInvariantString();
		ProjectDataSet projectDataSet = PjContext.PSI.PWAWebService.ProjectReadProjectEntities(ProjectUid, 1, DataStoreEnum.WorkingStore);
		if (projectDataSet.Project.Count > 0)
		{
			ProjectDataSet.ProjectRow projectRow = projectDataSet.Project[0];
			if (!projectRow.IsPROJ_OPT_MINUTES_PER_DAYNull() && TextConverter.IsMinutesPerDayValid(projectRow.PROJ_OPT_MINUTES_PER_DAY))
			{
				pageProperties.MinutesPerDay = projectRow.PROJ_OPT_MINUTES_PER_DAY;
			}
			if (!projectRow.IsPROJ_OPT_MINUTES_PER_WEEKNull() && TextConverter.IsMinutesPerWeekValid(projectRow.PROJ_OPT_MINUTES_PER_WEEK))
			{
				pageProperties.MinutesPerWeek = projectRow.PROJ_OPT_MINUTES_PER_WEEK;
			}
			if (!projectRow.IsPROJ_OPT_DAYS_PER_MONTHNull() && TextConverter.IsDaysPerMonthValid(projectRow.PROJ_OPT_DAYS_PER_MONTH))
			{
				pageProperties.DaysPerMonth = projectRow.PROJ_OPT_DAYS_PER_MONTH;
			}
			if (!projectRow.IsPROJ_NAMENull())
			{
				((Part)(object)this).Title = PJUtility.FormatString(PJUtility.GetLocalizedString("WEBPARTS_RESOURCEPLANPART_PAGE_TITLE"), projectRow.PROJ_NAME);
				pageProperties.ProjectName = projectRow.PROJ_NAME;
			}
			if (!projectRow.IsPROJ_OPT_CURRENCY_CODENull())
			{
				pageProperties.ProjCurrency = projectRow.PROJ_OPT_CURRENCY_CODE;
			}
		}
		GetPagePermissions();
		InitJSGrid();
	}

	protected override void PWA_OnLoad(EventArgs e)
	{
		((Part)(object)this).Description = PJUtility.GetLocalizedString("PAGE_DESCRIPTION_RESPLANS");
		OwnerDiv = new HtmlGenericControl("div");
		OwnerDiv.Controls.Add((Control)(object)ProjectEngagement_MainGrid);
		((Control)(object)this).Controls.Add(OwnerDiv);
		ScriptLink.RegisterScriptAfterUI(((Control)(object)this).Page, PJUtility.PWAResxFile(new string[2] { "ResourcePlans", "EngagementDialog" }), false);
		LogUserEngagement("ProjectEngagement");
		base.PWA_OnLoad(e);
	}

	protected void InitJSGrid()
	{
		((JSGrid)ProjectEngagement_MainGrid).JSControllerClassName = "PJ.ProjectEngagementSatelliteImpl";
		((JSGrid)ProjectEngagement_MainGrid).IncludeGanttJavaScript = false;
		ProjectEngagement_MainGrid.RibbonComponentFullyQualifiedClassName = "ProjectServer.Ribbon.ProjectEngagementsJSGridComponent";
		ProjectEngagement_MainGrid.RibbonComponentInstanceName = "ProjectEngagementsJSGridComponent";
		ProjectEngagement_MainGrid.RibbonContextualGroup = SPRibbonContextualGroups[0];
		ProjectEngagement_MainGrid.ViewType = ViewConstants.ViewType.PROJECTENGAGEMENT;
		ProjectEngagement_MainGrid.DefaultViewId = ViewConstants.ViewReportProjectEngagementSummary2;
		ProjectEngagement_MainGrid.PropertyGroup = pageProperties;
		ProjectEngagement_MainGrid.WebpartComponentId = ((SPRibbon.GetCurrent(((Control)(object)this).Page) != null) ? SPRibbon.GetWebPartPageComponentId((WebPart)(object)this) : null);
		ProjectEngagement_MainGrid.SatelliteImplementation = PJUtility.PWALibraryPath("ps.projectmanagers.js");
		((Control)(object)ProjectEngagement_MainGrid).ID = "ProjectEngagementsGrid";
		ProjectEngagement_MainGrid.ControlId = "ProjectEngagementsGrid_" + ProjectUid.ToString(string.Empty, CultureInfo.InvariantCulture);
		ProjectEngagement_MainGrid.ShouldRegisterSPRibbonScript = true;
		ProjectEngagement_MainGrid.PsiUrl = PsiUrl;
		ProjectEngagement_MainGrid.ServerInReadOnlyMode = PjContext != null && PjContext.IsReadOnly;
	}

	protected override void PWA_Render(HtmlTextWriter writer)
	{
		if (ProjectUid.Equals(Guid.Empty) || _ProjectDeleted || !_permGranted)
		{
			writer.Write(string.Format(CultureInfo.InvariantCulture, "<span style='line-height:36px;'>&nbsp;&nbsp;{0}&nbsp;&nbsp;</span>", new object[1] { PJUtility.GetLocalizedString("RM_RESPLANS_MISSING_PROJECT_TXT") }));
		}
		else
		{
			ProjectEngagement_MainGrid.PropertyGroup.TemplateContainerClientId = ((TemplateContainer != null) ? TemplateContainer.ClientID : null);
			ProjectEngagement_MainGrid.InitializationParams["GridOwnerId"] = OwnerDiv.ClientID;
			base.PWA_Render(writer);
		}
	}

	public void PostRender(HtmlTextWriter writer)
	{
		ProjectEngagementProperties projectEngagementProperties = ProjectEngagement_MainGrid.PropertyGroup as ProjectEngagementProperties;
		JsGridSerializerArguments jsGridSerializerArguments = new JsGridSerializerArguments();
		jsGridSerializerArguments.PagingInfo = new string[1] { "FirstVisible:40" };
		JsGridSerializerArguments gridSerializerArgs = jsGridSerializerArguments;
		string gridJson = PjContext.PSI.PWAWebService.EngagementGetProjectEngagementsForGridJson(gridSerializerArgs, projectEngagementProperties.ViewUid, projectEngagementProperties.ProjectUid, 3, 3, clearPersistedProperties: false);
		ProjectEngagement_MainGrid.PostRenderInitialData(writer, gridJson);
	}
}
