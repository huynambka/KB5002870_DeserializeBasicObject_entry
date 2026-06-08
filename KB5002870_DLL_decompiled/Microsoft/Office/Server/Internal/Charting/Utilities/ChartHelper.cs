using System;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Text.RegularExpressions;
using System.Web.UI.DataVisualization.Charting;
using System.Xml;
using System.Xml.XPath;
using Microsoft.Office.Server.Internal.Charting.WebParts.Resources;
using Microsoft.Office.Server.WebControls;

namespace Microsoft.Office.Server.Internal.Charting.Utilities;

internal static class ChartHelper
{
	internal enum SeriesAxisType
	{
		HorizontalXAxis,
		VerticalXAxis,
		NonAxis
	}

	internal enum FormulasType
	{
		None,
		BollingerBands,
		DetrendedPriceOscillator,
		Envelopes,
		ExponentialMovingAverage,
		Forecasting,
		MACD,
		Performance,
		RateOfChange,
		RelativeStrengthIndex,
		MovingAverage,
		StandardDeviation,
		TriangularMovingAverage,
		TRIX,
		WeightedMovingAverage,
		Mean,
		Median,
		Error,
		BoxPlot
	}

	internal enum ErrorBarStyle
	{
		Both,
		Upper,
		Lower
	}

	internal enum ErrorBarCalculationMethod
	{
		StandardError,
		StandardDeviation,
		Percentage,
		FixedValue
	}

	public static void CopyChartProperties(Microsoft.Office.Server.WebControls.Chart fromChart, Microsoft.Office.Server.WebControls.Chart toChart)
	{
		using StringWriter stringWriter = new StringWriter(CultureInfo.InvariantCulture);
		fromChart.Serializer.Save(stringWriter);
		using StringReader reader = new StringReader(stringWriter.ToString());
		toChart.Serializer.Load(reader);
	}

	public static void ApplyTransparency(Microsoft.Office.Server.WebControls.Chart chart, Transparency transparency)
	{
		if (transparency != Transparency.Custom)
		{
			ApplyTransparency(chart, checked((byte)transparency));
		}
	}

	public static void ApplyTransparency(Microsoft.Office.Server.WebControls.Chart chart, byte alfa)
	{
		checked
		{
			using Microsoft.Office.Server.WebControls.Chart chart2 = new Microsoft.Office.Server.WebControls.Chart();
			CopyChartProperties(chart, chart2);
			chart2.PaletteCustomColors = new Color[0];
			if (chart2.ChartAreas.Count == 0)
			{
				chart2.ChartAreas.Add("ChartArea1");
			}
			chart2.Series.Clear();
			for (int i = 0; i < 255; i++)
			{
				chart2.Series.Add(string.Format(CultureInfo.InvariantCulture, "Series {0}", new object[1] { i + 1 }));
				chart2.Series[i].ChartType = SeriesChartType.Column;
				chart2.Series[i].Points.Add(new DataPoint());
			}
			chart2.ApplyPaletteColors();
			int num = 255;
			int num2 = chart2.Series[0].Points[0].Color.ToArgb();
			int num3 = chart2.Series[1].Points[0].Color.ToArgb();
			for (int j = 2; j < 254; j++)
			{
				int num4 = chart2.Series[j].Points[0].Color.ToArgb();
				int num5 = chart2.Series[j + 1].Points[0].Color.ToArgb();
				if (num4 == num2 && num5 == num3)
				{
					num = j;
					break;
				}
			}
			chart.Palette = ChartColorPalette.None;
			chart.PaletteCustomColors = new Color[num];
			for (int k = 0; k < num; k++)
			{
				ref Color reference = ref chart.PaletteCustomColors[k];
				reference = Color.FromArgb(alfa, chart2.Series[k].Points[0].Color);
			}
		}
	}

	public static void ApplyDrawingStyleColumnRow(System.Web.UI.DataVisualization.Charting.Chart chart, string drawingStyle)
	{
		foreach (Series item in chart.Series)
		{
			item["DrawingStyle"] = drawingStyle;
		}
	}

	public static void ApplyDrawingStylePie(System.Web.UI.DataVisualization.Charting.Chart chart, string drawingStyle)
	{
		foreach (Series item in chart.Series)
		{
			item["PieDrawingStyle"] = drawingStyle;
		}
	}

	public static void ApplyTheme(Microsoft.Office.Server.WebControls.Chart chart, ChartTheme theme)
	{
		if (theme != ChartTheme.Custom)
		{
			Assembly executingAssembly = Assembly.GetExecutingAssembly();
			string text = executingAssembly.FullName.Split(",".ToCharArray(), 2)[0];
			XmlReader xmlReader = XmlReader.Create(executingAssembly.GetManifestResourceStream(text + ".WebParts.Utilities.ChartHelper.Themes.xml"));
			if (xmlReader == null)
			{
				throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, GlobalResources.ChartHelperResourceFileNotEmbeddedExceptionMessage, new object[1] { text }));
			}
			XPathDocument xPathDocument = new XPathDocument(xmlReader);
			XPathNavigator xNavigator = xPathDocument.CreateNavigator();
			ApplyTheme(chart, theme, xNavigator);
		}
	}

	public static void ApplyTheme(Microsoft.Office.Server.WebControls.Chart chart, ChartTheme theme, XPathNavigator xNavigator)
	{
		XPathNodeIterator xPathNodeIterator = xNavigator.Select(string.Format(CultureInfo.InvariantCulture, "/Themes/ChartTheme[@id='{0}']/Chart", new object[1] { theme }));
		if (xPathNodeIterator.MoveNext())
		{
			XPathNavigator current = xPathNodeIterator.Current;
			chart.AntiAliasing = AntiAliasingStyles.All;
			chart.Palette = (ChartColorPalette)Enum.Parse(typeof(ChartColorPalette), current.GetAttribute("Palette", ""));
			chart.BackColor = ProcessColor(current.GetAttribute("BackColor", ""));
			chart.BackGradientStyle = (GradientStyle)Enum.Parse(typeof(GradientStyle), current.GetAttribute("BackGradientType", ""));
			chart.BackSecondaryColor = ProcessColor(current.GetAttribute("BackGradientEndColor", ""));
			chart.BackHatchStyle = (ChartHatchStyle)Enum.Parse(typeof(ChartHatchStyle), current.GetAttribute("BackHatchStyle", ""));
			chart.BorderColor = ProcessColor(current.GetAttribute("BorderLineColor", ""));
			chart.BorderSkin.BackColor = ProcessColor(current.GetAttribute("BorderSkin-FrameBackColor", ""));
			chart.BorderSkin.BackSecondaryColor = ProcessColor(current.GetAttribute("BorderSkin-FrameBackGradientEndColor", ""));
		}
		xPathNodeIterator = xNavigator.Select(string.Format(CultureInfo.InvariantCulture, "/Themes/ChartTheme[@id='{0}']/ChartArea", new object[1] { theme }));
		if (xPathNodeIterator.MoveNext())
		{
			XPathNavigator current2 = xPathNodeIterator.Current;
			foreach (ChartArea chartArea in chart.ChartAreas)
			{
				string switchValue = (chartArea.Area3DStyle.Enable3D ? "3D" : "Default");
				chartArea.BackColor = ProcessColor(ProcessConditionalValue(switchValue, current2.GetAttribute("BackColor", "")));
				chartArea.BorderColor = ProcessColor(ProcessConditionalValue(switchValue, current2.GetAttribute("BorderColor", "")));
				chartArea.BorderDashStyle = (ChartDashStyle)Enum.Parse(typeof(ChartDashStyle), ProcessConditionalValue(switchValue, current2.GetAttribute("BorderStyle", "")));
				chartArea.BackSecondaryColor = ProcessColor(ProcessConditionalValue(switchValue, current2.GetAttribute("BackGradientType", "")));
				chartArea.BackGradientStyle = (GradientStyle)Enum.Parse(typeof(GradientStyle), current2.GetAttribute("BackGradientType", ""));
				chartArea.ShadowOffset = Convert.ToInt32(ProcessConditionalValue(switchValue, current2.GetAttribute("ShadowOffset", "")), CultureInfo.InvariantCulture);
			}
		}
		xPathNodeIterator = xNavigator.Select(string.Format(CultureInfo.InvariantCulture, "/Themes/ChartTheme[@id='{0}']/Axis", new object[1] { theme }));
		if (xPathNodeIterator.MoveNext())
		{
			XPathNavigator current4 = xPathNodeIterator.Current;
			foreach (ChartArea chartArea2 in chart.ChartAreas)
			{
				string switchValue2 = (chartArea2.Area3DStyle.Enable3D ? "3D" : "Default");
				Axis[] axes = chartArea2.Axes;
				foreach (Axis axis in axes)
				{
					axis.LineColor = ProcessColor(ProcessConditionalValue(switchValue2, current4.GetAttribute("LineColor", "")));
					axis.LineWidth = 1;
					axis.LabelStyle.ForeColor = ProcessColor(current4.GetAttribute("LabelStyle-FontColor", ""));
					axis.MajorGrid.LineColor = ProcessColor(ProcessConditionalValue(switchValue2, current4.GetAttribute("MajorGrid-LineColor", "")));
					axis.MajorGrid.LineDashStyle = (ChartDashStyle)Enum.Parse(typeof(ChartDashStyle), current4.GetAttribute("MajorGrid-LineStyle", ""));
					axis.MinorGrid.LineColor = ProcessColor(ProcessConditionalValue(switchValue2, current4.GetAttribute("MinorGrid-LineColor", "")));
					axis.MinorGrid.LineDashStyle = (ChartDashStyle)Enum.Parse(typeof(ChartDashStyle), current4.GetAttribute("MinorGrid-LineStyle", ""));
				}
			}
		}
		xPathNodeIterator = xNavigator.Select(string.Format(CultureInfo.InvariantCulture, "/Themes/ChartTheme[@id='{0}']/Legend", new object[1] { theme }));
		if (xPathNodeIterator.MoveNext())
		{
			XPathNavigator current6 = xPathNodeIterator.Current;
			foreach (Legend legend in chart.Legends)
			{
				legend.BackColor = ProcessColor(current6.GetAttribute("BackColor", ""));
				legend.BorderColor = ProcessColor(current6.GetAttribute("BorderColor", ""));
				legend.ShadowColor = ProcessColor(current6.GetAttribute("ShadowColor", ""));
				legend.ShadowOffset = Convert.ToInt32(current6.GetAttribute("ShadowOffset", ""), CultureInfo.InvariantCulture);
				legend.ForeColor = ProcessColor(current6.GetAttribute("FontColor", ""));
			}
		}
		xPathNodeIterator = xNavigator.Select(string.Format(CultureInfo.InvariantCulture, "/Themes/ChartTheme[@id='{0}']/Series", new object[1] { theme }));
		if (!xPathNodeIterator.MoveNext())
		{
			return;
		}
		XPathNavigator current8 = xPathNodeIterator.Current;
		foreach (Series item in chart.Series)
		{
			string switchValue3 = item.ChartType.ToString();
			item.ShadowOffset = Convert.ToInt32(ProcessConditionalValue(switchValue3, current8.GetAttribute("ShadowOffset", "")), CultureInfo.InvariantCulture);
			item.BorderColor = ProcessColor(current8.GetAttribute("BorderColor", ""));
			item.BorderWidth = Convert.ToInt32(current8.GetAttribute("BorderWidth", ""), CultureInfo.InvariantCulture);
			item.BackSecondaryColor = ProcessColor(current8.GetAttribute("BackGradientEndColor", ""));
			item.BackGradientStyle = (GradientStyle)Enum.Parse(typeof(GradientStyle), ProcessConditionalValue(switchValue3, current8.GetAttribute("BackGradientType", "")));
			switch (item.ChartType)
			{
			case SeriesChartType.Pie:
			case SeriesChartType.Doughnut:
			case SeriesChartType.Radar:
			case SeriesChartType.Polar:
			case SeriesChartType.Funnel:
			case SeriesChartType.Pyramid:
				if (item.ChartArea != null && !string.IsNullOrEmpty(item.ChartArea.Trim()))
				{
					chart.ChartAreas[item.ChartArea].BackColor = Color.Transparent;
					chart.ChartAreas[item.ChartArea].BorderColor = Color.Transparent;
					chart.ChartAreas[item.ChartArea].ShadowOffset = 0;
				}
				break;
			case SeriesChartType.Line:
			case SeriesChartType.Spline:
			case SeriesChartType.StepLine:
				if (item.ChartArea != null && item.ChartArea.Trim().Length != 0 && chart.ChartAreas[item.ChartArea].Area3DStyle.Enable3D)
				{
					item.BorderWidth = 2;
				}
				break;
			}
		}
	}

	public static void ApplyTheme(Microsoft.Office.Server.WebControls.Chart chart, string theme)
	{
		ApplyTheme(chart, (ChartTheme)Enum.Parse(typeof(ChartTheme), theme));
	}

	public static bool CheckTheme(Microsoft.Office.Server.WebControls.Chart chart, ChartTheme theme)
	{
		Transparency transparency = FindCurrentTransparency(chart);
		if (transparency == Transparency.Custom)
		{
			return false;
		}
		using Microsoft.Office.Server.WebControls.Chart chart2 = new Microsoft.Office.Server.WebControls.Chart();
		CopyChartProperties(chart, chart2);
		ApplyTheme(chart2, theme);
		ApplyTransparency(chart2, transparency);
		string text;
		string text2;
		using (StringWriter stringWriter = new StringWriter(CultureInfo.InvariantCulture))
		{
			chart.Serializer.Save(stringWriter);
			text = stringWriter.ToString();
			using StringWriter stringWriter2 = new StringWriter(CultureInfo.InvariantCulture);
			chart2.Serializer.Save(stringWriter2);
			text2 = stringWriter2.ToString();
		}
		return text == text2;
	}

	public static ChartTheme FindCurrentTheme(Microsoft.Office.Server.WebControls.Chart chart)
	{
		foreach (int value in Enum.GetValues(typeof(ChartTheme)))
		{
			if (CheckTheme(chart, (ChartTheme)value))
			{
				return (ChartTheme)value;
			}
		}
		return ChartTheme.Custom;
	}

	public static Transparency FindCurrentTransparency(System.Web.UI.DataVisualization.Charting.Chart chart)
	{
		if (chart.PaletteCustomColors == null || chart.PaletteCustomColors.Length == 0)
		{
			return Transparency.Alfa100;
		}
		Transparency transparency = Transparency.Custom;
		Color[] paletteCustomColors = chart.PaletteCustomColors;
		for (int i = 0; i < paletteCustomColors.Length; i++)
		{
			Color color = paletteCustomColors[i];
			if (!Enum.IsDefined(typeof(Transparency), (int)color.A))
			{
				return Transparency.Custom;
			}
			Transparency a = (Transparency)color.A;
			if (transparency == Transparency.Custom)
			{
				transparency = a;
			}
			else if (a != transparency)
			{
				return Transparency.Custom;
			}
		}
		return transparency;
	}

	internal static Color ProcessColor(string color)
	{
		string[] array = color.Split(',');
		return array.Length switch
		{
			2 => Color.FromArgb(Convert.ToInt32(array[0], CultureInfo.InvariantCulture), Color.FromName(array[1])), 
			3 => Color.FromArgb(Convert.ToInt32(array[0], CultureInfo.InvariantCulture), Convert.ToInt32(array[1], CultureInfo.InvariantCulture), Convert.ToInt32(array[2], CultureInfo.InvariantCulture)), 
			4 => Color.FromArgb(Convert.ToInt32(array[0], CultureInfo.InvariantCulture), Convert.ToInt32(array[1], CultureInfo.InvariantCulture), Convert.ToInt32(array[2], CultureInfo.InvariantCulture), Convert.ToInt32(array[3], CultureInfo.InvariantCulture)), 
			_ => Color.FromName(color), 
		};
	}

	internal static string ProcessConditionalValue(string switchValue, string value)
	{
		if (!value.StartsWith("?", StringComparison.OrdinalIgnoreCase))
		{
			return value;
		}
		string result = null;
		string[] array = value.Substring(1).Split(";:".ToCharArray());
		checked
		{
			for (int i = 0; i < array.Length; i += 2)
			{
				string[] array2 = array[i].Split('|');
				for (int j = 0; j < array2.Length; j++)
				{
					if (array2[j].Trim() == switchValue)
					{
						return array[i + 1].Trim();
					}
					if (array2[j].Trim() == "Default")
					{
						result = array[i + 1].Trim();
					}
				}
			}
			return result;
		}
	}

	public static void AddDefaults(Microsoft.Office.Server.WebControls.Chart chart)
	{
		chart.ChartAreas.Add("Default");
		chart.ChartAreas[0].Area3DStyle.IsRightAngleAxes = true;
		chart.Series.Add("Default");
		chart.Font.Name = "Verdana";
	}

	public static ChartArea GetFirstEmptyArea(System.Web.UI.DataVisualization.Charting.Chart chart)
	{
		foreach (ChartArea chartArea in chart.ChartAreas)
		{
			bool flag = false;
			foreach (Series item in chart.Series)
			{
				if (item.ChartArea == chartArea.Name)
				{
					flag = true;
					break;
				}
			}
			if (!flag)
			{
				return chartArea;
			}
		}
		return null;
	}

	public static Series GetFirstSeries(System.Web.UI.DataVisualization.Charting.Chart chart)
	{
		if (chart.Series.Count == 0)
		{
			Series item = new Series();
			chart.Series.Add(item);
		}
		return chart.Series[0];
	}

	internal static Type GetValueType(ChartValueType valueType)
	{
		switch (valueType)
		{
		case ChartValueType.Auto:
		case ChartValueType.Double:
			return typeof(double);
		case ChartValueType.Int32:
			return typeof(int);
		case ChartValueType.Int64:
			return typeof(long);
		case ChartValueType.Single:
			return typeof(float);
		case ChartValueType.UInt32:
			return typeof(ulong);
		case ChartValueType.UInt64:
			return typeof(ulong);
		case ChartValueType.String:
			return typeof(string);
		case ChartValueType.DateTime:
		case ChartValueType.Date:
			return typeof(DateTime);
		case ChartValueType.Time:
			return typeof(TimeSpan);
		default:
			return typeof(double);
		}
	}

	public static bool AreChartTypesCompatible(Series series1, Series series2)
	{
		SeriesAxisType seriesAxisType = GetSeriesAxisType(series1.ChartType);
		SeriesAxisType seriesAxisType2 = GetSeriesAxisType(series2.ChartType);
		if (seriesAxisType != seriesAxisType2)
		{
			return false;
		}
		if (seriesAxisType == SeriesAxisType.NonAxis && series1.ChartType != SeriesChartType.Radar && series1.ChartType != SeriesChartType.Polar)
		{
			return false;
		}
		return true;
	}

	public static bool IsNewChartTypeCompatible(System.Web.UI.DataVisualization.Charting.Chart chart, string chartArea, SeriesChartType newChartType)
	{
		SeriesAxisType seriesAxisType = GetSeriesAxisType(newChartType);
		foreach (Series item in chart.Series)
		{
			if (item.ChartArea == chartArea)
			{
				SeriesAxisType seriesAxisType2 = GetSeriesAxisType(item.ChartType);
				if (seriesAxisType2 != seriesAxisType)
				{
					return false;
				}
				if (seriesAxisType2 == SeriesAxisType.NonAxis && newChartType != SeriesChartType.Radar && newChartType != SeriesChartType.Polar)
				{
					return false;
				}
			}
		}
		return true;
	}

	public static SeriesAxisType GetSeriesAxisType(SeriesChartType chartType)
	{
		SeriesAxisType result = SeriesAxisType.HorizontalXAxis;
		switch (chartType)
		{
		case SeriesChartType.Point:
		case SeriesChartType.Bubble:
		case SeriesChartType.Line:
		case SeriesChartType.Spline:
		case SeriesChartType.StepLine:
		case SeriesChartType.FastLine:
		case SeriesChartType.Column:
		case SeriesChartType.StackedColumn:
		case SeriesChartType.StackedColumn100:
		case SeriesChartType.Area:
		case SeriesChartType.SplineArea:
		case SeriesChartType.StackedArea:
		case SeriesChartType.StackedArea100:
		case SeriesChartType.Stock:
		case SeriesChartType.Candlestick:
		case SeriesChartType.Range:
		case SeriesChartType.SplineRange:
		case SeriesChartType.RangeColumn:
		case SeriesChartType.ErrorBar:
		case SeriesChartType.BoxPlot:
		case SeriesChartType.Renko:
		case SeriesChartType.Kagi:
			result = SeriesAxisType.HorizontalXAxis;
			break;
		case SeriesChartType.Pie:
		case SeriesChartType.Doughnut:
		case SeriesChartType.Radar:
		case SeriesChartType.Polar:
		case SeriesChartType.ThreeLineBreak:
		case SeriesChartType.PointAndFigure:
		case SeriesChartType.Funnel:
		case SeriesChartType.Pyramid:
			result = SeriesAxisType.NonAxis;
			break;
		case SeriesChartType.Bar:
		case SeriesChartType.StackedBar:
		case SeriesChartType.StackedBar100:
		case SeriesChartType.RangeBar:
			result = SeriesAxisType.VerticalXAxis;
			break;
		}
		return result;
	}

	public static Series FindSeries(SeriesCollection seriesCollection, string name)
	{
		foreach (Series item in seriesCollection)
		{
			if (string.Compare(item.Name, name, StringComparison.OrdinalIgnoreCase) == 0)
			{
				return item;
			}
		}
		return null;
	}

	internal static string GetUniqueSeriesName(System.Web.UI.DataVisualization.Charting.Chart chart, string seriesName)
	{
		if (FindSeries(chart.Series, seriesName) == null)
		{
			return seriesName;
		}
		Regex regex = new Regex("\\d*$");
		Match match = regex.Match(seriesName);
		checked
		{
			if (match.Success && match.Value.Length < 10)
			{
				try
				{
					int num = Convert.ToInt32(match.Value, CultureInfo.InvariantCulture) + 1;
					string text = seriesName.Replace(match.Value, num.ToString(CultureInfo.InvariantCulture));
					while (FindSeries(chart.Series, text) != null)
					{
						text = seriesName.Replace(match.Value, num++.ToString(CultureInfo.InvariantCulture));
					}
					return text;
				}
				catch
				{
					return seriesName + "1";
				}
			}
			return seriesName + "1";
		}
	}

	internal static void FixKnownChartIssues(Microsoft.Office.Server.WebControls.Chart renderChart)
	{
	}

	public static int GetFormulasParametersNumber(string formulaType)
	{
		switch (formulaType)
		{
		case "Perfomance":
		case "Mean":
		case "Median":
			return 0;
		case "DetrendedPriceOscillator":
		case "RateOfChange":
		case "RelativeStrengthIndex":
		case "StandardDeviation":
		case "TRIX":
			return 1;
		case "BollingerBands":
		case "MovingAverage":
		case "ExponentialMovingAverage":
		case "TriangularMovingAverage":
		case "WeightedMovingAverage":
		case "MACD":
		case "Envelopes":
			return 2;
		case "Error":
			return 3;
		case "BoxPlot":
		case "Forecasting":
			return 5;
		default:
			return 0;
		}
	}

	public static bool IsFinancialFormula(string formulaType)
	{
		if (!IsStatisticalFormula(formulaType) && !IsErrorBar(formulaType))
		{
			return !IsBoxPlot(formulaType);
		}
		return false;
	}

	public static bool IsStatisticalFormula(string formulaType)
	{
		if (!(formulaType == "Mean"))
		{
			return formulaType == "Median";
		}
		return true;
	}

	public static bool IsErrorBar(string formulaType)
	{
		return formulaType == "Error";
	}

	public static bool IsBoxPlot(string formulaType)
	{
		return formulaType == "BoxPlot";
	}
}
