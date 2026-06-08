using System;
using System.Collections.Generic;
using System.Drawing;
using System.Web.UI.DataVisualization.Charting;
using Microsoft.Office.Project.Conversion;

namespace Microsoft.Office.Project.PWA.CommonControls;

public class AvailabilityChartTemplate : ProjectChart.IChartTemplate
{
	public const int MaxDataSeries = 10;

	private const int MaxDateRangeLength = 158;

	private const string DefaultUncheckedSeriesColor = "#FFFFFF";

	public const string DataSeriesPrefix = "Resource ";

	private static readonly string[] PrimaryColors = new string[10] { "#0072BC", "#36B000", "#FAE032", "#FD9F08", "#00ADEE", "#EC008C", "#7ECCFF", "#A2FF79", "#FDF2AD", "#FED89C" };

	private static readonly string[] SecondaryColors = new string[10] { "#3DB2FF", "#74FF36", "#FCEC84", "#FDC56A", "#5BD2FF", "#FF5ABC", "#BEE5FF", "#D0FFBC", "#FEF8D6", "#FEEBCD" };

	private static readonly string[] BorderColors = new string[10] { "#00558D", "#288400", "#DBBF05", "#C27801", "#0081B2", "#B10069", "#0072BC", "#36B000", "#FAE032", "#FD9F08" };

	private string yAxisTitle;

	public string Title { get; set; }

	public string YAxisTitle
	{
		get
		{
			return yAxisTitle;
		}
		set
		{
			yAxisTitle = (string.IsNullOrEmpty(value) ? PJUtility.GetLocalizedString("PROJECT_CHART_AVAIL_WORK_DEFAULT_Y_AXIS_TITLE") : value);
		}
	}

	public static string UncheckedSeriesColor => "#FFFFFF";

	public static string GetSeriesColor(uint seriesIndex)
	{
		if (seriesIndex >= 10)
		{
			return "#FFFFFF";
		}
		return PrimaryColors[seriesIndex];
	}

	public static void GetSeriesColorSet(uint seriesIndex, out Color primaryColor, out Color secondaryColor, out Color borderColor)
	{
		if (seriesIndex >= 10)
		{
			primaryColor = ColorTranslator.FromHtml("#FFFFFF");
			secondaryColor = primaryColor;
			borderColor = Color.Black;
		}
		else
		{
			primaryColor = ColorTranslator.FromHtml(PrimaryColors[seriesIndex]);
			secondaryColor = ColorTranslator.FromHtml(SecondaryColors[seriesIndex]);
			borderColor = ColorTranslator.FromHtml(BorderColors[seriesIndex]);
		}
	}

	public void Prepare(Chart chartInstance, IDictionary<string, ProjectChart.DataSeries> series)
	{
		if (chartInstance == null)
		{
			throw new ArgumentNullException("chartInstance", "A null chart instance object was passed to the Assignment Work Chart Template");
		}
		string[] array = ValidateDateRange(series);
		chartInstance.BorderSkin.SkinStyle = BorderSkinStyle.None;
		chartInstance.RenderType = RenderType.ImageTag;
		if (!string.IsNullOrEmpty(Title))
		{
			Title title = new Title(Title);
			title.TextStyle = TextStyle.Shadow;
			title.Font = new Font(title.Font.FontFamily, title.Font.Size + 3f);
			chartInstance.Titles.Add(title);
		}
		ChartArea chartArea = new ChartArea("Work/Availability by Resources");
		chartArea.AxisX.MajorGrid.Enabled = false;
		chartArea.AxisX.IsReversed = PJContext.Current.IsLanguageCultureRightToLeft;
		for (int i = 0; i < array.Length; i++)
		{
			chartArea.AxisX.CustomLabels.Add(new CustomLabel((double)i + 0.5, (double)i + 1.5, array[i], 0, LabelMarkStyle.None));
		}
		chartArea.AxisY.MajorGrid.LineColor = Color.LightGray;
		chartArea.AxisY.Title = YAxisTitle;
		chartInstance.ChartAreas.Add(chartArea);
		uint num = 0u;
		foreach (ProjectChart.DataSeries value in series.Values)
		{
			ProjectChart.DataPoint[] data = value.GetData();
			if (data != null)
			{
				GetSeriesColorSet(num, out var primaryColor, out var secondaryColor, out var borderColor);
				Series series2 = new Series(value.Name);
				series2.ChartType = SeriesChartType.Column;
				series2.BackGradientStyle = GradientStyle.DiagonalRight;
				series2.Color = primaryColor;
				series2.BackSecondaryColor = secondaryColor;
				series2.BorderColor = borderColor;
				series2.BorderWidth = 1;
				for (int j = 0; j < data.Length; j++)
				{
					series2.Points.AddXY((double)j + 1.0, data[j].YValue);
				}
				chartInstance.Series.Add(series2);
			}
			num++;
		}
	}

	private static string[] ValidateDateRange(IDictionary<string, ProjectChart.DataSeries> series)
	{
		if (series == null || series.Count == 0)
		{
			throw new InvalidOperationException("You cannot render a chart without any series.");
		}
		if (series.Count > 10)
		{
			string message = PJUtility.FormatString(PJUtility.GetLocalizedString("PROJECT_CHART_TOO_MANY_SERIES"), 10, PJUtility.GetLocalizedString("PROJECT_CHART_RESOURCES_TEXT"));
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
