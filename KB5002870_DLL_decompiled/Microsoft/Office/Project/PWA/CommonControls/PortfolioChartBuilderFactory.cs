using System;
using System.Globalization;
using System.Xml.Linq;

namespace Microsoft.Office.Project.PWA.CommonControls;

internal class PortfolioChartBuilderFactory
{
	internal static XName xnChartMode = "ChartMode";

	internal static XName xnAnalysisUid = "AnalysisUid";

	internal static XName xnSolutionUid = "SolutionUid";

	internal static XName xnTempSolutionUid = "TempSolutionUid";

	internal static XName xnWidth = "Width";

	internal static XName xnHeight = "Height";

	internal static XName xnChartType = "ChartType";

	internal static string efficientFrontierChart = "EfficientFrontier";

	internal static string chartModeOptimizer = "Optimizer";

	internal static string chartModePlanner = "Planner";

	internal static string strategicAlignmentChart = "StrategicAlignment";

	internal static string bubbleChart = "BubbleChart";

	internal static PortfolioChartBuilderBase CreateChartBuilder(XElement elem)
	{
		if (elem == null)
		{
			throw new ArgumentNullException("elem", "Xml element cannot be null");
		}
		XElement xElement = elem.Element(xnChartType);
		if (xElement == null)
		{
			throw new ArgumentException(string.Format(CultureInfo.InvariantCulture, "Element {0} is not present in the xml node", new object[1] { xnChartType.LocalName }));
		}
		if (string.Compare(xElement.Value, efficientFrontierChart, StringComparison.Ordinal) == 0)
		{
			return EfficientFrontierChartBuilder.CreateChartBuilder(elem);
		}
		if (string.Compare(xElement.Value, strategicAlignmentChart, StringComparison.Ordinal) == 0)
		{
			return StrategicBusinessAlignmentChartBuilder.CreateChartBuilder(elem);
		}
		if (string.Compare(xElement.Value, bubbleChart, StringComparison.Ordinal) == 0)
		{
			return BubbleChartBuilder.CreateChartBuilder(elem);
		}
		throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, "Invalid chart type {0} ", new object[1] { xElement.Value }));
	}
}
