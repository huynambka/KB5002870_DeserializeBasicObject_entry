using System;
using System.ComponentModel;
using System.Drawing;
using System.Globalization;
using System.Reflection;
using System.Web.UI.DataVisualization.Charting;

namespace Microsoft.Office.Server.Internal.Charting.Utilities;

internal static class ObjectConverter
{
	public static object Convert(PropertyInfo propertyInfo, string propertyValue)
	{
		object result = null;
		switch (propertyInfo.PropertyType.ToString())
		{
		case "System.Web.UI.DataVisualization.Charting.AxisType":
			result = ((!string.IsNullOrEmpty(propertyValue)) ? ((object)(AxisType)Enum.Parse(typeof(AxisType), propertyValue, ignoreCase: true)) : null);
			break;
		case "System.Web.UI.DataVisualization.Charting.ChartColorPalette":
			result = ((!string.IsNullOrEmpty(propertyValue)) ? ((object)(ChartColorPalette)Enum.Parse(typeof(ChartColorPalette), propertyValue, ignoreCase: true)) : null);
			break;
		case "System.Web.UI.DataVisualization.Charting.ChartDashStyle":
			result = ((!string.IsNullOrEmpty(propertyValue)) ? ((object)(ChartDashStyle)Enum.Parse(typeof(ChartDashStyle), propertyValue, ignoreCase: true)) : null);
			break;
		case "System.Web.UI.DataVisualization.Charting.ChartHatchStyle":
			result = ((!string.IsNullOrEmpty(propertyValue)) ? ((object)(ChartHatchStyle)Enum.Parse(typeof(ChartHatchStyle), propertyValue, ignoreCase: true)) : null);
			break;
		case "System.Web.UI.DataVisualization.Charting.ChartImageAlign":
			result = ((!string.IsNullOrEmpty(propertyValue)) ? ((object)(ChartImageAlignmentStyle)Enum.Parse(typeof(ChartImageAlignmentStyle), propertyValue, ignoreCase: true)) : null);
			break;
		case "System.Web.UI.DataVisualization.Charting.ChartImageWrapMode":
			result = ((!string.IsNullOrEmpty(propertyValue)) ? ((object)(ChartImageWrapMode)Enum.Parse(typeof(ChartImageWrapMode), propertyValue, ignoreCase: true)) : null);
			break;
		case "System.Web.UI.DataVisualization.Charting.ChartValueType":
			result = ((!string.IsNullOrEmpty(propertyValue)) ? ((object)(ChartValueType)Enum.Parse(typeof(ChartValueType), propertyValue, ignoreCase: true)) : null);
			break;
		case "System.Web.UI.DataVisualization.Charting.GradientStyle":
			result = ((!string.IsNullOrEmpty(propertyValue)) ? ((object)(GradientStyle)Enum.Parse(typeof(GradientStyle), propertyValue, ignoreCase: true)) : null);
			break;
		case "System.Web.UI.DataVisualization.Charting.MarkerStyle":
			result = ((!string.IsNullOrEmpty(propertyValue)) ? ((object)(MarkerStyle)Enum.Parse(typeof(MarkerStyle), propertyValue, ignoreCase: true)) : null);
			break;
		case "System.Web.UI.DataVisualization.Charting.SeriesChartType":
			result = ((!string.IsNullOrEmpty(propertyValue)) ? ((object)(SeriesChartType)Enum.Parse(typeof(SeriesChartType), propertyValue, ignoreCase: true)) : null);
			break;
		case "System.Web.UI.DataVisualization.Charting.TickMarkStyle":
			result = ((!string.IsNullOrEmpty(propertyValue)) ? ((object)(TickMarkStyle)Enum.Parse(typeof(TickMarkStyle), propertyValue, ignoreCase: true)) : null);
			break;
		case "System.Web.UI.DataVisualization.Charting.BorderSkinStyle":
			result = ((!string.IsNullOrEmpty(propertyValue)) ? ((object)(BorderSkinStyle)Enum.Parse(typeof(BorderSkinStyle), propertyValue, ignoreCase: true)) : null);
			break;
		case "System.Web.UI.DataVisualization.Charting.TextStyle":
			result = ((!string.IsNullOrEmpty(propertyValue)) ? ((object)(TextStyle)Enum.Parse(typeof(TextStyle), propertyValue, ignoreCase: true)) : null);
			break;
		case "System.Web.UI.DataVisualization.Charting.Docking":
			result = ((!string.IsNullOrEmpty(propertyValue)) ? ((object)(Docking)Enum.Parse(typeof(Docking), propertyValue, ignoreCase: true)) : null);
			break;
		case "System.Web.UI.DataVisualization.Charting.LegendTableStyle":
			result = ((!string.IsNullOrEmpty(propertyValue)) ? ((object)(LegendTableStyle)Enum.Parse(typeof(LegendTableStyle), propertyValue, ignoreCase: true)) : null);
			break;
		case "System.Web.UI.DataVisualization.Charting.LegendStyle":
			result = ((!string.IsNullOrEmpty(propertyValue)) ? ((object)(LegendStyle)Enum.Parse(typeof(LegendStyle), propertyValue, ignoreCase: true)) : null);
			break;
		case "System.Web.UI.DataVisualization.Charting.LabelOutsidePlotAreaStyle":
			result = ((!string.IsNullOrEmpty(propertyValue)) ? ((object)(LabelOutsidePlotAreaStyle)Enum.Parse(typeof(LabelOutsidePlotAreaStyle), propertyValue, ignoreCase: true)) : null);
			break;
		case "System.Web.UI.DataVisualization.Charting.LabelCalloutStyle":
			result = ((!string.IsNullOrEmpty(propertyValue)) ? ((object)(LabelCalloutStyle)Enum.Parse(typeof(LabelCalloutStyle), propertyValue, ignoreCase: true)) : null);
			break;
		case "System.Web.UI.DataVisualization.Charting.LabelAlignmentStyles":
			result = ((!string.IsNullOrEmpty(propertyValue)) ? ((object)(LabelAlignmentStyles)Enum.Parse(typeof(LabelAlignmentStyles), propertyValue, ignoreCase: true)) : null);
			break;
		case "System.Web.UI.DataVisualization.Charting.LineAnchorCap":
			result = ((!string.IsNullOrEmpty(propertyValue)) ? ((object)(LineAnchorCapStyle)Enum.Parse(typeof(LineAnchorCapStyle), propertyValue, ignoreCase: true)) : null);
			break;
		case "System.Drawing.StringAlignment":
			result = ((!string.IsNullOrEmpty(propertyValue)) ? ((object)(StringAlignment)Enum.Parse(typeof(StringAlignment), propertyValue, ignoreCase: true)) : null);
			break;
		case "System.Boolean":
			try
			{
				result = bool.Parse(propertyValue);
			}
			catch
			{
				result = false;
			}
			break;
		case "System.Double":
		{
			DateTime result3;
			if (double.TryParse(propertyValue, out var result2))
			{
				result = result2;
			}
			else if (DateTime.TryParse(propertyValue, out result3))
			{
				result = result3.ToOADate();
			}
			break;
		}
		case "System.Drawing.Color":
			try
			{
				ColorConverter colorConverter = new ColorConverter();
				result = ((string.Compare(propertyValue, "Empty", StringComparison.OrdinalIgnoreCase) != 0) ? ((object)(Color)colorConverter.ConvertFromString(null, CultureInfo.InvariantCulture, propertyValue)) : ((object)Color.Empty));
			}
			catch
			{
				result = Color.Empty;
			}
			break;
		case "System.Drawing.Font":
			try
			{
				TypeConverter converter = TypeDescriptor.GetConverter(typeof(Font));
				result = (Font)converter.ConvertFromString(null, CultureInfo.InvariantCulture, propertyValue);
			}
			catch
			{
				result = new Font("Microsoft Sans Serif", 8f);
			}
			break;
		case "System.Int32":
			try
			{
				result = int.Parse(propertyValue, CultureInfo.InvariantCulture);
			}
			catch
			{
				result = null;
			}
			break;
		case "System.String":
			result = propertyValue;
			break;
		}
		return result;
	}
}
