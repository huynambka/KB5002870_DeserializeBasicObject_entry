using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Security.Permissions;
using System.Threading;
using System.Web;
using System.Web.Services.Protocols;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Microsoft.Office.Project.Conversion;
using Microsoft.Office.Project.PWA.CommonControls;
using Microsoft.Office.Project.PWA.GridStructs;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Project.PWA.ApplicationPages;

[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
public class CompareSolutionsPage : PJDlgPage
{
	public enum ParamType
	{
		Analysis,
		OptimizerSolution
	}

	public enum Status
	{
		OptimizerIn,
		OptimizerOut,
		PlannerIn,
		PlannerOut,
		ForcedIn,
		ForcedOut
	}

	private class ExportExcelOverride : ExportExcel
	{
		public ExportExcelOverride(string fileName)
			: base(fileName)
		{
		}

		public override void OverrideCellProperties(XmlGridRow row, XmlGridColumn col, ref string cellstyle, ref string cellhref, ref string datatype, ref string data)
		{
			if (col.ID.StartsWith("SOLUTION") && !string.IsNullOrEmpty(data))
			{
				data = GetCellTextAndColor(data, out var _);
			}
		}
	}

	protected XmlGrid idProjectsGrid;

	protected XmlGrid idMCGrid;

	protected HtmlInputHidden idError;

	protected Guid parentUid;

	protected ParamType parentType;

	protected Label idMetricsTitle;

	protected Label idProjectsTitle;

	protected Label idChartTitle;

	protected Label idPageDescription;

	protected Literal projectChartContainer;

	protected HtmlInputHidden idOperation;

	private DataTable projectsDataSource;

	private DataTable mcDataSource;

	private Dictionary<Guid, string> solutionsDict = new Dictionary<Guid, string>();

	private Dictionary<Guid, DateTime> solutionsCreationDates = new Dictionary<Guid, DateTime>();

	private Dictionary<Guid, string> constraints = new Dictionary<Guid, string>();

	private Dictionary<Guid, string> metrics = new Dictionary<Guid, string>();

	private OptimizerSolutionDataSet alloptimizersolutionsds;

	private PlannerSolutionDataSet allplannerolutionsds;

	private OptimizerMetricValue[] metricValues;

	private Guid analysisUid;

	private Guid solutionUid;

	private TextConverter tc = new TextConverter(PJContext.Current);

	private static Guid plannerConstraintCostGuid = new Guid(0u, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0);

	private static Guid plannerConstraintFTEGuid = new Guid(1u, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0);

	public override Guid PageUID
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			return PageGuid.CompareSolutions;
		}
	}

	public override void PJDlgPage_OnLoad(EventArgs e)
	{
		AddClientIdReferences();
		ProcessParameters();
		try
		{
			tc.SetCurrency(PJContext.Current.ServerCurrency);
			tc.Cost.MultiplierEnabled = false;
			LoadInitialData();
			SetupProjectsDataSource();
			SetupMCDataSource();
			LoadMainData();
			InitControls();
			InitGrid();
			if (((Page)(object)this).IsPostBack && idOperation.Value == "ExportExcel")
			{
				ExportExcel exportExcel = new ExportExcelOverride("CompareSolutions");
				exportExcel.RenderMultipleGrids(((Page)(object)this).Response, new List<KeyValuePair<string, XmlGrid>>
				{
					new KeyValuePair<string, XmlGrid>(PJUtility.GetLocalizedString("OPTIMIZER_COMPSOL_PAGE_METRICS_TITLE"), idMCGrid),
					new KeyValuePair<string, XmlGrid>(PJUtility.GetLocalizedString("OPTIMIZER_COMPSOL_PAGE_PROJECTS_TITLE"), idProjectsGrid)
				});
			}
		}
		catch (SoapException e2)
		{
			PSClientError pSClientError = new PSClientError(e2);
			if (pSClientError.HasErrors)
			{
				PSErrorInfo[] allErrors = pSClientError.GetAllErrors();
				for (int i = 0; i < allErrors.Length; i++)
				{
					HtmlInputHidden htmlInputHidden = idError;
					htmlInputHidden.Value = htmlInputHidden.Value + (int)allErrors[i].ErrId + ",";
				}
			}
		}
		LogUserEngagement("ComparePortfolioSelectionScenarios");
	}

	private void AddClientIdReferences()
	{
		AddClientIDReference(idError);
		AddClientIDReference(idOperation);
		AddClientIDReference(idChartTitle);
		AddClientIDReference(idMetricsTitle);
		AddClientIDReference(idProjectsTitle);
		AddClientIDReference(idPageDescription);
	}

	private void InitControls()
	{
		if (((Control)(object)this).Page.IsPostBack)
		{
			return;
		}
		string stringID = ((parentType == ParamType.Analysis) ? "OPTIMIZER_SPREADSHEET_CHART_TITLE_EFFICIENTFRONTIER" : "PLANNER_CHART_SCENARIO_CHART");
		idPageDescription.Text = HttpUtility.HtmlEncode(PJUtility.GetLocalizedString("OPTIMIZER_COMPSOL_PAGE_DESC_OPT"));
		idChartTitle.Text = HttpUtility.HtmlEncode(PJUtility.GetLocalizedString(stringID));
		idMetricsTitle.Text = HttpUtility.HtmlEncode(PJUtility.GetLocalizedString("OPTIMIZER_COMPSOL_PAGE_METRICS_TITLE"));
		idProjectsTitle.Text = HttpUtility.HtmlEncode(PJUtility.GetLocalizedString("OPTIMIZER_COMPSOL_PAGE_PROJECTS_TITLE"));
		if (ContainsMixedConstraintTypes())
		{
			DisplayChartError(PJUtility.GetLocalizedString("PLANNER_CHART_SCENARIO_CHART_MIXED_CONSTRAINTS_ERROR_MESSAGE"));
			return;
		}
		try
		{
			InitializeChart();
		}
		catch (FileNotFoundException)
		{
			DisplayChartError(PJUtility.GetLocalizedString("PROJECT_CHART_GENERIC_ERROR_MESSAGE"));
		}
	}

	private bool ContainsMixedConstraintTypes()
	{
		if (allplannerolutionsds != null)
		{
			return (from dr in allplannerolutionsds.Solutions.Rows.OfType<PlannerSolutionDataSet.SolutionsRow>()
				select dr.CONSTRAINT_TYPE).Distinct().Count() > 1;
		}
		return false;
	}

	private void DisplayChartError(string message)
	{
		projectChartContainer.Text = PJUtility.FormatString("<span style=\"width:300px;\" class=\"ms-error\">{0}</span>", SPHttpUtility.HtmlEncode(message));
	}

	private void InitializeChart()
	{
		EfficientFrontierChart efficientFrontierChart;
		if (parentType == ParamType.Analysis)
		{
			Guid temporarySolutionUid = base.PjContext.PSI.PWAWebService.OptimizerGetTemporaryOptimizerSolutionUid(analysisUid);
			efficientFrontierChart = new EfficientFrontierChart(analysisUid, solutionUid, temporarySolutionUid, EfficientFrontierChart.ChartMode.Optimizer);
		}
		else
		{
			efficientFrontierChart = new EfficientFrontierChart(parentUid, solutionUid, solutionUid, EfficientFrontierChart.ChartMode.Planner);
		}
		((WebControl)(object)efficientFrontierChart).Width = new Unit(300);
		((WebControl)(object)efficientFrontierChart).Height = new Unit(400);
		try
		{
			efficientFrontierChart.UpdateImage();
			projectChartContainer.Text = efficientFrontierChart.RenderContents();
		}
		catch (ProjectChartException ex)
		{
			DisplayChartError(ex.Message);
		}
		catch (Exception ex2)
		{
			PJUtility.SendTraceTag(1714971491u, ULSCat.msoulscat_PS_ProjectWebAccess, ULSTraceLevel.High, "Compare Portfolio Selection Scenarios: An exception occurred while preparing the Efficient Frontier Chart: {0}", ex2);
			DisplayChartError(PJUtility.GetLocalizedString("PROJECT_CHART_GENERIC_ERROR_MESSAGE"));
		}
	}

	private void ProcessParameters()
	{
		//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			string qS = GetQS("parentUid");
			parentUid = new Guid(qS);
			string qS2 = GetQS("parentType");
			parentType = (ParamType)Convert.ToInt32(qS2, CultureInfo.InvariantCulture);
			if (parentType != ParamType.Analysis && parentType != ParamType.OptimizerSolution)
			{
				throw new FormatException(qS2);
			}
			string qS3 = GetQS("solutionUid");
			solutionUid = new Guid(qS3);
			if (parentUid == Guid.Empty || solutionUid == Guid.Empty)
			{
				throw new SPException(PJUtility.GetLocalizedString("GENERAL_ERROR_INVALID_FORM_DATA"));
			}
		}
		catch (FormatException ex)
		{
			PJUtility.SendTraceTag(7172387u, ULSCat.msoulscat_PS_PortfolioStrategyOptimizer, ULSTraceLevel.High, "ComparePortfolioSelectionScenarios.ProcessParameters: An unexpected exception occurred: {0}", ex);
			throw new SPException(PJUtility.GetLocalizedString("GENERAL_ERROR_PAGE_LOAD_FAILURE"));
		}
	}

	private void SetupProjectsDataSource()
	{
		projectsDataSource = new DataTable("Projects");
		projectsDataSource.Locale = Thread.CurrentThread.CurrentCulture;
		projectsDataSource.Columns.Add("UID", typeof(Guid));
		projectsDataSource.Columns.Add("NAME", typeof(string));
		projectsDataSource.Columns.Add("PRIORITY", typeof(double));
		foreach (KeyValuePair<Guid, string> item in solutionsDict)
		{
			projectsDataSource.Columns.Add("SOLUTION" + item.Key.ToString(), typeof(string));
		}
		projectsDataSource.PrimaryKey = new DataColumn[1] { projectsDataSource.Columns["UID"] };
	}

	private void SetupMCDataSource()
	{
		mcDataSource = new DataTable("Solutions");
		mcDataSource.Locale = Thread.CurrentThread.CurrentCulture;
		mcDataSource.Columns.Add("UID", typeof(Guid));
		mcDataSource.Columns.Add("NAME", typeof(string));
		mcDataSource.Columns.Add("CREATED_DATE", typeof(DateTime));
		foreach (Guid key in metrics.Keys)
		{
			mcDataSource.Columns.Add("METRIC" + key.ToString(), typeof(string));
		}
		foreach (Guid key2 in constraints.Keys)
		{
			mcDataSource.Columns.Add("CONSTRAINT" + key2.ToString(), typeof(decimal));
		}
		mcDataSource.PrimaryKey = new DataColumn[1] { mcDataSource.Columns["UID"] };
	}

	private void LoadInitialData()
	{
		if (parentType == ParamType.Analysis)
		{
			LoadInitialDataFromAnalysis(parentUid);
		}
		else
		{
			LoadInitialDataFromOptimizerSolution(parentUid);
		}
	}

	private void LoadMainData()
	{
		if (parentType == ParamType.Analysis)
		{
			foreach (KeyValuePair<Guid, string> item in solutionsDict)
			{
				OptimizerSolutionDataSet.SolutionProjectsRow[] array = alloptimizersolutionsds.SolutionProjects.Select("SOLUTION_UID = '" + item.Key.ToString() + "'") as OptimizerSolutionDataSet.SolutionProjectsRow[];
				SetMCDataSourceValue(item.Key, "NAME", item.Value);
				SetMCDataSourceValue(item.Key, "CREATED_DATE", solutionsCreationDates[item.Key]);
				OptimizerMetricValue[] array2 = metricValues;
				foreach (OptimizerMetricValue optimizerMetricValue in array2)
				{
					if (optimizerMetricValue.SolutionUID.Equals(item.Key))
					{
						SetMCDataSourceValue(item.Key, "METRIC" + optimizerMetricValue.MetricUID.ToString(), GetFormattedGridValue(optimizerMetricValue.MetricUID, optimizerMetricValue.value, array.Length));
					}
				}
				OptimizerSolutionDataSet.SolutionConstraintsRow[] array3 = alloptimizersolutionsds.SolutionConstraints.Select("SOLUTION_UID = '" + item.Key.ToString() + "'") as OptimizerSolutionDataSet.SolutionConstraintsRow[];
				OptimizerSolutionDataSet.SolutionConstraintsRow[] array4 = array3;
				foreach (OptimizerSolutionDataSet.SolutionConstraintsRow solutionConstraintsRow in array4)
				{
					SetMCDataSourceValue(item.Key, "CONSTRAINT" + solutionConstraintsRow.MD_PROP_UID, solutionConstraintsRow.MAX_VALUE);
				}
				OptimizerSolutionDataSet.SolutionProjectsRow[] array5 = array;
				foreach (OptimizerSolutionDataSet.SolutionProjectsRow solutionProjectsRow in array5)
				{
					SetProjectsDataSourceValue(solutionProjectsRow.PROJ_UID, "NAME", solutionProjectsRow.IsPROJ_NAMENull() ? PJUtility.GetLocalizedString("OPTIMIZER_SHARED_TAG_DELETED_PROJECT") : solutionProjectsRow.PROJ_NAME);
					SetProjectsDataSourceValue(solutionProjectsRow.PROJ_UID, "PRIORITY", 100.0 * solutionProjectsRow.PRIORITY);
					SetProjectsDataSourceValue(solutionProjectsRow.PROJ_UID, "SOLUTION" + item.Key.ToString(), GetFormattedGridValue(solutionProjectsRow.PROJ_UID, GetProjectStatus(solutionProjectsRow), null));
				}
			}
			return;
		}
		foreach (KeyValuePair<Guid, string> item2 in solutionsDict)
		{
			PlannerSolutionDataSet.SolutionProjectsRow[] array6 = allplannerolutionsds.SolutionProjects.Select("SOLUTION_UID = '" + item2.Key.ToString() + "'") as PlannerSolutionDataSet.SolutionProjectsRow[];
			SetMCDataSourceValue(item2.Key, "NAME", item2.Value);
			SetMCDataSourceValue(item2.Key, "CREATED_DATE", solutionsCreationDates[item2.Key]);
			OptimizerMetricValue[] array7 = metricValues;
			foreach (OptimizerMetricValue optimizerMetricValue2 in array7)
			{
				if (optimizerMetricValue2.SolutionUID.Equals(item2.Key))
				{
					SetMCDataSourceValue(item2.Key, "METRIC" + optimizerMetricValue2.MetricUID.ToString(), GetFormattedGridValue(optimizerMetricValue2.MetricUID, optimizerMetricValue2.value, array6.Length));
				}
			}
			PlannerSolutionDataSet.SolutionsRow solutionsRow = allplannerolutionsds.Solutions.FindBySOLUTION_UID(item2.Key);
			if (solutionsRow.CONSTRAINT_TYPE == 0)
			{
				SetMCDataSourceValue(item2.Key, "CONSTRAINT" + plannerConstraintCostGuid.ToString(), solutionsRow.CONSTRAINT_VALUE);
			}
			else
			{
				SetMCDataSourceValue(item2.Key, "CONSTRAINT" + plannerConstraintFTEGuid.ToString(), solutionsRow.CONSTRAINT_VALUE);
			}
			PlannerSolutionDataSet.SolutionProjectsRow[] array8 = array6;
			foreach (PlannerSolutionDataSet.SolutionProjectsRow solutionProjectsRow2 in array8)
			{
				SetProjectsDataSourceValue(solutionProjectsRow2.PROJ_UID, "NAME", solutionProjectsRow2.IsPROJ_NAMENull() ? PJUtility.GetLocalizedString("OPTIMIZER_SHARED_TAG_DELETED_PROJECT") : solutionProjectsRow2.PROJ_NAME);
				SetProjectsDataSourceValue(solutionProjectsRow2.PROJ_UID, "PRIORITY", 100.0 * solutionProjectsRow2.PRIORITY);
				SetProjectsDataSourceValue(solutionProjectsRow2.PROJ_UID, "SOLUTION" + item2.Key.ToString(), GetFormattedGridValue(solutionProjectsRow2.PROJ_UID, GetProjectStatus(solutionProjectsRow2), null));
			}
		}
	}

	private string GetProjectStatus(DataRow solutionProjectRow)
	{
		byte b = Convert.ToByte(solutionProjectRow["FORCE_STATUS"], CultureInfo.InvariantCulture);
		byte b2 = Convert.ToByte(solutionProjectRow["STATUS"], CultureInfo.InvariantCulture);
		string text = (solutionProjectRow.IsNull("FORCE_ALIAS_LT_VALUE_FULL") ? string.Empty : solutionProjectRow["FORCE_ALIAS_LT_VALUE_FULL"].ToString());
		return b switch
		{
			2 => (parentType != ParamType.Analysis) ? ((byte)((b2 == 1) ? 2 : 3)) : ((b2 != 1) ? ((byte)1) : ((byte)0)), 
			0 => 4, 
			_ => 5, 
		} + text;
	}

	public string GetFormattedGridValue(Guid rowUid, object value, object value2)
	{
		if (rowUid == Optimizer.MetricUidProjectsSelected)
		{
			return string.Format(CultureInfo.CurrentCulture, PJUtility.GetLocalizedString("OPTIMIZER_COMPSOL_METRIC_FMT1"), new object[2]
			{
				tc.Number.ToString(value),
				tc.Number.ToString(value2)
			});
		}
		if (rowUid == Optimizer.MetricUidStrategicValue)
		{
			return tc.Percent.ToString(100.0 * (double)value);
		}
		if (rowUid == Planner.MetricUidAdditionalResourcesCost)
		{
			return tc.Cost.ToString(value);
		}
		if (rowUid == Planner.MetricUidAdditionalResourcesFTE)
		{
			return tc.Number.ToString(value);
		}
		return value.ToString();
	}

	private void LoadInitialDataFromAnalysis(Guid parentUid)
	{
		analysisUid = parentUid;
		alloptimizersolutionsds = base.PjContext.PSI.PWAWebService.OptimizerReadOptimizerSolutions(analysisUid, null);
		if (alloptimizersolutionsds.Solution.Count == 0)
		{
			return;
		}
		foreach (OptimizerSolutionDataSet.SolutionRow item in alloptimizersolutionsds.Solution)
		{
			solutionsDict.Add(item.SOLUTION_UID, item.SOLUTION_NAME);
			solutionsCreationDates.Add(item.SOLUTION_UID, item.CREATED_DATE);
		}
		Guid[] array = new Guid[solutionsDict.Count];
		solutionsDict.Keys.CopyTo(array, 0);
		metricValues = base.PjContext.PSI.PWAWebService.OptimizerReadMetricsValuesForOptimizerSolutions(analysisUid, array);
		OptimizerMetricValue[] array2 = metricValues;
		foreach (OptimizerMetricValue optimizerMetricValue in array2)
		{
			if (!metrics.ContainsKey(optimizerMetricValue.MetricUID))
			{
				metrics.Add(optimizerMetricValue.MetricUID, optimizerMetricValue.Name);
			}
		}
		foreach (OptimizerSolutionDataSet.SolutionConstraintsRow solutionConstraint in alloptimizersolutionsds.SolutionConstraints)
		{
			if (!constraints.ContainsKey(solutionConstraint.MD_PROP_UID))
			{
				constraints.Add(solutionConstraint.MD_PROP_UID, solutionConstraint.IsMD_PROP_NAMENull() ? PJUtility.GetLocalizedString("OPTIMIZER_SHARED_TAG_DELETED_FIELD") : solutionConstraint.MD_PROP_NAME);
			}
		}
	}

	private void LoadInitialDataFromOptimizerSolution(Guid optimizerSolutionUid)
	{
		allplannerolutionsds = base.PjContext.PSI.PWAWebService.PlannerReadSolutions(optimizerSolutionUid, null);
		if (allplannerolutionsds.Solutions.Count == 0)
		{
			return;
		}
		foreach (PlannerSolutionDataSet.SolutionsRow solution in allplannerolutionsds.Solutions)
		{
			solutionsDict.Add(solution.SOLUTION_UID, solution.SOLUTION_NAME);
			solutionsCreationDates.Add(solution.SOLUTION_UID, solution.CREATED_DATE);
		}
		analysisUid = allplannerolutionsds.Solutions[0].ANALYSIS_UID;
		Guid[] array = new Guid[solutionsDict.Count];
		solutionsDict.Keys.CopyTo(array, 0);
		metricValues = base.PjContext.PSI.PWAWebService.OptimizerReadMetricsValuesForPlannerSolutions(analysisUid, array);
		OptimizerMetricValue[] array2 = metricValues;
		foreach (OptimizerMetricValue optimizerMetricValue in array2)
		{
			if (!metrics.ContainsKey(optimizerMetricValue.MetricUID))
			{
				metrics.Add(optimizerMetricValue.MetricUID, optimizerMetricValue.Name);
			}
		}
		constraints.Add(plannerConstraintCostGuid, PJUtility.GetLocalizedString("OPTIMIZER_COMPSOL_PAGE_ADDITIONAL_COST"));
		constraints.Add(plannerConstraintFTEGuid, PJUtility.GetLocalizedString("OPTIMIZER_COMPSOL_PAGE_ADDITIONAL_FTE"));
	}

	private static void ColDecision_OnBeforeInitCell(XmlGridColumn sender, XmlGridColumnEventArgs args)
	{
		if (args.DataValue.Length != 0)
		{
			args.Cell.Text = GetCellTextAndColor(args.DataValue, out var scolor);
			args.Cell.ForeColor = Color.Black;
			args.Cell.Style.Value += $";background-color:{scolor}";
			args.Cell.HorizontalAlign = HorizontalAlign.Center;
			args.Cancel = true;
		}
	}

	public static string GetCellTextAndColor(string decisionAndReason, out string scolor)
	{
		byte b = Convert.ToByte(decisionAndReason.Substring(0, 1), CultureInfo.InvariantCulture);
		scolor = string.Empty;
		string result = null;
		try
		{
			switch ((Status)b)
			{
			case Status.ForcedIn:
				scolor = Optimizer.Colors.ForceInBackground;
				result = PJUtility.GetLocalizedString("OPTIMIZER_SHARED_STATUS_OPT_FIN");
				break;
			case Status.ForcedOut:
				scolor = Optimizer.Colors.ForceOutBackground;
				result = PJUtility.GetLocalizedString("OPTIMIZER_SHARED_STATUS_OPT_FOUT");
				break;
			case Status.OptimizerIn:
				scolor = Optimizer.Colors.StatusInBackground;
				result = PJUtility.GetLocalizedString("OPTIMIZER_SHARED_STATUS_OPT_IN");
				break;
			case Status.OptimizerOut:
				scolor = Optimizer.Colors.StatusOutBackground;
				result = PJUtility.GetLocalizedString("OPTIMIZER_SHARED_STATUS_OPT_OUT");
				break;
			case Status.PlannerIn:
				scolor = Optimizer.Colors.StatusInBackground;
				result = PJUtility.GetLocalizedString("OPTIMIZER_SHARED_STATUS_PLN_IN");
				break;
			case Status.PlannerOut:
				scolor = Optimizer.Colors.StatusOutBackground;
				result = PJUtility.GetLocalizedString("OPTIMIZER_SHARED_STATUS_PLN_OUT");
				break;
			}
			if (decisionAndReason.Length > 1)
			{
				result = decisionAndReason.Substring(1);
			}
		}
		catch (FormatException)
		{
			return string.Empty;
		}
		return result;
	}

	private void InitGrid()
	{
		if (!((Control)(object)this).Page.IsPostBack)
		{
			idProjectsGrid.GridStructure = GetProjectsGridStruct();
			idMCGrid.GridStructure = GetMCGridStruct();
		}
		FormatCostColumns(idMCGrid.GridStructure);
		idMCGrid.HeaderStyle.Height = new Unit(22);
		idMCGrid.AllowPaging = false;
		idMCGrid.ShowHeader = true;
		idMCGrid.DataSource = new XmlGridBinding(mcDataSource, idMCGrid.GridStructure);
		idMCGrid.AllowSorting = false;
		idMCGrid.DataBind();
		idProjectsGrid.HeaderStyle.Height = new Unit(22);
		idProjectsGrid.PagerStyle.Mode = PagerMode.NumericPages;
		idProjectsGrid.AllowPaging = true;
		idProjectsGrid.ShowHeader = true;
		idProjectsGrid.DataSource = new XmlGridBinding(projectsDataSource, idProjectsGrid.GridStructure);
		idProjectsGrid.AllowSorting = true;
		idProjectsGrid.DataBind();
	}

	private XmlGridStructure GetProjectsGridStruct()
	{
		XmlGridStructure xmlGridStructure = new XmlGridStructure();
		XmlGridTextColumn value = new XmlGridTextColumn("NAME", PJUtility.GetLocalizedString("OPTIMIZER_COMPSOL_GRID_HEADER_PROJECTS"), "NAME", editable: false, base.PjContext);
		XmlGridNumericColumn xmlGridNumericColumn = new XmlGridNumericColumn("PRIORITY", PJUtility.GetLocalizedString("OPTIMIZER_COMPSOL_GRID_HEADER_PRIORITY"), "PRIORITY", editable: false, ConversionType.PercentWithDecimals, base.PjContext);
		xmlGridNumericColumn.ItemStyle.HorizontalAlign = HorizontalAlign.Right;
		xmlGridNumericColumn.HeaderStyle.HorizontalAlign = HorizontalAlign.Center;
		xmlGridStructure.Columns.Add(value);
		xmlGridStructure.Columns.Add(xmlGridNumericColumn);
		SortedDictionary<string, XmlGridTextColumn> sortedDictionary = new SortedDictionary<string, XmlGridTextColumn>();
		foreach (KeyValuePair<Guid, string> item in solutionsDict)
		{
			string title = HttpUtility.HtmlEncode(PJUtility.SafeTruncateStringWithElipse(item.Value, 20));
			string headerTooltip = HttpUtility.HtmlEncode(item.Value);
			XmlGridTextColumn xmlGridTextColumn = new XmlGridTextColumn("SOLUTION" + item.Key.ToString(), title, "SOLUTION" + item.Key.ToString(), editable: false, base.PjContext);
			xmlGridTextColumn.HeaderTooltip = headerTooltip;
			xmlGridTextColumn.OnBeforeInitCell += ColDecision_OnBeforeInitCell;
			sortedDictionary.Add(item.Value, xmlGridTextColumn);
		}
		foreach (XmlGridTextColumn value2 in sortedDictionary.Values)
		{
			xmlGridStructure.Columns.Add(value2);
		}
		xmlGridStructure.SelectionType = XmlGridSelection.None;
		xmlGridStructure.KeyColumn = "UID";
		xmlGridStructure.AddSortColumn("PRIORITY", ListSortDirection.Descending);
		xmlGridStructure.AddSortColumn("NAME", ListSortDirection.Ascending);
		xmlGridStructure.FixedLayout = false;
		return xmlGridStructure;
	}

	private XmlGridStructure GetMCGridStruct()
	{
		XmlGridStructure xmlGridStructure = new XmlGridStructure();
		XmlGridTextColumn value = new XmlGridTextColumn("NAME", PJUtility.GetLocalizedString("OPTIMIZER_COMPSOL_GRID_HEADER_METRICS"), "NAME", editable: false, base.PjContext);
		xmlGridStructure.Columns.Add(value);
		foreach (KeyValuePair<Guid, string> metric in metrics)
		{
			XmlGridTextColumn xmlGridTextColumn = new XmlGridTextColumn("METRIC" + metric.Key.ToString(), HttpUtility.HtmlEncode(metric.Value), "METRIC" + metric.Key.ToString(), editable: false, base.PjContext);
			xmlGridTextColumn.ItemStyle.HorizontalAlign = HorizontalAlign.Right;
			xmlGridTextColumn.HeaderStyle.HorizontalAlign = HorizontalAlign.Center;
			xmlGridStructure.Columns.Add(xmlGridTextColumn);
		}
		if (parentType == ParamType.OptimizerSolution)
		{
			XmlGridNumericColumn xmlGridNumericColumn = new XmlGridNumericColumn("CONSTRAINT" + plannerConstraintCostGuid.ToString(), HttpUtility.HtmlEncode(constraints[plannerConstraintCostGuid]), "CONSTRAINT" + plannerConstraintCostGuid.ToString(), editable: false, ConversionType.Cost, base.PjContext);
			xmlGridNumericColumn.ItemStyle.HorizontalAlign = HorizontalAlign.Right;
			xmlGridNumericColumn.HeaderStyle.HorizontalAlign = HorizontalAlign.Center;
			xmlGridStructure.Columns.Add(xmlGridNumericColumn);
			constraints.Remove(plannerConstraintCostGuid);
			xmlGridNumericColumn = new XmlGridNumericColumn("CONSTRAINT" + plannerConstraintFTEGuid.ToString(), HttpUtility.HtmlEncode(constraints[plannerConstraintFTEGuid]), "CONSTRAINT" + plannerConstraintFTEGuid.ToString(), editable: false, ConversionType.Double, base.PjContext);
			xmlGridNumericColumn.ItemStyle.HorizontalAlign = HorizontalAlign.Right;
			xmlGridNumericColumn.HeaderStyle.HorizontalAlign = HorizontalAlign.Center;
			xmlGridStructure.Columns.Add(xmlGridNumericColumn);
			constraints.Remove(plannerConstraintFTEGuid);
		}
		if (constraints.Count != 0)
		{
			Guid[] md_prop_uids = new List<Guid>(constraints.Keys).ToArray();
			CustomFieldDataSet customFieldDataSet = base.PjContext.PSI.CustomFieldsWebService.ReadCustomFieldsByMdPropUids2(md_prop_uids, autoCheckOut: false);
			foreach (KeyValuePair<Guid, string> constraint in constraints)
			{
				CustomFieldDataSet.CustomFieldsRow customFieldsRow = customFieldDataSet.CustomFields.FindByMD_PROP_UID(constraint.Key);
				ConversionType datatype = ((customFieldsRow != null && customFieldsRow.MD_PROP_TYPE_ENUM == 9) ? ConversionType.Cost : ConversionType.Double);
				XmlGridNumericColumn xmlGridNumericColumn2 = new XmlGridNumericColumn("CONSTRAINT" + constraint.Key.ToString(), HttpUtility.HtmlEncode(constraint.Value), "CONSTRAINT" + constraint.Key.ToString(), editable: false, datatype, base.PjContext);
				xmlGridNumericColumn2.ItemStyle.HorizontalAlign = HorizontalAlign.Right;
				xmlGridNumericColumn2.HeaderStyle.HorizontalAlign = HorizontalAlign.Center;
				xmlGridStructure.Columns.Add(xmlGridNumericColumn2);
			}
		}
		xmlGridStructure.SelectionType = XmlGridSelection.None;
		xmlGridStructure.KeyColumn = "UID";
		xmlGridStructure.AddSortColumn("NAME", ListSortDirection.Ascending);
		xmlGridStructure.FixedLayout = false;
		return xmlGridStructure;
	}

	private static void FormatCostColumns(XmlGridStructure gridStructure)
	{
		for (int i = 0; i < gridStructure.Columns.Count; i++)
		{
			XmlGridColumn xmlGridColumn = gridStructure.Columns[i];
			if (xmlGridColumn is XmlGridNumericColumn && ((XmlGridNumericColumn)xmlGridColumn).ConvType == ConversionType.Cost)
			{
				xmlGridColumn.TextConv.SetCurrency(PJContext.Current.ServerCurrency);
				xmlGridColumn.TextConv.Cost.MultiplierEnabled = false;
			}
		}
	}

	private static void SetDataSourceValue(ref DataTable dataSource, Guid rowUid, string colName, object colValue)
	{
		DataRow dataRow = dataSource.Rows.Find(rowUid);
		if (dataRow == null)
		{
			dataRow = dataSource.NewRow();
			dataRow["UID"] = rowUid;
			dataRow[colName] = colValue;
			dataSource.Rows.Add(dataRow);
		}
		else
		{
			dataRow[colName] = colValue;
		}
	}

	private void SetProjectsDataSourceValue(Guid rowUid, string colName, object colValue)
	{
		SetDataSourceValue(ref projectsDataSource, rowUid, colName, colValue);
	}

	private void SetMCDataSourceValue(Guid rowUid, string colName, object colValue)
	{
		SetDataSourceValue(ref mcDataSource, rowUid, colName, colValue);
	}
}
