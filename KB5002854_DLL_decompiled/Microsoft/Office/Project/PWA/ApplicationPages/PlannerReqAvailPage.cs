using System;
using System.Collections.Generic;
using System.Data;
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
public class PlannerReqAvailPage : AnalysisChartPage
{
	private class ResourceConstraintReqAvailPropertyGroup : PortfolioStrategyPagePropertyGroup
	{
		[PWAProperty(PersistenceType.IfChanged)]
		public bool IsHighlightDeficit { get; set; }
	}

	internal class ResourceConstraintFilterGroup : IPropertyGroup
	{
		[PWAProperty(PersistenceType.Always)]
		public string projUids { get; set; }

		[PWAProperty(PersistenceType.Always)]
		public string roleUids { get; set; }

		[PWAProperty(PersistenceType.Always)]
		public string startDate { get; set; }

		[PWAProperty(PersistenceType.Always)]
		public string endDate { get; set; }

		public ResourceConstraintFilterGroup()
		{
			projUids = (roleUids = (startDate = (endDate = string.Empty)));
		}

		public static string GetKey(Guid analysisUid)
		{
			return analysisUid.ToString().ToUpperInvariant();
		}
	}

	protected JSGrid availGrid;

	protected JSGrid reqGrid;

	protected PageProperty PageProp;

	protected CMFields metrics;

	protected CMFields constraints;

	private AnalysisDataSet dsAnalysis;

	private ResourceConstraintReqAvailPropertyGroup properties;

	private PropertyManager propertyManager;

	private ResourceConstraintFilterGroup filterProperties;

	private PropertyManager filterPropertyManager;

	private Guid[] projUids;

	private IDictionary<string, object> _initializationParams;

	internal override ClientApi? JsApiType => ClientApi.ResourceConstraintReqAvail;

	protected Guid AnalysisUid { get; private set; }

	protected Guid CostSolutionUid { get; private set; }

	protected Guid ResourceSolutionUid { get; private set; }

	protected string SerializedPropertyManager => Serializer.Shared.SerializeToJson((object)propertyManager);

	protected string FilterSerializedPropertyManager => Serializer.Shared.SerializeToJson((object)filterPropertyManager);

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
		PageDescription = PJUtility.GetLocalizedString("PAGE_DESCRIPTION_RESOURCECONSTRAINTREQAVAIL");
		ScriptLink.RegisterScriptAfterUI((Page)(object)this, PJUtility.PWAResxFile(new string[1] { "PortfolioAnalysisDashboard" }), false, false);
		ScriptLink.RegisterScriptAfterUI((Page)(object)this, PJUtility.PWALibraryPath("PortfolioAnalysis.js"), false, false);
		ProcessParameters();
		InitPropertyManager();
		ReadAnalysisData();
		PJContext.Current.RibbonScriptManager.ClientIDs.Add("RibbonReady");
		InitRibbon(RibbonTab.Ribbon_Tabs_ResourceConstraintAnalysis_Home, new RibbonTab[2]
		{
			RibbonTab.Ribbon_Tabs_ResourceConstraintAnalysis_Home,
			RibbonTab.Ribbon_Tabs_ResourceConstraintAnalysis_Options
		}, null);
		InitJSGrid();
		InitConstraintsMetrics();
		RegisterCallbackFunctions();
		LogUserEngagement("ResourceConstraintReqAvail");
	}

	protected override void RegisterCallbackFunctions()
	{
		string text = "CallChartServer";
		SPPageContentManager.RegisterClientScriptBlock(((Control)(object)this).Page, ((object)this).GetType(), text, "\r\n\r\nvar ChartCallers = {};\r\n\r\nChartCallers.RenderEfficientFrontierChart = function(args)\r\n{\r\n" + ((Control)(object)this).Page.ClientScript.GetCallbackEventReference((Control)(object)this, "args", "ChartCallbackResults.OnUpdateEfficientFrontierChartSuccess", "ChartCallbackResults.OnUpdateEfficientFrontierChartFailure", useAsync: true) + "}");
	}

	private void ProcessParameters()
	{
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		AnalysisUid = GetQSGuid("analysisUid");
		CostSolutionUid = GetQSGuid("costSolutionUid");
		ResourceSolutionUid = GetQSGuid("resourceSolutionUid");
		if (AnalysisUid == Guid.Empty || CostSolutionUid == Guid.Empty || ResourceSolutionUid == Guid.Empty)
		{
			throw new SPException(PJUtility.GetLocalizedString("SHARED_ERRMSG_GENERALREQUESTINVALIDPARAMETER"));
		}
	}

	protected void InitJSGrid()
	{
		availGrid.JSControllerClassName = "PJ.SolutionJSGrid";
		availGrid.IncludeGanttJavaScript = false;
		availGrid.ShowLoadingIndicator = false;
		availGrid.JsInitObject = InitializationParams;
		reqGrid.JSControllerClassName = "PJ.ReqJSGrid";
		reqGrid.IncludeGanttJavaScript = false;
		reqGrid.JsInitObject = InitializationParams;
		reqGrid.ShowLoadingIndicator = false;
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
		properties = new ResourceConstraintReqAvailPropertyGroup();
		propertyManager = new PropertyManager();
		propertyManager.Init(null, properties, persistedValues, text);
		text = ResourceConstraintFilterGroup.GetKey(AnalysisUid);
		persistedValues = PJContext.Current.PSI.PWAWebService.AdminGetUserWebpartProperties(text);
		filterProperties = new ResourceConstraintFilterGroup();
		filterPropertyManager = new PropertyManager();
		filterPropertyManager.Init(null, filterProperties, persistedValues, text);
	}
}
