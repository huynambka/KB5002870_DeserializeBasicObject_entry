using System;
using System.Security.Permissions;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Schema;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Project.PWA.CommonControls;

public class StrategicBusinessAlignmentChart : ProjectChart
{
	private Guid solutionUid;

	public StrategicBusinessAlignmentChart()
	{
		base.Template = new StrategicBusinessAlignmentChartTemplate();
	}

	public StrategicBusinessAlignmentChart(Guid solUid)
	{
		base.Template = new StrategicBusinessAlignmentChartTemplate();
		solutionUid = solUid;
	}

	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public override void UpdateImage()
	{
		ClearImage();
		try
		{
			AddStrategicBusinessAlignmentSeries();
		}
		catch (ProjectChartException)
		{
			ClearImage();
			throw;
		}
		catch (Exception ex2)
		{
			ClearImage();
			PJUtility.SendTraceTag(1668691056u, ULSCat.msoulscat_PS_ProjectWebAccess, ULSTraceLevel.Medium, "StrategicBusinessAlignmentChart.UpdateImage: An unexpected error occurred: {0}", ex2);
			throw new ProjectChartException(PJUtility.GetLocalizedString("PROJECT_CHART_GENERIC_ERROR_MESSAGE"), ex2);
		}
		base.UpdateImage();
	}

	private void AddStrategicBusinessAlignmentSeries()
	{
		OptimizerSolutionDataSet optimizerSolutionDataSet = PJContext.Current.PSI.PortfolioAnalysesWebService.ReadOptimizerSolution(solutionUid);
		((StrategicBusinessAlignmentChartTemplate)base.Template).Title = string.Format(null, PJUtility.GetLocalizedString("OPTIMIZER_CHART_STRATEGICBUSINESSALIGNMENT_TITLE"), new object[2]
		{
			optimizerSolutionDataSet.Solution[0].ANALYSIS_NAME,
			optimizerSolutionDataSet.Solution[0].SOLUTION_NAME
		});
		DataPoint[] array = new DataPoint[optimizerSolutionDataSet.SolutionStrategicAlignment.Rows.Count];
		DataPoint[] array2 = new DataPoint[optimizerSolutionDataSet.SolutionStrategicAlignment.Rows.Count];
		decimal num = 0m;
		foreach (OptimizerSolutionDataSet.SolutionStrategicAlignmentRow row in optimizerSolutionDataSet.SolutionStrategicAlignment.Rows)
		{
			num += row.REVERSE_VALUE;
		}
		int num2 = 0;
		for (int num3 = optimizerSolutionDataSet.SolutionStrategicAlignment.Count - 1; num3 >= 0; num3--)
		{
			OptimizerSolutionDataSet.SolutionStrategicAlignmentRow solutionStrategicAlignmentRow2 = optimizerSolutionDataSet.SolutionStrategicAlignment.Rows[num3] as OptimizerSolutionDataSet.SolutionStrategicAlignmentRow;
			array[num3] = new DataPoint(solutionStrategicAlignmentRow2.DRIVER_NAME, num2, (num != 0m) ? ((double)(solutionStrategicAlignmentRow2.REVERSE_VALUE / num)) : 0.0);
			array2[num3] = new DataPoint(solutionStrategicAlignmentRow2.DRIVER_NAME, num2, solutionStrategicAlignmentRow2.DRIVER_PRIORITY);
			num2++;
		}
		string label = string.Empty;
		foreach (OptimizerSolutionDataSet.SolutionConstraintsRow row2 in optimizerSolutionDataSet.SolutionConstraints.Rows)
		{
			if (row2.MD_PROP_POS == 0)
			{
				label = (row2.IsMD_PROP_NAMENull() ? PJUtility.GetLocalizedString("OPTIMIZER_SHARED_TAG_DELETED_FIELD") : row2.MD_PROP_NAME);
				break;
			}
		}
		AddSeries(new DataSeries("PrimaryConstraint", label, array));
		string localizedString = PJUtility.GetLocalizedString("OPTIMIZER_CHART_STRATEGICBUSINESSALIGNMENT_DRIVERPRIORITY_LABEL");
		AddSeries(new DataSeries("DriverPriority", localizedString, array2));
	}
}
