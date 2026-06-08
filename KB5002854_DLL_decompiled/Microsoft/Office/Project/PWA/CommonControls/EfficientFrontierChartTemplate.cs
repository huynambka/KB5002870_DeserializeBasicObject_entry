using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Web.UI.DataVisualization.Charting;
using Microsoft.Office.Project.Conversion;

namespace Microsoft.Office.Project.PWA.CommonControls;

public class EfficientFrontierChartTemplate : ProjectChart.IChartTemplate
{
	private const int MaxDataSeries = 3;

	private const int CurrentSnapshotExactDataPoints = 1;

	private const int EfficientFrontierExactDataPoints = 11;

	private const double AlmostZero = 1E-06;

	public const string SavedSnapshotsDataSeriesName = "SavedSnapshots";

	public const string CurrentSnapshotDataSeriesName = "CurrentSnapshot";

	public const string EfficientFrontierDataSeriesName = "EfficientFrontier";

	private string title;

	private TextConverter textConverter;

	private EfficientFrontierChart.ChartMode chartMode;

	public string HorizontalAxisTitle { get; set; }

	public bool IsCostPrimaryConstraint { get; set; }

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

	public EfficientFrontierChartTemplate(EfficientFrontierChart.ChartMode chartMode)
	{
		textConverter = new TextConverter(PJContext.Current);
		textConverter.SetCurrency(PJContext.Current.ServerCurrency);
		textConverter.Cost.MultiplierEnabled = false;
		this.chartMode = chartMode;
	}

	public void Prepare(Chart chartInstance, IDictionary<string, ProjectChart.DataSeries> series)
	{
		if (chartInstance == null)
		{
			throw new ArgumentNullException("chartInstance", "A null Chart object was passed to the Efficient Frontier Chart Template");
		}
		ValidateSeries(series);
		chartInstance.BorderSkin.SkinStyle = BorderSkinStyle.None;
		chartInstance.RenderType = RenderType.ImageTag;
		chartInstance.AntiAliasing = AntiAliasingStyles.All;
		chartInstance.IsSoftShadows = true;
		ChartArea chartArea = new ChartArea("Efficient Frontier");
		chartArea.AxisX.MajorGrid.Enabled = false;
		chartArea.AxisX.Title = HorizontalAxisTitle;
		chartArea.AxisX.Minimum = 0.0;
		chartArea.AxisX.IsReversed = PJContext.Current.IsLanguageCultureRightToLeft;
		chartArea.AxisX.LabelStyle.ForeColor = Color.Gray;
		chartArea.AxisX.LineColor = Color.LightGray;
		chartArea.AxisX.TitleForeColor = Color.Gray;
		chartArea.AxisX.MinorTickMark.LineColor = Color.Gray;
		chartArea.AxisX.MajorTickMark.LineColor = Color.Gray;
		chartArea.AxisX.LabelAutoFitMaxFontSize = 8;
		chartArea.AxisY.MajorGrid.LineColor = Color.GhostWhite;
		chartArea.AxisY.Title = PJUtility.GetLocalizedString("PLANNER_SPREADSHEET_STRATEGIC_VALUE");
		chartArea.AxisY.Maximum = 1.1;
		chartArea.AxisY.LabelStyle.ForeColor = Color.Gray;
		chartArea.AxisY.LineColor = Color.LightGray;
		chartArea.AxisY.TitleForeColor = Color.Gray;
		chartArea.AxisY.MinorTickMark.LineColor = Color.Gray;
		chartArea.AxisY.MajorTickMark.LineColor = Color.Gray;
		chartArea.AxisY.LabelAutoFitMaxFontSize = 8;
		SetAxisFormats(chartArea, series.Values);
		chartInstance.ChartAreas.Add(chartArea);
		Legend legend = new Legend();
		legend.Docking = Docking.Bottom;
		legend.Enabled = true;
		legend.TextWrapThreshold = 0;
		legend.Alignment = StringAlignment.Center;
		chartInstance.Legends.Add(legend);
		if (chartMode != EfficientFrontierChart.ChartMode.Planner)
		{
			AddEfficientFrontierSeries(chartInstance, series["EfficientFrontier"]);
		}
		AddCurrentSnapshotSeries(chartInstance, series["CurrentSnapshot"]);
		AddSavedSnapshotSeries(chartInstance, series["SavedSnapshots"]);
	}

	private void SetAxisFormats(ChartArea chartArea, ICollection<ProjectChart.DataSeries> series)
	{
		double num = double.MinValue;
		double num2 = double.MaxValue;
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
			}
		}
		if (num - num2 >= 10.0)
		{
			chartArea.AxisX.LabelStyle.Format = (IsCostPrimaryConstraint ? "C0" : "N0");
		}
		else
		{
			chartArea.AxisX.LabelStyle.Format = (IsCostPrimaryConstraint ? "C" : "N");
		}
		chartArea.AxisY.LabelStyle.Format = "P0";
	}

	private static void AddEfficientFrontierSeries(Chart chartInstance, ProjectChart.DataSeries dataSeries)
	{
		Series series = new Series(dataSeries.Name);
		series.LegendText = dataSeries.Label;
		series.ChartType = SeriesChartType.Spline;
		series.Color = ColorTranslator.FromHtml("#6890BE");
		series.ShadowColor = Color.LightGray;
		series.BorderWidth = 2;
		series.ShadowOffset = 1;
		series.CustomProperties = "LineTension=0.2";
		ProjectChart.DataPoint[] data = dataSeries.GetData();
		foreach (ProjectChart.DataPoint dataPoint in data)
		{
			series.Points.AddXY(dataPoint.XValue, dataPoint.YValue);
		}
		chartInstance.Series.Add(series);
	}

	private void AddSavedSnapshotSeries(Chart chartInstance, ProjectChart.DataSeries dataSeries)
	{
		Series series = new Series(dataSeries.Label);
		series.LegendText = dataSeries.Label;
		series.ChartType = SeriesChartType.Point;
		series.Color = ColorTranslator.FromHtml("#00558D");
		series.MarkerSize = 9;
		series.MarkerStyle = MarkerStyle.Square;
		series.Font = new Font(series.Font.FontFamily, series.Font.Size - 1f);
		series.SmartLabelStyle.CalloutLineColor = Color.DarkGray;
		series.SmartLabelStyle.CalloutLineWidth = 1;
		series.SmartLabelStyle.IsOverlappedHidden = false;
		bool flag = dataSeries.GetData().All((ProjectChart.DataPoint point) => (double)point.XValue == 0.0);
		ProjectChart.DataPoint[] data = dataSeries.GetData();
		foreach (ProjectChart.DataPoint dataPoint in data)
		{
			double xValue = (flag ? 1E-06 : ((double)dataPoint.XValue));
			DataPoint dataPoint2 = new DataPoint(xValue, dataPoint.YValue);
			dataPoint2.Label = dataPoint.Label;
			dataPoint2.ToolTip = BuildTooltipForSolution(dataPoint);
			series.Points.Add(dataPoint2);
		}
		chartInstance.Series.Add(series);
	}

	private void AddCurrentSnapshotSeries(Chart chartInstance, ProjectChart.DataSeries dataSeries)
	{
		Series series = new Series(dataSeries.Name);
		series.LegendText = dataSeries.Label;
		series.ChartType = SeriesChartType.Point;
		series.Color = ColorTranslator.FromHtml("#B10069");
		series.MarkerSize = 15;
		series.MarkerStyle = MarkerStyle.Square;
		ProjectChart.DataPoint dataPoint = dataSeries.GetData()[0];
		double xValue = (((double)dataPoint.XValue == 0.0) ? 1E-06 : ((double)dataPoint.XValue));
		DataPoint dataPoint2 = new DataPoint(xValue, dataPoint.YValue);
		dataPoint2.ToolTip = BuildTooltipForSolution(dataPoint);
		series.Points.Add(dataPoint2);
		chartInstance.Series.Add(series);
	}

	private string BuildTooltipForSolution(ProjectChart.DataPoint dataPoint)
	{
		string text = textConverter.ToString(IsCostPrimaryConstraint ? ConversionType.Cost : ConversionType.Number, (double)dataPoint.XValue);
		string text2 = textConverter.ToString(ConversionType.Percent, dataPoint.YValue * 100.0);
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(PJUtility.GetLocalizedString("SHARED_A_COLON_B", HorizontalAxisTitle, text));
		stringBuilder.Append("\n");
		stringBuilder.Append(PJUtility.GetLocalizedString("SHARED_A_COLON_B", PJUtility.GetLocalizedString("PLANNER_SPREADSHEET_STRATEGIC_VALUE"), text2));
		return stringBuilder.ToString();
	}

	private void ValidateSeries(IDictionary<string, ProjectChart.DataSeries> series)
	{
		if (series == null || series.Count == 0)
		{
			throw new InvalidOperationException("You cannot render a chart without any series.");
		}
		if (series.Count > 3)
		{
			throw new InvalidOperationException(string.Format(null, "Efficient frontier chart cannot have more than {0} data series: Saved portfolio selection scenario, Current portfolio selection scenario and Efficient Frontier.", new object[1] { 3 }));
		}
		if (chartMode != EfficientFrontierChart.ChartMode.Planner)
		{
			ValidateEfficientFrontierSeries(series);
		}
		ValidateSolutionSeries(series);
	}

	private static void ValidateEfficientFrontierSeries(IDictionary<string, ProjectChart.DataSeries> series)
	{
		if (series.TryGetValue("EfficientFrontier", out var value))
		{
			ProjectChart.DataPoint[] data = value.GetData();
			if (data == null || data.Length != 11)
			{
				throw new InvalidOperationException(string.Format(null, "Data series {0} is expected with {1} data points but has {2} data points.", new object[3] { value.Label, 11, data.Length }));
			}
			return;
		}
		throw new InvalidOperationException(string.Format(null, "Missing series {0}.", new object[1] { "EfficientFrontier" }));
	}

	private static void ValidateSolutionSeries(IDictionary<string, ProjectChart.DataSeries> series)
	{
		if (series.TryGetValue("CurrentSnapshot", out var value))
		{
			ProjectChart.DataPoint[] data = value.GetData();
			if (data == null || data.Length != 1)
			{
				throw new InvalidOperationException(string.Format(null, "Data series {0} is expected with {1} data points but has {2} data points.", new object[3] { value.Label, 1, data.Length }));
			}
			if (!series.TryGetValue("SavedSnapshots", out var _))
			{
				throw new InvalidOperationException(string.Format(null, "Missing series {0}.", new object[1] { "SavedSnapshots" }));
			}
			return;
		}
		throw new InvalidOperationException(string.Format(null, "Missing series {0}.", new object[1] { "CurrentSnapshot" }));
	}
}
