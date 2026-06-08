using System;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.Services.Protocols;
using System.Web.UI;
using System.Web.UI.WebControls.WebParts;
using Microsoft.Office.Project.PWA.CommonControls;
using Microsoft.Office.Project.PWA.StatusingLib;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Exceptions;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Utility;
using Microsoft.Office.Project.Server.Utility.JsGrid;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.JsonUtilities;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.WebControls;
using Microsoft.SharePoint.WebPartPages;
using Microsoft.Web.CommandUI;

namespace Microsoft.Office.Project.PWA.WebParts;

[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class TaskPart : PWAPart, IDeferredRender
{
	public class TaskPartViewPropertyGroup : JSGridViewPropertyGroup
	{
		[PWAProperty(PersistenceType.IfChanged)]
		public bool CommentOnSubmit { get; set; }

		[PWAProperty(PersistenceType.IfChanged)]
		public bool ShowTotals { get; set; }

		[PWAProperty(PersistenceType.IfChanged)]
		public int Duration { get; set; }

		[PWAProperty(PersistenceType.IfChanged)]
		public int Work { get; set; }

		[PWAProperty(PersistenceType.IfChanged)]
		public int Date { get; set; }

		[PWAProperty(PersistenceType.IfChanged)]
		public int Filter { get; set; }

		[PWAProperty(PersistenceType.Never)]
		public byte DefaultTrackingMode { get; set; }

		[PWAProperty(PersistenceType.Never)]
		public bool ForceTrackingMode { get; set; }

		[PWAProperty(PersistenceType.IfChanged)]
		public bool Planned { get; set; }

		[PWAProperty(PersistenceType.IfChanged)]
		public bool Overtime { get; set; }

		[PWAProperty(PersistenceType.Never)]
		public bool HasReassignPermission { get; set; }

		[PWAProperty(PersistenceType.Never)]
		public bool HasCreateNewAssignmentPermission { get; set; }

		[PWAProperty(PersistenceType.Never)]
		public bool HasSelfAssignTeamTasksPermission { get; set; }

		[PWAProperty(PersistenceType.Never)]
		public bool TimesheetTiedMode { get; set; }

		[PWAProperty(PersistenceType.IfChanged)]
		public long TimephasedStart { get; set; }

		[PWAProperty(PersistenceType.IfChanged)]
		public long TimephasedEnd { get; set; }

		[PWAProperty(PersistenceType.Never)]
		public long CurrentTime { get; set; }

		public DateTime CurrentDateTime { get; set; }

		[PWAProperty(PersistenceType.Never)]
		public string CorrelationUid { get; set; }

		[PWAProperty(PersistenceType.Never)]
		public bool IsExchangeSyncFeatureOnline { get; set; }

		public TaskPartViewPropertyGroup(PJContext pjContext)
		{
			StatusingAdminSettings statusingAdminSettings = new StatusingAdminSettings(pjContext);
			CommentOnSubmit = false;
			DefaultTrackingMode = statusingAdminSettings.DefaultTrackingMethod;
			ForceTrackingMode = statusingAdminSettings.IsTrackingMethodLocked;
			TimesheetTiedMode = statusingAdminSettings.TimesheetTiedMode;
			Planned = false;
			SPRegionalSettings val = pjContext.Web.CurrentUser.RegionalSettings ?? pjContext.Web.RegionalSettings;
			CurrentDateTime = val.TimeZone.UTCToLocalTime(DateTime.UtcNow);
			CurrentTime = JsonUtility.DateTicksToJsTicks(CurrentDateTime.Ticks);
		}
	}

	public static readonly Guid TaskTableNamesKillSwitch = new Guid("2130f6f5-571d-4f1b-a623-654c0d0669ef");

	private readonly Guid ExchangeSyncFeatureId = new Guid("5F68444A-0131-4BB0-B013-454D925681A2");

	private PJViewJSGrid Grid { get; set; }

	protected override Guid? HomePageUID => PageGuid.Tasks;

	internal override ClientApi? JsApiType => ClientApi.MyTasks;

	protected override string SPRibbonScript => Grid.SPRibbonScript;

	protected override bool MinimizeRibbon => true;

	protected override bool PrefetchScript => false;

	protected override RibbonTab SPRibbonInitialTab => RibbonTab.Ribbon_ContextualTabs_MyWork_Home;

	protected override RibbonTab[] SPRibbonVisibleTabs => new RibbonTab[1] { RibbonTab.Ribbon_ContextualTabs_MyWork_Home };

	protected override RibbonContextualGroup[] SPRibbonContextualGroups => new RibbonContextualGroup[1]
	{
		new RibbonContextualGroup(RibbonContextualGroupId.Ribbon_ContextualTabs_MyWork, RibbonContextualGroupCommand.MyWorkGroup)
		{
			NormalizeGroup = WebpartIsOnItsHome()
		}
	};

	public DeferredRenderPriority Priority => (DeferredRenderPriority)1000;

	public TaskPart()
	{
		Grid = new PJViewJSGrid();
	}

	protected override void PWA_OnInit(EventArgs e)
	{
		//IL_01d4: Unknown result type (might be due to invalid IL or missing references)
		base.PWA_OnInit(e);
		Page page = ((Control)(object)this).Page;
		((DeltaPage)((page is WebPartPage) ? page : null)).RegisterDeferredRenderControl((IDeferredRender)(object)this);
		((JSGrid)Grid).JSControllerClassName = "PJ.MyTasksSatelliteImpl";
		((JSGrid)Grid).IncludeGanttJavaScript = true;
		Grid.RibbonComponentFullyQualifiedClassName = "ProjectServer.Ribbon.MyTasksComponent";
		Grid.RibbonComponentInstanceName = "MyTasksComponent";
		Grid.WebpartComponentId = ((SPRibbon.GetCurrent(((Control)(object)this).Page) != null) ? SPRibbon.GetWebPartPageComponentId((WebPart)(object)this) : null);
		PJViewJSGrid grid = Grid;
		string iD = (Grid.ControlId = "MyTasksJSGridControl");
		((Control)(object)grid).ID = iD;
		Grid.ServerInReadOnlyMode = PjContext != null && PjContext.IsReadOnly;
		Grid.SatelliteImplementation = PJUtility.PWALibraryPath("ps.teammembers.js");
		Grid.SatelliteDependencies.Add(PJUtility.PWALibraryPath("CustomFieldWidget.js"));
		Grid.ViewType = ViewConstants.ViewType.MYWORK;
		Grid.DefaultViewId = new Guid("A20480EF-C755-4DA7-A36F-5FE92FED0C68");
		Grid.RegisterStartUpScriptOnInit = true;
		TaskPartViewPropertyGroup taskPartViewPropertyGroup = new TaskPartViewPropertyGroup(PjContext);
		taskPartViewPropertyGroup.Work = -1;
		TaskPartViewPropertyGroup taskPartViewPropertyGroup2 = taskPartViewPropertyGroup;
		Grid.PropertyGroup = taskPartViewPropertyGroup2;
		taskPartViewPropertyGroup2.HasReassignPermission = PjContext.Security.GetGlobalPermissions()[PSSecurityGlobalPermission.ReassignTask];
		taskPartViewPropertyGroup2.HasCreateNewAssignmentPermission = PjContext.Security.GetGlobalPermissions()[PSSecurityGlobalPermission.NewTaskAssignment];
		taskPartViewPropertyGroup2.HasSelfAssignTeamTasksPermission = PjContext.Security.GetGlobalPermissions()[PSSecurityGlobalPermission.SelfAssignTeamTasks];
		taskPartViewPropertyGroup2.CorrelationUid = PjContext.ContextInfo.UlsCorrelationUid.ToInvariantString();
		SPFeatureDefinition val = SPFarm.Local.FeatureDefinitions[ExchangeSyncFeatureId];
		if ((SPPersistedObject)(object)val != (SPPersistedObject)null && (int)((SPPersistedObject)val).Status == 0)
		{
			SPWebService value = ((SPPersistedObjectCollection<SPService>)(object)SPFarm.Local.Services).GetValue<SPWebService>(string.Empty);
			if ((SPPersistedObject)(object)value != (SPPersistedObject)null && value.Features[ExchangeSyncFeatureId] != null)
			{
				taskPartViewPropertyGroup2.IsExchangeSyncFeatureOnline = true;
			}
		}
		if (taskPartViewPropertyGroup2.TimesheetTiedMode && SPRibbon.GetCurrent(((Control)(object)this).Page) != null)
		{
			((Ribbon)(object)SPRibbon.GetCurrent(((Control)(object)this).Page)).TrimById("Ribbon.ContextualTabs.MyWork.Home.Tasks.Import");
		}
		Grid.PsiUrl = PsiUrl;
		((Control)(object)this).Controls.Add((Control)(object)Grid);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void PWA_OnLoad(EventArgs e)
	{
		base.PWA_OnLoad(e);
		if (!PjContext.Security.AccessCheckGlobal(PSSecurityGlobalPermission.ViewTaskCenter))
		{
			throw new ProjectServerUnauthorizedAccessException();
		}
		TreePickerUtility.RegisterTreePickerCssAndJavaScript(((Control)(object)this).Page);
		ScriptLink.RegisterScriptAfterUI(((Control)(object)this).Page, PJUtility.PWAResxFile(new string[1] { "MyTasksWebPart" }), false);
		SPPageContentManager.RegisterStartupScript(((Control)(object)this).Page, ((object)this).GetType(), "DateFormatScript", RibbonUtility.GenerateDateFormatRibbonFunctions("MyWork", PjContext));
		LogUserEngagement("Task");
	}

	protected override void PWA_OnPreRender(EventArgs e)
	{
		Grid.PropertyGroup.TemplateContainerClientId = ((TemplateContainer != null) ? TemplateContainer.ClientID : null);
		base.PWA_OnPreRender(e);
	}

	public void PostRender(HtmlTextWriter writer)
	{
		TaskPartViewPropertyGroup taskPartViewPropertyGroup = Grid.PropertyGroup as TaskPartViewPropertyGroup;
		JsGridSerializerArguments jsGridSerializerArguments = new JsGridSerializerArguments();
		jsGridSerializerArguments.utcOffsetTicks = taskPartViewPropertyGroup.UtcOffsetTicks;
		try
		{
			string gridJson = PjContext.PSI.PWAWebService.StatusingGetMyWorkForGridJson(jsGridSerializerArguments, string.Empty, string.Empty, taskPartViewPropertyGroup.ViewUid, taskPartViewPropertyGroup.TimephasedStart.ToInvariantString(), taskPartViewPropertyGroup.TimephasedEnd.ToInvariantString(), JsonUtility.SerializeDateTime(taskPartViewPropertyGroup.CurrentDateTime), taskPartViewPropertyGroup.Duration, taskPartViewPropertyGroup.Work, taskPartViewPropertyGroup.Date, clearPersistedProperties: false, taskPartViewPropertyGroup.Filter);
			if (!SPKillSwitch.IsActivated(TaskTableNamesKillSwitch, "4/19/2018", "TaskTablesCaption"))
			{
				Grid.PostRenderInitialData(writer, gridJson, "_leftpane_mainTable", "_rightpane_mainTable");
			}
			else
			{
				Grid.PostRenderInitialData(writer, gridJson);
			}
		}
		catch (SoapException se)
		{
			string localizedErrorMessageFromSoapException = GetLocalizedErrorMessageFromSoapException(se);
			if (!string.IsNullOrEmpty(localizedErrorMessageFromSoapException))
			{
				string script = string.Format(CultureInfo.InvariantCulture, "PJAlert(unescape('{0}'), null, false, function () {{ }});", new object[1] { PJUtility.PJEscape(localizedErrorMessageFromSoapException) });
				ULS.SendTraceTag(20022360u, ULSCat.msoulscat_PS_ProjectResource, ULSTraceLevel.Medium, "Failed to load Tasks page with exception: {0}", localizedErrorMessageFromSoapException);
				Grid.PostRenderJavaScript(writer, script);
			}
		}
	}
}
