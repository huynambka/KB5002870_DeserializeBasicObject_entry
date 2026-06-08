using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Permissions;
using System.Text;
using System.Web.UI.DataVisualization.Charting;
using System.Xml.Serialization;
using Microsoft.Office.Server.Internal.Charting.Utilities;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Server.WebControls;

[Serializable]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class SeriesDataBinding
{
	private string seriesName = "";

	private SeriesChartType? seriesType = null;

	private string xField = "";

	private string yFields = "";

	private string groupField = "";

	private PointSortOrder? sorting = PointSortOrder.Ascending;

	private string sortBy = "";

	private string chartAreaName = "";

	private Hashtable otherFieldsHashtable = new Hashtable();

	private string formulaType = "None";

	private bool newChartArea;

	private object[] parameters;

	private bool showLegend = true;

	private string legendText = string.Empty;

	[XmlAttribute]
	public string SeriesName
	{
		get
		{
			return seriesName;
		}
		set
		{
			seriesName = value;
		}
	}

	[XmlElement]
	public SeriesChartType? SeriesType
	{
		get
		{
			return seriesType;
		}
		set
		{
			seriesType = value;
		}
	}

	[XmlAttribute]
	public string XField
	{
		get
		{
			return xField;
		}
		set
		{
			xField = value;
		}
	}

	[XmlAttribute]
	public string YFields
	{
		get
		{
			return yFields;
		}
		set
		{
			Verify.ArgumentNotEmpty(value, "YFields", 0u, ULSCat.msoulscat_mosschart);
			string[] array = value.Split(',');
			yFields = "";
			for (int i = 0; i < array.Length; i = checked(i + 1))
			{
				if (!string.IsNullOrEmpty(array[i].Trim()))
				{
					yFields = yFields + ((!string.IsNullOrEmpty(yFields)) ? "," : "") + array[i].Trim();
				}
			}
		}
	}

	[XmlAttribute]
	public string GroupField
	{
		get
		{
			return groupField;
		}
		set
		{
			groupField = value;
		}
	}

	[XmlAttribute]
	public string OtherFields
	{
		get
		{
			return JoinHashtable(otherFieldsHashtable);
		}
		set
		{
			otherFieldsHashtable = SplitHashtable(value);
		}
	}

	[XmlIgnore]
	public Hashtable OtherFieldsHashtable
	{
		get
		{
			return otherFieldsHashtable;
		}
		set
		{
			otherFieldsHashtable = value;
		}
	}

	[XmlElement]
	public PointSortOrder? Sorting
	{
		get
		{
			return sorting;
		}
		set
		{
			sorting = value;
		}
	}

	[XmlAttribute]
	public string SortBy
	{
		get
		{
			return sortBy;
		}
		set
		{
			sortBy = value;
		}
	}

	[XmlAttribute]
	public string ChartAreaName
	{
		get
		{
			return chartAreaName;
		}
		set
		{
			chartAreaName = value;
		}
	}

	[XmlIgnore]
	public bool HasMultipleYValue => yFields.Contains(",");

	[XmlAttribute]
	public string FormulaType
	{
		get
		{
			return formulaType;
		}
		set
		{
			formulaType = value;
		}
	}

	[XmlAttribute]
	public bool NewChartArea
	{
		get
		{
			return newChartArea;
		}
		set
		{
			newChartArea = value;
		}
	}

	[XmlIgnore]
	public object[] Parameters
	{
		get
		{
			return parameters;
		}
		set
		{
			parameters = value;
		}
	}

	[XmlAttribute]
	public bool ShowLegend
	{
		get
		{
			return showLegend;
		}
		set
		{
			showLegend = value;
		}
	}

	[XmlAttribute]
	public string LegendText
	{
		get
		{
			return legendText;
		}
		set
		{
			legendText = value;
		}
	}

	internal void Bind(System.Web.UI.DataVisualization.Charting.Chart renderChart, IEnumerable enumerable, Series orgSeries, IDictionary<string, string> dict)
	{
		int count = renderChart.Series.Count;
		if (!string.IsNullOrEmpty(GroupField))
		{
			if (Sorting.HasValue && SortBy == "Y")
			{
				renderChart.DataBindCrossTable(enumerable, GroupField, XField, YFields, OtherFields, Sorting.Value);
			}
			else
			{
				renderChart.DataBindCrossTable(enumerable, GroupField, XField, YFields, OtherFields);
				ChartDataBindingHelper.SortSeries(renderChart, Sorting, SortBy, count);
			}
			Series series = null;
			if (!string.IsNullOrEmpty(SeriesName))
			{
				series = ChartHelper.FindSeries(renderChart.Series, SeriesName);
				if (series != null)
				{
					orgSeries = series;
				}
			}
			ChartDataBindingHelper.SetSeriesProperties(renderChart, SeriesType, count, orgSeries);
			if (dict != null)
			{
				ChartDataBindingHelper.ChangeSeriesNames(renderChart, GroupField, dict);
			}
			if (series != null)
			{
				renderChart.Series.Remove(series);
			}
			ChartDataBindingHelper.SetSeriesChartAreaName(renderChart, ChartAreaName, count);
		}
		else if (YFields.Length == 0 && OtherFields.Length == 0 && SeriesName.Length == 0)
		{
			List<Series> backupList = ChartDataBindingHelper.BackupSeries(renderChart);
			renderChart.Series.Clear();
			renderChart.DataBindTable(enumerable, XField);
			ChartDataBindingHelper.SetSeriesProperties(renderChart, SeriesType, count, orgSeries);
			ChartDataBindingHelper.SetSeriesChartAreaName(renderChart, ChartAreaName, count);
			ChartDataBindingHelper.RestoreSeries(renderChart, backupList);
			ChartDataBindingHelper.SortSeries(renderChart, Sorting, SortBy, count);
		}
		else
		{
			Series series2;
			if (SeriesName.Length != 0)
			{
				series2 = ChartHelper.FindSeries(renderChart.Series, SeriesName);
				if (series2 == null)
				{
					series2 = renderChart.Series.Add(SeriesName);
				}
				else
				{
					orgSeries = null;
				}
			}
			else
			{
				series2 = new Series();
				renderChart.Series.Add(series2);
				SeriesName = series2.Name;
			}
			ChartDataBindingHelper.SetSeriesProperties(renderChart, SeriesType, count, orgSeries);
			ChartDataBindingHelper.SetSeriesChartAreaName(renderChart, ChartAreaName, count);
			series2.Points.DataBind(enumerable, XField, YFields, OtherFields);
			ChartDataBindingHelper.SortSeries(renderChart, Sorting, SortBy, count);
		}
		if (FormulaType != null && FormulaType != "None")
		{
			RenderFormulaSeries(renderChart);
		}
	}

	private static string JoinHashtable(Hashtable table)
	{
		if (table.Count == 0)
		{
			return "";
		}
		StringBuilder stringBuilder = new StringBuilder();
		foreach (string key in table.Keys)
		{
			if (stringBuilder.Length != 0)
			{
				stringBuilder.Append(",");
			}
			stringBuilder.AppendFormat("{0}={1}", key, table[key]);
		}
		return stringBuilder.ToString();
	}

	private static Hashtable SplitHashtable(string delimitedString)
	{
		Hashtable hashtable = new Hashtable();
		if (delimitedString == null)
		{
			return hashtable;
		}
		string[] array = delimitedString.Split(',');
		foreach (string text in array)
		{
			string[] array2 = text.Split(new char[1] { '=' }, 2);
			if (array2.Length == 2)
			{
				hashtable[array2[0]] = array2[1];
			}
		}
		return hashtable;
	}

	private void RenderFormulaSeries(System.Web.UI.DataVisualization.Charting.Chart renderChart)
	{
		if (ChartHelper.IsFinancialFormula(FormulaType))
		{
			RenderFinancialFormulaSeries(renderChart);
		}
		else if (ChartHelper.IsStatisticalFormula(FormulaType))
		{
			RenderStatisticalFormulaSeries(renderChart);
		}
		else if (ChartHelper.IsErrorBar(FormulaType))
		{
			RenderErrorBarFormulaSeries(renderChart);
		}
		else if (ChartHelper.IsBoxPlot(FormulaType))
		{
			RenderBoxPlotFormulaSeries(renderChart);
		}
	}

	private void RenderFinancialFormulaSeries(System.Web.UI.DataVisualization.Charting.Chart renderChart)
	{
		SeriesChartType financialFormulasSeriesType = GetFinancialFormulasSeriesType();
		bool sendToBack = financialFormulasSeriesType != SeriesChartType.Line && financialFormulasSeriesType != SeriesChartType.Spline;
		Series series = CreateFormulaSeries(renderChart, financialFormulasSeriesType, sendToBack);
		string text = string.Empty;
		bool isStartFromFirst = false;
		ChartHelper.FormulasType formulasType = (ChartHelper.FormulasType)Enum.Parse(typeof(ChartHelper.FormulasType), FormulaType);
		if (formulasType != ChartHelper.FormulasType.Forecasting)
		{
			int formulasParametersNumber = ChartHelper.GetFormulasParametersNumber(FormulaType);
			for (int i = 0; i < formulasParametersNumber; i = checked(i + 1))
			{
				if (i == 1 && (formulasType == ChartHelper.FormulasType.MovingAverage || formulasType == ChartHelper.FormulasType.ExponentialMovingAverage || formulasType == ChartHelper.FormulasType.TriangularMovingAverage || formulasType == ChartHelper.FormulasType.WeightedMovingAverage))
				{
					isStartFromFirst = bool.Parse(Parameters[i].ToString());
				}
				else
				{
					text = text + Parameters[i].ToString() + ",";
				}
			}
		}
		else
		{
			text = ((!(Parameters[0].ToString() == "Polynomial")) ? (Parameters[0].ToString() + ",") : (Parameters[1].ToString() + ","));
			text = text + Parameters[2].ToString() + ",";
			text = text + Parameters[3].ToString() + ",";
			text = text + Parameters[4].ToString() + ",";
		}
		string empty = string.Empty;
		switch (formulasType)
		{
		case ChartHelper.FormulasType.BollingerBands:
		case ChartHelper.FormulasType.Envelopes:
			empty = series.Name + ":Y," + series.Name + ":Y2";
			break;
		case ChartHelper.FormulasType.Forecasting:
			empty = series.Name + ":Y," + series.Name + ":Y2," + series.Name + ":Y3";
			break;
		default:
			empty = series.Name;
			break;
		}
		renderChart.DataManipulator.IsStartFromFirst = isStartFromFirst;
		renderChart.DataManipulator.FinancialFormula((FinancialFormula)Enum.Parse(typeof(FinancialFormula), FormulaType), text.TrimEnd(','), SeriesName, empty);
	}

	private void RenderStatisticalFormulaSeries(System.Web.UI.DataVisualization.Charting.Chart renderChart)
	{
		Series series = CreateFormulaSeries(renderChart, SeriesChartType.Line, sendToBack: false);
		double num = 0.0;
		if (FormulaType == "Mean")
		{
			num = renderChart.DataManipulator.Statistics.Mean(SeriesName);
		}
		else if (FormulaType == "Median")
		{
			num = renderChart.DataManipulator.Statistics.Median(SeriesName);
		}
		foreach (DataPoint point in renderChart.Series[SeriesName].Points)
		{
			DataPoint dataPoint = point.Clone();
			if (dataPoint.YValues.Length > 0)
			{
				dataPoint.Label = string.Empty;
				dataPoint.YValues[0] = num;
				series.Points.Add(dataPoint);
			}
		}
	}

	private void RenderErrorBarFormulaSeries(System.Web.UI.DataVisualization.Charting.Chart renderChart)
	{
		Series series = CreateFormulaSeries(renderChart, SeriesChartType.ErrorBar, sendToBack: false);
		series["ErrorBarSeries"] = SeriesName;
		series["ErrorBarStyle"] = Parameters[0].ToString();
		series["ErrorBarType"] = Parameters[1].ToString() + "(" + Parameters[2].ToString() + ")";
	}

	private void RenderBoxPlotFormulaSeries(System.Web.UI.DataVisualization.Charting.Chart renderChart)
	{
		Series series = CreateFormulaSeries(renderChart, SeriesChartType.BoxPlot, sendToBack: false);
		series["BoxPlotSeries"] = SeriesName;
		series["BoxPlotWhiskerPercentile"] = Parameters[0].ToString();
		series["BoxPlotPercentile"] = Parameters[1].ToString();
		series["BoxPlotShowAverage"] = Parameters[2].ToString();
		series["BoxPlotShowMedian"] = Parameters[3].ToString();
		series["BoxPlotShowUnusualValues"] = Parameters[4].ToString();
	}

	private SeriesChartType GetFinancialFormulasSeriesType()
	{
		SeriesChartType seriesChartType = SeriesChartType.Line;
		switch ((ChartHelper.FormulasType)Enum.Parse(typeof(ChartHelper.FormulasType), FormulaType))
		{
		case ChartHelper.FormulasType.BollingerBands:
		case ChartHelper.FormulasType.DetrendedPriceOscillator:
		case ChartHelper.FormulasType.Envelopes:
		case ChartHelper.FormulasType.MACD:
			seriesChartType = SeriesChartType.Range;
			break;
		case ChartHelper.FormulasType.ExponentialMovingAverage:
		case ChartHelper.FormulasType.Performance:
		case ChartHelper.FormulasType.RateOfChange:
		case ChartHelper.FormulasType.RelativeStrengthIndex:
		case ChartHelper.FormulasType.MovingAverage:
		case ChartHelper.FormulasType.StandardDeviation:
		case ChartHelper.FormulasType.TriangularMovingAverage:
		case ChartHelper.FormulasType.TRIX:
		case ChartHelper.FormulasType.WeightedMovingAverage:
			seriesChartType = SeriesChartType.Line;
			break;
		case ChartHelper.FormulasType.Forecasting:
			seriesChartType = (((bool)Parameters[3] || (bool)Parameters[4]) ? SeriesChartType.Range : SeriesChartType.Line);
			break;
		}
		if (SeriesType == SeriesChartType.Spline || SeriesType == SeriesChartType.SplineArea || SeriesType == SeriesChartType.SplineRange)
		{
			switch (seriesChartType)
			{
			case SeriesChartType.Line:
				seriesChartType = SeriesChartType.Spline;
				break;
			case SeriesChartType.Range:
				seriesChartType = SeriesChartType.SplineRange;
				break;
			}
		}
		return seriesChartType;
	}

	private Series CreateFormulaSeries(System.Web.UI.DataVisualization.Charting.Chart renderChart, SeriesChartType formulaSeriesType, bool sendToBack)
	{
		int num = 1;
		string empty = string.Empty;
		do
		{
			empty = "Formula " + num.ToString(CultureInfo.InvariantCulture) + " for " + SeriesName;
			num = checked(num + 1);
		}
		while (renderChart.Series.IndexOf(empty) != -1);
		Series series = new Series(empty);
		series.ChartType = formulaSeriesType;
		series.IsVisibleInLegend = ShowLegend && renderChart.Legends.Count > 0 && renderChart.Legends[0].Enabled;
		series.LegendText = LegendText.ToString(CultureInfo.InvariantCulture).Replace("_x003B_", ";").Replace("_x003D_", "=");
		string chartArea = renderChart.Series[SeriesName].ChartArea;
		if (NewChartArea || IsNewAreaRequired(renderChart.Series[SeriesName].ChartType))
		{
			ChartArea chartArea2 = renderChart.ChartAreas[chartArea];
			if (chartArea2 != null)
			{
				ChartArea chartArea3 = CreateNewArea(renderChart, chartArea2);
				chartArea3.AlignWithChartArea = chartArea2.Name;
				chartArea3.AlignmentStyle = AreaAlignmentStyles.All;
				CopyAxisRootProperties(chartArea2.AxisX, chartArea3.AxisX);
				CopyAxisRootProperties(chartArea2.AxisY, chartArea3.AxisY);
				series.ChartArea = chartArea3.Name;
			}
		}
		else
		{
			series.ChartArea = chartArea;
		}
		if (sendToBack)
		{
			renderChart.Series.Insert(0, series);
			if (renderChart.Legends.Count > 0)
			{
				renderChart.Legends[0].LegendItemOrder = LegendItemOrder.ReversedSeriesOrder;
			}
		}
		else
		{
			renderChart.Series.Add(series);
		}
		return series;
	}

	private static bool IsNewAreaRequired(SeriesChartType seriesType)
	{
		if (seriesType == SeriesChartType.Bar || seriesType == SeriesChartType.StackedBar || seriesType == SeriesChartType.StackedArea || seriesType == SeriesChartType.StackedArea100 || seriesType == SeriesChartType.StackedColumn || seriesType == SeriesChartType.Bubble || seriesType == SeriesChartType.Pie || seriesType == SeriesChartType.Doughnut || seriesType == SeriesChartType.Funnel || seriesType == SeriesChartType.Pyramid || seriesType == SeriesChartType.Polar || seriesType == SeriesChartType.Radar || seriesType == SeriesChartType.RangeBar)
		{
			return true;
		}
		return false;
	}

	private static ChartArea CreateNewArea(System.Web.UI.DataVisualization.Charting.Chart renderChart, ChartArea prevChartArea)
	{
		int num = 0;
		string text = "";
		bool flag = false;
		checked
		{
			do
			{
				num++;
				text = "Chart Area " + num.ToString(CultureInfo.InvariantCulture);
				flag = false;
				foreach (ChartArea chartArea2 in renderChart.ChartAreas)
				{
					if (chartArea2.Name == text)
					{
						flag = true;
						break;
					}
				}
			}
			while (flag);
			ChartArea chartArea = renderChart.ChartAreas.Add(text);
			if (prevChartArea != null)
			{
				chartArea.BackColor = prevChartArea.BackColor;
				chartArea.BackSecondaryColor = prevChartArea.BackSecondaryColor;
				chartArea.BackGradientStyle = prevChartArea.BackGradientStyle;
				chartArea.BackHatchStyle = prevChartArea.BackHatchStyle;
				chartArea.BorderColor = prevChartArea.BorderColor;
				chartArea.BorderDashStyle = prevChartArea.BorderDashStyle;
				chartArea.BorderWidth = prevChartArea.BorderWidth;
				chartArea.ShadowColor = prevChartArea.ShadowColor;
				chartArea.ShadowOffset = prevChartArea.ShadowOffset;
				chartArea.Area3DStyle.IsClustered = prevChartArea.Area3DStyle.IsClustered;
				chartArea.Area3DStyle.Enable3D = prevChartArea.Area3DStyle.Enable3D;
				chartArea.Area3DStyle.LightStyle = prevChartArea.Area3DStyle.LightStyle;
				chartArea.Area3DStyle.Perspective = prevChartArea.Area3DStyle.Perspective;
				chartArea.Area3DStyle.PointDepth = prevChartArea.Area3DStyle.PointDepth;
				chartArea.Area3DStyle.PointGapDepth = prevChartArea.Area3DStyle.PointGapDepth;
				chartArea.Area3DStyle.IsRightAngleAxes = prevChartArea.Area3DStyle.IsRightAngleAxes;
				chartArea.Area3DStyle.WallWidth = prevChartArea.Area3DStyle.WallWidth;
				chartArea.Area3DStyle.Inclination = prevChartArea.Area3DStyle.Inclination;
				chartArea.Area3DStyle.Rotation = prevChartArea.Area3DStyle.Rotation;
				for (int i = 0; i < prevChartArea.Axes.Length; i++)
				{
					Axis axis = prevChartArea.Axes[i];
					Axis axis2 = chartArea.Axes[i];
					axis2.MajorGrid.LineColor = axis.MajorGrid.LineColor;
					axis2.MinorGrid.LineColor = axis.MinorGrid.LineColor;
					axis2.MajorTickMark.LineColor = axis.MajorTickMark.LineColor;
					axis2.MinorTickMark.LineColor = axis.MinorTickMark.LineColor;
					axis2.MajorGrid.LineDashStyle = axis.MajorGrid.LineDashStyle;
					axis2.MinorGrid.LineDashStyle = axis.MinorGrid.LineDashStyle;
					axis2.MajorTickMark.LineDashStyle = axis.MajorTickMark.LineDashStyle;
					axis2.MinorTickMark.LineDashStyle = axis.MinorTickMark.LineDashStyle;
					axis2.MajorGrid.LineWidth = axis.MajorGrid.LineWidth;
					axis2.MinorGrid.LineWidth = axis.MinorGrid.LineWidth;
					axis2.MajorTickMark.LineWidth = axis.MajorTickMark.LineWidth;
					axis2.MinorTickMark.LineWidth = axis.MinorTickMark.LineWidth;
					axis2.MajorGrid.Enabled = axis.MajorGrid.Enabled;
					axis2.MinorGrid.Enabled = axis.MinorGrid.Enabled;
					axis2.MajorTickMark.Enabled = axis.MajorTickMark.Enabled;
					axis2.MinorTickMark.Enabled = axis.MinorTickMark.Enabled;
					axis2.IsStartedFromZero = axis.IsStartedFromZero;
					axis2.IsMarginVisible = axis.IsMarginVisible;
					axis2.Enabled = axis.Enabled;
				}
			}
			return chartArea;
		}
	}

	private static void CopyAxisRootProperties(Axis source, Axis target)
	{
		target.LabelStyle.Font = source.LabelStyle.Font;
		target.LabelStyle.Angle = source.LabelStyle.Angle;
		target.LabelStyle.ForeColor = source.LabelStyle.ForeColor;
		target.LabelStyle.Format = source.LabelStyle.Format;
		target.LabelStyle.Interval = source.LabelStyle.Interval;
		target.LabelStyle.IntervalOffset = source.LabelStyle.IntervalOffset;
		target.LabelStyle.IntervalOffsetType = source.LabelStyle.IntervalOffsetType;
		target.LabelStyle.IntervalType = source.LabelStyle.IntervalType;
		target.LabelStyle.IsStaggered = source.LabelStyle.IsStaggered;
		target.LabelStyle.IsEndLabelVisible = source.LabelStyle.IsEndLabelVisible;
		target.LabelStyle.TruncatedLabels = source.LabelStyle.TruncatedLabels;
		if (source.MajorGrid.Enabled)
		{
			target.MajorGrid.Interval = source.MajorGrid.Interval;
			target.MajorGrid.IntervalOffset = source.MajorGrid.IntervalOffset;
			target.MajorGrid.IntervalOffsetType = source.MajorGrid.IntervalOffsetType;
			target.MajorGrid.IntervalType = source.MajorGrid.IntervalType;
		}
		else
		{
			target.MajorGrid.Enabled = source.MajorGrid.Enabled;
		}
		if (source.MinorGrid.Enabled)
		{
			target.MinorGrid.Interval = source.MinorGrid.Interval;
			target.MinorGrid.IntervalOffset = source.MinorGrid.IntervalOffset;
			target.MinorGrid.IntervalOffsetType = source.MinorGrid.IntervalOffsetType;
			target.MinorGrid.IntervalType = source.MinorGrid.IntervalType;
		}
		else
		{
			target.MinorGrid.Enabled = source.MinorGrid.Enabled;
		}
		if (source.MajorTickMark.Enabled)
		{
			target.MajorTickMark.Interval = source.MajorTickMark.Interval;
			target.MajorTickMark.IntervalOffset = source.MajorTickMark.IntervalOffset;
			target.MajorTickMark.IntervalOffsetType = source.MajorTickMark.IntervalOffsetType;
			target.MajorTickMark.IntervalType = source.MajorTickMark.IntervalType;
			target.MajorTickMark.Size = source.MajorTickMark.Size;
			target.MajorTickMark.TickMarkStyle = source.MajorTickMark.TickMarkStyle;
		}
		else
		{
			target.MajorTickMark.Enabled = source.MajorTickMark.Enabled;
		}
		if (source.MinorTickMark.Enabled)
		{
			target.MinorTickMark.Interval = source.MinorTickMark.Interval;
			target.MinorTickMark.IntervalOffset = source.MinorTickMark.IntervalOffset;
			target.MinorTickMark.IntervalOffsetType = source.MinorTickMark.IntervalOffsetType;
			target.MinorTickMark.IntervalType = source.MinorTickMark.IntervalType;
			target.MinorTickMark.Size = source.MinorTickMark.Size;
			target.MinorTickMark.TickMarkStyle = source.MinorTickMark.TickMarkStyle;
		}
		else
		{
			target.MinorTickMark.Enabled = source.MinorTickMark.Enabled;
		}
		target.ArrowStyle = source.ArrowStyle;
		target.Crossing = source.Crossing;
		target.IsInterlaced = source.IsInterlaced;
		target.InterlacedColor = source.InterlacedColor;
		target.Interval = source.Interval;
		target.IntervalAutoMode = source.IntervalAutoMode;
		target.IntervalOffset = source.IntervalOffset;
		target.IntervalOffsetType = source.IntervalOffsetType;
		target.IntervalType = source.IntervalType;
		target.LabelAutoFitMaxFontSize = source.LabelAutoFitMaxFontSize;
		target.LabelAutoFitMinFontSize = source.LabelAutoFitMinFontSize;
		target.LabelAutoFitStyle = source.LabelAutoFitStyle;
		target.IsLabelAutoFit = source.IsLabelAutoFit;
		target.LineColor = source.LineColor;
		target.LineDashStyle = source.LineDashStyle;
		target.LineWidth = source.LineWidth;
		target.LogarithmBase = source.LogarithmBase;
		target.IsLogarithmic = source.IsLogarithmic;
		target.IsMarksNextToAxis = source.IsMarksNextToAxis;
		target.IsReversed = source.IsReversed;
		target.ScaleBreakStyle = source.ScaleBreakStyle;
	}
}
