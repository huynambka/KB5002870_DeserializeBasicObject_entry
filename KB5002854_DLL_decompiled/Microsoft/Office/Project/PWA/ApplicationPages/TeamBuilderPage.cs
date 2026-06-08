using System;
using System.Diagnostics;
using System.Security.Permissions;
using System.Web.UI;
using Microsoft.Office.Project.PWA.CommonControls;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Utility;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.Project.PWA.ApplicationPages;

[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
public abstract class TeamBuilderPage : PJWebPage
{
	protected class TeamBuilderPropertyGroup : JSGridViewPropertyGroup
	{
		[PWAProperty(PersistenceType.IfChanged)]
		public int JSGridWidth { get; set; }

		[PWAProperty(PersistenceType.IfChanged)]
		public string ProjectTeamJsGridFields { get; set; }

		[PWAProperty(PersistenceType.Never)]
		public string ProjectTeamJson { get; set; }

		[PWAProperty(PersistenceType.Never)]
		public Guid ProjectUid { get; set; }

		[PWAProperty(PersistenceType.Never)]
		public Guid SessionUid { get; set; }

		[PWAProperty(PersistenceType.Never)]
		public int ReturnLocation { get; set; }

		[PWAProperty(PersistenceType.Never)]
		public int ResourcePlanStatus { get; set; }

		[PWAProperty(PersistenceType.Never)]
		public bool ErrorOnPage { get; set; }

		[PWAProperty(PersistenceType.Never)]
		public bool AlreadyCheckedOut { get; set; }

		[PWAProperty(PersistenceType.Never)]
		public bool HasViewResourceAvailabilityPermission { get; set; }

		[PWAProperty(PersistenceType.Never)]
		public bool HasViewResourcePlanPermission { get; set; }

		[PWAProperty(PersistenceType.Never)]
		public bool IsMasterProject { get; set; }

		[PWAProperty(PersistenceType.Never)]
		public bool SupportsLegacyResourcePlans { get; set; }

		public TeamBuilderPropertyGroup()
		{
			JSGridWidth = 1024;
			ProjectTeamJsGridFields = "";
		}
	}

	protected abstract string PageTitleFormatString { get; }

	protected abstract PJViewJSGrid Grid { get; }

	protected abstract string ControlId { get; }

	protected abstract Guid DefaultViewUid { get; }

	protected abstract RibbonTab RibbonHomeTabId { get; }

	protected abstract string QueryInfoClassName { get; }

	protected abstract string SatelliteClassName { get; }

	protected virtual RibbonItem[] RibbonTrimmedItems => null;

	protected abstract string TeamBuilderPageDescription { get; }

	protected bool ErrorOnPage { get; set; }

	protected Guid ProjectUid { get; private set; }

	protected Guid SessionUid { get; private set; }

	public bool OpenedInPublished { get; set; }

	public TeamBuilderPage()
	{
		ProjectUid = Guid.Empty;
		SessionUid = Guid.Empty;
		ErrorOnPage = false;
	}

	protected void BuildInitialProjectTeamForGridJson()
	{
		string projectTeamJson = "";
		if (ProjectUid != Guid.Empty)
		{
			base.PjContext.TryPSITag(1836378u, new StackFrame(0, fNeedFileInfo: true), delegate(PSI psi)
			{
				projectTeamJson = psi.PWAWebService.ResourceGetTeamBuilderTeamForGridJson(QueryInfoClassName, ProjectUid, 0);
			}, delegate(PSI psi, PSClientError err)
			{
				ErrorOnPage = true;
				AddPageError(err);
			}, () => false);
		}
		((TeamBuilderPropertyGroup)Grid.PropertyGroup).ProjectTeamJson = projectTeamJson;
	}

	public override bool CheckPagePermission()
	{
		InitProjUid();
		if (base.PjContext.Security.AccessCheckProject(PSSecurityCategoryPermission.BuildTeamOnProject, ProjectUid))
		{
			return base.CheckPagePermission();
		}
		return false;
	}

	protected void InitProjUid()
	{
		string text = ((Control)(object)this).Page.Request["_projectUID"];
		if (text == null)
		{
			text = ((Control)(object)this).Page.Request["projUID"];
		}
		ProjectUid = new Guid(text);
	}

	protected override void OnInit(EventArgs e)
	{
		string text = ((Control)(object)this).Page.Request["_sessionUID"];
		SessionUid = ((text != null) ? new Guid(text) : PSUtility.NewSequentialUid());
		string text2 = base.PjContext.PSI.PWAWebService.ProjectGetProjectNameFromProjectUid(ProjectUid, DataStoreEnum.WorkingStore);
		PageDescription = TeamBuilderPageDescription;
		if (!string.IsNullOrEmpty(text2))
		{
			PageTitle = PJUtility.FormatString(PJUtility.GetLocalizedString(PageTitleFormatString), text2);
			LockPageProperties();
		}
		Grid.PropertyGroup = new TeamBuilderPropertyGroup();
		BuildInitialProjectTeamForGridJson();
		((TeamBuilderPropertyGroup)Grid.PropertyGroup).AlreadyCheckedOut = text != null;
		((TeamBuilderPropertyGroup)Grid.PropertyGroup).ErrorOnPage = ErrorOnPage;
		((TeamBuilderPropertyGroup)Grid.PropertyGroup).ProjectUid = ProjectUid;
		((TeamBuilderPropertyGroup)Grid.PropertyGroup).SessionUid = SessionUid;
		((TeamBuilderPropertyGroup)Grid.PropertyGroup).HasViewResourceAvailabilityPermission = base.PjContext.Security.GetGlobalPermissions()[PSSecurityGlobalPermission.ViewResourceAvailability];
		((TeamBuilderPropertyGroup)Grid.PropertyGroup).HasViewResourcePlanPermission = base.PjContext.Security.GetGlobalPermissions()[PSSecurityGlobalPermission.ViewResourcePlan];
		((TeamBuilderPropertyGroup)Grid.PropertyGroup).IsMasterProject = base.PjContext.PSI.PWAWebService.ProjectIsMasterProject(ProjectUid);
		((TeamBuilderPropertyGroup)Grid.PropertyGroup).SupportsLegacyResourcePlans = !base.PjContext.PSI.PWAWebService.IsResourceEngagementsFeatureEnabled();
		PopulateResPlanStatusOnPropertyGroup();
		((JSGrid)Grid).JSControllerClassName = SatelliteClassName;
		((JSGrid)Grid).IncludeGanttJavaScript = false;
		Grid.RibbonComponentFullyQualifiedClassName = "ProjectServer.Ribbon.TeamBuilderComponent";
		Grid.RibbonComponentInstanceName = "teamBuilderComponent";
		Grid.RibbonComponentCustomConstructorArgs = "PJ.ClientApi.TeamBuilder";
		Grid.ControlId = ControlId;
		Grid.ViewType = ViewConstants.ViewType.BUILDTEAM;
		Grid.DefaultViewId = DefaultViewUid;
		Grid.InitializationParams["GridOwnerId"] = "GridOwnerDiv";
		Grid.ServerInReadOnlyMode = base.PjContext != null && base.PjContext.IsReadOnly;
		Grid.ShouldRegisterSPRibbonScript = true;
		Grid.SatelliteImplementation = PJUtility.PWALibraryPath("ps.projectmanagers.js");
		Grid.SatelliteDependencies.Add(PJUtility.PWALibraryPath("ScrollListManager.js"));
		string text3 = ((Control)(object)this).Page.Request["ret"];
		int returnLocation = ((!string.IsNullOrEmpty(text3)) ? int.Parse(text3) : 0);
		((TeamBuilderPropertyGroup)Grid.PropertyGroup).ReturnLocation = returnLocation;
		((UnsecuredLayoutsPageBase)this).OnInit(e);
	}

	public override void PJWebPage_OnLoad(EventArgs e)
	{
		InitRibbon(RibbonHomeTabId, new RibbonTab[1] { RibbonHomeTabId }, null, RibbonTrimmedItems);
		ScriptLink.RegisterScriptAfterUI(((Control)(object)this).Page, PJUtility.PWAResxFile(new string[1] { "TeamBuilderPage" }), false);
		base.PJWebPage_OnLoad(e);
	}

	private void PopulateResPlanStatusOnPropertyGroup()
	{
		int resourcePlanStatus = 0;
		if (((TeamBuilderPropertyGroup)Grid.PropertyGroup).HasViewResourcePlanPermission && !base.PjContext.PSI.PWAWebService.IsResourceEngagementsFeatureEnabled())
		{
			base.PjContext.TryPSITag(1836379u, new StackFrame(0, fNeedFileInfo: true), delegate(PSI psi)
			{
				resourcePlanStatus = (int)psi.ResourcePlanWebService.ReadResourcePlanStatus(ProjectUid);
			}, delegate(PSI psi, PSClientError err)
			{
				AddPageError(err);
			}, () => false);
		}
		((TeamBuilderPropertyGroup)Grid.PropertyGroup).ResourcePlanStatus = resourcePlanStatus;
	}
}
