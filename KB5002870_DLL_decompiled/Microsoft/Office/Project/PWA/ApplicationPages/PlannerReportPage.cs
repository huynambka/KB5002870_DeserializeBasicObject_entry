using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Security.Permissions;
using System.Web.UI;
using Microsoft.Office.Project.PWA.CommonControls;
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
public class PlannerReportPage : AnalysisChartPage
{
	private class ResourceConstraintReportPropertyGroup : PortfolioStrategyPagePropertyGroup
	{
	}

	protected JSGrid _SolutionGrid;

	protected PageProperty PageProp;

	protected CMFields metrics;

	protected CMFields constraints;

	private ResourceConstraintReportPropertyGroup properties;

	private PropertyManager propertyManager;

	private PlannerReqAvailPage.ResourceConstraintFilterGroup filterProperties;

	private PropertyManager filterPropertyManager;

	private AnalysisDataSet dsAnalysis;

	private IDictionary<string, object> _initializationParams;

	protected string SerializedPropertyManager => Serializer.Shared.SerializeToJson((object)propertyManager);

	protected string FilterSerializedPropertyManager => Serializer.Shared.SerializeToJson((object)filterPropertyManager);

	protected Guid AnalysisUid { get; private set; }

	protected Guid CostSolutionUid { get; private set; }

	protected Guid ResourceSolutionUid { get; private set; }

	protected int ReportType { get; private set; }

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
			return PageGuid.PlannerReport;
		}
	}

	protected bool PrioritizeUsingCustomFields => dsAnalysis.Analysis[0].PRIORITIZATION_TYPE == 1;

	public override void PJWebPage_OnLoad(EventArgs e)
	{
		ScriptLink.RegisterScriptAfterUI((Page)(object)this, PJUtility.PWAResxFile(new string[1] { "PortfolioAnalysisDashboard" }), false, false);
		ScriptLink.RegisterScriptAfterUI((Page)(object)this, PJUtility.PWALibraryPath("PortfolioAnalysis.js"), false, false);
		ProcessParameters();
		ReadAnalysisData();
		PageDescription = PJUtility.GetLocalizedString("PAGE_DESCRIPTION_RESOURCECONSTRAINTREPORT");
		PJContext.Current.RibbonScriptManager.ClientIDs.Add("RibbonReady");
		InitRibbon(RibbonTab.Ribbon_Tabs_ResourceConstraintAnalysis_Home, new RibbonTab[2]
		{
			RibbonTab.Ribbon_Tabs_ResourceConstraintAnalysis_Home,
			RibbonTab.Ribbon_Tabs_ResourceConstraintAnalysis_Options
		}, null);
		InitJSGrid();
		InitConstraintsMetrics();
		InitPropertyManager();
		RegisterCallbackFunctions();
		LogUserEngagement("ResourceConstraintReport");
	}

	protected override void RegisterCallbackFunctions()
	{
		string text = "CallChartServer";
		SPPageContentManager.RegisterClientScriptBlock(((Control)(object)this).Page, ((object)this).GetType(), text, "\r\n\r\nvar ChartCallers = {};\r\n\r\nChartCallers.RenderEfficientFrontierChart = function(args)\r\n{\r\n" + ((Control)(object)this).Page.ClientScript.GetCallbackEventReference((Control)(object)this, "args", "ChartCallbackResults.OnUpdateEfficientFrontierChartSuccess", "ChartCallbackResults.OnUpdateEfficientFrontierChartFailure", useAsync: true) + "}");
	}

	private void ProcessParameters()
	{
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		AnalysisUid = GetQSGuid("analysisUid");
		CostSolutionUid = GetQSGuid("costSolutionUid");
		ResourceSolutionUid = GetQSGuid("resourceSolutionUid");
		if (AnalysisUid == Guid.Empty || CostSolutionUid == Guid.Empty || ResourceSolutionUid == Guid.Empty)
		{
			throw new SPException(PJUtility.GetLocalizedString("SHARED_ERRMSG_GENERALREQUESTINVALIDPARAMETER"));
		}
		try
		{
			string qS = GetQS("ReportType");
			if (!string.IsNullOrEmpty(qS))
			{
				ReportType = Convert.ToInt32(qS, CultureInfo.InvariantCulture);
			}
		}
		catch (Exception)
		{
			throw new SPException(PJUtility.GetLocalizedString("GENERAL_ERROR_PAGE_LOAD_FAILURE"));
		}
	}

	protected void InitJSGrid()
	{
		_SolutionGrid.JSControllerClassName = "PJ.SolutionJSGrid";
		_SolutionGrid.IncludeGanttJavaScript = false;
		_SolutionGrid.ShowLoadingIndicator = false;
		_SolutionGrid.JsInitObject = InitializationParams;
	}

	private void InitConstraintsMetrics()
	{
		constraints.AddField(Planner.ConstraintUidAdditResCost.ToString(), PJUtility.GetLocalizedString("PLANNER_SPREADSHEET_ADDITIONAL_RESOURCES"), 0.0);
	}

	private void ReadAnalysisData()
	{
		dsAnalysis = base.PjContext.PSI.PortfolioAnalysesWebService.ReadAnalysis(AnalysisUid);
		PageProp.Title = string.Format(PJUtility.GetLocalizedString("PLANNER_SPREADSHEET_PAGE_TITLE"), dsAnalysis.Analysis[0].ANALYSIS_NAME);
	}

	private void InitPropertyManager()
	{
		string text = AnalysisUid.ToString().ToUpperInvariant();
		DataSet persistedValues = PJContext.Current.PSI.PWAWebService.AdminGetUserWebpartProperties(text);
		properties = new ResourceConstraintReportPropertyGroup();
		propertyManager = new PropertyManager();
		propertyManager.Init(null, properties, persistedValues, text);
		text = PlannerReqAvailPage.ResourceConstraintFilterGroup.GetKey(AnalysisUid);
		persistedValues = PJContext.Current.PSI.PWAWebService.AdminGetUserWebpartProperties(text);
		filterProperties = new PlannerReqAvailPage.ResourceConstraintFilterGroup();
		filterPropertyManager = new PropertyManager();
		filterPropertyManager.Init(null, filterProperties, persistedValues, text);
	}
}
