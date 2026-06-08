using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Security.Permissions;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Project.PWA.CommonControls;

public class EfficientFrontierChart : ProjectChart
{
	public enum ChartMode
	{
		Optimizer,
		Planner
	}

	private Guid analysisUid;

	private Guid solutionUid;

	private Guid temporarySolutionUid;

	private ChartMode chartMode;

	private List<DataPoint> savedSnapshotsDataPoints = new List<DataPoint>();

	private List<DataPoint> currentSnapshotDataPoints = new List<DataPoint>();

	private List<DataPoint> efficientFrontierDataPoints = new List<DataPoint>();

	public EfficientFrontierChart()
	{
		chartMode = ChartMode.Optimizer;
		base.Template = new EfficientFrontierChartTemplate(chartMode);
	}

	public EfficientFrontierChart(Guid analysisUid, Guid solutionUid, Guid temporarySolutionUid, ChartMode chartMode)
	{
		this.analysisUid = analysisUid;
		this.solutionUid = solutionUid;
		this.temporarySolutionUid = temporarySolutionUid;
		this.chartMode = chartMode;
		base.Template = new EfficientFrontierChartTemplate(chartMode);
	}

	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public override void UpdateImage()
	{
		ClearImage();
		if (analysisUid == Guid.Empty)
		{
			throw ProjectChart.CreateSafeException("Efficient frontier chart error: An Analysis UID was not specified.");
		}
		if (solutionUid == Guid.Empty)
		{
			throw ProjectChart.CreateSafeException("Efficient frontier chart error. A Portfolio Selection Scenario UID was not specified.");
		}
		try
		{
			switch (chartMode)
			{
			case ChartMode.Optimizer:
				AddSeriesForOptimizer();
				break;
			case ChartMode.Planner:
				AddSeriesForPlanner();
				break;
			default:
				throw ProjectChart.CreateSafeException(string.Format(CultureInfo.CurrentCulture, "Efficient frontier chart error: An unknown Chart Mode ({0}) was found.", new object[1] { chartMode }));
			}
			AddSeriesToTemplate();
		}
		catch (ProjectChartException)
		{
			ClearImage();
			throw;
		}
		catch (Exception ex2)
		{
			ClearImage();
			PJUtility.SendTraceTag(1668691055u, ULSCat.msoulscat_PS_ProjectWebAccess, ULSTraceLevel.Medium, "EfficitionFrontierChart.UpdateImage: An unexpected error occurred: {0}", ex2);
			throw new ProjectChartException(PJUtility.GetLocalizedString("PROJECT_CHART_GENERIC_ERROR_MESSAGE"), ex2);
		}
		base.UpdateImage();
	}

	private void AddSeriesToTemplate()
	{
		AddSolutionSeriesToTemplate();
		if (chartMode != ChartMode.Planner)
		{
			AddEfficientFrontierSeriesToTemplate();
		}
	}

	private void AddSolutionSeriesToTemplate()
	{
		DataSeries dataSeries = new DataSeries("SavedSnapshots", PJUtility.GetLocalizedString("OPTIMIZER_CHART_EFFICIENTFRONTIER_SAVED_SELECTIONS"), savedSnapshotsDataPoints.ToArray());
		AddSeries(dataSeries);
		DataSeries dataSeries2 = new DataSeries("CurrentSnapshot", PJUtility.GetLocalizedString("OPTIMIZER_CHART_EFFICIENTFRONTIER_CURRENT_SELECTION"), currentSnapshotDataPoints.ToArray());
		AddSeries(dataSeries2);
	}

	private void AddEfficientFrontierSeriesToTemplate()
	{
		DataSeries dataSeries = new DataSeries("EfficientFrontier", PJUtility.GetLocalizedString("OPTIMIZER_CHART_EFFICIENTFRONTIER_EFFICIENT_FRONTIER"), efficientFrontierDataPoints.ToArray());
		AddSeries(dataSeries);
	}

	private void AddSeriesForOptimizer()
	{
		OptimizerSolutionDataSet optimizerSolutionDataSet = PJContext.Current.PSI.PWAWebService.OptimizerReadEfficientFrontier(analysisUid, solutionUid);
		((EfficientFrontierChartTemplate)base.Template).Title = string.Format(CultureInfo.CurrentCulture, PJUtility.GetLocalizedString("OPTIMIZER_CHART_EFFICIENTFRONTIER_TITLE"), new object[1] { optimizerSolutionDataSet.Solution[0].ANALYSIS_NAME });
		((EfficientFrontierChartTemplate)base.Template).HorizontalAxisTitle = (optimizerSolutionDataSet.Solution[0].IsHARD_CONSTRAINT_CF_NAMENull() ? PJUtility.GetLocalizedString("OPTIMIZER_SHARED_TAG_DELETED_FIELD") : optimizerSolutionDataSet.Solution[0].HARD_CONSTRAINT_CF_NAME);
		if (!optimizerSolutionDataSet.Solution[0].IsHARD_CONSTRAINT_CF_NAMENull())
		{
			CustomFieldDataSet customFieldDataSet = PJContext.Current.PSI.CustomFieldsWebService.ReadCustomFieldsByMdPropUids2(new Guid[1] { optimizerSolutionDataSet.Solution[0].HARD_CONSTRAINT_CF_UID }, autoCheckOut: false);
			if (customFieldDataSet != null && customFieldDataSet.CustomFields != null && customFieldDataSet.CustomFields.Count > 0 && customFieldDataSet.CustomFields[0].MD_PROP_TYPE_ENUM == 9)
			{
				((EfficientFrontierChartTemplate)base.Template).IsCostPrimaryConstraint = true;
			}
		}
		foreach (OptimizerSolutionDataSet.SolutionRow row in optimizerSolutionDataSet.Solution.Rows)
		{
			string sOLUTION_NAME = row.SOLUTION_NAME;
			decimal tOTAL_HARD_CONSTRAINT_VALUE = row.TOTAL_HARD_CONSTRAINT_VALUE;
			decimal tOTAL_PRIORITY_VALUE = row.TOTAL_PRIORITY_VALUE;
			DataPoint item = new DataPoint(sOLUTION_NAME, (double)tOTAL_HARD_CONSTRAINT_VALUE, (double)tOTAL_PRIORITY_VALUE);
			if (row.SOLUTION_UID == solutionUid)
			{
				currentSnapshotDataPoints.Add(item);
			}
			if (row.SOLUTION_UID != temporarySolutionUid)
			{
				savedSnapshotsDataPoints.Add(item);
			}
		}
		foreach (OptimizerSolutionDataSet.SolutionEfficientFrontierRow row2 in optimizerSolutionDataSet.SolutionEfficientFrontier.Rows)
		{
			DataPoint item2 = new DataPoint(null, (double)row2.X_VALUE, (double)row2.Y_VALUE);
			efficientFrontierDataPoints.Add(item2);
		}
	}

	private void AddSeriesForPlanner()
	{
		PlannerSolutionDataSet plannerSolutionDataSet = PJContext.Current.PSI.PWAWebService.OptimizerReadPlannerEfficientFrontier(analysisUid, solutionUid);
		bool flag = plannerSolutionDataSet.Solutions[0].CONSTRAINT_TYPE == 0;
		((EfficientFrontierChartTemplate)base.Template).Title = string.Format(CultureInfo.CurrentCulture, PJUtility.GetLocalizedString("PLANNER_CHART_SCENARIO_CHART_TITLE"), new object[1] { plannerSolutionDataSet.Solutions[0].OPTIMIZER_SOLUTION_NAME });
		((EfficientFrontierChartTemplate)base.Template).HorizontalAxisTitle = PJUtility.GetLocalizedString("PLANNER_SPREADSHEET_ADDITIONAL_RESOURCES");
		((EfficientFrontierChartTemplate)base.Template).IsCostPrimaryConstraint = flag;
		if (!flag)
		{
			plannerSolutionDataSet.Solutions.Rows.OfType<PlannerSolutionDataSet.SolutionsRow>().Apply(delegate(PlannerSolutionDataSet.SolutionsRow dr)
			{
				dr.CONSTRAINT_VALUE /= 600m;
			});
		}
		foreach (PlannerSolutionDataSet.SolutionsRow row in plannerSolutionDataSet.Solutions.Rows)
		{
			DataPoint item = new DataPoint(row.SOLUTION_NAME, (double)row.CONSTRAINT_VALUE, (double)row.TOTAL_PRIORITY_VALUE);
			if (row.SOLUTION_UID == solutionUid)
			{
				currentSnapshotDataPoints.Add(item);
			}
			if (row.SOLUTION_UID != temporarySolutionUid)
			{
				savedSnapshotsDataPoints.Add(item);
			}
		}
	}
}
