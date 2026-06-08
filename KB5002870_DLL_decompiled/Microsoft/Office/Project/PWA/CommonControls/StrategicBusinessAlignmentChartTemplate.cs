using System;
using System.Collections.Generic;
using System.Drawing;
using System.Web.UI.DataVisualization.Charting;
using Microsoft.Office.Project.Conversion;

namespace Microsoft.Office.Project.PWA.CommonControls;

public class StrategicBusinessAlignmentChartTemplate : ProjectChart.IChartTemplate
{
	private const int ExactDataSeries = 2;

	public const string PrimaryConstraintDataSeriesName = "PrimaryConstraint";

	public const string DriverPriorityDataSeriesName = "DriverPriority";

	private const int MaxLabelLength = 10;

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

	public StrategicBusinessAlignmentChartTemplate()
	{
		textConverter = new TextConverter(PJContext.Current);
	}

	public void Prepare(Chart chartInstance, IDictionary<string, ProjectChart.DataSeries> series)
	{
		if (chartInstance == null)
		{
			throw new ArgumentNullException("chartInstance", "A null Chart object was passed to the Strategic Business Alignment Chart Template");
		}
		ValidateSeries(series);
		chartInstance.BorderSkin.SkinStyle = BorderSkinStyle.None;
		chartInstance.RenderType = RenderType.ImageTag;
		chartInstance.IsSoftShadows = true;
		chartInstance.Customize += CustomizeChart;
		ChartArea chartArea = new ChartArea("Strategic Business Alignment");
		chartArea.AxisX.MajorGrid.Enabled = false;
		chartArea.AxisX.IsLabelAutoFit = true;
		chartArea.AxisY.MajorGrid.LineColor = Color.GhostWhite;
		chartArea.AxisY.LabelStyle.Format = "P0";
		chartArea.AxisY.IsReversed = PJContext.Current.IsLanguageCultureRightToLeft;
		chartInstance.ChartAreas.Add(chartArea);
		Legend legend = new Legend();
		legend.Docking = Docking.Bottom;
		legend.Enabled = true;
		legend.Alignment = StringAlignment.Center;
		chartInstance.Legends.Add(legend);
		AddDriverImportanceSeries(chartInstance, series["DriverPriority"]);
		AddPrimaryConstraintSeries(chartInstance, series["PrimaryConstraint"]);
	}

	private void CustomizeChart(object sender, EventArgs e)
	{
		Chart chart = (Chart)sender;
		ChartArea chartArea = chart.ChartAreas[0];
		if (chartArea.AxisY.Maximum > 1.0)
		{
			chartArea.AxisY.Maximum = 1.0;
		}
		foreach (CustomLabel customLabel in chartArea.AxisX.CustomLabels)
		{
			if (string.IsNullOrEmpty(customLabel.ToolTip))
			{
				customLabel.ToolTip = customLabel.Text;
			}
			if (customLabel.Text.Length > 10)
			{
				customLabel.Text = PJUtility.SafeTruncateStringWithElipse(customLabel.Text, 10);
			}
		}
	}

	private void AddDriverImportanceSeries(Chart chartInstance, ProjectChart.DataSeries dataSeries)
	{
		Series series = new Series(dataSeries.Name);
		series.LegendText = dataSeries.Label;
		series.ChartType = SeriesChartType.Bar;
		series.BackGradientStyle = GradientStyle.DiagonalRight;
		series.Color = ColorTranslator.FromHtml("#00ADEE");
		series.BackSecondaryColor = ColorTranslator.FromHtml("#5BD2FF");
		series.BorderColor = ColorTranslator.FromHtml("#0081B2");
		series.BorderWidth = 2;
		series.ShadowColor = Color.LightGray;
		series.ShadowOffset = 2;
		ProjectChart.DataPoint[] data = dataSeries.GetData();
		foreach (ProjectChart.DataPoint dataPoint in data)
		{
			DataPoint dataPoint2 = new DataPoint((double)dataPoint.XValue, dataPoint.YValue);
			dataPoint2.AxisLabel = dataPoint.Label;
			dataPoint2.ToolTip = textConverter.ToString(ConversionType.Percent, dataPoint.YValue * 100.0);
			series.Points.Add(dataPoint2);
		}
		chartInstance.Series.Add(series);
	}

	private void AddPrimaryConstraintSeries(Chart chartInstance, ProjectChart.DataSeries dataSeries)
	{
		Series series = new Series(dataSeries.Name);
		series.LegendText = dataSeries.Label;
		series.ChartType = SeriesChartType.Bar;
		series.BackGradientStyle = GradientStyle.DiagonalRight;
		series.Color = ColorTranslator.FromHtml("#0072BC");
		series.BackSecondaryColor = ColorTranslator.FromHtml("#00558D");
		series.BorderColor = ColorTranslator.FromHtml("#00395E");
		series.BorderWidth = 2;
		series.ShadowColor = Color.LightGray;
		series.ShadowOffset = 2;
		ProjectChart.DataPoint[] data = dataSeries.GetData();
		foreach (ProjectChart.DataPoint dataPoint in data)
		{
			DataPoint dataPoint2 = new DataPoint((double)dataPoint.XValue, dataPoint.YValue);
			dataPoint2.ToolTip = textConverter.ToString(ConversionType.Percent, dataPoint.YValue * 100.0);
			series.Points.Add(dataPoint2);
		}
		chartInstance.Series.Add(series);
	}

	private static void ValidateSeries(IDictionary<string, ProjectChart.DataSeries> series)
	{
		if (series == null || series.Count == 0)
		{
			throw new InvalidOperationException("You cannot render a chart without any series.");
		}
		if (series.Count != 2)
		{
			throw new InvalidOperationException(string.Format(null, "Strategic business alignment chart needs {0} data series: business drivers priorities and reversed cost constraint values.", new object[1] { 2 }));
		}
		if (!series.TryGetValue("PrimaryConstraint", out var value))
		{
			throw new InvalidOperationException(string.Format(null, "Missing series {0}.", new object[1] { "PrimaryConstraint" }));
		}
		if (!series.TryGetValue("DriverPriority", out var value2))
		{
			throw new InvalidOperationException(string.Format(null, "Missing series {0}.", new object[1] { "DriverPriority" }));
		}
		ProjectChart.DataPoint[] data = value.GetData();
		ProjectChart.DataPoint[] data2 = value2.GetData();
		if (data == null || data.Length == 0)
		{
			throw new InvalidOperationException(string.Format(null, "Data series {0} has no data points.", new object[1] { value.Label }));
		}
		if (data2 == null || data2.Length == 0)
		{
			throw new InvalidOperationException(string.Format(null, "Data series {0} has no data points.", new object[1] { value2.Label }));
		}
		if (data.Length != data2.Length)
		{
			throw new InvalidOperationException("All series need to have the same number of data points.");
		}
		for (int i = 0; i < data.Length; i++)
		{
			if (!data[i].Label.Equals(data2[i].Label))
			{
				throw new InvalidOperationException(string.Format(null, "Different label for the same data point in different series, at index.", new object[1] { i }));
			}
		}
	}
}
