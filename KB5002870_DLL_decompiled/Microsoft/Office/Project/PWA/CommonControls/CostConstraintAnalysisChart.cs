using System;
using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Schema;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Project.PWA.CommonControls;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class CostConstraintAnalysisChart : ProjectChart
{
	private Guid solutionUid;

	public CostConstraintAnalysisChart()
	{
		base.Template = new CostConstraintAnalysisChartTemplate();
	}

	public CostConstraintAnalysisChart(Guid solUid)
	{
		base.Template = new CostConstraintAnalysisChartTemplate();
		solutionUid = solUid;
	}

	public override void UpdateImage()
	{
		ClearImage();
		try
		{
			AddCostConstraintAnalysisSeries();
		}
		catch (ProjectChartException)
		{
			ClearImage();
			throw;
		}
		catch (Exception ex2)
		{
			ClearImage();
			PJUtility.SendTraceTag(1668691054u, ULSCat.msoulscat_PS_ProjectWebAccess, ULSTraceLevel.Medium, "CostConstraintAnalysisChart.UpdateImage: An unexpected error occurred: {0}", ex2);
			throw new ProjectChartException(PJUtility.GetLocalizedString("PROJECT_CHART_GENERIC_ERROR_MESSAGE"), ex2);
		}
		base.UpdateImage();
	}

	private void AddCostConstraintAnalysisSeries()
	{
		OptimizerSolutionDataSet optimizerSolutionDataSet = PJContext.Current.PSI.PortfolioAnalysesWebService.ReadOptimizerSolution(solutionUid);
		((CostConstraintAnalysisChartTemplate)base.Template).Title = string.Format(null, PJUtility.GetLocalizedString("OPTIMIZER_CHART_COSTCONSTRAINTANALYSIS_TITLE"), new object[2]
		{
			optimizerSolutionDataSet.Solution[0].ANALYSIS_NAME,
			optimizerSolutionDataSet.Solution[0].SOLUTION_NAME
		});
		Guid guid = Guid.Empty;
		string xAxisLabel = string.Empty;
		bool flag = false;
		foreach (OptimizerSolutionDataSet.SolutionConstraintsRow row in optimizerSolutionDataSet.SolutionConstraints.Rows)
		{
			if (row.MD_PROP_POS == 0)
			{
				guid = row.MD_PROP_UID;
				flag = row.IsMD_PROP_NAMENull();
				xAxisLabel = (flag ? PJUtility.GetLocalizedString("OPTIMIZER_SHARED_TAG_DELETED_FIELD") : row.MD_PROP_NAME);
				break;
			}
		}
		((CostConstraintAnalysisChartTemplate)base.Template).XAxisLabel = xAxisLabel;
		((CostConstraintAnalysisChartTemplate)base.Template).YAxisLabel = PJUtility.GetLocalizedString("OPTIMIZER_CHART_COSTCONSTRAINTANALYSIS_PROJECTPRIORITY_LABEL");
		if (!flag)
		{
			CustomFieldDataSet customFieldDataSet = PJContext.Current.PSI.CustomFieldsWebService.ReadCustomFieldsByMdPropUids2(new Guid[1] { guid }, autoCheckOut: false);
			if (customFieldDataSet != null && customFieldDataSet.CustomFields != null && customFieldDataSet.CustomFields.Count > 0 && customFieldDataSet.CustomFields[0].MD_PROP_TYPE_ENUM == 9)
			{
				((CostConstraintAnalysisChartTemplate)base.Template).IsXAxisCostBased = true;
			}
		}
		List<DataPoint> list = new List<DataPoint>();
		List<DataPoint> list2 = new List<DataPoint>();
		List<DataPoint> list3 = new List<DataPoint>();
		List<DataPoint> list4 = new List<DataPoint>();
		foreach (OptimizerSolutionDataSet.SolutionProjectsRow row2 in optimizerSolutionDataSet.SolutionProjects.Rows)
		{
			OptimizerSolutionDataSet.SolutionConstraintValuesRow solutionConstraintValuesRow = optimizerSolutionDataSet.SolutionConstraintValues.FindBySOLUTION_UIDMD_PROP_UIDPROJ_UID(solutionUid, guid, row2.PROJ_UID);
			double xValue = ((solutionConstraintValuesRow != null) ? ((double)solutionConstraintValuesRow.NUM_VALUE) : 0.0);
			string label = (row2.IsPROJ_NAMENull() ? PJUtility.GetLocalizedString("OPTIMIZER_SHARED_TAG_DELETED_PROJECT") : row2.PROJ_NAME);
			DataPoint item = new DataPoint(label, xValue, row2.PRIORITY);
			switch (row2.FORCE_STATUS)
			{
			case 0:
				list3.Add(item);
				continue;
			case 1:
				list4.Add(item);
				continue;
			}
			if (row2.STATUS == 1)
			{
				list.Add(item);
			}
			else
			{
				list2.Add(item);
			}
		}
		DataSeries dataSeries = new DataSeries("SelectedProjects", PJUtility.GetLocalizedString("OPTIMIZER_CHART_COSTCONSTRAINTANALYSIS_SERIES_SELECTEDPROJECTS_LABEL"), list.ToArray());
		AddSeries(dataSeries);
		DataSeries dataSeries2 = new DataSeries("UnelectedProjects", PJUtility.GetLocalizedString("OPTIMIZER_CHART_COSTCONSTRAINTANALYSIS_SERIES_UNSELECTEDPROJECTS_LABEL"), list2.ToArray());
		AddSeries(dataSeries2);
		DataSeries dataSeries3 = new DataSeries("ForcedInProjects", PJUtility.GetLocalizedString("OPTIMIZER_CHART_COSTCONSTRAINTANALYSIS_SERIES_FORCEDINPROJECTS_LABEL"), list3.ToArray());
		AddSeries(dataSeries3);
		DataSeries dataSeries4 = new DataSeries("ForcedOutProjects", PJUtility.GetLocalizedString("OPTIMIZER_CHART_COSTCONSTRAINTANALYSIS_SERIES_FORCEDOUTPROJECTS_LABEL"), list4.ToArray());
		AddSeries(dataSeries4);
	}
}
