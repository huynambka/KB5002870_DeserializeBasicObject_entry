using System;
using System.Globalization;
using System.Security.Permissions;
using System.Web.UI;
using System.Web.UI.WebControls.WebParts;
using Microsoft.Office.Project.Constants;
using Microsoft.Office.Project.Conversion;
using Microsoft.Office.Project.PWA.CommonControls;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;
using Microsoft.Office.Project.Server.Utility;
using Microsoft.SharePoint;
using Microsoft.SharePoint.JsonUtilities;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.Project.PWA.WebParts;

[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
public class ResourcePlansPart : PWAPart
{
	private enum ReturnLocation
	{
		ProjectCenter,
		ProjectDrilldown
	}

	private class ResourcePlanProperties : JSGridViewPropertyGroup
	{
		[PWAProperty(PersistenceType.Always)]
		public ResourcePlan.WorkUnits GridTimeScaleUnits { get; set; }

		[PWAProperty(PersistenceType.Never)]
		public ReturnLocation ReturnLocation { get; set; }

		[PWAProperty(PersistenceType.Never)]
		public bool HasManageResourcePlanPermission { get; set; }

		[PWAProperty(PersistenceType.Never)]
		public bool HasAssignResourcesPermission { get; set; }

		[PWAProperty(PersistenceType.Never)]
		public bool HasBuildTeamOnProjectPermission { get; set; }

		[PWAProperty(PersistenceType.Never)]
		public bool HasViewTeamBuilderPermission { get; set; }

		[PWAProperty(PersistenceType.Never)]
		public bool CanPublish { get; set; }

		[PWAProperty(PersistenceType.Never)]
		public bool NeedToCheckout { get; set; }

		[PWAProperty(PersistenceType.Never)]
		public Guid ProjUid { get; set; }

		[PWAProperty(PersistenceType.Always)]
		public string DateRangeFrom { get; set; }

		[PWAProperty(PersistenceType.Always)]
		public string DateRangeTo { get; set; }

		[PWAProperty(PersistenceType.Always)]
		public RscConst.RateScale DateRangeUnits { get; set; }

		[PWAProperty(PersistenceType.Never)]
		public Guid ServiceCheckInJobGuid => PSUtility.NewSequentialUid();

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

		public ResourcePlanProperties(PJContext pjContext)
		{
			DateTime todaysLocalDate = PJUtility.GetTodaysLocalDate();
			DateTime localDate = todaysLocalDate.AddDays(7.0);
			TimeSpan currentTimeZoneOffset = PJUtility.CurrentTimeZoneOffset;
			DateRangeTo = JsonUtility.SerializeDateTime(PJUtility.ConvertLocalToUtc(localDate, currentTimeZoneOffset));
			DateRangeFrom = JsonUtility.SerializeDateTime(PJUtility.ConvertLocalToUtc(todaysLocalDate, currentTimeZoneOffset));
			DateRangeUnits = RscConst.RateScale.s_rid_tdays;
			GridTimeScaleUnits = ResourcePlan.WorkUnits.Days;
			ReturnLocation = ReturnLocation.ProjectCenter;
		}
	}

	protected const string ResourcePlanPersistenceKey = "RES_PLAN_KEY";

	protected PJViewJSGrid ResourcePlans_MainGrid;

	private Guid _ProjUid;

	private bool projQueried;

	private string _RetLocParam;

	private bool _ProjectDeleted;

	private bool _permGranted;

	public Guid ProjUid
	{
		get
		{
			if (!projQueried)
			{
				string text = ((Control)(object)this).Page.Request["_projectUID"];
				if (!string.IsNullOrEmpty(text))
				{
					PSUtility.TryParseGuid(text, out _ProjUid);
				}
				else
				{
					text = ((Control)(object)this).Page.Request["ProjUID"];
					if (!string.IsNullOrEmpty(text))
					{
						PSUtility.TryParseGuid(text, out _ProjUid);
					}
				}
				if (_ProjUid.Equals(Guid.Empty))
				{
					SPWeb web = SPContext.Current.Web;
					if (web.WebTemplateId >= 6000 && web.WebTemplateId <= 6220)
					{
						text = web.AllProperties["MSPWAPROJUID"] as string;
						if (!string.IsNullOrEmpty(text))
						{
							try
							{
								_ProjUid = new Guid(text);
							}
							catch (SystemException)
							{
							}
						}
					}
				}
				projQueried = true;
			}
			return _ProjUid;
		}
	}

	private string RetLocParam
	{
		get
		{
			if (string.IsNullOrEmpty(_RetLocParam))
			{
				_RetLocParam = ((Control)(object)this).Page.Request["ret"];
			}
			return _RetLocParam;
		}
	}

	private ResourcePlanProperties pageProperties { get; set; }

	protected override Guid? HomePageUID => PageGuid.Resource_Plans;

	internal override ClientApi? JsApiType => ClientApi.ResPlan;

	protected override string SPRibbonScript => ResourcePlans_MainGrid.SPRibbonScript;

	protected override RibbonTab SPRibbonInitialTab => RibbonTab.Ribbon_ContextualTabs_ResourcePlans_Home;

	protected override RibbonTab[] SPRibbonVisibleTabs => new RibbonTab[1] { RibbonTab.Ribbon_ContextualTabs_ResourcePlans_Home };

	protected override RibbonContextualGroup[] SPRibbonContextualGroups => new RibbonContextualGroup[1]
	{
		new RibbonContextualGroup(RibbonContextualGroupId.Ribbon_ContextualTabs_ResourcePlans, RibbonContextualGroupCommand.cxtResourcePlansPart)
		{
			NormalizeGroup = WebpartIsOnItsHome()
		}
	};

	public ResourcePlansPart()
	{
		ResourcePlans_MainGrid = new PJViewJSGrid();
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	private void CheckPagePermission()
	{
		_permGranted = PjContext.Security.AccessCheckGlobal(PSSecurityGlobalPermission.ViewResourcePlan) && PjContext.Security.AccessCheckProject(PSSecurityCategoryPermission.ViewProjectDetailsInProjectCenter, ProjUid);
		_ProjectDeleted = !PjContext.PSI.PWAWebService.ProjectCheckProjectExistsInWorkingStore(ProjUid);
	}

	protected override void PWA_OnInit(EventArgs e)
	{
		base.PWA_OnInit(e);
		if (ProjUid.Equals(Guid.Empty))
		{
			return;
		}
		pageProperties = new ResourcePlanProperties(PjContext);
		short result = 0;
		if (!string.IsNullOrEmpty(RetLocParam) && short.TryParse(RetLocParam, out result))
		{
			pageProperties.ReturnLocation = (ReturnLocation)result;
		}
		string text = PjContext.PSI.PWAWebService.ProjectGetProjectNameFromProjectUid(ProjUid, DataStoreEnum.WorkingStore);
		if (text != null)
		{
			((Part)(object)this).Title = PJUtility.FormatString(PJUtility.GetLocalizedString("WEBPARTS_RESOURCEPLANPART_PAGE_TITLE"), text);
		}
		pageProperties.HasManageResourcePlanPermission = PjContext.Security.GetProjectPermissions(ProjUid)[PSSecurityCategoryPermission.ManageResourcePlan];
		pageProperties.NeedToCheckout = pageProperties.HasManageResourcePlanPermission;
		pageProperties.CanPublish = pageProperties.HasManageResourcePlanPermission && PjContext.PSI.PWAWebService.ProjectGetProjectIsPublished(ProjUid) == 1;
		pageProperties.HasAssignResourcesPermission = PjContext.PSI.PWAWebService.ResourceCheckResourceHasAssignResourcesPermission();
		pageProperties.HasBuildTeamOnProjectPermission = PjContext.Security.GetProjectPermissions(ProjUid)[PSSecurityCategoryPermission.BuildTeamOnProject];
		pageProperties.HasViewTeamBuilderPermission = PjContext.Security.GetGlobalPermissions()[PSSecurityGlobalPermission.ViewTeamBuilder];
		pageProperties.ProjUid = ProjUid;
		pageProperties.ProjCurrency = PjContext.PSI.PWAWebService.ProjectGetProjectCurrency(ProjUid);
		ProjectDataSet projectDataSet = PjContext.PSI.PWAWebService.ProjectReadProjectEntities(ProjUid, 1, DataStoreEnum.WorkingStore);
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
		}
	}

	protected override void PWA_OnLoad(EventArgs e)
	{
		((Part)(object)this).Description = PJUtility.GetLocalizedString("PAGE_DESCRIPTION_RESPLANS");
		if (!ProjUid.Equals(Guid.Empty))
		{
			CheckPagePermission();
			ScriptLink.RegisterScriptAfterUI(((Control)(object)this).Page, PJUtility.PWAResxFile(new string[1] { "ResourcePlans" }), false, false);
			InitJSGrid();
			((Control)(object)this).Controls.Add((Control)(object)ResourcePlans_MainGrid);
		}
		LogUserEngagement("ResPlans");
		base.PWA_OnLoad(e);
	}

	protected void InitJSGrid()
	{
		TreePickerUtility.RegisterTreePickerCssAndJavaScript(((Control)(object)this).Page);
		((JSGrid)ResourcePlans_MainGrid).JSControllerClassName = "PJ.ResPlanSatellite";
		ResourcePlans_MainGrid.RibbonComponentFullyQualifiedClassName = "ProjectServer.Ribbon.ResourcePlansJSGridComponent";
		ResourcePlans_MainGrid.RibbonComponentInstanceName = "ResourcePlansJSGridComponent";
		ResourcePlans_MainGrid.ViewType = ViewConstants.ViewType.RESPLAN;
		ResourcePlans_MainGrid.DefaultViewId = new Guid("3DDFC79D-5B7D-4338-91FA-C2E2F42B5BF5");
		ResourcePlans_MainGrid.PropertyGroup = pageProperties;
		ResourcePlans_MainGrid.WebpartComponentId = ((SPRibbon.GetCurrent(((Control)(object)this).Page) != null) ? SPRibbon.GetWebPartPageComponentId((WebPart)(object)this) : null);
		ResourcePlans_MainGrid.SatelliteImplementation = PJUtility.PWALibraryPath("ResourcePlans.js");
		ResourcePlans_MainGrid.SatelliteDependencies.Add(PJUtility.PWALibraryPath("CustomFieldWidget.js"));
		((Control)(object)ResourcePlans_MainGrid).ID = "ResPlansGrid";
		ResourcePlans_MainGrid.ControlId = "ResPlansGrid_" + ProjUid.ToString(string.Empty, CultureInfo.InvariantCulture);
		ResourcePlans_MainGrid.ShouldRegisterSPRibbonScript = true;
		ResourcePlans_MainGrid.PsiUrl = PsiUrl;
		ResourcePlans_MainGrid.ServerInReadOnlyMode = PjContext != null && PjContext.IsReadOnly;
	}

	protected override void PWA_Render(HtmlTextWriter writer)
	{
		if (PjContext.PSI.PWAWebService.IsResourceEngagementsFeatureEnabled())
		{
			writer.Write(string.Format(CultureInfo.InvariantCulture, "<span style='line-height:36px;'>&nbsp;&nbsp;{0}&nbsp;&nbsp;</span>", new object[1] { PJUtility.GetLocalizedString("RM_RESPLANS_FEATURE_NOT_SUPPORTED_MESSAGE") }));
		}
		else if (ProjUid.Equals(Guid.Empty) || _ProjectDeleted || !_permGranted)
		{
			writer.Write(string.Format(CultureInfo.InvariantCulture, "<span style='line-height:36px;'>&nbsp;&nbsp;{0}&nbsp;&nbsp;</span>", new object[1] { PJUtility.GetLocalizedString("RM_RESPLANS_MISSING_PROJECT_TXT") }));
		}
		else
		{
			base.PWA_Render(writer);
		}
	}
}
