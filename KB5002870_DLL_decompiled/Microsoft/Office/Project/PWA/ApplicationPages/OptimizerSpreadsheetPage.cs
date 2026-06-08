using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.Security.Permissions;
using System.Text;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using Microsoft.Office.Project.Conversion;
using Microsoft.Office.Project.PWA.CommonControls;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Exceptions;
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
public class OptimizerSpreadsheetPage : AnalysisChartPage
{
	private class CostConstraintAnalysisPropertyGroup : PortfolioStrategyPagePropertyGroup
	{
		[PWAProperty(PersistenceType.IfChanged)]
		public bool IsViewBubbleChart { get; set; }

		[PWAProperty(PersistenceType.IfChanged)]
		public bool IsViewSBAChart { get; set; }

		[PWAProperty(PersistenceType.Never)]
		public SortedDictionary<string, Guid> Solutions { get; set; }

		[PWAProperty(PersistenceType.Never)]
		public Dictionary<string, byte> DecisionColumnBackgrounds { get; set; }

		[PWAProperty(PersistenceType.Never)]
		public long UtcOffsetTicks => PJUtility.CurrentTimeZoneOffset.Ticks;

		public CostConstraintAnalysisPropertyGroup()
		{
			Solutions = new SortedDictionary<string, Guid>();
			DecisionColumnBackgrounds = new Dictionary<string, byte>();
		}
	}

	private const double REAL_SCALING_FACTOR = 1000000.0;

	protected JSGrid SolutionGrid;

	protected CMFields idMetricsConstraints;

	protected CMFields idMetricsTotals;

	protected PageProperty PageProp;

	protected HtmlInputHidden idError;

	protected Guid temporarySolutionUid;

	protected string BaselineJobUidSolutionUid;

	private PropertyManager propertyManager;

	private CostConstraintAnalysisPropertyGroup properties;

	protected AnalysisDataSet dsAnalysis;

	protected int SolutionCount => dsAnalysis.AnalysisOptimizerSolutions.Count;

	protected Guid HardConstraintUid => dsAnalysis.Analysis[0].HARD_CONSTRAINT_CF_UID;

	protected string HardConstraintName
	{
		get
		{
			if (!dsAnalysis.Analysis[0].IsHARD_CONSTRAINT_CF_NAMENull())
			{
				return dsAnalysis.Analysis[0].HARD_CONSTRAINT_CF_NAME;
			}
			return PJUtility.GetLocalizedString("OPTIMIZER_SHARED_TAG_DELETED_FIELD");
		}
	}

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

	protected int PrioritizationType => dsAnalysis.Analysis[0].PRIORITIZATION_TYPE;

	protected bool IsPlannerEnabled => dsAnalysis.Analysis[0].ANALYSIS_TYPE == 2;

	protected bool PrioritizeUsingCustomFields => dsAnalysis.Analysis[0].PRIORITIZATION_TYPE == 1;

	public override Guid PageUID
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			return PageGuid.PortfolioOptimizerSpreadsheet;
		}
	}

	internal override ClientApi? JsApiType => ClientApi.CostConstraintAnalysis;

	protected Guid AnalysisUid { get; private set; }

	protected Guid CostSolutionUid { get; private set; }

	protected Guid ResourceSolutionUid { get; private set; }

	protected string SerializedPropertyManager => Serializer.Shared.SerializeToJson((object)propertyManager);

	protected static string QueueTimeoutErrorMessage => PJUtility.GetLocalizedString("ANALYSIS_RECALCULATE_TIMEOUT_MESSAGE", PJUtility.FormatString("<a href=\"{0}\">{1}</a>", PJContext.Current.GetWebPartPageUrl("MyJobs.aspx"), PJUtility.GetLocalizedString("HOME_PERSONALSETTINGS_MY_JOBS_LINK")));

	protected static string MsgLimitTooHigh
	{
		get
		{
			TextConverter textConverter = new TextConverter(PJContext.Current);
			return PJUtility.GetLocalizedString("OPTIMIZER_ENGINE_ERROR_INFEASIBLE_SOLUTION_REASON_LIMIT_TOO_HIGH", textConverter.Number.ToString(Math.Truncate(9223372036854.775)));
		}
	}

	public override void PJWebPage_OnLoad(EventArgs e)
	{
		PageDescription = PJUtility.GetLocalizedString("PAGE_DESCRIPTION_COSTCONSTRAINTANALYSIS");
		ScriptLink.RegisterScriptAfterUI((Page)(object)this, PJUtility.PWAResxFile(new string[1] { "PortfolioAnalysisDashboard" }), false, false);
		ScriptLink.RegisterScriptAfterUI((Page)(object)this, PJUtility.PWALibraryPath("PortfolioAnalysis.js"), false, false);
		if (!((Page)(object)this).IsCallback)
		{
			AddClientIDReferences();
			ProcessParameters();
			ClearPageErrors();
			InitPropertyManager();
			ReadAnalysisData();
			InitJSGrid();
			RibbonItem[] trimmedItems = ((!IsPlannerEnabled) ? new RibbonItem[1] { RibbonItem.Ribbon_Tabs_CostConstraintAnalysis_Home_Navigate_AnalyzeResources } : null);
			PJContext.Current.RibbonScriptManager.ClientIDs.Add("RibbonReady");
			InitRibbon(RibbonTab.Ribbon_Tabs_CostConstraintAnalysis_Home, new RibbonTab[2]
			{
				RibbonTab.Ribbon_Tabs_CostConstraintAnalysis_Home,
				RibbonTab.Ribbon_Tabs_CostConstraintAnalysis_Options
			}, null, trimmedItems);
			TreePickerUtility.RegisterTreePickerCssAndJavaScript(((Control)(object)this).Page);
		}
		RegisterCallbackFunctions();
		LogUserEngagement("CostConstraintAnalysis");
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
		SPPageContentManager.RegisterClientScriptBlock(((Control)(object)this).Page, ((object)this).GetType(), text, "\r\n\r\nvar ChartCallers = {};\r\n\r\nChartCallers.RenderEfficientFrontierChart = function(args)\r\n{\r\n" + ((Control)(object)this).Page.ClientScript.GetCallbackEventReference((Control)(object)this, "args", "ChartCallbackResults.OnUpdateEfficientFrontierChartSuccess", "ChartCallbackResults.OnUpdateEfficientFrontierChartFailure", useAsync: true) + "}\r\nChartCallers.RenderBubbleChart = function(args)\r\n{\r\n" + ((Control)(object)this).Page.ClientScript.GetCallbackEventReference((Control)(object)this, "args", "ChartCallbackResults.OnUpdateBubbleChartSuccess", "ChartCallbackResults.OnUpdateBubbleChartFailure", useAsync: true) + "}\r\nChartCallers.RenderStrategicBusinessAlignmentChart = function(args)\r\n{\r\n" + ((Control)(object)this).Page.ClientScript.GetCallbackEventReference((Control)(object)this, "args", "ChartCallbackResults.OnUpdateStrategicBusinessAlignmentChartSuccess", "ChartCallbackResults.OnUpdateStrategicBusinessAlignmentChartFailure", useAsync: true) + "}");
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

	protected void ClearPageErrors()
	{
		idError.Value = string.Empty;
	}

	private void AddClientIDReferences()
	{
		AddClientIDReference(idMetricsConstraints);
	}

	private void ReadAnalysisData()
	{
		dsAnalysis = new AnalysisDataSet();
		try
		{
			dsAnalysis = base.PjContext.PSI.PortfolioAnalysesWebService.ReadAnalysis(AnalysisUid);
			if (CostSolutionUid != Guid.Empty && dsAnalysis.AnalysisOptimizerSolutions.FindBySOLUTION_UID(CostSolutionUid) == null)
			{
				throw new ProjectServerUnauthorizedAccessException();
			}
			PageProp.Title = PJUtility.GetLocalizedString("OPTIMIZER_SPREADSHEET_PAGE_TITLE", dsAnalysis.Analysis[0].ANALYSIS_NAME);
			dsAnalysis.AnalysisOptimizerSolutions.DefaultView.Sort = dsAnalysis.AnalysisOptimizerSolutions.MOD_DATEColumn.ColumnName + " DESC";
			if (SolutionCount > 0)
			{
				temporarySolutionUid = base.PjContext.PSI.PWAWebService.OptimizerGetTemporaryOptimizerSolutionUid(AnalysisUid);
				if (CostSolutionUid == Guid.Empty)
				{
					CostSolutionUid = temporarySolutionUid;
					if (CostSolutionUid == Guid.Empty)
					{
						CostSolutionUid = ((AnalysisDataSet.AnalysisOptimizerSolutionsRow)dsAnalysis.AnalysisOptimizerSolutions.DefaultView[0].Row).SOLUTION_UID;
					}
				}
				if (!temporarySolutionUid.Equals(Guid.Empty))
				{
					properties.Solutions.Add(PJUtility.GetLocalizedString("OPTIMIZER_SPREADSHEET_SOLUTION_TEMPORARY_NAME"), temporarySolutionUid);
				}
				{
					foreach (DataRowView item in dsAnalysis.AnalysisOptimizerSolutions.DefaultView)
					{
						AnalysisDataSet.AnalysisOptimizerSolutionsRow analysisOptimizerSolutionsRow = item.Row as AnalysisDataSet.AnalysisOptimizerSolutionsRow;
						properties.Solutions.Add(analysisOptimizerSolutionsRow.SOLUTION_NAME, analysisOptimizerSolutionsRow.SOLUTION_UID);
					}
					return;
				}
			}
			base.PjContext.TryPSITag(1446234u, new StackFrame(0, fNeedFileInfo: true), delegate(PSI psi)
			{
				BaselineJobUidSolutionUid = psi.PWAWebService.OptimizerQueueCreateOptimizerSolutionJSON(AnalysisUid, Guid.Empty, PJUtility.GetLocalizedString("PORTFOLIO_ANALYSIS_BASELINE_SOLUTION_NAME"), new Guid[1] { HardConstraintUid }, null, null, useDependencies: true, reloadConstraints: false, isTemporary: false, isBaseline: true);
			}, delegate(PSI psi, PSClientError error)
			{
				PJUtility.SendTraceTag(1715038329u, ULSCat.msoulscat_PS_PortfolioStrategyOptimizer, ULSTraceLevel.High, "CostConstraintAnalysis.ReadAnalysisData: An unexpected exception occurred: {0}", error);
				StringBuilder stringBuilder = new StringBuilder();
				PSErrorInfo[] allErrors = error.GetAllErrors();
				foreach (PSErrorInfo pSErrorInfo in allErrors)
				{
					if (stringBuilder.Length != 0)
					{
						stringBuilder.Append(",");
					}
					stringBuilder.Append((int)pSErrorInfo.ErrId);
				}
				idError.Value = stringBuilder.ToString();
			}, () => false);
		}
		catch (Exception ex)
		{
			PJUtility.SendTraceTag(1715038512u, ULSCat.msoulscat_PS_PortfolioStrategyOptimizer, ULSTraceLevel.High, "CostConstraintAnalysis.ReadAnalysisData: An unexpected exception occurred: {0}", ex);
			throw;
		}
	}

	private void InitPropertyManager()
	{
		string text = AnalysisUid.ToString().ToUpperInvariant();
		DataSet persistedValues = PJContext.Current.PSI.PWAWebService.AdminGetUserWebpartProperties(text);
		properties = new CostConstraintAnalysisPropertyGroup();
		propertyManager = new PropertyManager();
		propertyManager.Init(null, properties, persistedValues, text);
	}

	protected void InitJSGrid()
	{
		ScriptLink.RegisterScriptAfterUI((Page)(object)this, PJUtility.PWALibraryPath("CustomFieldWidget.js"), false, false);
		SolutionGrid.JSControllerClassName = "PJ.SolutionJSGrid";
		SolutionGrid.ShowLoadingIndicator = false;
	}

	private string CreateForcedTree()
	{
		return new PlannerOptimizerHelpers(dsAnalysis).CreateForcedTree(base.PjContext, properties.DecisionColumnBackgrounds);
	}
}
