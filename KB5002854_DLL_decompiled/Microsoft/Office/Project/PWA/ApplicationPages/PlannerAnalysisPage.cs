using System;
using System.Collections.Generic;
using System.Data;
using System.Security.Permissions;
using System.Web.Services.Protocols;
using System.Web.UI;
using Microsoft.Office.Project.PWA.CommonControls;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;
using Microsoft.Office.Project.Server.Utility;
using Microsoft.SharePoint;
using Microsoft.SharePoint.JsonUtilities;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.Project.PWA.ApplicationPages;

[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
public class PlannerAnalysisPage : AnalysisChartPage
{
	private class ResourceConstraintAnalysisPropertyGroup : PortfolioStrategyPagePropertyGroup
	{
		[PWAProperty(PersistenceType.Never)]
		public Dictionary<string, byte> DecisionColumnBackgrounds { get; set; }

		public ResourceConstraintAnalysisPropertyGroup()
		{
			DecisionColumnBackgrounds = new Dictionary<string, byte>();
		}
	}

	protected JSGrid _SolutionGrid;

	protected PageProperty PageProp;

	protected CMFields metrics;

	protected CMFields constraints;

	private ResourceConstraintAnalysisPropertyGroup properties;

	private Guid[] projUids;

	protected Guid createBaselineJobUid;

	private AnalysisDataSet dsAnalysis;

	private IDictionary<string, object> _initializationParams;

	private PropertyManager propertyManager;

	internal override ClientApi? JsApiType => ClientApi.ResourceConstraintAnalysis;

	protected int SolutionCount => dsAnalysis.AnalysisOptimizerSolutions.Count;

	protected Guid AnalysisUid { get; private set; }

	protected Guid CostSolutionUid { get; private set; }

	protected Guid ResourceSolutionUid { get; private set; }

	protected Guid[] ProjectUids
	{
		get
		{
			if (projUids == null)
			{
				projUids = new Guid[dsAnalysis.AnalysisProjects.Count];
				for (int i = 0; i < dsAnalysis.AnalysisProjects.Count; i++)
				{
					ref Guid reference = ref projUids[i];
					reference = dsAnalysis.AnalysisProjects[i].PROJ_UID;
				}
			}
			return projUids;
		}
	}

	protected Guid HardConstraintUid => dsAnalysis.Analysis[0].HARD_CONSTRAINT_CF_UID;

	protected Guid DepartmentUid
	{
		get
		{
			if (!dsAnalysis.Analysis[0].IsDEPARTMENT_UIDNull())
			{
				return dsAnalysis.Analysis[0].DEPARTMENT_UID;
			}
			return Guid.Empty;
		}
	}

	protected IDictionary<string, object> InitializationParams
	{
		get
		{
			if (_initializationParams == null)
			{
				_initializationParams = new Dictionary<string, object>(2);
				_initializationParams.Add("PWASitePath", "");
				_initializationParams.Add("WebServiceName", "PWA.ASMX");
				_initializationParams.Add("ServerInReadOnlyMode", base.PjContext != null && base.PjContext.IsReadOnly);
			}
			return _initializationParams;
		}
	}

	public override Guid PageUID
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			return PageGuid.PlannerSpreadsheet;
		}
	}

	protected string SerializedPropertyManager => Serializer.Shared.SerializeToJson((object)propertyManager);

	protected static string QueueTimeoutErrorMessage => PJUtility.GetLocalizedString("ANALYSIS_RECALCULATE_TIMEOUT_MESSAGE", PJUtility.FormatString("<a href=\"{0}\">{1}</a>", PJContext.Current.GetWebPartPageUrl("MyJobs.aspx"), PJUtility.GetLocalizedString("HOME_PERSONALSETTINGS_MY_JOBS_LINK")));

	protected bool PrioritizeUsingCustomFields => dsAnalysis.Analysis[0].PRIORITIZATION_TYPE == 1;

	public override void PJWebPage_OnLoad(EventArgs e)
	{
		ScriptLink.RegisterScriptAfterUI((Page)(object)this, PJUtility.PWAResxFile(new string[1] { "PortfolioAnalysisDashboard" }), false, false);
		ScriptLink.RegisterScriptAfterUI((Page)(object)this, PJUtility.PWALibraryPath("PortfolioAnalysis.js"), false, false);
		ProcessParameters();
		InitPropertyManager();
		ReadAnalysisData();
		PageDescription = PJUtility.GetLocalizedString("PAGE_DESCRIPTION_RESOURCECONSTRAINTANALYSIS");
		PJContext.Current.RibbonScriptManager.ClientIDs.Add("RibbonReady");
		InitRibbon(RibbonTab.Ribbon_Tabs_ResourceConstraintAnalysis_Home, new RibbonTab[2]
		{
			RibbonTab.Ribbon_Tabs_ResourceConstraintAnalysis_Home,
			RibbonTab.Ribbon_Tabs_ResourceConstraintAnalysis_Options
		}, null);
		InitJSGrid();
		InitConstraintsMetrics();
		RegisterCallbackFunctions();
		LogUserEngagement("ResourceConstraintAnalysis");
	}

	public string GetPwaUrl()
	{
		return PJUtility.GetPWASiteUrl(PJContext.Current.HttpContext);
	}

	public string CreateForceInOutTreeModelConstructor()
	{
		TreePickerDataModel treePickerDataModel = new TreePickerDataModel("forceInOut");
		treePickerDataModel.Data = CreateForcedTree();
		return treePickerDataModel.TreePickerModelConstructorScript;
	}

	protected override void RegisterCallbackFunctions()
	{
		string text = "CallChartServer";
		SPPageContentManager.RegisterClientScriptBlock(((Control)(object)this).Page, ((object)this).GetType(), text, "\r\n\r\nvar ChartCallers = {};\r\n\r\nChartCallers.RenderEfficientFrontierChart = function(args)\r\n{\r\n" + ((Control)(object)this).Page.ClientScript.GetCallbackEventReference((Control)(object)this, "args", "ChartCallbackResults.OnUpdateEfficientFrontierChartSuccess", "ChartCallbackResults.OnUpdateEfficientFrontierChartFailure", useAsync: true) + "}");
	}

	private void InitConstraintsMetrics()
	{
		constraints.AddField(Planner.ConstraintUidAdditResCost.ToString(), PJUtility.GetLocalizedString("PLANNER_SPREADSHEET_HIRE_ADDITIONAL_RESOURCES"), 0.0);
	}

	private void ProcessParameters()
	{
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		AnalysisUid = GetQSGuid("analysisUid");
		CostSolutionUid = GetQSGuid("costSolutionUid");
		ResourceSolutionUid = GetQSGuid("resourceSolutionUid");
		if (AnalysisUid == Guid.Empty)
		{
			throw new SPException(PJUtility.GetLocalizedString("SHARED_ERRMSG_GENERALREQUESTINVALIDPARAMETER"));
		}
	}

	private void ReadAnalysisData()
	{
		//IL_022a: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			dsAnalysis = base.PjContext.PSI.PortfolioAnalysesWebService.ReadAnalysis(AnalysisUid);
			PageProp.Title = string.Format(null, PJUtility.GetLocalizedString("PLANNER_SPREADSHEET_PAGE_TITLE"), new object[1] { dsAnalysis.Analysis[0].ANALYSIS_NAME });
			if (CostSolutionUid == Guid.Empty && ResourceSolutionUid == Guid.Empty && dsAnalysis.Analysis[0].ANALYSIS_TYPE == 2)
			{
				DataView defaultView = dsAnalysis.AnalysisOptimizerSolutions.DefaultView;
				defaultView.Sort = "MOD_DATE DESC";
				if (defaultView.Count > 0)
				{
					CostSolutionUid = (Guid)defaultView[0]["SOLUTION_UID"];
				}
			}
			if (ResourceSolutionUid == Guid.Empty)
			{
				ResourceSolutionUid = base.PjContext.PSI.PWAWebService.PlannerGetTemporarySolutionUid(CostSolutionUid);
				if (ResourceSolutionUid == Guid.Empty)
				{
					using DataView dataView = new DataView(dsAnalysis.AnalysisPlannerSolutions, "OPTIMIZER_SOLUTION_UID = '" + CostSolutionUid.ToString() + "'", dsAnalysis.AnalysisPlannerSolutions.MOD_DATEColumn.ColumnName + " DESC", DataViewRowState.OriginalRows);
					if (dataView.Count > 0)
					{
						AnalysisDataSet.AnalysisPlannerSolutionsRow analysisPlannerSolutionsRow = dataView[0].Row as AnalysisDataSet.AnalysisPlannerSolutionsRow;
						ResourceSolutionUid = analysisPlannerSolutionsRow.SOLUTION_UID;
					}
				}
			}
			if ((!(CostSolutionUid == Guid.Empty) || !(ResourceSolutionUid != Guid.Empty)) && !(ResourceSolutionUid == Guid.Empty))
			{
			}
		}
		catch (SoapException ex)
		{
			PJUtility.SendTraceTag(1715038520u, ULSCat.msoulscat_PS_PortfolioStrategyPlanner, ULSTraceLevel.High, "ResourceConstraintAnalysis.ReadAnalysisData: An unexpected exception occurred: {0}", ex);
			throw new SPException(PJUtility.GetLocalizedString("SHARED_ERRMSG_GENERALPSIERROR"));
		}
		catch (Exception ex2)
		{
			PJUtility.SendTraceTag(1715038521u, ULSCat.msoulscat_PS_PortfolioStrategyPlanner, ULSTraceLevel.High, "ResourceConstraintAnalysis.ReadAnalysisData: An unexpected exception occurred: {0}", ex2);
			throw;
		}
	}

	private void InitPropertyManager()
	{
		string text = AnalysisUid.ToString().ToUpperInvariant();
		DataSet persistedValues = PJContext.Current.PSI.PWAWebService.AdminGetUserWebpartProperties(text);
		properties = new ResourceConstraintAnalysisPropertyGroup();
		propertyManager = new PropertyManager();
		propertyManager.Init(null, properties, persistedValues, text);
	}

	protected void InitJSGrid()
	{
		TreePickerUtility.RegisterTreePickerCssAndJavaScript(((Control)(object)this).Page);
		ScriptLink.RegisterScriptAfterUI((Page)(object)this, PJUtility.PWALibraryPath("CustomFieldWidget.js"), false, false);
		_SolutionGrid.JSControllerClassName = "PJ.SolutionJSGrid";
		_SolutionGrid.IncludeGanttJavaScript = true;
		_SolutionGrid.ShowLoadingIndicator = false;
		_SolutionGrid.JsInitObject = InitializationParams;
	}

	private string CreateForcedTree()
	{
		return new PlannerOptimizerHelpers(dsAnalysis).CreateForcedTree(base.PjContext, properties.DecisionColumnBackgrounds);
	}
}
