using System;
using System.Collections.Generic;
using System.Drawing;
using System.Web.UI.DataVisualization.Charting;
using Microsoft.Office.Project.Conversion;

namespace Microsoft.Office.Project.PWA.CommonControls;

public class AssignmentWorkChartTemplate : ProjectChart.IChartTemplate
{
	public const int MaxDataSeries = 36;

	private const int MaxDateRangeLength = 158;

	private const string DefaultCapacityColor = "#000000";

	private const string DefaultUncheckedSeriesColor = "#FFFFFF";

	public const string DataSeriesPrefix = "Resource/Project ";

	public const string CapacitySeriesName = "Capacity";

	private static readonly string[][] SeriesColors = new string[6][]
	{
		new string[6] { "#0072BC", "#BEE5FF", "#7ECCFF", "#3DB2FF", "#00558D", "#00395E" },
		new string[6] { "#36B000", "#D0FFBC", "#A2FF79", "#74FF36", "#288400", "#1B5800" },
		new string[6] { "#FAE032", "#FEF8D6", "#FDF2AD", "#FCEC84", "#DBBF05", "#927F03" },
		new string[6] { "#FD9F08", "#FEEBCD", "#FED89C", "#FDC56A", "#C27801", "#815001" },
		new string[6] { "#00ADEE", "#C8F0FF", "#92E1FF", "#5BD2FF", "#0081B2", "#005677" },
		new string[6] { "#EC008C", "#FFC8E8", "#FF91D2", "#FF5ABC", "#B10069", "#760046" }
	};

	private static readonly int[] PrimaryColorOrder = new int[6] { 0, 2, 5, 3, 4, 1 };

	private static readonly int[] SecondaryColorOrder = new int[6] { 3, 1, 4, 2, 0, 1 };

	private static readonly int[] BorderColorOrder = new int[6] { 4, 0, 5, 4, 5, 2 };

	public static string CapacityColor => "#000000";

	public static string UncheckedSeriesColor => "#FFFFFF";

	public string Title { get; set; }

	public static string GetSeriesColor(uint seriesIndex)
	{
		if (seriesIndex >= 36)
		{
			return "#FFFFFF";
		}
		uint num = seriesIndex % (uint)SeriesColors.Length;
		int num2 = (int)seriesIndex / SeriesColors.Length;
		return SeriesColors[num][PrimaryColorOrder[num2]];
	}

	private static void GetSeriesColorSet(uint seriesIndex, out Color primaryColor, out Color secondaryColor, out Color borderColor)
	{
		if (seriesIndex >= 36)
		{
			primaryColor = ColorTranslator.FromHtml("#FFFFFF");
			secondaryColor = primaryColor;
			borderColor = Color.Black;
		}
		else
		{
			uint num = seriesIndex % (uint)SeriesColors.Length;
			int num2 = (int)seriesIndex / SeriesColors.Length;
			primaryColor = ColorTranslator.FromHtml(SeriesColors[num][PrimaryColorOrder[num2]]);
			secondaryColor = ColorTranslator.FromHtml(SeriesColors[num][SecondaryColorOrder[num2]]);
			borderColor = ColorTranslator.FromHtml(SeriesColors[num][BorderColorOrder[num2]]);
		}
	}

	public void Prepare(Chart chartInstance, IDictionary<string, ProjectChart.DataSeries> series)
	{
		if (chartInstance == null)
		{
			throw new ArgumentNullException("chartInstance", "A null chart instance object was passed to the Assignment Work Chart Template");
		}
		string[] array = ValidateDateRange(series);
		chartInstance.RenderType = RenderType.ImageTag;
		chartInstance.BorderSkin.SkinStyle = BorderSkinStyle.None;
		chartInstance.IsSoftShadows = true;
		if (!string.IsNullOrEmpty(Title))
		{
			Title title = new Title(Title);
			title.TextStyle = TextStyle.Shadow;
			title.Font = new Font(title.Font.FontFamily, title.Font.Size + 3f);
			chartInstance.Titles.Add(title);
		}
		ChartArea chartArea = new ChartArea("Assignment Work by Resources/Projects");
		chartArea.AxisX.MajorGrid.Enabled = false;
		chartArea.AxisX.Minimum = 0.0;
		chartArea.AxisX.Maximum = array.Length + 1;
		chartArea.AxisX.IsReversed = PJContext.Current.IsLanguageCultureRightToLeft;
		for (int i = 0; i < array.Length; i++)
		{
			chartArea.AxisX.CustomLabels.Add(new CustomLabel((double)i + 0.5, (double)i + 1.5, array[i], 0, LabelMarkStyle.None));
		}
		chartArea.AxisY.MajorGrid.LineColor = Color.LightGray;
		chartArea.AxisY.Title = PJUtility.GetLocalizedString("PROJECT_CHART_ASSIGNMENT_WORK_Y_AXIS_TITLE");
		chartInstance.ChartAreas.Add(chartArea);
		uint num = 0u;
		foreach (ProjectChart.DataSeries value in series.Values)
		{
			if (!(value.Name != "Capacity"))
			{
				continue;
			}
			ProjectChart.DataPoint[] data = value.GetData();
			if (data != null)
			{
				GetSeriesColorSet(num, out var primaryColor, out var secondaryColor, out var borderColor);
				Series series2 = new Series(value.Name);
				series2.ChartType = SeriesChartType.StackedColumn;
				series2.BackGradientStyle = GradientStyle.DiagonalRight;
				series2.Color = primaryColor;
				series2.BackSecondaryColor = secondaryColor;
				series2.BorderColor = borderColor;
				series2.BorderWidth = 2;
				for (int j = 0; j < data.Length; j++)
				{
					series2.Points.AddXY((double)j + 1.0, data[j].YValue);
				}
				chartInstance.Series.Add(series2);
			}
			num++;
		}
		Series series3 = new Series("Capacity");
		series3.ChartType = SeriesChartType.StepLine;
		series3.Color = ColorTranslator.FromHtml("#000000");
		series3.BorderWidth = 3;
		series3.ShadowOffset = 1;
		series3.ShadowColor = Color.DarkGray;
		ProjectChart.DataPoint[] data2 = series["Capacity"].GetData();
		for (int k = 0; k < data2.Length; k++)
		{
			double xValue = (double)k + 0.5;
			series3.Points.AddXY(xValue, data2[k].YValue);
		}
		series3.Points.AddXY((double)data2.Length + 0.5, data2[data2.Length - 1].YValue);
		chartInstance.Series.Add(series3);
	}

	private static string[] ValidateDateRange(IDictionary<string, ProjectChart.DataSeries> series)
	{
		if (series == null || series.Count == 0)
		{
			throw new InvalidOperationException("You cannot render a chart without any series.");
		}
		if (series.Count > 37)
		{
			string message = PJUtility.FormatString(PJUtility.GetLocalizedString("PROJECT_CHART_TOO_MANY_SERIES"), 36, PJUtility.GetLocalizedString("PROJECT_CHART_RESOURCES_OR_PROJECTS_TEXT"));
			throw new ProjectChartException(message);
		}
		DateTime[] array = null;
		string[] array2 = null;
		foreach (ProjectChart.DataSeries value in series.Values)
		{
			ProjectChart.DataPoint[] data = value.GetData();
			if (data == null || data.Length == 0)
			{
				continue;
			}
			if (array == null)
			{
				if (data.Length > 158)
				{
					throw new ProjectChartException(PJUtility.FormatString(PJUtility.GetLocalizedString("PROJECT_CHART_TOO_MANY_DATES"), 158));
				}
				array = new DateTime[data.Length];
				for (int i = 0; i < data.Length; i++)
				{
					if (!(data[i].XValue is DateTime))
					{
						throw new InvalidOperationException("For the availability chart template, all x values must be DateTime values.");
					}
					ref DateTime reference = ref array[i];
					reference = (DateTime)data[i].XValue;
				}
				TextConverter textConverter = new TextConverter(PJContext.Current);
				array2 = new string[array.Length];
				for (int j = 0; j < array.Length; j++)
				{
					array2[j] = (string.IsNullOrEmpty(data[j].Label) ? textConverter.Date.ToString(array[j]) : data[j].Label);
				}
				continue;
			}
			if (data.Length != array.Length)
			{
				throw new InvalidOperationException("All data series must be the same length");
			}
			for (int k = 0; k < array.Length; k++)
			{
				if (!(data[k].XValue is DateTime) || array[k] != (DateTime)data[k].XValue)
				{
					throw new InvalidOperationException("Two of the series have mismatching dates.");
				}
			}
		}
		if (array2 == null)
		{
			throw new InvalidOperationException("All of the specified series were empty.");
		}
		return array2;
	}
}
