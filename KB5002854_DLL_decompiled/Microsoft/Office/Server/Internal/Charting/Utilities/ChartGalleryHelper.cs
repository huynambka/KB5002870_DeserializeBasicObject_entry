using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.Text;
using System.Web.UI.DataVisualization.Charting;
using System.Web.UI.WebControls;
using System.Xml;
using Microsoft.Office.Server.Internal.Charting.WebParts.Resources;
using Microsoft.Office.Server.WebControls;

namespace Microsoft.Office.Server.Internal.Charting.Utilities;

internal class ChartGalleryHelper
{
	private const string DEFAULT_Y_VALUE_NAME = "Value Y";

	private bool volumeAreaAdded;

	private bool chartTypeListLoading;

	private string[] groups = new string[16]
	{
		"Column", "Bar", "Area", "Line", "Point/Bubble", "Financial", "Pie", "Radar", "Rose", "Polar",
		"Gantt/RangeColumn", "Range", "ErrorBar", "BoxPlot", "Funnel", "Pyramid"
	};

	public string[] Groups => groups;

	public void LoadGallery(string path, string groupName, string chartTheme, bool show3D, bool image, Size imageSize, XmlNode templatesNode)
	{
		chartTypeListLoading = true;
		using (System.Web.UI.DataVisualization.Charting.Chart chart = new System.Web.UI.DataVisualization.Charting.Chart())
		{
			for (int i = 0; i < 10; i = checked(i + 1))
			{
				chart.Serializer.Reset();
				InitChart(chart, imageSize, show3D);
				string text = string.Empty;
				switch (groupName)
				{
				case "Column":
					text = SetColumnChartData(chart, i, show3D);
					break;
				case "Bar":
					text = SetBarChartData(chart, i, show3D);
					break;
				case "Line":
					text = SetLineChartData(chart, i, show3D);
					break;
				case "Point/Bubble":
					text = SetPointChartData(chart, i, show3D);
					break;
				case "Area":
					text = SetAreaChartData(chart, i, show3D);
					break;
				case "Financial":
					text = SetFinancialChartData(chart, i, show3D);
					break;
				case "Pie":
					text = SetPieChartData(chart, i, show3D);
					break;
				case "Radar":
					text = SetRadarChartData(chart, i, show3D);
					break;
				case "ErrorBar":
					text = SetErrorBarChartData(chart, i, show3D);
					break;
				case "BoxPlot":
					text = SetBoxPlotChartData(chart, i, show3D);
					break;
				case "Range":
					text = SetRangeChartData(chart, i, show3D);
					break;
				case "Gantt/RangeColumn":
					text = SetGanttChartData(chart, i, show3D);
					break;
				case "Polar":
					text = SetPolarChartData(chart, i, show3D);
					break;
				case "Funnel":
					text = SetFunnelChartData(chart, i, show3D);
					break;
				case "Pyramid":
					text = SetPyramidChartData(chart, i, show3D);
					break;
				case "High Performance":
					text = SetHighPerformanceChartData(chart, i, show3D);
					break;
				}
				if (string.IsNullOrEmpty(text))
				{
					break;
				}
				if (string.Compare(chart.Series["Series 2"].ChartArea, "Volume", StringComparison.OrdinalIgnoreCase) != 0)
				{
					chart.Series["Series 2"].ChartArea = "Default";
					chart.Series["Series 2"].IsVisibleInLegend = true;
					if (chart.Series[0].ChartType == SeriesChartType.Stock || chart.Series[0].ChartType == SeriesChartType.Candlestick || chart.Series[0].ChartType == SeriesChartType.Pie || chart.Series[0].ChartType == SeriesChartType.ErrorBar || chart.Series[0].ChartType == SeriesChartType.BoxPlot || chart.Series[0].ChartType == SeriesChartType.Renko || chart.Series[0].ChartType == SeriesChartType.Kagi || chart.Series[0].ChartType == SeriesChartType.ThreeLineBreak || chart.Series[0].ChartType == SeriesChartType.PointAndFigure || chart.Series[0].ChartType == SeriesChartType.Doughnut)
					{
						chart.Series["Series 2"].ChartArea = "";
						chart.Series["Series 2"].IsVisibleInLegend = false;
					}
				}
				if (chart.Series[0].ChartType == SeriesChartType.Renko)
				{
					chart.Series[0]["BoxSize"] = "1";
					chart.Series[0].Points.Clear();
					chart.Series[0].Points.AddY(3, 0, 0, 0);
					chart.Series[0].Points.AddY(8, 0, 0, 0);
					chart.Series[0].Points.AddY(4, 0, 0, 0);
					chart.Series[0].Points.AddY(9, 0, 0, 0);
					chart.Series[0].Points.AddY(7, 0, 0, 0);
				}
				else if (chart.Series[0].ChartType == SeriesChartType.PointAndFigure)
				{
					chart.Series[0]["BoxSize"] = "1";
					chart.Series[0].Points.Clear();
					chart.Series[0].Points.AddY(3, 0, 0, 0);
					chart.Series[0].Points.AddY(8, 0, 0, 0);
					chart.Series[0].Points.AddY(4, 0, 0, 0);
					chart.Series[0].Points.AddY(9, 0, 0, 0);
					chart.Series[0].Points.AddY(7, 0, 0, 0);
					chart.Series[0].Points.AddY(5, 0, 0, 0);
					chart.Series[0].Points.AddY(10, 0, 0, 0);
					chart.Series[0].Points.AddY(7, 0, 0, 0);
				}
				else if (chart.Series[0].ChartType == SeriesChartType.Kagi)
				{
					chart.Series[0]["BoxSize"] = "0.5";
					chart.Series[0].Points.Clear();
					chart.Series[0].Points.AddY(3, 0, 0, 0);
					chart.Series[0].Points.AddY(5, 0, 0, 0);
					chart.Series[0].Points.AddY(2, 0, 0, 0);
					chart.Series[0].Points.AddY(9, 0, 0, 0);
					chart.Series[0].Points.AddY(6, 0, 0, 0);
					chart.Series[0].Points.AddY(12, 0, 0, 0);
					chart.Series[0].Points.AddY(3, 0, 0, 0);
					chart.Series[0].Points.AddY(9, 0, 0, 0);
					chart.Series[0].Points.AddY(5, 0, 0, 0);
				}
				else if (chart.Series[0].ChartType == SeriesChartType.ThreeLineBreak)
				{
					chart.Series[0]["BoxSize"] = "0.5";
					chart.Series[0].Points.Clear();
					chart.Series[0].Points.AddY(3, 0, 0, 0);
					chart.Series[0].Points.AddY(5, 0, 0, 0);
					chart.Series[0].Points.AddY(2, 0, 0, 0);
					chart.Series[0].Points.AddY(9, 0, 0, 0);
					chart.Series[0].Points.AddY(6, 0, 0, 0);
					chart.Series[0].Points.AddY(12, 0, 0, 0);
					chart.Series[0].Points.AddY(3, 0, 0, 0);
					chart.Series[0].Points.AddY(9, 0, 0, 0);
					chart.Series[0].Points.AddY(5, 0, 0, 0);
					chart.Series[0].Points.AddY(8, 0, 0, 0);
					chart.Series[0].Points.AddY(2, 0, 0, 0);
					chart.Series[0].Points.AddY(4, 0, 0, 0);
					chart.Series[0].Points.AddY(3, 0, 0, 0);
					chart.Series[0].Points.AddY(10, 0, 0, 0);
					chart.Series[0].Points.AddY(6, 0, 0, 0);
					chart.Series[0].Points.AddY(2, 0, 0, 0);
					chart.Series[0].Points.AddY(12, 0, 0, 0);
				}
				else if (chart.Series[0].ChartType == SeriesChartType.Polar)
				{
					chart.Series["Series 1"].Points[0].XValue = 0.0;
					chart.Series["Series 1"].Points[1].XValue = 45.0;
					chart.Series["Series 1"].Points[2].XValue = 135.0;
					chart.Series["Series 1"].Points[3].XValue = 180.0;
					chart.Series["Series 1"].Points[4].XValue = 220.0;
					chart.Series["Series 2"].Points[0].XValue = 0.0;
					chart.Series["Series 2"].Points[1].XValue = 45.0;
					chart.Series["Series 2"].Points[2].XValue = 135.0;
					chart.Series["Series 2"].Points[3].XValue = 180.0;
					chart.Series["Series 2"].Points[4].XValue = 220.0;
				}
				else if (chart.Series[0].ChartType == SeriesChartType.Funnel)
				{
					chart.Series["Series 1"].Points[0].YValues[0] = 100.0;
					chart.Series["Series 1"].Points[1].YValues[0] = 85.0;
					chart.Series["Series 1"].Points[2].YValues[0] = 50.0;
					chart.Series["Series 1"].Points[3].YValues[0] = 40.0;
					chart.Series["Series 1"].Points[4].YValues[0] = 10.0;
					chart.Series["Series 2"].Points[0].YValues[0] = 100.0;
					chart.Series["Series 2"].Points[1].YValues[0] = 85.0;
					chart.Series["Series 2"].Points[2].YValues[0] = 50.0;
					chart.Series["Series 2"].Points[3].YValues[0] = 30.0;
					chart.Series["Series 2"].Points[4].YValues[0] = 30.0;
				}
				ApplyAppearanceStyle(chart, chartTheme);
				foreach (Series item in chart.Series)
				{
					if (item.ChartType == SeriesChartType.Funnel || item.ChartType == SeriesChartType.Pyramid)
					{
						item.Font = new Font(item.Font.FontFamily, 6f);
					}
				}
				string fileName = GetFileName(text);
				int num;
				if (show3D)
				{
					fileName += "3D";
					num = 3;
				}
				else
				{
					fileName += "2D";
					num = 2;
				}
				chart.BorderSkin.SkinStyle = BorderSkinStyle.None;
				chart.BorderStyle = BorderStyle.NotSet;
				if (image)
				{
					string imageFileName = path + "Template_" + fileName + ".png";
					chart.SaveImage(imageFileName, ChartImageFormat.Png);
					continue;
				}
				if (templatesNode != null)
				{
					XmlElement xmlElement = templatesNode.OwnerDocument.CreateElement("Template");
					XmlAttribute xmlAttribute = templatesNode.OwnerDocument.CreateAttribute("id");
					xmlAttribute.Value = fileName;
					xmlElement.Attributes.Append(xmlAttribute);
					xmlAttribute = templatesNode.OwnerDocument.CreateAttribute("dimensions");
					xmlAttribute.Value = num.ToString(CultureInfo.InvariantCulture);
					xmlElement.Attributes.Append(xmlAttribute);
					xmlAttribute = templatesNode.OwnerDocument.CreateAttribute("text");
					xmlAttribute.Value = text;
					xmlElement.Attributes.Append(xmlAttribute);
					xmlAttribute = templatesNode.OwnerDocument.CreateAttribute("categoryId");
					xmlAttribute.Value = groupName;
					xmlElement.Attributes.Append(xmlAttribute);
					templatesNode.AppendChild(xmlElement);
				}
				chart.Serializer.Save(path + fileName + ".xml");
			}
		}
		chartTypeListLoading = false;
	}

	private static string GetFileName(string itemName)
	{
		StringBuilder stringBuilder = new StringBuilder();
		for (int i = 0; i < itemName.Length; i = checked(i + 1))
		{
			if (!char.IsWhiteSpace(itemName[i]) && !char.IsSymbol(itemName[i]) && !char.IsPunctuation(itemName[i]))
			{
				stringBuilder.Append(itemName[i]);
			}
		}
		return stringBuilder.ToString();
	}

	public void CustomizeChartControl(System.Web.UI.DataVisualization.Charting.Chart chartControl, string groupName, int selectedChartTypeIndex, string chartTheme, Size chartSize, bool show3D)
	{
		List<Series> list = new List<Series>();
		chartControl.Serializer.Reset();
		InitChart(chartControl, chartSize, show3D);
		foreach (Series item in chartControl.Series)
		{
			if (item.ChartType == SeriesChartType.ErrorBar && item.IsCustomPropertySet("ErrorBarSeries"))
			{
				list.Add(item);
				continue;
			}
			if (item.ChartArea != "Volume")
			{
				int isVisibleInLegend;
				switch (groupName)
				{
				default:
					isVisibleInLegend = 1;
					break;
				case "BoxPlot":
				case "ErrorBar":
				case "Pie":
				case "Financial":
					isVisibleInLegend = 0;
					break;
				}
				item.IsVisibleInLegend = (byte)isVisibleInLegend != 0;
				object chartArea;
				switch (groupName)
				{
				default:
					chartArea = "Default";
					break;
				case "BoxPlot":
				case "ErrorBar":
				case "Pie":
				case "Financial":
					chartArea = "";
					break;
				}
				item.ChartArea = (string)chartArea;
			}
			foreach (DataPoint point in item.Points)
			{
				point.DeleteCustomProperty("Color");
			}
		}
		foreach (Series item2 in list)
		{
			chartControl.Series.Remove(item2);
		}
		if (volumeAreaAdded)
		{
			try
			{
				foreach (Series item3 in chartControl.Series)
				{
					if (item3.ChartArea == "Volume")
					{
						object chartArea2;
						switch (groupName)
						{
						default:
							chartArea2 = "Default";
							break;
						case "BoxPlot":
						case "ErrorBar":
						case "Pie":
						case "Financial":
							chartArea2 = "";
							break;
						}
						item3.ChartArea = (string)chartArea2;
					}
				}
				chartControl.ChartAreas.Remove(chartControl.ChartAreas["Volume"]);
			}
			catch
			{
			}
			volumeAreaAdded = false;
		}
		switch (groupName)
		{
		case "Column":
			SetColumnChartData(chartControl, selectedChartTypeIndex, show3D);
			break;
		case "Bar":
			SetBarChartData(chartControl, selectedChartTypeIndex, show3D);
			break;
		case "Line":
			SetLineChartData(chartControl, selectedChartTypeIndex, show3D);
			break;
		case "Point/Bubble":
			SetPointChartData(chartControl, selectedChartTypeIndex, show3D);
			break;
		case "Area":
			SetAreaChartData(chartControl, selectedChartTypeIndex, show3D);
			break;
		case "Financial":
			SetFinancialChartData(chartControl, selectedChartTypeIndex, show3D);
			chartControl.Series[0].IsVisibleInLegend = true;
			chartControl.Series[0].ChartArea = "Default";
			break;
		case "Pie":
			SetPieChartData(chartControl, selectedChartTypeIndex, show3D);
			chartControl.Series[0].IsVisibleInLegend = true;
			chartControl.Series[0].ChartArea = "Default";
			break;
		case "Radar":
			SetRadarChartData(chartControl, selectedChartTypeIndex, show3D);
			break;
		case "ErrorBar":
			SetErrorBarChartData(chartControl, selectedChartTypeIndex, show3D);
			chartControl.Series[0].IsVisibleInLegend = true;
			chartControl.Series[0].ChartArea = "Default";
			break;
		case "BoxPlot":
			SetBoxPlotChartData(chartControl, selectedChartTypeIndex, show3D);
			chartControl.Series[0].IsVisibleInLegend = true;
			chartControl.Series[0].ChartArea = "Default";
			break;
		case "Range":
			SetRangeChartData(chartControl, selectedChartTypeIndex, show3D);
			break;
		case "Gantt/RangeColumn":
			SetGanttChartData(chartControl, selectedChartTypeIndex, show3D);
			break;
		case "Polar":
			SetPolarChartData(chartControl, selectedChartTypeIndex, show3D);
			break;
		case "Funnel":
			SetFunnelChartData(chartControl, selectedChartTypeIndex, show3D);
			break;
		case "Pyramid":
			SetPyramidChartData(chartControl, selectedChartTypeIndex, show3D);
			break;
		case "High Performance":
			SetHighPerformanceChartData(chartControl, selectedChartTypeIndex, show3D);
			break;
		}
		string text = ",ERRORBAR,BAR,DOUGHNUT,PIE,100%STACKEDCOLUMN,100%STACKEDBAR,RADAR,ROSE,100%STACKEDAREA,GANTT,";
		if (chartControl.Series.Count > 0 && text.IndexOf("," + chartControl.Series[0].ChartType.ToString().ToUpper(CultureInfo.InvariantCulture) + ",", StringComparison.OrdinalIgnoreCase) == -1)
		{
			foreach (Series item4 in list)
			{
				if (chartControl.Series.IndexOf(item4.Name) == -1)
				{
					chartControl.Series.Add(item4);
				}
			}
		}
		if (!string.IsNullOrEmpty(chartTheme))
		{
			ApplyAppearanceStyle(chartControl, chartTheme);
		}
	}

	internal static string[] GetYValueNames(string groupName, int chartTypeIndex, bool show3D)
	{
		switch (groupName)
		{
		case "BoxPlot":
			return GetYValueNames(SeriesChartType.BoxPlot);
		case "ErrorBar":
			return GetYValueNames(SeriesChartType.ErrorBar);
		case "Range":
			return GetYValueNames(SeriesChartType.Range);
		case "Financial":
			if (chartTypeIndex == 0 || chartTypeIndex == 1 || (show3D && (chartTypeIndex == 6 || chartTypeIndex == 7)) || (!show3D && (chartTypeIndex == 7 || chartTypeIndex == 8)))
			{
				return new string[4] { "High Value", "Low Value", "Open Value", "Close Value" };
			}
			if (!show3D && chartTypeIndex == 6)
			{
				return new string[5] { "High Value", "Low Value", "Open Value", "Close Value", "Volume" };
			}
			break;
		case "Point/Bubble":
			if (chartTypeIndex == 2)
			{
				return GetYValueNames(SeriesChartType.Bubble);
			}
			break;
		case "Gantt/RangeColumn":
			if (chartTypeIndex == 0 || chartTypeIndex == 1 || chartTypeIndex == 2)
			{
				return GetYValueNames(SeriesChartType.RangeBar);
			}
			break;
		}
		return new string[1] { "Value Y" };
	}

	internal static string[] GetYValueNames(string seriesTypeName)
	{
		try
		{
			return GetYValueNames((SeriesChartType)Enum.Parse(typeof(SeriesChartType), seriesTypeName));
		}
		catch
		{
			return new string[1] { "Value Y" };
		}
	}

	internal static string[] GetYValueNames(SeriesChartType seriesType)
	{
		switch (seriesType)
		{
		case SeriesChartType.BoxPlot:
			return new string[6] { "Lower Whisker", "Upper Whisker", "Lower Box", "Upper Box", "Average", "Median" };
		case SeriesChartType.Bubble:
			return new string[2] { "Bubble", "Bubble Size" };
		case SeriesChartType.Stock:
		case SeriesChartType.Candlestick:
			return new string[4] { "High Value", "Low Value", "Open Value", "Close Value" };
		case SeriesChartType.ErrorBar:
			return new string[3] { "Center Value", "Lower Error", "Upper Error" };
		case SeriesChartType.RangeBar:
			return new string[2] { "Start Value", "End Value" };
		case SeriesChartType.Range:
		case SeriesChartType.SplineRange:
		case SeriesChartType.RangeColumn:
			return new string[2] { "Top Value", "Bottom Value" };
		default:
			return new string[1] { "Value Y" };
		}
	}

	internal static bool IsMultiAreaChart(string groupName, int chartTypeIndex, bool show3D)
	{
		if (groupName == "Financial" && chartTypeIndex == 6 && !show3D)
		{
			return true;
		}
		return false;
	}

	internal static void ReApplyAppearance(System.Web.UI.DataVisualization.Charting.Chart chart)
	{
		switch (chart.Palette)
		{
		case ChartColorPalette.EarthTones:
			ApplyEarthTonesStyle(chart);
			break;
		case ChartColorPalette.Pastel:
			ApplyLightSteelBlueStyle(chart);
			break;
		case ChartColorPalette.Grayscale:
			ApplyGrayScaleStyle(chart);
			break;
		case ChartColorPalette.SemiTransparent:
			ApplySemiTransparentStyle(chart);
			break;
		case ChartColorPalette.Excel:
			ApplyExcelLikeStyle(chart);
			break;
		case ChartColorPalette.Light:
			ApplyLightBeigeStyle(chart);
			break;
		case ChartColorPalette.Berry:
			ApplyBerryStyle(chart);
			break;
		case ChartColorPalette.Chocolate:
			ApplyChocolateStyle(chart);
			break;
		case ChartColorPalette.Fire:
			ApplyFireStyle(chart);
			break;
		case ChartColorPalette.SeaGreen:
			ApplyGreenBlueStyle(chart);
			break;
		case ChartColorPalette.BrightPastel:
			ApplyDefaultStyle(chart);
			break;
		}
	}

	internal static string GetPaletteName(ChartColorPalette palette)
	{
		switch (palette)
		{
		case ChartColorPalette.Grayscale:
		case ChartColorPalette.EarthTones:
		case ChartColorPalette.SemiTransparent:
		case ChartColorPalette.Berry:
		case ChartColorPalette.Chocolate:
		case ChartColorPalette.Fire:
		case ChartColorPalette.BrightPastel:
			return palette.ToString();
		case ChartColorPalette.Excel:
			return "ExcelLike";
		case ChartColorPalette.Light:
			return "LightBeige";
		case ChartColorPalette.Pastel:
			return "LightSteelBlue";
		case ChartColorPalette.SeaGreen:
			return "GreenBlue";
		default:
			return ChartColorPalette.BrightPastel.ToString();
		}
	}

	internal static bool DetermineChartType(System.Web.UI.DataVisualization.Charting.Chart chart, out string chartTypeGroupName, out int chartGalleryIndex, out bool exactMatch)
	{
		if (chart.ChartAreas.Count == 2 && !chart.ChartAreas[0].Area3DStyle.Enable3D && chart.Series.Count == 2 && chart.Series[0].ChartType == SeriesChartType.Stock && chart.Series[1].ChartType == SeriesChartType.Column)
		{
			chartTypeGroupName = "Financial";
			chartGalleryIndex = 6;
			exactMatch = true;
			return true;
		}
		string text = string.Empty;
		int num = -1;
		exactMatch = false;
		if (chart.Series.Count > 0)
		{
			Series series = chart.Series[0];
			SeriesChartType chartType = series.ChartType;
			switch (chartType)
			{
			case SeriesChartType.Area:
			case SeriesChartType.SplineArea:
			case SeriesChartType.StackedArea:
			case SeriesChartType.StackedArea100:
				text = "Area";
				break;
			case SeriesChartType.Bar:
			case SeriesChartType.StackedBar:
			case SeriesChartType.StackedBar100:
				text = "Bar";
				break;
			case SeriesChartType.Column:
			case SeriesChartType.StackedColumn:
			case SeriesChartType.StackedColumn100:
				text = "Column";
				break;
			case SeriesChartType.Pie:
			case SeriesChartType.Doughnut:
				text = "Pie";
				break;
			case SeriesChartType.FastLine:
			case SeriesChartType.Funnel:
				text = "Funnel";
				break;
			case SeriesChartType.Renko:
			case SeriesChartType.ThreeLineBreak:
			case SeriesChartType.Kagi:
			case SeriesChartType.PointAndFigure:
				text = "Financial";
				break;
			case SeriesChartType.Line:
			case SeriesChartType.Spline:
			case SeriesChartType.StepLine:
				text = "Line";
				break;
			case SeriesChartType.Point:
				text = "Point/Bubble";
				break;
			case SeriesChartType.Polar:
				text = "Polar";
				break;
			case SeriesChartType.Pyramid:
				text = "Pyramid";
				break;
			case SeriesChartType.Radar:
				text = "Radar";
				break;
			}
			switch (chartType)
			{
			case SeriesChartType.Point:
			case SeriesChartType.Line:
			case SeriesChartType.Spline:
			case SeriesChartType.FastLine:
			case SeriesChartType.Bar:
			case SeriesChartType.StackedBar:
			case SeriesChartType.Column:
			case SeriesChartType.StackedColumn:
			case SeriesChartType.Area:
			case SeriesChartType.SplineArea:
			case SeriesChartType.Pie:
			case SeriesChartType.Doughnut:
			case SeriesChartType.Radar:
			case SeriesChartType.Polar:
			case SeriesChartType.Funnel:
			case SeriesChartType.Pyramid:
				num = 1;
				break;
			case SeriesChartType.StepLine:
			case SeriesChartType.StackedBar100:
			case SeriesChartType.StackedColumn100:
			case SeriesChartType.StackedArea:
			case SeriesChartType.Renko:
				num = 2;
				break;
			case SeriesChartType.StackedArea100:
			case SeriesChartType.Kagi:
				num = 3;
				break;
			case SeriesChartType.ThreeLineBreak:
				num = 4;
				break;
			case SeriesChartType.PointAndFigure:
				num = 5;
				break;
			}
			if (num > -1)
			{
				chartTypeGroupName = text;
				chartGalleryIndex = num;
				if (chart.ChartAreas.Count > 1)
				{
					exactMatch = false;
					return true;
				}
				foreach (Series item in chart.Series)
				{
					if (item.ChartType != chartType)
					{
						exactMatch = false;
						return true;
					}
				}
				return true;
			}
			switch (chartType)
			{
			case SeriesChartType.BoxPlot:
				text = "BoxPlot";
				break;
			case SeriesChartType.Bubble:
				text = "Point/Bubble";
				break;
			case SeriesChartType.Stock:
			case SeriesChartType.Candlestick:
				text = "Financial";
				break;
			case SeriesChartType.ErrorBar:
				text = "ErrorBar";
				break;
			case SeriesChartType.RangeBar:
			case SeriesChartType.RangeColumn:
				text = "Gantt/RangeColumn";
				break;
			case SeriesChartType.Range:
			case SeriesChartType.SplineRange:
				text = "Range";
				break;
			}
			switch (chartType)
			{
			case SeriesChartType.Stock:
			case SeriesChartType.Range:
			case SeriesChartType.RangeBar:
			case SeriesChartType.ErrorBar:
			case SeriesChartType.BoxPlot:
				num = 0;
				break;
			case SeriesChartType.Candlestick:
			case SeriesChartType.SplineRange:
				num = 1;
				break;
			case SeriesChartType.Bubble:
				num = 2;
				break;
			case SeriesChartType.RangeColumn:
				num = 3;
				break;
			}
			chartTypeGroupName = text;
			chartGalleryIndex = num;
			if (num > -1)
			{
				if (chart.ChartAreas.Count == 1 && chart.Series.Count == 1)
				{
					exactMatch = true;
				}
				return true;
			}
		}
		chartTypeGroupName = text;
		chartGalleryIndex = num;
		exactMatch = false;
		return false;
	}

	internal static void ApplyAppearanceStyle(System.Web.UI.DataVisualization.Charting.Chart chart, string styleName)
	{
		chart.Serializer.NonSerializableContent = "";
		switch (styleName)
		{
		case "EarthTones":
			ApplyEarthTonesStyle(chart);
			return;
		case "LightSteelBlue":
			ApplyLightSteelBlueStyle(chart);
			return;
		case "GrayScale":
			ApplyGrayScaleStyle(chart);
			return;
		case "SemiTransparent":
			ApplySemiTransparentStyle(chart);
			return;
		case "ExcelLike":
			ApplyExcelLikeStyle(chart);
			return;
		case "LightBeige":
			ApplyLightBeigeStyle(chart);
			return;
		case "Berry":
			ApplyBerryStyle(chart);
			return;
		case "Chocolate":
			ApplyChocolateStyle(chart);
			return;
		case "Fire":
			ApplyFireStyle(chart);
			return;
		case "GreenBlue":
			ApplyGreenBlueStyle(chart);
			return;
		}
		if (styleName == ChartTheme.BrightPastel.ToString())
		{
			ApplyDefaultStyle(chart);
			return;
		}
		throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, GlobalResources.UnknownappearancestyleExceptionMessage, new object[1] { styleName }));
	}

	public static void ApplyTransparency(Microsoft.Office.Server.WebControls.Chart chart, Transparency transparency)
	{
		ApplyTransparency(chart, checked((byte)transparency));
	}

	public static void ApplyTransparency(Microsoft.Office.Server.WebControls.Chart chart, byte alfa)
	{
		checked
		{
			using Microsoft.Office.Server.WebControls.Chart chart2 = new Microsoft.Office.Server.WebControls.Chart();
			ChartHelper.CopyChartProperties(chart, chart2);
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
			chart.PaletteCustomColors = new Color[255];
			for (int j = 0; j < 255; j++)
			{
				ref Color reference = ref chart.PaletteCustomColors[j];
				reference = Color.FromArgb(alfa, chart2.Series[j].Points[0].Color);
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

	private static void InitChart(System.Web.UI.DataVisualization.Charting.Chart chart, Size chartSize, bool show3D)
	{
		chart.BackColor = Color.Transparent;
		chart.BorderWidth = 0;
		chart.Palette = ChartColorPalette.Pastel;
		chart.Legends.Add(new Legend("Default"));
		chart.Legends[0].Enabled = false;
		chart.Width = chartSize.Width;
		chart.Height = chartSize.Height;
		chart.ChartAreas.Add("Default");
		InitChartArea(chart.ChartAreas["Default"], show3D);
		chart.Series.Add("Series 1");
		chart.Series["Series 1"].YValuesPerPoint = 4;
		chart.Series["Series 1"].Points.AddY(3, 1, 1.2, 2.5);
		chart.Series["Series 1"].Points.AddY(7, 3, 5.5, 4);
		chart.Series["Series 1"].Points.AddY(3, 1, 1.5, 2.1);
		chart.Series["Series 1"].Points.AddY(5, 2, 4, 3.2);
		chart.Series["Series 1"].Points.AddY(8, 1, 4, 7);
		chart.Series.Add("Series 2");
		chart.Series["Series 2"].YValuesPerPoint = 4;
		chart.Series["Series 2"].Points.AddY(9, 3, 8, 4);
		chart.Series["Series 2"].Points.AddY(4, 2, 2.5, 2.8);
		chart.Series["Series 2"].Points.AddY(6, 1, 2, 3);
		chart.Series["Series 2"].Points.AddY(2, 0.1, 0.5, 1.9);
		chart.Series["Series 2"].Points.AddY(7, 4, 6, 5.5);
	}

	private static void InitChartArea(ChartArea area, bool show3D)
	{
		area.AxisX2.Enabled = AxisEnabled.True;
		area.AxisY2.Enabled = AxisEnabled.True;
		area.AxisX.LabelStyle.Enabled = false;
		area.AxisX.MajorTickMark.Enabled = false;
		area.AxisY.LabelStyle.Enabled = false;
		area.AxisY.MajorTickMark.Enabled = false;
		area.AxisX2.LabelStyle.Enabled = false;
		area.AxisX2.MajorTickMark.Enabled = false;
		area.AxisX2.MajorGrid.Enabled = false;
		area.AxisY2.LabelStyle.Enabled = false;
		area.AxisY2.MajorTickMark.Enabled = false;
		area.AxisY2.MajorGrid.Enabled = false;
		area.Area3DStyle.WallWidth = 4;
		area.BackColor = Color.FromArgb(235, 235, 235);
		area.ShadowOffset = 2;
		area.AxisX.MajorGrid.LineColor = (show3D ? Color.Gray : Color.LightGray);
		area.AxisY.MajorGrid.LineColor = (show3D ? Color.Gray : Color.LightGray);
	}

	private static string SetColumnChartData(System.Web.UI.DataVisualization.Charting.Chart chart, int index, bool show3D)
	{
		chart.Serializer.SerializableContent = "*.Perspective,*.Enable3D,*.Clustered,*.PointDepth,*.PointGapDepth,*.RightAngleAxes,*.XAngle,*.YAngle";
		chart.Serializer.NonSerializableContent = "*.*";
		chart.Serializer.Reset();
		chart.Serializer.SerializableContent = "";
		chart.Serializer.NonSerializableContent = "";
		foreach (Series item in chart.Series)
		{
			item.DeleteCustomProperty("PointWidth");
			item.DeleteCustomProperty("DrawingStyle");
			item.DeleteCustomProperty("ShowOpenClose");
			item.BorderWidth = 1;
			item.MarkerStyle = MarkerStyle.None;
			item.BorderDashStyle = ChartDashStyle.Solid;
			item.MarkerSize = 5;
		}
		chart.ChartAreas[0].AxisX.IsMarginVisible = true;
		chart.ChartAreas[0].AxisY.IsReversed = false;
		chart.ChartAreas[0].AxisY2.IsReversed = false;
		chart.ChartAreas[0].Area3DStyle.Enable3D = show3D;
		if (show3D)
		{
			chart.ChartAreas[0].Area3DStyle.LightStyle = LightStyle.Realistic;
			switch (index)
			{
			case 0:
				foreach (Series item2 in chart.Series)
				{
					item2.ChartType = SeriesChartType.Column;
					item2.BorderColor = Color.FromArgb(64, 64, 64);
				}
				return "Column";
			case 1:
				foreach (Series item3 in chart.Series)
				{
					item3.ChartType = SeriesChartType.StackedColumn;
					item3.BorderColor = Color.FromArgb(64, 64, 64);
				}
				return "Stacked Column";
			case 2:
				foreach (Series item4 in chart.Series)
				{
					item4.ChartType = SeriesChartType.StackedColumn100;
					item4.BorderColor = Color.FromArgb(64, 64, 64);
				}
				return "100% Stacked Column";
			case 3:
				chart.ChartAreas[0].Area3DStyle.IsClustered = true;
				foreach (Series item5 in chart.Series)
				{
					item5.ChartType = SeriesChartType.Column;
					item5["DrawingStyle"] = "Cylinder";
					item5.BorderColor = Color.FromArgb(64, 64, 64);
				}
				return "Cylinder";
			case 4:
				chart.ChartAreas[0].Area3DStyle.IsClustered = true;
				foreach (Series item6 in chart.Series)
				{
					item6.ChartType = SeriesChartType.Column;
					item6.BorderColor = Color.FromArgb(64, 64, 64);
				}
				return "Clustered Column";
			case 5:
				chart.ChartAreas[0].Area3DStyle.Perspective = 30;
				chart.ChartAreas[0].Area3DStyle.IsClustered = true;
				chart.ChartAreas[0].Area3DStyle.IsRightAngleAxes = false;
				foreach (Series item7 in chart.Series)
				{
					item7.ChartType = SeriesChartType.Column;
					item7.BorderColor = Color.FromArgb(64, 64, 64);
				}
				return "Column with Perspective";
			}
		}
		else
		{
			switch (index)
			{
			case 0:
				foreach (Series item8 in chart.Series)
				{
					item8.ChartType = SeriesChartType.Column;
					item8.BorderColor = Color.FromArgb(64, 64, 64);
					item8.ShadowOffset = 1;
				}
				return "Column";
			case 1:
				foreach (Series item9 in chart.Series)
				{
					item9.ChartType = SeriesChartType.StackedColumn;
					item9.BorderColor = Color.FromArgb(64, 64, 64);
					item9.ShadowOffset = 1;
				}
				return "Stacked Column";
			case 2:
				foreach (Series item10 in chart.Series)
				{
					item10.ChartType = SeriesChartType.StackedColumn100;
					item10.BorderColor = Color.FromArgb(64, 64, 64);
					item10.ShadowOffset = 1;
				}
				return "100% Stacked Column";
			case 3:
				chart.ChartAreas[0].AxisY.IsReversed = true;
				chart.ChartAreas[0].AxisY2.IsReversed = true;
				foreach (Series item11 in chart.Series)
				{
					item11.ChartType = SeriesChartType.Column;
					item11.BorderColor = Color.FromArgb(64, 64, 64);
					item11.ShadowOffset = 1;
				}
				return "Reversed Column";
			case 4:
				foreach (Series item12 in chart.Series)
				{
					item12.ChartType = SeriesChartType.StackedColumn;
					item12.BorderColor = Color.FromArgb(64, 64, 64);
					item12["PointWidth"] = "1.0";
					item12.ShadowOffset = 1;
				}
				return "No Gap Stacked Column";
			case 5:
				foreach (Series item13 in chart.Series)
				{
					item13.ChartType = SeriesChartType.Column;
					item13.BorderColor = Color.FromArgb(64, 64, 64);
					item13["PointWidth"] = "0.4";
					item13.ShadowOffset = 1;
				}
				return "Thin Column";
			}
		}
		return "";
	}

	private static string SetBarChartData(System.Web.UI.DataVisualization.Charting.Chart chart, int index, bool show3D)
	{
		chart.Serializer.SerializableContent = "*.Perspective,*.Enable3D,*.Clustered,*.PointDepth,*.PointGapDepth,*.RightAngleAxes,*.XAngle,*.YAngle";
		chart.Serializer.NonSerializableContent = "*.*";
		chart.Serializer.Reset();
		chart.Serializer.SerializableContent = "";
		chart.Serializer.NonSerializableContent = "";
		foreach (Series item in chart.Series)
		{
			item.DeleteCustomProperty("PointWidth");
			item.DeleteCustomProperty("DrawingStyle");
			item.DeleteCustomProperty("ShowOpenClose");
			item.BorderWidth = 1;
			item.MarkerStyle = MarkerStyle.None;
			item.BorderDashStyle = ChartDashStyle.Solid;
			item.MarkerSize = 5;
		}
		chart.ChartAreas[0].AxisX.IsMarginVisible = true;
		chart.ChartAreas[0].AxisY.IsReversed = false;
		chart.ChartAreas[0].AxisY2.IsReversed = false;
		chart.ChartAreas[0].Area3DStyle.Enable3D = show3D;
		if (show3D)
		{
			chart.ChartAreas[0].Area3DStyle.LightStyle = LightStyle.Realistic;
			switch (index)
			{
			case 0:
				foreach (Series item2 in chart.Series)
				{
					item2.ChartType = SeriesChartType.Bar;
					item2.BorderColor = Color.FromArgb(64, 64, 64);
				}
				return "Bar";
			case 1:
				foreach (Series item3 in chart.Series)
				{
					item3.ChartType = SeriesChartType.StackedBar;
					item3.BorderColor = Color.FromArgb(64, 64, 64);
				}
				return "Stacked Bar";
			case 2:
				foreach (Series item4 in chart.Series)
				{
					item4.ChartType = SeriesChartType.StackedBar100;
					item4.BorderColor = Color.FromArgb(64, 64, 64);
				}
				return "100% Stacked Bar";
			case 3:
				chart.ChartAreas[0].Area3DStyle.IsClustered = true;
				foreach (Series item5 in chart.Series)
				{
					item5.ChartType = SeriesChartType.Bar;
					item5["DrawingStyle"] = "Cylinder";
					item5.BorderColor = Color.FromArgb(64, 64, 64);
				}
				return "Horizontal Cylinder";
			case 4:
				chart.ChartAreas[0].Area3DStyle.IsClustered = true;
				foreach (Series item6 in chart.Series)
				{
					item6.ChartType = SeriesChartType.Bar;
					item6.BorderColor = Color.FromArgb(64, 64, 64);
				}
				return "Clustered Bar";
			case 5:
				chart.ChartAreas[0].Area3DStyle.Perspective = 30;
				chart.ChartAreas[0].Area3DStyle.IsClustered = true;
				chart.ChartAreas[0].Area3DStyle.IsRightAngleAxes = false;
				foreach (Series item7 in chart.Series)
				{
					item7.ChartType = SeriesChartType.Bar;
					item7.BorderColor = Color.FromArgb(64, 64, 64);
				}
				return "Bar with Perspective";
			}
		}
		else
		{
			switch (index)
			{
			case 0:
				foreach (Series item8 in chart.Series)
				{
					item8.ChartType = SeriesChartType.Bar;
					item8.BorderColor = Color.FromArgb(64, 64, 64);
					item8.ShadowOffset = 1;
				}
				return "Bar";
			case 1:
				foreach (Series item9 in chart.Series)
				{
					item9.ChartType = SeriesChartType.StackedBar;
					item9.BorderColor = Color.FromArgb(64, 64, 64);
					item9.ShadowOffset = 1;
				}
				return "Stacked Bar";
			case 2:
				foreach (Series item10 in chart.Series)
				{
					item10.ChartType = SeriesChartType.StackedBar100;
					item10.BorderColor = Color.FromArgb(64, 64, 64);
					item10.ShadowOffset = 1;
				}
				return "100% Stacked Bar";
			case 3:
				chart.ChartAreas[0].AxisY.IsReversed = true;
				chart.ChartAreas[0].AxisY2.IsReversed = true;
				foreach (Series item11 in chart.Series)
				{
					item11.ChartType = SeriesChartType.Bar;
					item11.BorderColor = Color.FromArgb(64, 64, 64);
					item11.ShadowOffset = 1;
				}
				return "Reversed Bar";
			case 4:
				foreach (Series item12 in chart.Series)
				{
					item12.ChartType = SeriesChartType.StackedBar;
					item12.BorderColor = Color.FromArgb(64, 64, 64);
					item12["PointWidth"] = "1.0";
					item12.ShadowOffset = 1;
				}
				return "No Gap Stacked Bar";
			case 5:
				foreach (Series item13 in chart.Series)
				{
					item13.ChartType = SeriesChartType.Bar;
					item13.BorderColor = Color.FromArgb(64, 64, 64);
					item13["PointWidth"] = "0.4";
					item13.ShadowOffset = 1;
				}
				return "Thin Bar";
			}
		}
		return "";
	}

	private static string SetLineChartData(System.Web.UI.DataVisualization.Charting.Chart chart, int index, bool show3D)
	{
		chart.Serializer.SerializableContent = "*.Perspective,*.Enable3D,*.Clustered,*.PointDepth,*.PointGapDepth,*.RightAngleAxes,*.XAngle,*.YAngle";
		chart.Serializer.NonSerializableContent = "*.*";
		chart.Serializer.Reset();
		chart.Serializer.SerializableContent = "";
		chart.Serializer.NonSerializableContent = "";
		foreach (Series item in chart.Series)
		{
			item.DeleteCustomProperty("PointWidth");
			item.DeleteCustomProperty("DrawingStyle");
			item.DeleteCustomProperty("ShowOpenClose");
			item.BorderWidth = 1;
			item.MarkerStyle = MarkerStyle.None;
			item.BorderDashStyle = ChartDashStyle.Solid;
			item.MarkerSize = 5;
		}
		chart.ChartAreas[0].AxisX.IsMarginVisible = true;
		chart.ChartAreas[0].AxisY.IsReversed = false;
		chart.ChartAreas[0].AxisY2.IsReversed = false;
		chart.ChartAreas[0].Area3DStyle.Enable3D = show3D;
		checked
		{
			if (show3D)
			{
				chart.ChartAreas[0].Area3DStyle.LightStyle = LightStyle.Realistic;
				switch (index)
				{
				case 0:
					foreach (Series item2 in chart.Series)
					{
						item2.ChartType = SeriesChartType.Line;
						item2.BorderDashStyle = ChartDashStyle.Solid;
						item2.BorderColor = Color.FromArgb(120, 64, 64, 64);
						item2.BorderWidth = 1;
					}
					return "Line";
				case 1:
					foreach (Series item3 in chart.Series)
					{
						item3.ChartType = SeriesChartType.Spline;
						item3.BorderDashStyle = ChartDashStyle.Solid;
						item3.BorderColor = Color.FromArgb(120, 64, 64, 64);
						item3.BorderWidth = 1;
					}
					return "Spline";
				case 2:
					foreach (Series item4 in chart.Series)
					{
						item4.ChartType = SeriesChartType.StepLine;
						item4.BorderDashStyle = ChartDashStyle.Solid;
						item4.BorderColor = Color.FromArgb(120, 64, 64, 64);
						item4.BorderWidth = 1;
					}
					return "Step Line";
				case 3:
					chart.ChartAreas[0].AxisX.IsMarginVisible = false;
					foreach (Series item5 in chart.Series)
					{
						item5.ChartType = SeriesChartType.Line;
						item5.BorderDashStyle = ChartDashStyle.Solid;
						item5.BorderColor = Color.FromArgb(120, 64, 64, 64);
						item5.BorderWidth = 1;
					}
					return "Line with no Margin";
				case 4:
					chart.ChartAreas[0].AxisX.IsMarginVisible = false;
					chart.ChartAreas[0].Area3DStyle.IsRightAngleAxes = false;
					chart.ChartAreas[0].Area3DStyle.Rotation = 50;
					chart.ChartAreas[0].Area3DStyle.PointDepth = 250;
					foreach (Series item6 in chart.Series)
					{
						item6.ChartType = SeriesChartType.Spline;
						item6.BorderDashStyle = ChartDashStyle.Solid;
						item6.BorderColor = Color.FromArgb(120, 64, 64, 64);
						item6.BorderWidth = 1;
					}
					return "Wider Spline";
				case 5:
					chart.ChartAreas[0].AxisX.IsMarginVisible = false;
					chart.ChartAreas[0].Area3DStyle.IsRightAngleAxes = false;
					chart.ChartAreas[0].Area3DStyle.Perspective = 30;
					foreach (Series item7 in chart.Series)
					{
						item7.ChartType = SeriesChartType.Line;
						item7.BorderDashStyle = ChartDashStyle.Solid;
						item7.BorderColor = Color.FromArgb(120, 64, 64, 64);
						item7.BorderWidth = 1;
					}
					return "Line with Perspective";
				}
			}
			else
			{
				switch (index)
				{
				case 0:
					foreach (Series item8 in chart.Series)
					{
						item8.ChartType = SeriesChartType.Line;
						item8.BorderWidth = 2;
						item8.ShadowOffset = 1;
					}
					return "Line";
				case 1:
					foreach (Series item9 in chart.Series)
					{
						item9.ChartType = SeriesChartType.Spline;
						item9.BorderWidth = 2;
						item9.ShadowOffset = 1;
					}
					return "Spline";
				case 2:
					foreach (Series item10 in chart.Series)
					{
						item10.ChartType = SeriesChartType.StepLine;
						item10.BorderWidth = 2;
						item10.ShadowOffset = 1;
					}
					return "Step Line";
				case 3:
				{
					int num2 = 0;
					foreach (Series item11 in chart.Series)
					{
						item11.MarkerStyle = ((num2++ == 0) ? MarkerStyle.Circle : MarkerStyle.Triangle);
						item11.MarkerBorderColor = Color.FromArgb(64, 64, 64);
						item11.ChartType = SeriesChartType.Spline;
						item11.BorderWidth = 2;
						item11.ShadowOffset = 1;
					}
					return "Spline with Markers";
				}
				case 4:
					chart.ChartAreas[0].AxisX.IsMarginVisible = false;
					foreach (Series item12 in chart.Series)
					{
						item12.ChartType = SeriesChartType.Line;
						item12.BorderWidth = 2;
						item12.ShadowOffset = 1;
					}
					return "Line with no Margin";
				case 5:
				{
					ChartDashStyle[] array = new ChartDashStyle[4]
					{
						ChartDashStyle.Dash,
						ChartDashStyle.DashDot,
						ChartDashStyle.DashDotDot,
						ChartDashStyle.Dot
					};
					int num = 0;
					foreach (Series item13 in chart.Series)
					{
						item13.ChartType = SeriesChartType.Spline;
						if (num >= array.Length)
						{
							num = 0;
						}
						item13.BorderDashStyle = array[num];
						item13.BorderWidth = 2;
						item13.ShadowOffset = 1;
						num++;
					}
					return "Different Line Style";
				}
				}
			}
			return "";
		}
	}

	private static string SetPointChartData(System.Web.UI.DataVisualization.Charting.Chart chart, int index, bool show3D)
	{
		chart.Serializer.SerializableContent = "*.Perspective,*.Enable3D,*.Clustered,*.PointDepth,*.PointGapDepth,*.RightAngleAxes,*.XAngle,*.YAngle";
		chart.Serializer.NonSerializableContent = "*.*";
		chart.Serializer.Reset();
		chart.Serializer.SerializableContent = "";
		chart.Serializer.NonSerializableContent = "";
		foreach (Series item in chart.Series)
		{
			item.DeleteCustomProperty("PointWidth");
			item.DeleteCustomProperty("DrawingStyle");
			item.DeleteCustomProperty("ShowOpenClose");
			item.BorderWidth = 1;
			item.MarkerStyle = MarkerStyle.None;
			item.BorderDashStyle = ChartDashStyle.Solid;
			item.MarkerSize = 5;
		}
		chart.ChartAreas[0].AxisX.IsMarginVisible = true;
		chart.ChartAreas[0].AxisY.IsReversed = false;
		chart.ChartAreas[0].AxisY2.IsReversed = false;
		chart.ChartAreas[0].Area3DStyle.Enable3D = show3D;
		if (show3D)
		{
			chart.ChartAreas[0].Area3DStyle.LightStyle = LightStyle.Realistic;
			switch (index)
			{
			case 0:
				foreach (Series item2 in chart.Series)
				{
					item2.ChartType = SeriesChartType.Point;
					item2.MarkerBorderColor = Color.FromArgb(64, 64, 64);
					item2.ShadowOffset = 1;
				}
				return "Point";
			case 1:
				foreach (Series item3 in chart.Series)
				{
					item3.ChartType = SeriesChartType.Bubble;
					item3.MarkerBorderColor = Color.FromArgb(64, 64, 64);
					item3.ShadowOffset = 1;
				}
				return "Bubble";
			case 2:
				chart.ChartAreas[0].Area3DStyle.IsRightAngleAxes = false;
				chart.ChartAreas[0].Area3DStyle.Perspective = 30;
				foreach (Series item4 in chart.Series)
				{
					item4.ChartType = SeriesChartType.Bubble;
					item4.MarkerBorderColor = Color.FromArgb(64, 64, 64);
					item4.BorderWidth = 1;
				}
				return "Bubble with Perspective";
			}
		}
		else
		{
			switch (index)
			{
			case 0:
				foreach (Series item5 in chart.Series)
				{
					item5.ChartType = SeriesChartType.Point;
					item5.MarkerBorderColor = Color.FromArgb(64, 64, 64);
					item5.ShadowOffset = 1;
				}
				return "Point";
			case 1:
				foreach (Series item6 in chart.Series)
				{
					item6.ChartType = SeriesChartType.Point;
					item6.MarkerBorderColor = Color.FromArgb(64, 64, 64);
					item6.MarkerSize = 10;
					item6.ShadowOffset = 1;
				}
				return "Point with Large Markers";
			case 2:
				foreach (Series item7 in chart.Series)
				{
					item7.ChartType = SeriesChartType.Bubble;
					item7.MarkerBorderColor = Color.FromArgb(64, 64, 64);
					item7.ShadowOffset = 1;
				}
				return "Bubble";
			}
		}
		return "";
	}

	private static string SetAreaChartData(System.Web.UI.DataVisualization.Charting.Chart chart, int index, bool show3D)
	{
		chart.Serializer.SerializableContent = "*.Perspective,*.Enable3D,*.Clustered,*.PointDepth,*.PointGapDepth,*.RightAngleAxes,*.XAngle,*.YAngle";
		chart.Serializer.NonSerializableContent = "*.*";
		chart.Serializer.Reset();
		chart.Serializer.SerializableContent = "";
		chart.Serializer.NonSerializableContent = "";
		foreach (Series item in chart.Series)
		{
			item.DeleteCustomProperty("PointWidth");
			item.DeleteCustomProperty("DrawingStyle");
			item.DeleteCustomProperty("OpenCloseStyle");
			item.DeleteCustomProperty("ShowMarkerLines");
			item.DeleteCustomProperty("ShowOpenClose");
			item.BorderWidth = 1;
			item.MarkerStyle = MarkerStyle.None;
			item.BorderDashStyle = ChartDashStyle.Solid;
			item.MarkerSize = 5;
		}
		chart.ChartAreas[0].AxisX.IsMarginVisible = false;
		chart.ChartAreas[0].BorderColor = Color.Empty;
		chart.ChartAreas[0].AxisY.IsReversed = false;
		chart.ChartAreas[0].AxisY2.IsReversed = false;
		chart.ChartAreas[0].Area3DStyle.Enable3D = show3D;
		if (show3D)
		{
			chart.ChartAreas[0].Area3DStyle.LightStyle = LightStyle.Realistic;
			switch (index)
			{
			case 0:
				foreach (Series item2 in chart.Series)
				{
					item2.ChartType = SeriesChartType.Area;
					item2.BorderColor = Color.FromArgb(120, 64, 64, 64);
				}
				return "Area";
			case 1:
				foreach (Series item3 in chart.Series)
				{
					item3.ChartType = SeriesChartType.SplineArea;
					item3.BorderColor = Color.FromArgb(120, 64, 64, 64);
				}
				return "Spline Area";
			case 2:
				foreach (Series item4 in chart.Series)
				{
					item4.ChartType = SeriesChartType.StackedArea;
					item4.BorderColor = Color.FromArgb(120, 64, 64, 64);
				}
				return "Stacked Area";
			case 3:
				foreach (Series item5 in chart.Series)
				{
					item5.ChartType = SeriesChartType.StackedArea100;
				}
				return "100% Stacked Area";
			case 4:
				chart.ChartAreas[0].Area3DStyle.Perspective = 30;
				chart.ChartAreas[0].Area3DStyle.Inclination = 50;
				chart.ChartAreas[0].Area3DStyle.Rotation = 40;
				foreach (Series item6 in chart.Series)
				{
					item6.ChartType = SeriesChartType.Area;
					item6.BorderColor = Color.FromArgb(120, 64, 64, 64);
				}
				return "Area with Perspective";
			case 5:
				chart.ChartAreas[0].Area3DStyle.IsRightAngleAxes = false;
				chart.ChartAreas[0].AxisX.IsMarginVisible = true;
				foreach (Series item7 in chart.Series)
				{
					item7.ChartType = SeriesChartType.SplineArea;
					item7.BorderColor = Color.FromArgb(120, 64, 64, 64);
					item7["ShowMarkerLines"] = "true";
				}
				return "Area with Drop Lines";
			}
		}
		else
		{
			switch (index)
			{
			case 0:
				foreach (Series item8 in chart.Series)
				{
					item8.ChartType = SeriesChartType.Area;
					item8.BorderColor = Color.FromArgb(64, 64, 64);
				}
				return "Area";
			case 1:
				foreach (Series item9 in chart.Series)
				{
					item9.ChartType = SeriesChartType.SplineArea;
					item9.BorderColor = Color.FromArgb(64, 64, 64);
				}
				return "Spline Area";
			case 2:
				foreach (Series item10 in chart.Series)
				{
					item10.ChartType = SeriesChartType.StackedArea;
					item10.BorderColor = Color.FromArgb(64, 64, 64);
				}
				return "Stacked Area";
			case 3:
				foreach (Series item11 in chart.Series)
				{
					item11.ChartType = SeriesChartType.StackedArea100;
					item11.BorderColor = Color.FromArgb(64, 64, 64);
				}
				return "100% Stacked Area";
			case 4:
				chart.ChartAreas[0].AxisX.IsMarginVisible = true;
				foreach (Series item12 in chart.Series)
				{
					item12.ChartType = SeriesChartType.Area;
					item12.BorderColor = Color.FromArgb(64, 64, 64);
				}
				return "Area with Margin";
			}
		}
		return "";
	}

	private string SetFinancialChartData(System.Web.UI.DataVisualization.Charting.Chart chart, int index, bool show3D)
	{
		chart.Serializer.SerializableContent = "*.Perspective,*.Enable3D,*.Clustered,*.PointDepth,*.PointGapDepth,*.RightAngleAxes,*.XAngle,*.YAngle";
		chart.Serializer.NonSerializableContent = "*.*";
		chart.Serializer.Reset();
		chart.Serializer.SerializableContent = "";
		chart.Serializer.NonSerializableContent = "";
		foreach (Series item in chart.Series)
		{
			item.DeleteCustomProperty("PointWidth");
			item.DeleteCustomProperty("DrawingStyle");
			item.DeleteCustomProperty("OpenCloseStyle");
			item.DeleteCustomProperty("ShowOpenClose");
			item.BorderWidth = 1;
			item.MarkerStyle = MarkerStyle.None;
			item.BorderDashStyle = ChartDashStyle.Solid;
			item.MarkerSize = 5;
		}
		chart.ChartAreas[0].AxisX.IsMarginVisible = true;
		chart.ChartAreas[0].BorderColor = Color.Empty;
		chart.ChartAreas[0].AxisY.IsReversed = false;
		chart.ChartAreas[0].AxisY2.IsReversed = false;
		chart.ChartAreas[0].Area3DStyle.Enable3D = show3D;
		if (show3D)
		{
			chart.ChartAreas[0].Area3DStyle.LightStyle = LightStyle.Realistic;
			switch (index)
			{
			case 0:
				foreach (Series item2 in chart.Series)
				{
					item2.ChartType = SeriesChartType.Stock;
					item2.BorderWidth = 2;
					item2.ShadowOffset = 1;
				}
				return "Stock";
			case 1:
				foreach (Series item3 in chart.Series)
				{
					item3.ChartType = SeriesChartType.Stock;
					item3.BorderWidth = 2;
					item3.ShadowOffset = 1;
					item3["ShowOpenClose"] = "Open";
				}
				return "Stock Open Markers Only";
			case 2:
				foreach (Series item4 in chart.Series)
				{
					item4.ChartType = SeriesChartType.Stock;
					item4.BorderWidth = 2;
					item4.ShadowOffset = 1;
					item4["ShowOpenClose"] = "Close";
				}
				return "Stock Close Markers Only";
			case 3:
				foreach (Series item5 in chart.Series)
				{
					item5.ChartType = SeriesChartType.Stock;
					item5.BorderWidth = 2;
					item5["OpenCloseStyle"] = "Triangle";
				}
				return "Stock Triangle Markers";
			case 4:
				foreach (Series item6 in chart.Series)
				{
					item6.ChartType = SeriesChartType.Candlestick;
					item6.ShadowOffset = 1;
					item6.BorderWidth = 2;
				}
				return "CandleStick";
			}
		}
		else
		{
			switch (index)
			{
			case 0:
				foreach (Series item7 in chart.Series)
				{
					item7.ChartType = SeriesChartType.Stock;
					item7.BorderWidth = 2;
					item7.ShadowOffset = 1;
				}
				return "Stock";
			case 1:
				foreach (Series item8 in chart.Series)
				{
					item8.ChartType = SeriesChartType.Stock;
					item8.BorderWidth = 2;
					item8.ShadowOffset = 1;
					item8["ShowOpenClose"] = "Open";
				}
				return "Stock Open Markers Only";
			case 2:
				foreach (Series item9 in chart.Series)
				{
					item9.ChartType = SeriesChartType.Stock;
					item9.BorderWidth = 2;
					item9.ShadowOffset = 1;
					item9["ShowOpenClose"] = "Close";
				}
				return "Stock Close Markers Only";
			case 3:
				foreach (Series item10 in chart.Series)
				{
					item10.ChartType = SeriesChartType.Stock;
					item10.BorderWidth = 2;
					item10["OpenCloseStyle"] = "Triangle";
				}
				return "Stock Triangle Markers";
			case 4:
				foreach (Series item11 in chart.Series)
				{
					item11.ChartType = SeriesChartType.Candlestick;
					item11.ShadowOffset = 1;
					item11.BorderWidth = 2;
				}
				return "CandleStick";
			case 5:
				if (chart.Series.Count <= 1)
				{
					chart.Series.Add("Volume");
				}
				foreach (Series item12 in chart.Series)
				{
					item12.ChartType = SeriesChartType.Stock;
					item12.BorderWidth = 2;
					item12.ShadowOffset = 1;
				}
				if (chart.ChartAreas.Count == 1)
				{
					chart.ChartAreas.Add("Volume");
					volumeAreaAdded = true;
					if (chartTypeListLoading)
					{
						InitChartArea(chart.ChartAreas["Volume"], show3D);
					}
					chart.ChartAreas["Volume"].AlignWithChartArea = chart.ChartAreas[0].Name;
				}
				chart.Series[1].ChartType = SeriesChartType.Column;
				chart.Series[1].BorderWidth = 1;
				chart.Series[1].ChartArea = chart.ChartAreas[1].Name;
				return "PriceVolume";
			}
		}
		return "";
	}

	private static string SetPieChartData(System.Web.UI.DataVisualization.Charting.Chart chart, int index, bool show3D)
	{
		chart.Serializer.SerializableContent = "*.Perspective,*.Enable3D,*.Clustered,*.PointDepth,*.PointGapDepth,*.RightAngleAxes,*.XAngle,*.YAngle";
		chart.Serializer.NonSerializableContent = "*.*";
		chart.Serializer.Reset();
		chart.Serializer.SerializableContent = "";
		chart.Serializer.NonSerializableContent = "";
		foreach (Series item in chart.Series)
		{
			item.DeleteCustomProperty("PointWidth");
			item.DeleteCustomProperty("DrawingStyle");
			item.DeleteCustomProperty("ShowOpenClose");
			item.DeleteCustomProperty("ShowOpenClose");
			item.BorderWidth = 1;
			item.MarkerStyle = MarkerStyle.None;
			item.BorderDashStyle = ChartDashStyle.Solid;
			item.MarkerSize = 5;
		}
		chart.ChartAreas[0].AxisX.IsMarginVisible = true;
		chart.ChartAreas[0].BorderColor = Color.Empty;
		chart.ChartAreas[0].AxisY.IsReversed = false;
		chart.ChartAreas[0].AxisY2.IsReversed = false;
		chart.ChartAreas[0].Area3DStyle.Enable3D = show3D;
		if (show3D)
		{
			chart.ChartAreas[0].Area3DStyle.LightStyle = LightStyle.Realistic;
			switch (index)
			{
			case 0:
				foreach (Series item2 in chart.Series)
				{
					item2.ChartType = SeriesChartType.Pie;
					item2.BorderColor = Color.FromArgb(64, 64, 64);
					item2.ShadowOffset = 1;
				}
				return "Pie";
			case 1:
				foreach (Series item3 in chart.Series)
				{
					item3.ChartType = SeriesChartType.Doughnut;
					item3.BorderColor = Color.FromArgb(64, 64, 64);
					item3.ShadowOffset = 1;
				}
				return "Doughnut";
			case 2:
				foreach (Series item4 in chart.Series)
				{
					item4.ChartType = SeriesChartType.Doughnut;
					item4.BorderColor = Color.FromArgb(64, 64, 64);
					item4.ShadowOffset = 1;
					item4["DoughnutRadius"] = "20";
				}
				return "Ring";
			case 3:
				chart.ChartAreas[0].Area3DStyle.PointDepth = 400;
				foreach (Series item5 in chart.Series)
				{
					item5.ChartType = SeriesChartType.Doughnut;
					item5.BorderColor = Color.FromArgb(64, 64, 64);
					item5["DoughnutRadius"] = "50";
					item5.ShadowOffset = 1;
				}
				return "Thick Doughnut";
			}
		}
		else
		{
			switch (index)
			{
			case 0:
				foreach (Series item6 in chart.Series)
				{
					item6.ChartType = SeriesChartType.Pie;
					item6.BorderColor = Color.FromArgb(64, 64, 64);
					item6.ShadowOffset = 1;
				}
				return "Pie";
			case 1:
				foreach (Series item7 in chart.Series)
				{
					item7.ChartType = SeriesChartType.Doughnut;
					item7.BorderColor = Color.FromArgb(64, 64, 64);
					item7.ShadowOffset = 1;
				}
				return "Doughnut";
			case 2:
				foreach (Series item8 in chart.Series)
				{
					item8.ChartType = SeriesChartType.Doughnut;
					item8.BorderColor = Color.FromArgb(64, 64, 64);
					item8.ShadowOffset = 1;
					item8["DoughnutRadius"] = "20";
				}
				return "Ring";
			}
		}
		return "";
	}

	private static string SetRadarChartData(System.Web.UI.DataVisualization.Charting.Chart chart, int index, bool show3D)
	{
		chart.Serializer.SerializableContent = "*.Perspective,*.Enable3D,*.Clustered,*.PointDepth,*.PointGapDepth,*.RightAngleAxes,*.XAngle,*.YAngle";
		chart.Serializer.NonSerializableContent = "*.*";
		chart.Serializer.Reset();
		chart.Serializer.SerializableContent = "";
		chart.Serializer.NonSerializableContent = "";
		foreach (Series item in chart.Series)
		{
			item.DeleteCustomProperty("PointWidth");
			item.DeleteCustomProperty("AreaDrawingStyle");
			item.DeleteCustomProperty("CircularLabelsStyle");
			item.DeleteCustomProperty("RadarDrawingStyle");
			item.BorderColor = Color.Empty;
			item.BorderWidth = 1;
			item.MarkerStyle = MarkerStyle.None;
			item.BorderDashStyle = ChartDashStyle.Solid;
			item.MarkerSize = 5;
		}
		chart.ChartAreas[0].AxisX.IsMarginVisible = true;
		chart.ChartAreas[0].BorderColor = Color.Empty;
		chart.ChartAreas[0].AxisY.IsReversed = false;
		chart.ChartAreas[0].AxisY2.IsReversed = false;
		chart.ChartAreas[0].AxisY.LineColor = Color.FromArgb(120, Color.Black);
		chart.ChartAreas[0].Area3DStyle.Enable3D = show3D;
		switch (index)
		{
		case 0:
			foreach (Series item2 in chart.Series)
			{
				item2.ChartType = SeriesChartType.Radar;
				item2["RadarDrawingStyle"] = "Area";
			}
			return "Radar Area";
		case 1:
			foreach (Series item3 in chart.Series)
			{
				item3.ChartType = SeriesChartType.Radar;
				item3.BorderWidth = 2;
				item3.ShadowOffset = 1;
				item3["RadarDrawingStyle"] = "Line";
			}
			return "Radar Line";
		case 2:
			foreach (Series item4 in chart.Series)
			{
				item4.ChartType = SeriesChartType.Radar;
				item4.MarkerBorderColor = Color.FromArgb(200, 64, 64, 64);
				item4.ShadowOffset = 1;
				item4["RadarDrawingStyle"] = "Marker";
			}
			return "Radar Marker";
		case 3:
			foreach (Series item5 in chart.Series)
			{
				item5.ChartType = SeriesChartType.Radar;
				item5["RadarDrawingStyle"] = "Area";
				item5["AreaDrawingStyle"] = "Polygon";
			}
			return "Radar Area Polygon";
		case 4:
			foreach (Series item6 in chart.Series)
			{
				item6.ChartType = SeriesChartType.Radar;
				item6.BorderWidth = 2;
				item6.ShadowOffset = 1;
				item6["RadarDrawingStyle"] = "Line";
				item6["AreaDrawingStyle"] = "Polygon";
			}
			return "Radar Line Polygon";
		case 5:
			foreach (Series item7 in chart.Series)
			{
				item7.ChartType = SeriesChartType.Radar;
				item7.MarkerBorderColor = Color.FromArgb(200, 64, 64, 64);
				item7.MarkerStyle = MarkerStyle.Circle;
				item7.BorderWidth = 2;
				item7.ShadowOffset = 1;
				item7["RadarDrawingStyle"] = "Line";
				item7["AreaDrawingStyle"] = "Polygon";
			}
			return "Radar Line Marker Polygon";
		default:
			return "";
		}
	}

	private static string SetPolarChartData(System.Web.UI.DataVisualization.Charting.Chart chart, int index, bool show3D)
	{
		chart.Serializer.SerializableContent = "*.Perspective,*.Enable3D,*.Clustered,*.PointDepth,*.PointGapDepth,*.RightAngleAxes,*.XAngle,*.YAngle";
		chart.Serializer.NonSerializableContent = "*.*";
		chart.Serializer.Reset();
		chart.Serializer.SerializableContent = "";
		chart.Serializer.NonSerializableContent = "";
		foreach (Series item in chart.Series)
		{
			item.DeleteCustomProperty("PointWidth");
			item.DeleteCustomProperty("AreaDrawingStyle");
			item.DeleteCustomProperty("CircularLabelsStyle");
			item.DeleteCustomProperty("RadarDrawingStyle");
			item.BorderColor = Color.Empty;
			item.BorderWidth = 1;
			item.MarkerStyle = MarkerStyle.None;
			item.BorderDashStyle = ChartDashStyle.Solid;
			item.MarkerSize = 5;
		}
		chart.ChartAreas[0].AxisX.IsMarginVisible = true;
		chart.ChartAreas[0].BorderColor = Color.Empty;
		chart.ChartAreas[0].AxisY.IsReversed = false;
		chart.ChartAreas[0].AxisY2.IsReversed = false;
		chart.ChartAreas[0].AxisY.LineColor = Color.FromArgb(120, Color.Black);
		chart.ChartAreas[0].Area3DStyle.Enable3D = show3D;
		switch (index)
		{
		case 0:
			foreach (Series item2 in chart.Series)
			{
				item2.ChartType = SeriesChartType.Polar;
				item2["PolarDrawingStyle"] = "Line";
				item2.BorderWidth = 2;
				item2.ShadowOffset = 1;
			}
			return "Polar Line";
		case 1:
			foreach (Series item3 in chart.Series)
			{
				item3.ChartType = SeriesChartType.Polar;
				item3.MarkerBorderColor = Color.FromArgb(200, 64, 64, 64);
				item3.ShadowOffset = 1;
				item3["PolarDrawingStyle"] = "Marker";
			}
			return "Polar Marker";
		case 2:
			foreach (Series item4 in chart.Series)
			{
				item4.ChartType = SeriesChartType.Polar;
				item4["PolarDrawingStyle"] = "Line";
				item4.BorderWidth = 2;
				item4.ShadowOffset = 1;
				item4["AreaDrawingStyle"] = "Polygon";
			}
			return "Polar Line Polygon";
		case 3:
			foreach (Series item5 in chart.Series)
			{
				item5.ChartType = SeriesChartType.Polar;
				item5.MarkerBorderColor = Color.FromArgb(200, 64, 64, 64);
				item5.ShadowOffset = 1;
				item5["PolarDrawingStyle"] = "Marker";
				item5["AreaDrawingStyle"] = "Polygon";
			}
			return "Polar Marker Polygon";
		default:
			return "";
		}
	}

	private static string SetFunnelChartData(System.Web.UI.DataVisualization.Charting.Chart chart, int index, bool show3D)
	{
		chart.Serializer.SerializableContent = "*.Perspective,*.Enable3D,*.Clustered,*.PointDepth,*.PointGapDepth,*.RightAngleAxes,*.XAngle,*.YAngle";
		chart.Serializer.NonSerializableContent = "*.*";
		chart.Serializer.Reset();
		chart.Serializer.SerializableContent = "";
		chart.Serializer.NonSerializableContent = "";
		foreach (Series item in chart.Series)
		{
			item.DeleteCustomProperty("PointWidth");
			item.DeleteCustomProperty("AreaDrawingStyle");
			item.DeleteCustomProperty("CircularLabelsStyle");
			item.DeleteCustomProperty("RadarDrawingStyle");
			item.DeleteCustomProperty("FunnelPointGap");
			item.DeleteCustomProperty("FunnelLabelStyle");
			item.DeleteCustomProperty("FunnelOutsideLabelPlacement");
			item.DeleteCustomProperty("Funnel3DDrawingStyle");
			item.DeleteCustomProperty("FunnelStyle");
			item.BorderColor = Color.Empty;
			item.BorderWidth = 1;
			item.MarkerStyle = MarkerStyle.None;
			item.BorderDashStyle = ChartDashStyle.Solid;
			item.MarkerSize = 5;
		}
		chart.ChartAreas[0].AxisX.IsMarginVisible = true;
		chart.ChartAreas[0].BorderColor = Color.Empty;
		chart.ChartAreas[0].AxisY.IsReversed = false;
		chart.ChartAreas[0].AxisY2.IsReversed = false;
		foreach (Series item2 in chart.Series)
		{
			item2.ChartType = SeriesChartType.Funnel;
			item2.Font = new Font(item2.Font.FontFamily, 6f);
		}
		chart.ChartAreas[0].Area3DStyle.Enable3D = show3D;
		switch (index)
		{
		case 0:
			foreach (Series item3 in chart.Series)
			{
				item3["FunnelStyle"] = "YIsHeight";
			}
			return "Funnel Variable Height";
		case 1:
			foreach (Series item4 in chart.Series)
			{
				item4["FunnelStyle"] = "YIsWidth";
			}
			return "Funnel Variable Width";
		case 2:
			foreach (Series item5 in chart.Series)
			{
				item5["FunnelPointGap"] = "3";
			}
			return "Funnel With Gaps";
		case 3:
			foreach (Series item6 in chart.Series)
			{
				item6.IsValueShownAsLabel = true;
				item6["FunnelLabelStyle"] = "Inside";
			}
			return "Funnel Inside Labels";
		case 4:
			foreach (Series item7 in chart.Series)
			{
				item7.IsValueShownAsLabel = true;
				item7["FunnelLabelStyle"] = "Outside";
				item7["FunnelOutsideLabelPlacement"] = "Right";
			}
			return "Funnel Outside Labels";
		case 5:
			foreach (Series item8 in chart.Series)
			{
				item8.IsValueShownAsLabel = true;
				item8["FunnelLabelStyle"] = "OutsideInColumn";
				item8["FunnelOutsideLabelPlacement"] = "Right";
			}
			return "Funnel Outside Column Labels";
		default:
			return "";
		}
	}

	private static string SetPyramidChartData(System.Web.UI.DataVisualization.Charting.Chart chart, int index, bool show3D)
	{
		chart.Serializer.SerializableContent = "*.Perspective,*.Enable3D,*.Clustered,*.PointDepth,*.PointGapDepth,*.RightAngleAxes,*.XAngle,*.YAngle";
		chart.Serializer.NonSerializableContent = "*.*";
		chart.Serializer.Reset();
		chart.Serializer.SerializableContent = "";
		chart.Serializer.NonSerializableContent = "";
		foreach (Series item in chart.Series)
		{
			item.DeleteCustomProperty("PointWidth");
			item.DeleteCustomProperty("AreaDrawingStyle");
			item.DeleteCustomProperty("CircularLabelsStyle");
			item.DeleteCustomProperty("RadarDrawingStyle");
			item.DeleteCustomProperty("PyramidPointGap");
			item.DeleteCustomProperty("PyramidLabelStyle");
			item.DeleteCustomProperty("PyramidOutsideLabelPlacement");
			item.DeleteCustomProperty("Pyramid3DDrawingStyle");
			item.BorderColor = Color.Empty;
			item.BorderWidth = 1;
			item.MarkerStyle = MarkerStyle.None;
			item.BorderDashStyle = ChartDashStyle.Solid;
			item.MarkerSize = 5;
		}
		chart.ChartAreas[0].AxisX.IsMarginVisible = true;
		chart.ChartAreas[0].BorderColor = Color.Empty;
		chart.ChartAreas[0].AxisY.IsReversed = false;
		chart.ChartAreas[0].AxisY2.IsReversed = false;
		foreach (Series item2 in chart.Series)
		{
			item2.ChartType = SeriesChartType.Pyramid;
			item2.Font = new Font(item2.Font.FontFamily, 6f);
		}
		chart.ChartAreas[0].Area3DStyle.Enable3D = show3D;
		switch (index)
		{
		case 0:
			foreach (Series item3 in chart.Series)
			{
				item3.ChartType = SeriesChartType.Pyramid;
			}
			return "Pyramid";
		case 1:
			foreach (Series item4 in chart.Series)
			{
				item4.ChartType = SeriesChartType.Pyramid;
				item4["PyramidPointGap"] = "2";
			}
			return "Pyramid With Gaps";
		case 2:
			foreach (Series item5 in chart.Series)
			{
				item5.ChartType = SeriesChartType.Pyramid;
				item5.IsValueShownAsLabel = true;
				item5["PyramidLabelStyle"] = "Inside";
				if (show3D)
				{
					item5["Pyramid3DDrawingStyle"] = "CircularBase";
				}
			}
			if (!show3D)
			{
				return "Pyramid Inside Labels";
			}
			return "Cylinder Inside Labels";
		case 3:
			foreach (Series item6 in chart.Series)
			{
				item6.ChartType = SeriesChartType.Pyramid;
				item6.IsValueShownAsLabel = true;
				item6["PyramidLabelStyle"] = "Outside";
			}
			return "Pyramid Outside Labels";
		case 4:
			foreach (Series item7 in chart.Series)
			{
				item7.ChartType = SeriesChartType.Pyramid;
				item7.IsValueShownAsLabel = true;
				item7["PyramidLabelStyle"] = "OutsideInColumn";
				item7["PyramidOutsideLabelPlacement"] = "Right";
			}
			return "Pyramid Outside Column Labels";
		case 5:
			foreach (Series item8 in chart.Series)
			{
				item8.ChartType = SeriesChartType.Pyramid;
				item8.IsValueShownAsLabel = true;
				item8["PyramidLabelStyle"] = "OutsideInColumn";
				item8["PyramidOutsideLabelPlacement"] = "Left";
			}
			return "Pyramid Outside Left Labels";
		default:
			return "";
		}
	}

	private static string SetHighPerformanceChartData(System.Web.UI.DataVisualization.Charting.Chart chart, int index, bool show3D)
	{
		chart.Serializer.SerializableContent = "*.Perspective,*.Enable3D,*.Clustered,*.PointDepth,*.PointGapDepth,*.RightAngleAxes,*.XAngle,*.YAngle";
		chart.Serializer.NonSerializableContent = "*.*";
		chart.Serializer.Reset();
		chart.Serializer.SerializableContent = "";
		chart.Serializer.NonSerializableContent = "";
		foreach (Series item in chart.Series)
		{
			item.DeleteCustomProperty("PointWidth");
			item.DeleteCustomProperty("AreaDrawingStyle");
			item.DeleteCustomProperty("CircularLabelsStyle");
			item.DeleteCustomProperty("RadarDrawingStyle");
			item.BorderColor = Color.Empty;
			item.BorderWidth = 1;
			item.MarkerStyle = MarkerStyle.None;
			item.BorderDashStyle = ChartDashStyle.Solid;
			item.MarkerSize = 5;
		}
		chart.ChartAreas[0].AxisX.IsMarginVisible = true;
		chart.ChartAreas[0].BorderColor = Color.Empty;
		chart.ChartAreas[0].AxisY.IsReversed = false;
		chart.ChartAreas[0].AxisY2.IsReversed = false;
		chart.ChartAreas[0].Area3DStyle.Enable3D = show3D;
		switch (index)
		{
		case 0:
			foreach (Series item2 in chart.Series)
			{
				item2.ChartType = SeriesChartType.FastLine;
			}
			return "FastLine";
		case 1:
			foreach (Series item3 in chart.Series)
			{
				item3.ChartType = SeriesChartType.FastPoint;
			}
			return "FastPoint";
		default:
			return "";
		}
	}

	private static string SetRangeChartData(System.Web.UI.DataVisualization.Charting.Chart chart, int index, bool show3D)
	{
		chart.Serializer.SerializableContent = "*.Perspective,*.Enable3D,*.Clustered,*.PointDepth,*.PointGapDepth,*.RightAngleAxes,*.XAngle,*.YAngle";
		chart.Serializer.NonSerializableContent = "*.*";
		chart.Serializer.Reset();
		chart.Serializer.SerializableContent = "";
		chart.Serializer.NonSerializableContent = "";
		foreach (Series item in chart.Series)
		{
			item.DeleteCustomProperty("PointWidth");
			item.DeleteCustomProperty("DrawingStyle");
			item.DeleteCustomProperty("OpenCloseStyle");
			item.DeleteCustomProperty("ShowMarkerLines");
			item.DeleteCustomProperty("ShowOpenClose");
			item.BorderWidth = 1;
			item.MarkerStyle = MarkerStyle.None;
			item.BorderDashStyle = ChartDashStyle.Solid;
			item.MarkerSize = 5;
		}
		chart.ChartAreas[0].AxisX.IsMarginVisible = false;
		chart.ChartAreas[0].BorderColor = Color.Empty;
		chart.ChartAreas[0].AxisY.IsReversed = false;
		chart.ChartAreas[0].AxisY2.IsReversed = false;
		chart.ChartAreas[0].Area3DStyle.Enable3D = show3D;
		if (show3D)
		{
			chart.ChartAreas[0].Area3DStyle.LightStyle = LightStyle.Realistic;
			switch (index)
			{
			case 0:
				foreach (Series item2 in chart.Series)
				{
					item2.ChartType = SeriesChartType.Range;
					item2.BorderColor = Color.FromArgb(64, 64, 64);
				}
				return "Range";
			case 1:
				foreach (Series item3 in chart.Series)
				{
					item3.ChartType = SeriesChartType.SplineRange;
					item3.BorderColor = Color.FromArgb(64, 64, 64);
				}
				return "Spline Range";
			case 2:
				chart.ChartAreas[0].AxisX.IsMarginVisible = true;
				foreach (Series item4 in chart.Series)
				{
					item4.ChartType = SeriesChartType.Range;
					item4.BorderColor = Color.FromArgb(64, 64, 64);
				}
				return "Range with Margin";
			case 3:
				chart.ChartAreas[0].Area3DStyle.IsRightAngleAxes = false;
				chart.ChartAreas[0].AxisX.IsMarginVisible = true;
				foreach (Series item5 in chart.Series)
				{
					item5.ChartType = SeriesChartType.SplineRange;
					item5.BorderColor = Color.FromArgb(120, 64, 64, 64);
					item5["ShowMarkerLines"] = "true";
				}
				return "Range with Drop Lines";
			case 4:
				chart.ChartAreas[0].Area3DStyle.Perspective = 30;
				chart.ChartAreas[0].AxisX.IsMarginVisible = true;
				foreach (Series item6 in chart.Series)
				{
					item6.ChartType = SeriesChartType.Range;
					item6.BorderColor = Color.FromArgb(120, 64, 64, 64);
				}
				return "Range with Perspective";
			case 5:
				chart.ChartAreas[0].Area3DStyle.Perspective = 20;
				chart.ChartAreas[0].Area3DStyle.Rotation = 40;
				chart.ChartAreas[0].Area3DStyle.Inclination = 60;
				chart.ChartAreas[0].AxisX.IsMarginVisible = true;
				foreach (Series item7 in chart.Series)
				{
					item7.ChartType = SeriesChartType.SplineRange;
					item7.BorderColor = Color.FromArgb(120, 64, 64, 64);
				}
				return "Spline Range with Perspective";
			}
		}
		else
		{
			switch (index)
			{
			case 0:
				foreach (Series item8 in chart.Series)
				{
					item8.ChartType = SeriesChartType.Range;
					item8.BorderColor = Color.FromArgb(64, 64, 64);
				}
				return "Range";
			case 1:
				foreach (Series item9 in chart.Series)
				{
					item9.ChartType = SeriesChartType.SplineRange;
					item9.BorderColor = Color.FromArgb(64, 64, 64);
				}
				return "Spline Range";
			case 2:
				chart.ChartAreas[0].AxisX.IsMarginVisible = true;
				foreach (Series item10 in chart.Series)
				{
					item10.ChartType = SeriesChartType.Range;
					item10.BorderColor = Color.FromArgb(64, 64, 64);
				}
				return "Range with Margin";
			}
		}
		return "";
	}

	private static string SetGanttChartData(System.Web.UI.DataVisualization.Charting.Chart chart, int index, bool show3D)
	{
		chart.Serializer.SerializableContent = "*.Perspective,*.Enable3D,*.Clustered,*.PointDepth,*.PointGapDepth,*.RightAngleAxes,*.XAngle,*.YAngle";
		chart.Serializer.NonSerializableContent = "*.*";
		chart.Serializer.Reset();
		chart.Serializer.SerializableContent = "";
		chart.Serializer.NonSerializableContent = "";
		foreach (Series item in chart.Series)
		{
			item.DeleteCustomProperty("PointWidth");
			item.DeleteCustomProperty("DrawingStyle");
			item.DeleteCustomProperty("OpenCloseStyle");
			item.DeleteCustomProperty("ShowMarkerLines");
			item.DeleteCustomProperty("ShowOpenClose");
			item.DeleteCustomProperty("DrawSideBySide");
			item.BorderWidth = 1;
			item.MarkerStyle = MarkerStyle.None;
			item.BorderDashStyle = ChartDashStyle.Solid;
			item.MarkerSize = 5;
		}
		chart.ChartAreas[0].AxisX.IsMarginVisible = true;
		chart.ChartAreas[0].BorderColor = Color.Empty;
		chart.ChartAreas[0].AxisY.IsReversed = false;
		chart.ChartAreas[0].AxisY2.IsReversed = false;
		chart.ChartAreas[0].Area3DStyle.Enable3D = show3D;
		if (show3D)
		{
			chart.ChartAreas[0].Area3DStyle.LightStyle = LightStyle.Realistic;
			switch (index)
			{
			case 0:
				foreach (Series item2 in chart.Series)
				{
					item2.ChartType = SeriesChartType.RangeBar;
					item2.BorderColor = Color.FromArgb(64, 64, 64);
				}
				return "Gantt";
			case 1:
				chart.ChartAreas[0].Area3DStyle.IsClustered = true;
				foreach (Series item3 in chart.Series)
				{
					item3.ChartType = SeriesChartType.RangeBar;
					item3.BorderColor = Color.FromArgb(64, 64, 64);
				}
				return "Clustered Gantt";
			case 2:
				chart.ChartAreas[0].Area3DStyle.IsClustered = true;
				chart.ChartAreas[0].Area3DStyle.IsRightAngleAxes = false;
				foreach (Series item4 in chart.Series)
				{
					item4.ChartType = SeriesChartType.RangeBar;
					item4.BorderColor = Color.FromArgb(64, 64, 64);
					item4["DrawingStyle"] = "Cylinder";
				}
				return "Cylinder Gantt";
			case 3:
				foreach (Series item5 in chart.Series)
				{
					item5.ChartType = SeriesChartType.RangeColumn;
					item5.BorderColor = Color.FromArgb(64, 64, 64);
				}
				return "Range Column";
			case 4:
				chart.ChartAreas[0].Area3DStyle.IsClustered = true;
				foreach (Series item6 in chart.Series)
				{
					item6.ChartType = SeriesChartType.RangeColumn;
					item6.BorderColor = Color.FromArgb(64, 64, 64);
				}
				return "Clustered Range Column";
			case 5:
				chart.ChartAreas[0].Area3DStyle.IsClustered = true;
				chart.ChartAreas[0].Area3DStyle.IsRightAngleAxes = false;
				foreach (Series item7 in chart.Series)
				{
					item7.ChartType = SeriesChartType.RangeColumn;
					item7.BorderColor = Color.FromArgb(64, 64, 64);
					item7["DrawingStyle"] = "Cylinder";
				}
				return "Cylinder Range Column";
			}
		}
		else
		{
			switch (index)
			{
			case 0:
				foreach (Series item8 in chart.Series)
				{
					item8.ChartType = SeriesChartType.RangeBar;
					item8.BorderColor = Color.FromArgb(64, 64, 64);
				}
				return "Gantt";
			case 1:
				foreach (Series item9 in chart.Series)
				{
					item9.ChartType = SeriesChartType.RangeBar;
					item9.BorderColor = Color.FromArgb(64, 64, 64);
					item9["DrawSideBySide"] = "true";
				}
				return "Gantt Side By Side";
			case 2:
				foreach (Series item10 in chart.Series)
				{
					item10.ChartType = SeriesChartType.RangeBar;
					item10.BorderColor = Color.FromArgb(64, 64, 64);
					item10["PointWidth"] = "0.2";
				}
				return "Gantt Thin Bars";
			case 3:
				foreach (Series item11 in chart.Series)
				{
					item11.ChartType = SeriesChartType.RangeColumn;
					item11.BorderColor = Color.FromArgb(64, 64, 64);
					item11["DrawSideBySide"] = "false";
				}
				return "Range Column";
			case 4:
				foreach (Series item12 in chart.Series)
				{
					item12.ChartType = SeriesChartType.RangeColumn;
					item12.BorderColor = Color.FromArgb(64, 64, 64);
				}
				return "Range Column Side By Side";
			case 5:
				foreach (Series item13 in chart.Series)
				{
					item13.ChartType = SeriesChartType.RangeColumn;
					item13.BorderColor = Color.FromArgb(64, 64, 64);
					item13["PointWidth"] = "0.2";
					item13["DrawSideBySide"] = "false";
				}
				return "Range Column Thin Bars";
			}
		}
		return "";
	}

	private static string SetErrorBarChartData(System.Web.UI.DataVisualization.Charting.Chart chart, int index, bool show3D)
	{
		chart.Serializer.SerializableContent = "*.Perspective,*.Enable3D,*.Clustered,*.PointDepth,*.PointGapDepth,*.RightAngleAxes,*.XAngle,*.YAngle";
		chart.Serializer.NonSerializableContent = "*.*";
		chart.Serializer.Reset();
		chart.Serializer.SerializableContent = "";
		chart.Serializer.NonSerializableContent = "";
		foreach (Series item in chart.Series)
		{
			item.YValuesPerPoint = 3;
			item.DeleteCustomProperty("PointWidth");
			item.DeleteCustomProperty("AreaDrawingStyle");
			item.DeleteCustomProperty("CircularLabelsStyle");
			item.DeleteCustomProperty("ErrorBarStyle");
			item.DeleteCustomProperty("ErrorBarCenterMarkerStyle");
			item.BorderColor = Color.Empty;
			item.BorderWidth = 1;
			item.MarkerStyle = MarkerStyle.None;
			item.BorderDashStyle = ChartDashStyle.Solid;
			item.MarkerSize = 5;
			chart.Series[0].Points.Clear();
			chart.Series[0].Points.AddY(5, 2, 7);
			chart.Series[0].Points.AddY(8, 4, 12);
			chart.Series[0].Points.AddY(3, 2, 4);
			chart.Series[0].Points.AddY(6, 3, 9);
			chart.Series[0].Points.AddY(7, 6, 8);
		}
		chart.ChartAreas[0].AxisX.IsMarginVisible = true;
		chart.ChartAreas[0].BorderColor = Color.Empty;
		chart.ChartAreas[0].AxisY.IsReversed = false;
		chart.ChartAreas[0].AxisY2.IsReversed = false;
		chart.ChartAreas[0].AxisY.LineColor = Color.FromArgb(120, Color.Black);
		chart.ChartAreas[0].Area3DStyle.Enable3D = show3D;
		switch (index)
		{
		case 0:
			foreach (Series item2 in chart.Series)
			{
				item2.ChartType = SeriesChartType.ErrorBar;
				item2.BorderWidth = 1;
				item2.ShadowOffset = 1;
			}
			return "ErrorBar";
		case 1:
			foreach (Series item3 in chart.Series)
			{
				item3.ChartType = SeriesChartType.ErrorBar;
				item3.BorderWidth = 1;
				item3.ShadowOffset = 1;
				item3["ErrorBarCenterMarkerStyle"] = "Circle";
				item3["ErrorBarStyle"] = "UpperError";
			}
			return "Upper ErrorBar";
		case 2:
			foreach (Series item4 in chart.Series)
			{
				item4.ChartType = SeriesChartType.ErrorBar;
				item4.BorderWidth = 1;
				item4.ShadowOffset = 1;
				item4["ErrorBarCenterMarkerStyle"] = "Circle";
				item4["ErrorBarStyle"] = "LowerError";
			}
			return "Lower ErrorBar";
		case 3:
			foreach (Series item5 in chart.Series)
			{
				item5.ChartType = SeriesChartType.ErrorBar;
				item5.BorderWidth = 1;
				item5.ShadowOffset = 1;
				item5["ErrorBarCenterMarkerStyle"] = "Circle";
			}
			return "ErrorBar With CenterMarker";
		case 4:
			foreach (Series item6 in chart.Series)
			{
				item6.ChartType = SeriesChartType.ErrorBar;
				item6.BorderWidth = 1;
				item6.ShadowOffset = 1;
				item6.MarkerSize = 5;
				item6.MarkerStyle = MarkerStyle.Circle;
			}
			return "ErrorBar With CircleMarker";
		case 5:
			foreach (Series item7 in chart.Series)
			{
				item7.ChartType = SeriesChartType.ErrorBar;
				item7.BorderWidth = 1;
				item7.ShadowOffset = 1;
				item7.MarkerSize = 5;
				item7.MarkerStyle = MarkerStyle.Square;
			}
			return "ErrorBar With SquareMarker";
		default:
			return "";
		}
	}

	private static string SetBoxPlotChartData(System.Web.UI.DataVisualization.Charting.Chart chart, int index, bool show3D)
	{
		chart.Serializer.SerializableContent = "*.Perspective,*.Enable3D,*.Clustered,*.PointDepth,*.PointGapDepth,*.RightAngleAxes,*.XAngle,*.YAngle";
		chart.Serializer.NonSerializableContent = "*.*";
		chart.Serializer.Reset();
		chart.Serializer.SerializableContent = "";
		chart.Serializer.NonSerializableContent = "";
		foreach (Series item in chart.Series)
		{
			item.YValuesPerPoint = 3;
			item.DeleteCustomProperty("PointWidth");
			item.DeleteCustomProperty("BoxPlotShowMedian");
			item.DeleteCustomProperty("BoxPlotShowAverage");
			item.BorderColor = Color.Empty;
			item.BorderWidth = 1;
			item.MarkerStyle = MarkerStyle.None;
			item.BorderDashStyle = ChartDashStyle.Solid;
			item.MarkerSize = 5;
		}
		chart.Series[0].YValuesPerPoint = 6;
		chart.Series[0].Points.Clear();
		chart.Series[0].Points.AddY(2, 9, 4, 7, 5, 6.5);
		chart.Series[0].Points.AddY(0.5, 8, 1, 7, 4, 5.5);
		chart.Series[0].Points.AddY(3, 7, 4, 6, 5, 5);
		chart.Series[0].Points.AddY(0.5, 6, 2, 5.5, 3, 4);
		chart.Series[0].Points.AddY(4, 8, 5, 7, 5.5, 6);
		chart.ChartAreas[0].AxisX.IsMarginVisible = true;
		chart.ChartAreas[0].BorderColor = Color.Empty;
		chart.ChartAreas[0].AxisY.IsReversed = false;
		chart.ChartAreas[0].AxisY2.IsReversed = false;
		chart.ChartAreas[0].AxisY.LineColor = Color.FromArgb(120, Color.Black);
		chart.ChartAreas[0].Area3DStyle.Enable3D = show3D;
		switch (index)
		{
		case 0:
			foreach (Series item2 in chart.Series)
			{
				item2.ChartType = SeriesChartType.BoxPlot;
				item2.BorderWidth = 1;
				item2.ShadowOffset = 1;
			}
			return "BoxPlot";
		case 1:
			foreach (Series item3 in chart.Series)
			{
				item3.ChartType = SeriesChartType.BoxPlot;
				item3.BorderWidth = 1;
				item3.ShadowOffset = 1;
				item3["BoxPlotShowMedian"] = "false";
			}
			return "BoxPlot No Median";
		case 2:
			foreach (Series item4 in chart.Series)
			{
				item4.ChartType = SeriesChartType.BoxPlot;
				item4.BorderWidth = 1;
				item4.ShadowOffset = 1;
				item4["BoxPlotShowMedian"] = "false";
				item4["BoxPlotShowAverage"] = "false";
			}
			return "BoxPlot No Median&Average";
		case 3:
			foreach (Series item5 in chart.Series)
			{
				item5.ChartType = SeriesChartType.BoxPlot;
				item5.BorderWidth = 1;
				item5.ShadowOffset = 1;
				item5.MarkerStyle = MarkerStyle.Circle;
			}
			return "BoxPlot Circle Markers";
		case 4:
			foreach (Series item6 in chart.Series)
			{
				item6.ChartType = SeriesChartType.BoxPlot;
				item6.BorderWidth = 1;
				item6.ShadowOffset = 1;
				item6["PointWidth"] = "0.3";
			}
			return "Thin BoxPlot";
		default:
			return "";
		}
	}

	private static void ApplyEarthTonesStyle(System.Web.UI.DataVisualization.Charting.Chart chart)
	{
		chart.Palette = ChartColorPalette.EarthTones;
		chart.BackColor = Color.Goldenrod;
		chart.BackGradientStyle = GradientStyle.DiagonalLeft;
		chart.BackSecondaryColor = Color.PaleGoldenrod;
		chart.BorderColor = Color.Gray;
		chart.BorderSkin.BackColor = Color.Khaki;
		chart.BorderSkin.BackSecondaryColor = Color.Olive;
		foreach (ChartArea chartArea in chart.ChartAreas)
		{
			chartArea.BackColor = (chartArea.Area3DStyle.Enable3D ? Color.FromArgb(120, Color.Goldenrod) : Color.Transparent);
			chartArea.BorderColor = (chartArea.Area3DStyle.Enable3D ? Color.FromArgb(120, Color.DarkGoldenrod) : Color.FromArgb(64, 64, 64));
			chartArea.BorderDashStyle = (chartArea.Area3DStyle.Enable3D ? ChartDashStyle.Solid : ChartDashStyle.NotSet);
			chartArea.ShadowOffset = 0;
			chartArea.AxisX.LineColor = chartArea.BorderColor;
			chartArea.AxisY.LineColor = chartArea.BorderColor;
			chartArea.AxisX2.LineColor = chartArea.BorderColor;
			chartArea.AxisY2.LineColor = chartArea.BorderColor;
			chartArea.AxisX.MajorGrid.LineColor = Color.Gray;
			chartArea.AxisX.MajorGrid.LineDashStyle = ChartDashStyle.Dash;
			chartArea.AxisY.MajorGrid.LineColor = Color.Gray;
			chartArea.AxisY.MajorGrid.LineDashStyle = ChartDashStyle.Dash;
		}
		foreach (Legend legend in chart.Legends)
		{
			legend.BackColor = Color.Transparent;
			legend.BorderColor = Color.Transparent;
		}
		for (int i = 0; i < chart.Series.Count; i = checked(i + 1))
		{
			Series series = chart.Series[i];
			series.ShadowOffset = 2;
			series.BorderColor = Color.FromArgb(64, 64, 64);
			series.BackSecondaryColor = Color.Khaki;
			series.BackGradientStyle = GradientStyle.VerticalCenter;
			if (series.ChartType == SeriesChartType.Bar || series.ChartType == SeriesChartType.StackedBar || series.ChartType == SeriesChartType.StackedBar100 || series.ChartType == SeriesChartType.RangeBar)
			{
				series.BackGradientStyle = GradientStyle.HorizontalCenter;
			}
			else if (series.ChartType == SeriesChartType.Area || series.ChartType == SeriesChartType.SplineArea || series.ChartType == SeriesChartType.StackedArea || series.ChartType == SeriesChartType.StackedArea100 || series.ChartType == SeriesChartType.Range || series.ChartType == SeriesChartType.SplineRange)
			{
				series.ShadowOffset = 0;
				series.BackGradientStyle = GradientStyle.TopBottom;
			}
			else
			{
				if (series.ChartType != SeriesChartType.Pie && series.ChartType != SeriesChartType.Doughnut)
				{
					continue;
				}
				series.BackGradientStyle = GradientStyle.None;
				foreach (ChartArea chartArea2 in chart.ChartAreas)
				{
					chartArea2.BackColor = Color.Transparent;
					chartArea2.BorderColor = Color.Transparent;
				}
			}
		}
	}

	private static void ApplyLightSteelBlueStyle(System.Web.UI.DataVisualization.Charting.Chart chart)
	{
		chart.Palette = ChartColorPalette.Pastel;
		chart.BackColor = Color.LightSteelBlue;
		chart.BorderColor = Color.LightSlateGray;
		chart.BorderSkin.BackColor = Color.SteelBlue;
		chart.BorderSkin.BackSecondaryColor = Color.LightBlue;
		foreach (ChartArea chartArea in chart.ChartAreas)
		{
			chartArea.BackColor = Color.Lavender;
			chartArea.BorderColor = (chartArea.Area3DStyle.Enable3D ? Color.FromArgb(120, 64, 64, 64) : Color.Empty);
			chartArea.BorderDashStyle = (chartArea.Area3DStyle.Enable3D ? ChartDashStyle.Solid : ChartDashStyle.NotSet);
			chartArea.ShadowOffset = 2;
			chartArea.AxisX.LineColor = (chartArea.Area3DStyle.Enable3D ? Color.FromArgb(120, 64, 64, 64) : Color.Black);
			chartArea.AxisY.LineColor = chartArea.AxisX.LineColor;
			chartArea.AxisX2.LineColor = chartArea.AxisX.LineColor;
			chartArea.AxisY2.LineColor = chartArea.AxisX.LineColor;
			chartArea.AxisX.MajorGrid.LineColor = Color.LightSteelBlue;
			chartArea.AxisX.MajorGrid.LineDashStyle = ChartDashStyle.Dash;
			chartArea.AxisY.MajorGrid.LineColor = Color.LightSteelBlue;
			chartArea.AxisY.MajorGrid.LineDashStyle = ChartDashStyle.Dash;
		}
		foreach (Legend legend in chart.Legends)
		{
			legend.BackColor = Color.Lavender;
			legend.BorderColor = Color.Gray;
			legend.ShadowOffset = 2;
		}
		for (int i = 0; i < chart.Series.Count; i = checked(i + 1))
		{
			Series series = chart.Series[i];
			series.ShadowOffset = 2;
			series.BorderColor = Color.FromArgb(64, 64, 64);
			if (series.ChartType == SeriesChartType.Bar || series.ChartType == SeriesChartType.StackedBar || series.ChartType == SeriesChartType.StackedBar100 || series.ChartType == SeriesChartType.RangeBar)
			{
				continue;
			}
			if (series.ChartType == SeriesChartType.Area || series.ChartType == SeriesChartType.SplineArea || series.ChartType == SeriesChartType.StackedArea || series.ChartType == SeriesChartType.StackedArea100 || series.ChartType == SeriesChartType.Range || series.ChartType == SeriesChartType.SplineRange)
			{
				series.ShadowOffset = 0;
			}
			else
			{
				if (series.ChartType != SeriesChartType.Pie && series.ChartType != SeriesChartType.Doughnut)
				{
					continue;
				}
				foreach (ChartArea chartArea2 in chart.ChartAreas)
				{
					chartArea2.BackColor = Color.Transparent;
					chartArea2.BorderColor = Color.Transparent;
					chartArea2.ShadowOffset = 0;
				}
			}
		}
	}

	private static void ApplyGrayScaleStyle(System.Web.UI.DataVisualization.Charting.Chart chart)
	{
		chart.Palette = ChartColorPalette.Grayscale;
		chart.BackColor = Color.Gainsboro;
		chart.BorderColor = Color.DarkGray;
		chart.BorderSkin.BackColor = Color.Gray;
		chart.BorderSkin.BackSecondaryColor = Color.Silver;
		foreach (ChartArea chartArea in chart.ChartAreas)
		{
			chartArea.BackColor = Color.Silver;
			chartArea.BorderColor = (chartArea.Area3DStyle.Enable3D ? Color.FromArgb(120, 64, 64, 64) : Color.Empty);
			chartArea.BorderDashStyle = (chartArea.Area3DStyle.Enable3D ? ChartDashStyle.Solid : ChartDashStyle.NotSet);
			chartArea.ShadowOffset = 2;
			chartArea.AxisX.LineColor = (chartArea.Area3DStyle.Enable3D ? Color.FromArgb(120, 64, 64, 64) : Color.Black);
			chartArea.AxisY.LineColor = chartArea.AxisX.LineColor;
			chartArea.AxisX2.LineColor = chartArea.AxisX.LineColor;
			chartArea.AxisY2.LineColor = chartArea.AxisX.LineColor;
			chartArea.AxisX.MajorGrid.LineColor = Color.Gray;
			chartArea.AxisX.MajorGrid.LineDashStyle = ChartDashStyle.Dash;
			chartArea.AxisY.MajorGrid.LineColor = Color.Gray;
			chartArea.AxisY.MajorGrid.LineDashStyle = ChartDashStyle.Dash;
		}
		foreach (Legend legend in chart.Legends)
		{
			legend.BackColor = Color.Silver;
			legend.BorderColor = Color.Gray;
			legend.ShadowOffset = 2;
		}
		int num = 1;
		for (int i = 0; i < chart.Series.Count; i = checked(i + 1))
		{
			Series series = chart.Series[i];
			if (string.IsNullOrEmpty(series.ChartArea))
			{
				continue;
			}
			series.ShadowOffset = 2;
			series.BorderColor = Color.FromArgb(64, 64, 64);
			series.BorderWidth = 1;
			series.BackSecondaryColor = Color.DimGray;
			if (num > 20)
			{
				num = 1;
			}
			series.BackHatchStyle = (ChartHatchStyle)checked(num++);
			if (chart.ChartAreas[series.ChartArea].Area3DStyle.Enable3D)
			{
				series.BackHatchStyle = ChartHatchStyle.None;
			}
			if (series.ChartType == SeriesChartType.Bar || series.ChartType == SeriesChartType.StackedBar || series.ChartType == SeriesChartType.StackedBar100 || series.ChartType == SeriesChartType.RangeBar)
			{
				continue;
			}
			if (series.ChartType == SeriesChartType.Line || series.ChartType == SeriesChartType.Spline || series.ChartType == SeriesChartType.StepLine)
			{
				if (!chart.ChartAreas[series.ChartArea].Area3DStyle.Enable3D)
				{
					series.BorderWidth = 2;
				}
			}
			else if (series.ChartType == SeriesChartType.Area || series.ChartType == SeriesChartType.SplineArea || series.ChartType == SeriesChartType.StackedArea || series.ChartType == SeriesChartType.StackedArea100 || series.ChartType == SeriesChartType.Range || series.ChartType == SeriesChartType.SplineRange)
			{
				series.ShadowOffset = 0;
			}
			else if (series.ChartType == SeriesChartType.Pie || series.ChartType == SeriesChartType.Doughnut)
			{
				series.BackHatchStyle = ChartHatchStyle.None;
				chart.ChartAreas[series.ChartArea].BackColor = Color.Transparent;
				chart.ChartAreas[series.ChartArea].BorderColor = Color.Transparent;
				chart.ChartAreas[series.ChartArea].ShadowOffset = 0;
			}
		}
	}

	private static void ApplySemiTransparentStyle(System.Web.UI.DataVisualization.Charting.Chart chart)
	{
		chart.Palette = ChartColorPalette.SemiTransparent;
		chart.BackColor = Color.Azure;
		chart.BackSecondaryColor = Color.SkyBlue;
		chart.BackGradientStyle = GradientStyle.DiagonalLeft;
		chart.BorderColor = Color.LightGray;
		chart.BorderSkin.BackColor = Color.LightSkyBlue;
		chart.BorderSkin.BackSecondaryColor = Color.DodgerBlue;
		foreach (ChartArea chartArea in chart.ChartAreas)
		{
			chartArea.BackColor = (chartArea.Area3DStyle.Enable3D ? Color.FromArgb(120, Color.LightBlue) : Color.Transparent);
			chartArea.BorderColor = (chartArea.Area3DStyle.Enable3D ? Color.DimGray : Color.DimGray);
			chartArea.BorderDashStyle = (chartArea.Area3DStyle.Enable3D ? ChartDashStyle.Solid : ChartDashStyle.NotSet);
			chartArea.ShadowOffset = 0;
			chartArea.AxisX.LineColor = Color.DimGray;
			chartArea.AxisY.LineColor = Color.DimGray;
			chartArea.AxisX2.LineColor = Color.DimGray;
			chartArea.AxisY2.LineColor = Color.DimGray;
			chartArea.AxisX.MajorTickMark.LineColor = Color.DimGray;
			chartArea.AxisX.MajorGrid.LineColor = Color.DimGray;
			chartArea.AxisX.MajorGrid.LineDashStyle = ChartDashStyle.Dot;
			chartArea.AxisY.MajorTickMark.LineColor = Color.DimGray;
			chartArea.AxisY.MajorGrid.LineColor = Color.DimGray;
			chartArea.AxisY.MajorGrid.LineDashStyle = ChartDashStyle.Dot;
		}
		foreach (Legend legend in chart.Legends)
		{
			legend.BackColor = Color.Transparent;
			legend.BorderColor = Color.Transparent;
		}
		for (int i = 0; i < chart.Series.Count; i = checked(i + 1))
		{
			Series series = chart.Series[i];
			if (string.IsNullOrEmpty(series.ChartArea))
			{
				continue;
			}
			series.BorderColor = Color.FromArgb(120, 50, 50, 50);
			series.BorderWidth = 1;
			if (series.ChartType == SeriesChartType.Bar || series.ChartType == SeriesChartType.StackedBar || series.ChartType == SeriesChartType.StackedBar100 || series.ChartType == SeriesChartType.RangeBar)
			{
				continue;
			}
			if (series.ChartType == SeriesChartType.Line || series.ChartType == SeriesChartType.Spline || series.ChartType == SeriesChartType.StepLine)
			{
				if (!chart.ChartAreas[series.ChartArea].Area3DStyle.Enable3D)
				{
					series.BorderWidth = 2;
				}
			}
			else if (series.ChartType == SeriesChartType.Area || series.ChartType == SeriesChartType.SplineArea || series.ChartType == SeriesChartType.StackedArea || series.ChartType == SeriesChartType.StackedArea100 || series.ChartType == SeriesChartType.Range || series.ChartType == SeriesChartType.SplineRange)
			{
				series.ShadowOffset = 0;
			}
			else if (series.ChartType == SeriesChartType.Pie || series.ChartType == SeriesChartType.Doughnut)
			{
				chart.ChartAreas[series.ChartArea].BackColor = Color.Transparent;
				chart.ChartAreas[series.ChartArea].BorderColor = Color.Transparent;
				chart.ChartAreas[series.ChartArea].ShadowOffset = 0;
			}
		}
	}

	private static void ApplyExcelLikeStyle(System.Web.UI.DataVisualization.Charting.Chart chart)
	{
		chart.Palette = ChartColorPalette.Excel;
		chart.BackColor = Color.White;
		chart.BorderColor = Color.Black;
		chart.BorderSkin.BackColor = Color.Gray;
		chart.BorderSkin.BackSecondaryColor = Color.White;
		foreach (ChartArea chartArea in chart.ChartAreas)
		{
			chartArea.BackColor = Color.Silver;
			chartArea.BorderColor = Color.Black;
			chartArea.BorderDashStyle = ChartDashStyle.Solid;
			chartArea.ShadowOffset = 0;
		}
		foreach (Legend legend in chart.Legends)
		{
			legend.BackColor = Color.White;
			legend.BorderColor = Color.Black;
		}
		for (int i = 0; i < chart.Series.Count; i = checked(i + 1))
		{
			Series series = chart.Series[i];
			if (string.IsNullOrEmpty(series.ChartArea))
			{
				continue;
			}
			series.BorderColor = Color.Black;
			series.BorderWidth = 1;
			if (series.ChartType == SeriesChartType.Bar || series.ChartType == SeriesChartType.StackedBar || series.ChartType == SeriesChartType.StackedBar100 || series.ChartType == SeriesChartType.RangeBar)
			{
				continue;
			}
			if (series.ChartType == SeriesChartType.Line || series.ChartType == SeriesChartType.Spline || series.ChartType == SeriesChartType.StepLine)
			{
				if (!chart.ChartAreas[series.ChartArea].Area3DStyle.Enable3D)
				{
					series.BorderWidth = 2;
				}
			}
			else if (series.ChartType == SeriesChartType.Area || series.ChartType == SeriesChartType.SplineArea || series.ChartType == SeriesChartType.StackedArea || series.ChartType == SeriesChartType.StackedArea100 || series.ChartType == SeriesChartType.Range || series.ChartType == SeriesChartType.SplineRange)
			{
				series.ShadowOffset = 0;
			}
			else if (series.ChartType == SeriesChartType.Pie || series.ChartType == SeriesChartType.Doughnut)
			{
				chart.ChartAreas[series.ChartArea].BackColor = Color.Transparent;
				chart.ChartAreas[series.ChartArea].BorderColor = Color.Transparent;
				chart.ChartAreas[series.ChartArea].ShadowOffset = 0;
			}
		}
	}

	private static void ApplyLightBeigeStyle(System.Web.UI.DataVisualization.Charting.Chart chart)
	{
		chart.Palette = ChartColorPalette.Light;
		chart.BackColor = Color.Beige;
		chart.BorderColor = Color.DarkKhaki;
		chart.BackSecondaryColor = Color.PaleGoldenrod;
		chart.BackGradientStyle = GradientStyle.DiagonalLeft;
		chart.BorderSkin.BackColor = Color.Khaki;
		chart.BorderSkin.BackSecondaryColor = Color.DarkGoldenrod;
		foreach (ChartArea chartArea in chart.ChartAreas)
		{
			chartArea.BackColor = (chartArea.Area3DStyle.Enable3D ? Color.FromArgb(120, Color.Beige) : Color.Transparent);
			chartArea.BorderColor = (chartArea.Area3DStyle.Enable3D ? Color.DarkKhaki : Color.DarkKhaki);
			chartArea.BorderDashStyle = (chartArea.Area3DStyle.Enable3D ? ChartDashStyle.Solid : ChartDashStyle.NotSet);
			chartArea.ShadowOffset = 0;
		}
		foreach (Legend legend in chart.Legends)
		{
			legend.BackColor = Color.Transparent;
			legend.BorderColor = Color.Transparent;
		}
		for (int i = 0; i < chart.Series.Count; i = checked(i + 1))
		{
			Series series = chart.Series[i];
			if (string.IsNullOrEmpty(series.ChartArea))
			{
				continue;
			}
			series.BorderColor = Color.FromArgb(64, 64, 64);
			series.BorderWidth = 1;
			series.ShadowOffset = 2;
			if (series.ChartType == SeriesChartType.Bar || series.ChartType == SeriesChartType.StackedBar || series.ChartType == SeriesChartType.StackedBar100 || series.ChartType == SeriesChartType.RangeBar)
			{
				continue;
			}
			if (series.ChartType == SeriesChartType.Line || series.ChartType == SeriesChartType.Spline || series.ChartType == SeriesChartType.StepLine)
			{
				if (!chart.ChartAreas[series.ChartArea].Area3DStyle.Enable3D)
				{
					series.BorderWidth = 2;
				}
			}
			else if (series.ChartType == SeriesChartType.Area || series.ChartType == SeriesChartType.SplineArea || series.ChartType == SeriesChartType.StackedArea || series.ChartType == SeriesChartType.StackedArea100 || series.ChartType == SeriesChartType.Range || series.ChartType == SeriesChartType.SplineRange)
			{
				series.ShadowOffset = 0;
			}
			else if (series.ChartType == SeriesChartType.Pie || series.ChartType == SeriesChartType.Doughnut)
			{
				chart.ChartAreas[series.ChartArea].BackColor = Color.Transparent;
				chart.ChartAreas[series.ChartArea].BorderColor = Color.Transparent;
				chart.ChartAreas[series.ChartArea].ShadowOffset = 0;
			}
		}
	}

	private static void ApplyBerryStyle(System.Web.UI.DataVisualization.Charting.Chart chart)
	{
		chart.Palette = ChartColorPalette.Berry;
		chart.BackColor = Color.Navy;
		chart.BorderColor = Color.RoyalBlue;
		chart.BorderWidth = 2;
		chart.BackSecondaryColor = Color.CornflowerBlue;
		chart.BackGradientStyle = GradientStyle.HorizontalCenter;
		chart.AntiAliasing = AntiAliasingStyles.Graphics;
		chart.BorderSkin.BackColor = Color.CornflowerBlue;
		chart.BorderSkin.BackSecondaryColor = Color.DarkBlue;
		foreach (ChartArea chartArea in chart.ChartAreas)
		{
			if (chartArea.Area3DStyle.Enable3D)
			{
				chart.AntiAliasing = AntiAliasingStyles.All;
			}
			chartArea.BackColor = (chartArea.Area3DStyle.Enable3D ? Color.FromArgb(120, 222, 222, 222) : Color.FromArgb(120, 70, 70, 200));
			chartArea.BorderColor = Color.FromArgb(64, 64, 64);
			chartArea.BorderDashStyle = (chartArea.Area3DStyle.Enable3D ? ChartDashStyle.Solid : ChartDashStyle.NotSet);
			chartArea.AxisX.MajorTickMark.LineColor = Color.White;
			chartArea.AxisY.MajorTickMark.LineColor = Color.White;
			chartArea.AxisX.LabelStyle.ForeColor = Color.White;
			chartArea.AxisY.LabelStyle.ForeColor = Color.White;
		}
		foreach (Legend legend in chart.Legends)
		{
			legend.BackColor = Color.FromArgb(120, 252, 252, 252);
			legend.ShadowColor = Color.FromArgb(128, 50, 50, 50);
			legend.BorderColor = Color.Black;
			legend.ForeColor = Color.White;
			legend.ShadowOffset = 2;
		}
		for (int i = 0; i < chart.Series.Count; i = checked(i + 1))
		{
			Series series = chart.Series[i];
			if (string.IsNullOrEmpty(series.ChartArea))
			{
				continue;
			}
			series.BorderColor = Color.FromArgb(64, 64, 64);
			series.BorderWidth = 1;
			if (series.ChartType == SeriesChartType.Bar || series.ChartType == SeriesChartType.StackedBar || series.ChartType == SeriesChartType.StackedBar100 || series.ChartType == SeriesChartType.RangeBar)
			{
				continue;
			}
			if (series.ChartType == SeriesChartType.Line || series.ChartType == SeriesChartType.Spline || series.ChartType == SeriesChartType.StepLine)
			{
				if (!chart.ChartAreas[series.ChartArea].Area3DStyle.Enable3D)
				{
					series.BorderWidth = 2;
				}
			}
			else if (series.ChartType == SeriesChartType.Area || series.ChartType == SeriesChartType.SplineArea || series.ChartType == SeriesChartType.StackedArea || series.ChartType == SeriesChartType.StackedArea100 || series.ChartType == SeriesChartType.Range || series.ChartType == SeriesChartType.SplineRange)
			{
				series.ShadowOffset = 0;
			}
			else if (series.ChartType == SeriesChartType.Pie || series.ChartType == SeriesChartType.Doughnut)
			{
				chart.ChartAreas[series.ChartArea].BackColor = Color.Transparent;
				chart.ChartAreas[series.ChartArea].BorderColor = Color.Transparent;
				chart.ChartAreas[series.ChartArea].ShadowOffset = 0;
			}
		}
	}

	private static void ApplyChocolateStyle(System.Web.UI.DataVisualization.Charting.Chart chart)
	{
		chart.Palette = ChartColorPalette.Chocolate;
		chart.BackColor = Color.BurlyWood;
		chart.BorderColor = Color.Chocolate;
		chart.BorderWidth = 2;
		chart.BackSecondaryColor = Color.NavajoWhite;
		chart.BackHatchStyle = ChartHatchStyle.Shingle;
		chart.BorderSkin.BackColor = Color.Chocolate;
		chart.BorderSkin.BackSecondaryColor = Color.Sienna;
		foreach (ChartArea chartArea in chart.ChartAreas)
		{
			chartArea.BackColor = (chartArea.Area3DStyle.Enable3D ? Color.FromArgb(120, Color.Chocolate) : Color.Transparent);
			chartArea.BorderColor = (chartArea.Area3DStyle.Enable3D ? Color.Sienna : Color.Sienna);
			chartArea.BorderDashStyle = (chartArea.Area3DStyle.Enable3D ? ChartDashStyle.Solid : ChartDashStyle.NotSet);
			chartArea.ShadowOffset = 0;
			if (chartArea.Area3DStyle.Enable3D)
			{
				chartArea.AxisX.LineColor = Color.Sienna;
				chartArea.AxisY.LineColor = chartArea.AxisX.LineColor;
				chartArea.AxisX2.LineColor = chartArea.AxisX.LineColor;
				chartArea.AxisY2.LineColor = chartArea.AxisX.LineColor;
				chartArea.AxisX.MajorGrid.LineColor = Color.Sienna;
				chartArea.AxisY.MajorGrid.LineColor = Color.Sienna;
			}
		}
		foreach (Legend legend in chart.Legends)
		{
			legend.BorderColor = Color.Chocolate;
			legend.BorderWidth = 2;
			legend.ShadowOffset = 2;
		}
		for (int i = 0; i < chart.Series.Count; i = checked(i + 1))
		{
			Series series = chart.Series[i];
			if (string.IsNullOrEmpty(series.ChartArea) || series.ChartType == SeriesChartType.Bar || series.ChartType == SeriesChartType.StackedBar || series.ChartType == SeriesChartType.StackedBar100 || series.ChartType == SeriesChartType.RangeBar)
			{
				continue;
			}
			if (series.ChartType == SeriesChartType.Line || series.ChartType == SeriesChartType.Spline || series.ChartType == SeriesChartType.StepLine)
			{
				if (!chart.ChartAreas[series.ChartArea].Area3DStyle.Enable3D)
				{
					series.BorderWidth = 2;
				}
			}
			else if (series.ChartType == SeriesChartType.Area || series.ChartType == SeriesChartType.SplineArea || series.ChartType == SeriesChartType.StackedArea || series.ChartType == SeriesChartType.StackedArea100 || series.ChartType == SeriesChartType.Range || series.ChartType == SeriesChartType.SplineRange)
			{
				series.ShadowOffset = 0;
			}
			else if (series.ChartType == SeriesChartType.Pie || series.ChartType == SeriesChartType.Doughnut)
			{
				chart.ChartAreas[series.ChartArea].BackColor = Color.Transparent;
				chart.ChartAreas[series.ChartArea].BorderColor = Color.Transparent;
				chart.ChartAreas[series.ChartArea].ShadowOffset = 0;
			}
		}
	}

	private static void ApplyFireStyle(System.Web.UI.DataVisualization.Charting.Chart chart)
	{
		chart.Palette = ChartColorPalette.Fire;
		chart.BackColor = Color.DarkOrange;
		chart.BorderColor = Color.Black;
		chart.BorderWidth = 2;
		chart.BackSecondaryColor = Color.White;
		chart.BackGradientStyle = GradientStyle.TopBottom;
		chart.BorderSkin.BackColor = Color.SandyBrown;
		chart.BorderSkin.BackSecondaryColor = Color.Chocolate;
		foreach (ChartArea chartArea in chart.ChartAreas)
		{
			chartArea.BackColor = Color.DarkOrange;
			chartArea.BorderColor = (chartArea.Area3DStyle.Enable3D ? Color.FromArgb(120, 64, 64, 64) : Color.Peru);
			chartArea.BorderDashStyle = (chartArea.Area3DStyle.Enable3D ? ChartDashStyle.Solid : ChartDashStyle.NotSet);
			chartArea.BackSecondaryColor = Color.White;
			chartArea.BackGradientStyle = GradientStyle.TopBottom;
			chartArea.ShadowOffset = 0;
			chartArea.AxisX.MajorGrid.LineColor = Color.WhiteSmoke;
			chartArea.AxisY.MajorGrid.LineColor = Color.WhiteSmoke;
			if (chartArea.Area3DStyle.Enable3D)
			{
				chartArea.AxisX.MajorGrid.LineColor = Color.FromArgb(120, 64, 64, 64);
				chartArea.AxisY.MajorGrid.LineColor = Color.FromArgb(120, 64, 64, 64);
				chartArea.AxisX.LineColor = Color.FromArgb(120, 64, 64, 64);
				chartArea.AxisY.LineColor = chartArea.AxisX.LineColor;
				chartArea.AxisX2.LineColor = chartArea.AxisX.LineColor;
				chartArea.AxisY2.LineColor = chartArea.AxisX.LineColor;
			}
		}
		foreach (Legend legend in chart.Legends)
		{
			legend.BorderColor = Color.Transparent;
			legend.BackColor = Color.Transparent;
		}
		for (int i = 0; i < chart.Series.Count; i = checked(i + 1))
		{
			Series series = chart.Series[i];
			if (string.IsNullOrEmpty(series.ChartArea) || series.ChartType == SeriesChartType.Bar || series.ChartType == SeriesChartType.StackedBar || series.ChartType == SeriesChartType.StackedBar100 || series.ChartType == SeriesChartType.RangeBar)
			{
				continue;
			}
			if (series.ChartType == SeriesChartType.Line || series.ChartType == SeriesChartType.Spline || series.ChartType == SeriesChartType.StepLine)
			{
				if (!chart.ChartAreas[series.ChartArea].Area3DStyle.Enable3D)
				{
					series.BorderWidth = 2;
				}
			}
			else if (series.ChartType == SeriesChartType.Area || series.ChartType == SeriesChartType.SplineArea || series.ChartType == SeriesChartType.StackedArea || series.ChartType == SeriesChartType.StackedArea100 || series.ChartType == SeriesChartType.Range || series.ChartType == SeriesChartType.SplineRange)
			{
				series.ShadowOffset = 0;
			}
			else if (series.ChartType == SeriesChartType.Pie || series.ChartType == SeriesChartType.Doughnut)
			{
				chart.ChartAreas[series.ChartArea].BackColor = Color.Transparent;
				chart.ChartAreas[series.ChartArea].BorderColor = Color.Transparent;
				chart.ChartAreas[series.ChartArea].ShadowOffset = 0;
			}
		}
	}

	private static void ApplyGreenBlueStyle(System.Web.UI.DataVisualization.Charting.Chart chart)
	{
		chart.Palette = ChartColorPalette.SeaGreen;
		chart.BackColor = Color.PaleTurquoise;
		chart.BorderColor = Color.Black;
		chart.BorderWidth = 1;
		chart.BackSecondaryColor = Color.White;
		chart.BackGradientStyle = GradientStyle.DiagonalLeft;
		chart.BorderSkin.BackColor = Color.MediumTurquoise;
		chart.BorderSkin.BackSecondaryColor = Color.Teal;
		foreach (ChartArea chartArea in chart.ChartAreas)
		{
			chartArea.BackColor = (chartArea.Area3DStyle.Enable3D ? Color.FromArgb(120, Color.MediumTurquoise) : Color.Transparent);
			chartArea.BorderColor = (chartArea.Area3DStyle.Enable3D ? Color.FromArgb(120, 64, 64, 64) : Color.Peru);
			chartArea.BorderDashStyle = (chartArea.Area3DStyle.Enable3D ? ChartDashStyle.Solid : ChartDashStyle.NotSet);
		}
		foreach (Legend legend in chart.Legends)
		{
			legend.BorderColor = Color.Black;
			legend.BackColor = Color.Transparent;
		}
		for (int i = 0; i < chart.Series.Count; i = checked(i + 1))
		{
			Series series = chart.Series[i];
			if (string.IsNullOrEmpty(series.ChartArea) || series.ChartType == SeriesChartType.Bar || series.ChartType == SeriesChartType.StackedBar || series.ChartType == SeriesChartType.StackedBar100 || series.ChartType == SeriesChartType.RangeBar)
			{
				continue;
			}
			if (series.ChartType == SeriesChartType.Line || series.ChartType == SeriesChartType.Spline || series.ChartType == SeriesChartType.StepLine)
			{
				if (!chart.ChartAreas[series.ChartArea].Area3DStyle.Enable3D)
				{
					series.BorderWidth = 2;
				}
			}
			else if (series.ChartType == SeriesChartType.Area || series.ChartType == SeriesChartType.SplineArea || series.ChartType == SeriesChartType.StackedArea || series.ChartType == SeriesChartType.StackedArea100 || series.ChartType == SeriesChartType.Range || series.ChartType == SeriesChartType.SplineRange)
			{
				series.ShadowOffset = 0;
			}
			else if (series.ChartType == SeriesChartType.Pie || series.ChartType == SeriesChartType.Doughnut)
			{
				chart.ChartAreas[series.ChartArea].BackColor = Color.Transparent;
				chart.ChartAreas[series.ChartArea].BorderColor = Color.Transparent;
				chart.ChartAreas[series.ChartArea].ShadowOffset = 0;
			}
		}
	}

	private static void ApplyDefaultStyle(System.Web.UI.DataVisualization.Charting.Chart chart)
	{
		chart.Palette = ChartColorPalette.BrightPastel;
		chart.BackGradientStyle = GradientStyle.None;
		chart.BorderColor = Color.FromArgb(26, 59, 105);
		chart.BorderWidth = 1;
		chart.BorderlineDashStyle = ChartDashStyle.Solid;
		chart.BorderSkin.BackColor = Color.CornflowerBlue;
		chart.BorderSkin.BackSecondaryColor = Color.CornflowerBlue;
		chart.BorderSkin.PageColor = Color.White;
		foreach (ChartArea chartArea in chart.ChartAreas)
		{
			chartArea.BackColor = Color.White;
			chartArea.BorderColor = (chartArea.Area3DStyle.Enable3D ? Color.FromArgb(26, 59, 105) : Color.FromArgb(26, 59, 105));
			chartArea.BorderDashStyle = ChartDashStyle.Solid;
			chartArea.ShadowOffset = 2;
			Axis[] axes = chartArea.Axes;
			foreach (Axis axis in axes)
			{
				axis.MajorGrid.LineColor = Color.Silver;
				axis.MinorGrid.LineColor = Color.Silver;
			}
		}
		foreach (Legend legend in chart.Legends)
		{
			legend.BorderColor = Color.FromArgb(26, 59, 105);
			legend.BackColor = Color.White;
			legend.ShadowOffset = 2;
		}
		for (int j = 0; j < chart.Series.Count; j = checked(j + 1))
		{
			Series series = chart.Series[j];
			if (string.IsNullOrEmpty(series.ChartArea))
			{
				continue;
			}
			series.ShadowOffset = 2;
			series.BorderColor = Color.FromArgb(26, 59, 105);
			series.BorderWidth = 1;
			series.BorderDashStyle = ChartDashStyle.Solid;
			if (series.ChartType == SeriesChartType.Bar || series.ChartType == SeriesChartType.StackedBar || series.ChartType == SeriesChartType.StackedBar100 || series.ChartType == SeriesChartType.RangeBar)
			{
				continue;
			}
			if (series.ChartType == SeriesChartType.Line || series.ChartType == SeriesChartType.Spline || series.ChartType == SeriesChartType.StepLine)
			{
				if (!chart.ChartAreas[series.ChartArea].Area3DStyle.Enable3D)
				{
					series.BorderWidth = 2;
				}
			}
			else if (series.ChartType == SeriesChartType.Area || series.ChartType == SeriesChartType.SplineArea || series.ChartType == SeriesChartType.StackedArea || series.ChartType == SeriesChartType.StackedArea100 || series.ChartType == SeriesChartType.Range || series.ChartType == SeriesChartType.SplineRange)
			{
				series.ShadowOffset = 0;
			}
			else if (series.ChartType == SeriesChartType.Pie || series.ChartType == SeriesChartType.Doughnut || series.ChartType == SeriesChartType.Polar || series.ChartType == SeriesChartType.Radar || series.ChartType == SeriesChartType.Funnel || series.ChartType == SeriesChartType.Pyramid)
			{
				chart.ChartAreas[series.ChartArea].BackColor = Color.Transparent;
				chart.ChartAreas[series.ChartArea].BorderColor = Color.Transparent;
				chart.ChartAreas[series.ChartArea].ShadowOffset = 0;
			}
		}
	}
}
