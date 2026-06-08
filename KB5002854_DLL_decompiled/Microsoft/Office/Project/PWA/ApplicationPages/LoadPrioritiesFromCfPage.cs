using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Security.Permissions;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.Office.Project.PWA.CommonControls;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Schema;
using Microsoft.Office.Project.Server.Utility;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.Project.PWA.ApplicationPages;

[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
public class LoadPrioritiesFromCfPage : AnalysisWizardPage
{
	protected class CustomFieldPrioritiesPropertyGroup : JSGridPropertyGroup
	{
		[PWAProperty(PersistenceType.Never)]
		public Guid AnalysisUid { get; set; }

		[PWAProperty(PersistenceType.Never)]
		public Guid DepartmentUid { get; set; }

		[PWAProperty(PersistenceType.Never)]
		public Guid CostSolutionUid { get; set; }

		[PWAProperty(PersistenceType.Never)]
		public Guid ResourceSolutionUid { get; set; }

		[PWAProperty(PersistenceType.Never)]
		public bool HasPriorities { get; set; }

		[PWAProperty(PersistenceType.IfChanged)]
		public string JsGridFields { get; set; }

		[PWAProperty(PersistenceType.IfChanged)]
		public string SortBy { get; set; }

		[PWAProperty(PersistenceType.IfChanged)]
		public int SortByOrder { get; set; }
	}

	private static readonly Dictionary<int, string> ErrorMessages = new Dictionary<int, string>
	{
		{
			10000,
			PJUtility.GetLocalizedString("OPTIMIZER_SHARED_ERROR_ANALYSIS_INVALID_UID")
		},
		{
			29505,
			PJUtility.GetLocalizedString("OPTIMIZER_SHARED_ERROR_ANALYSIS_INVALID_UID")
		},
		{
			20020,
			PJUtility.GetLocalizedString("OPTIMIZER_SHARED_ERROR_ANALYSIS_INVALID_UID")
		},
		{
			29613,
			PJUtility.GetLocalizedString("OPTIMIZER_SHARED_ERROR_ANALYSIS_CANNOT_CHANGE_PRIORITY_DATA")
		},
		{
			29503,
			PJUtility.GetLocalizedString("OPTIMIZER_SHARED_ERROR_CUSTOMFIELD_INVALID")
		},
		{
			29200,
			PJUtility.GetLocalizedString("OPTIMIZER_SHARED_ERROR_ANALYSIS_INVALID_RANGE")
		},
		{
			29201,
			PJUtility.GetLocalizedString("OPTIMIZER_LOADFROMCF_NORM_ERROR")
		},
		{
			29614,
			PJUtility.GetLocalizedString("OPTIMIZER_SHARED_ERROR_ANALYSIS_CANNOT_EDIT")
		},
		{
			29504,
			PJUtility.GetLocalizedString("OPTIMIZER_SHARED_ERROR_PRIMARYCONSTRAINT_INVALID")
		},
		{
			29502,
			PJUtility.GetLocalizedString("OPTIMIZER_SHARED_ERROR_ANALYSIS_INVALID_PROJECT")
		},
		{
			29102,
			PJUtility.GetLocalizedString("OPTIMIZER_SHARED_ERROR_ANALYSIS_CANNOT_CALCULATE_PROJECT_PRIORITIES")
		},
		{
			29604,
			PJUtility.GetLocalizedString("OPTIMIZER_SHARED_ERROR_ANALYSIS_CANNOT_UPDATE")
		},
		{
			29682,
			PJUtility.GetLocalizedString("OPTIMIZER_SHARED_ERROR_ANALYSIS_CANNOT_UPDATE")
		}
	};

	private static readonly Dictionary<int, bool> IgnoredErrors = new Dictionary<int, bool>
	{
		{ 29682, true },
		{ 26000, true }
	};

	private CustomFieldPrioritiesPropertyGroup pageProperties;

	protected PJJSGrid customFieldsGrid;

	protected PageProperty PageProp;

	protected AnalysisDataSet dsAnalysis;

	protected Panel projectsWithoutRequirementsPanel;

	protected Literal projectsWithoutRequirements;

	public override Guid PageUID
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			return PageGuid.LoadPrioritiesFromCf;
		}
	}

	public override void PJWebPage_OnLoad(EventArgs e)
	{
		PageDescription = PJUtility.GetLocalizedString("PAGE_DESCRIPTION_PROJECTPRIORITYUSINGCUSTOMFIELDS");
		pageProperties = new CustomFieldPrioritiesPropertyGroup();
		ProcessParameters();
		ReadData();
		InitControls();
		RibbonItem[] trimmedItems = ((dsAnalysis.Analysis[0].ANALYSIS_TYPE == 0) ? new RibbonItem[1] { RibbonItem.Ribbon_Tabs_ProjectPrioritiesUsingCustomFields_Home_Navigate_AnalyzeResources } : null);
		InitRibbon(RibbonTab.Ribbon_Tabs_ProjectPrioritiesUsingCustomFields_Home, new RibbonTab[1] { RibbonTab.Ribbon_Tabs_ProjectPrioritiesUsingCustomFields_Home }, null, trimmedItems);
		LogUserEngagement("ProjectPriorityUsingCustomFields");
	}

	protected override void OnPreRender(EventArgs eventArgs)
	{
		base.OnPreRender(eventArgs);
		ScriptLink.RegisterScriptAfterUI((Page)(object)this, PJUtility.PWAResxFile(new string[1] { "AnalysisPrioritiesUsingCustomFields" }), false);
		ScriptLink.RegisterScriptAfterUI((Page)(object)this, PJUtility.PWALibraryPath("PortfolioAnalysis.js"), false, false);
	}

	private void ProcessParameters()
	{
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		pageProperties.AnalysisUid = GetQSGuid("analysisUid");
		pageProperties.CostSolutionUid = GetQSGuid("costSolutionUid");
		pageProperties.ResourceSolutionUid = GetQSGuid("resourceSolutionUid");
		if (pageProperties.AnalysisUid == Guid.Empty)
		{
			throw new SPException(PJUtility.GetLocalizedString("SHARED_ERRMSG_GENERALREQUESTINVALIDPARAMETER"));
		}
	}

	protected void CheckForProjectsWithoutReq()
	{
		if (dsAnalysis != null && dsAnalysis.Analysis.Count != 0 && dsAnalysis.Analysis[0].ANALYSIS_TYPE != 0)
		{
			DataRelation dr = new DataRelation("AnProjReq", new DataColumn[2]
			{
				dsAnalysis.AnalysisProjects.ANALYSIS_UIDColumn,
				dsAnalysis.AnalysisProjects.PROJ_UIDColumn
			}, new DataColumn[2]
			{
				dsAnalysis.AnalysisProjectRequirementsByRole.ANALYSIS_UIDColumn,
				dsAnalysis.AnalysisProjectRequirementsByRole.PROJ_UIDColumn
			});
			dsAnalysis.Relations.Add(dr);
			int num = dsAnalysis.AnalysisProjects.Rows.OfType<AnalysisDataSet.AnalysisProjectsRow>().Count((AnalysisDataSet.AnalysisProjectsRow apr) => apr.GetChildRows(dr).Length == 0);
			if (num > 0)
			{
				projectsWithoutRequirements.Text = PJUtility.GetLocalizedString("PLANNER_GENERIC_PROJECT_WITHOUT_REQUIREMENTS", num, dsAnalysis.AnalysisProjects.Count);
				projectsWithoutRequirementsPanel.Visible = true;
			}
		}
	}

	private void ReadData()
	{
		try
		{
			dsAnalysis = base.PjContext.PSI.PortfolioAnalysesWebService.ReadAnalysis(pageProperties.AnalysisUid);
			PageProp.Title = string.Format(null, PJUtility.GetLocalizedString("OPTIMIZER_LOADFROMCF_PAGE_TITLE"), new object[1] { dsAnalysis.Analysis[0].ANALYSIS_NAME });
			if (dsAnalysis.Analysis[0].ANALYSIS_TYPE == 2)
			{
				CheckForProjectsWithoutReq();
			}
			pageProperties.DepartmentUid = (dsAnalysis.Analysis[0].IsDEPARTMENT_UIDNull() ? Guid.Empty : dsAnalysis.Analysis[0].DEPARTMENT_UID);
			pageProperties.HasPriorities = dsAnalysis.AnalysisPriorityData.Count != 0;
		}
		catch (Exception ex)
		{
			PJUtility.SendTraceTag(1715038516u, ULSCat.msoulscat_PS_PortfolioStrategyPlanner, ULSTraceLevel.High, "ProjectPrioritiesUsingCustomFields.ReadData: An unexpected exception occurred: {0}", ex);
			throw;
		}
	}

	private void InitControls()
	{
		customFieldsGrid.PropertyGroup = pageProperties;
		((JSGrid)customFieldsGrid).JSControllerClassName = "PJ.AnalysisPrioritiesUsingCustomFieldsSatelliteImpl";
		customFieldsGrid.ControlId = PageUID.ToString() + pageProperties.AnalysisUid.ToString();
		customFieldsGrid.ShouldRegisterSPRibbonScript = true;
		customFieldsGrid.RibbonComponentFullyQualifiedClassName = "ProjectServer.Ribbon.ProjectPrioritiesUsingCustomFieldsComponent";
		customFieldsGrid.RibbonComponentCustomConstructorArgs = PJUtility.FormatString("'{0}'", pageProperties.AnalysisUid);
		customFieldsGrid.InitializationParams.Add("ErrorMessages", ErrorMessages);
		customFieldsGrid.InitializationParams.Add("IgnoredErrorIds", IgnoredErrors);
		customFieldsGrid.ServerInReadOnlyMode = base.PjContext != null && base.PjContext.IsReadOnly;
		customFieldsGrid.SatelliteImplementation = PJUtility.PWALibraryPath("ps.portfoliomanagers.js");
	}
}
