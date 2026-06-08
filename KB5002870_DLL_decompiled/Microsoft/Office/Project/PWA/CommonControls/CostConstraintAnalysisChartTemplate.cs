using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Web.UI.DataVisualization.Charting;
using Microsoft.Office.Project.Conversion;

namespace Microsoft.Office.Project.PWA.CommonControls;

public class CostConstraintAnalysisChartTemplate : ProjectChart.IChartTemplate
{
	private const int MaxDataSeries = 4;

	public const string SelectedProjectsDataSeriesName = "SelectedProjects";

	public const string UnselectedProjectsDataSeriesName = "UnelectedProjects";

	public const string ForcedInProjectsDataSeriesName = "ForcedInProjects";

	public const string ForcedOutProjectsDataSeriesName = "ForcedOutProjects";

	private string title;

	private TextConverter textConverter;

	public string Title
	{
		get
		{
			return title;
		}
		set
		{
			title = value;
		}
	}

	public string XAxisLabel { get; set; }

	public string YAxisLabel { get; set; }

	public bool IsXAxisCostBased { get; set; }

	public CostConstraintAnalysisChartTemplate()
	{
		textConverter = new TextConverter(PJContext.Current);
		textConverter.SetCurrency(PJContext.Current.ServerCurrency);
		textConverter.Cost.MultiplierEnabled = false;
	}

	public void Prepare(Chart chartInstance, IDictionary<string, ProjectChart.DataSeries> series)
	{
		if (chartInstance == null)
		{
			throw new ArgumentNullException("chartInstance", "A null Chart object was passed to the Cost Constraint Analysis Chart Template");
		}
		ValidateSeries(series);
		chartInstance.BorderSkin.SkinStyle = BorderSkinStyle.None;
		chartInstance.RenderType = RenderType.ImageTag;
		chartInstance.IsSoftShadows = true;
		chartInstance.Customize += CustomizeChart;
		ChartArea chartArea = new ChartArea("Cost Constraint Analysis");
		chartArea.AxisX.MajorGrid.LineColor = Color.GhostWhite;
		chartArea.AxisX.IsReversed = PJContext.Current.IsLanguageCultureRightToLeft;
		if (!string.IsNullOrEmpty(XAxisLabel))
		{
			chartArea.AxisX.Title = XAxisLabel;
		}
		chartArea.AxisY.MajorGrid.LineColor = Color.GhostWhite;
		chartArea.AxisY.Minimum = 0.0;
		if (!string.IsNullOrEmpty(YAxisLabel))
		{
			chartArea.AxisY.Title = YAxisLabel;
		}
		SetAxisFormats(chartArea, series.Values);
		chartInstance.ChartAreas.Add(chartArea);
		Legend legend = new Legend();
		legend.Docking = Docking.Bottom;
		legend.Enabled = true;
		legend.Alignment = StringAlignment.Center;
		chartInstance.Legends.Add(legend);
		chartInstance.CustomizeLegend += CustomizeLegend;
		AddScatterSeries(chartInstance, series["UnelectedProjects"], ColorTranslator.FromHtml("#F5F6F7"), ColorTranslator.FromHtml("#B0B8C0"), PJUtility.GetLocalizedString("OPTIMIZER_SHARED_STATUS_OPT_OUT"));
		AddScatterSeries(chartInstance, series["ForcedOutProjects"], ColorTranslator.FromHtml("#D9DDE1"), ColorTranslator.FromHtml("#6D7B88"), PJUtility.GetLocalizedString("OPTIMIZER_SHARED_STATUS_OPT_FOUT"));
		AddScatterSeries(chartInstance, series["SelectedProjects"], ColorTranslator.FromHtml("#C3D69B"), ColorTranslator.FromHtml("#288400"), PJUtility.GetLocalizedString("OPTIMIZER_SHARED_STATUS_OPT_IN"));
		AddScatterSeries(chartInstance, series["ForcedInProjects"], ColorTranslator.FromHtml("#77933C"), ColorTranslator.FromHtml("#1B5800"), PJUtility.GetLocalizedString("OPTIMIZER_SHARED_STATUS_OPT_FIN"));
	}

	private void SetAxisFormats(ChartArea chartArea, ICollection<ProjectChart.DataSeries> series)
	{
		double num = double.MinValue;
		double num2 = double.MaxValue;
		double num3 = double.MinValue;
		double num4 = double.MaxValue;
		foreach (ProjectChart.DataSeries item in series)
		{
			ProjectChart.DataPoint[] data = item.GetData();
			foreach (ProjectChart.DataPoint dataPoint in data)
			{
				if (dataPoint.XValue is double)
				{
					if ((double)dataPoint.XValue > num)
					{
						num = (double)dataPoint.XValue;
					}
					if ((double)dataPoint.XValue < num2)
					{
						num2 = (double)dataPoint.XValue;
					}
				}
				if (dataPoint.YValue > num3)
				{
					num3 = dataPoint.YValue;
				}
				if (dataPoint.YValue < num4)
				{
					num4 = dataPoint.YValue;
				}
			}
		}
		if (num - num2 >= 10.0)
		{
			chartArea.AxisX.LabelStyle.Format = (IsXAxisCostBased ? "C0" : "N0");
		}
		else
		{
			chartArea.AxisX.LabelStyle.Format = (IsXAxisCostBased ? "C" : "N");
		}
		chartArea.AxisY.LabelStyle.Format = ((num3 - num4 >= 0.1) ? "P0" : "P");
	}

	private void CustomizeChart(object sender, EventArgs e)
	{
		Chart chart = (Chart)sender;
		ChartArea chartArea = chart.ChartAreas[0];
		if (chartArea.AxisX.Minimum < 0.0)
		{
			chartArea.AxisX.Minimum = 0.0;
		}
	}

	private void CustomizeLegend(object sender, CustomizeLegendEventArgs e)
	{
		foreach (LegendItem legendItem in e.LegendItems)
		{
			legendItem.MarkerSize = 10;
		}
	}

	private void AddScatterSeries(Chart chartInstance, ProjectChart.DataSeries dataSeries, Color color, Color borderColor, string statusText)
	{
		Series series = new Series(dataSeries.Label);
		series.LegendText = dataSeries.Label;
		series.ChartType = SeriesChartType.Point;
		series.MarkerStyle = MarkerStyle.Circle;
		series.MarkerSize = 15;
		series.Color = color;
		series.BorderColor = borderColor;
		series.BorderWidth = 2;
		series.ShadowColor = Color.Gray;
		series.ShadowOffset = 1;
		series.IsXValueIndexed = false;
		bool flag = dataSeries.GetData().All((ProjectChart.DataPoint point) => (double)point.XValue == 0.0);
		double num = 1E-06;
		ProjectChart.DataPoint[] data = dataSeries.GetData();
		foreach (ProjectChart.DataPoint dataPoint in data)
		{
			DataPoint dataPoint2 = new DataPoint();
			dataPoint2.XValue = (flag ? num : ((double)dataPoint.XValue));
			dataPoint2.YValues = new double[1] { dataPoint.YValue };
			dataPoint2.ToolTip = BuildTooltipForProject(dataPoint, statusText);
			series.Points.Add(dataPoint2);
		}
		chartInstance.Series.Add(series);
	}

	private string BuildTooltipForProject(ProjectChart.DataPoint dataPoint, string statusText)
	{
		string text = textConverter.ToString(ConversionType.Percent, dataPoint.YValue * 100.0);
		string text2 = textConverter.ToString(IsXAxisCostBased ? ConversionType.Cost : ConversionType.Number, (double)dataPoint.XValue);
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(PJUtility.GetLocalizedString("SHARED_A_COLON_B", PJUtility.GetLocalizedString("OPTIMIZER_PRIORITIES_PROJECT_NAME"), dataPoint.Label));
		stringBuilder.Append("\n");
		stringBuilder.Append(PJUtility.GetLocalizedString("SHARED_A_COLON_B", PJUtility.GetLocalizedString("SHARED_STATUS_TEXT"), statusText));
		stringBuilder.Append("\n");
		stringBuilder.Append(PJUtility.GetLocalizedString("SHARED_A_COLON_B", PJUtility.GetLocalizedString("OPTIMIZER_PRIORITIES_PRIORITY"), text));
		stringBuilder.Append("\n");
		stringBuilder.Append(PJUtility.GetLocalizedString("SHARED_A_COLON_B", XAxisLabel, text2));
		return stringBuilder.ToString();
	}

	private static void ValidateSeries(IDictionary<string, ProjectChart.DataSeries> series)
	{
		if (series == null || series.Count == 0)
		{
			throw new InvalidOperationException("You cannot render a chart without any series.");
		}
		if (series.Count > 4)
		{
			throw new InvalidOperationException(string.Format(null, "Project bubble chart cannot have more than {0} data series: Selected, Unselected, Forced In and Forced Out projects.", new object[1] { 4 }));
		}
	}
}
