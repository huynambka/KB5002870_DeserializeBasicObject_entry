using System;
using System.Globalization;
using System.Xml.Linq;

namespace Microsoft.Office.Project.PWA.CommonControls;

internal class EfficientFrontierChartBuilder : PortfolioChartBuilderBase
{
	public Guid AnalysisUid { get; private set; }

	public Guid SolutionUid { get; private set; }

	public Guid TempSolutionUid { get; private set; }

	public EfficientFrontierChart.ChartMode ChartMode { get; private set; }

	protected EfficientFrontierChartBuilder()
	{
	}

	internal static PortfolioChartBuilderBase CreateChartBuilder(XElement elem)
	{
		if (elem == null)
		{
			throw new ArgumentNullException("elem", "XElement cannot be null");
		}
		XElement xElement = elem.Element(PortfolioChartBuilderFactory.xnChartMode);
		if (xElement == null)
		{
			throw new ArgumentException(string.Format(CultureInfo.InvariantCulture, "Element {0} is not present in the xml node", new object[1] { PortfolioChartBuilderFactory.xnChartMode.LocalName }));
		}
		EfficientFrontierChart.ChartMode mode;
		if (string.Compare(xElement.Value, PortfolioChartBuilderFactory.chartModeOptimizer, StringComparison.Ordinal) == 0)
		{
			mode = EfficientFrontierChart.ChartMode.Optimizer;
		}
		else
		{
			if (string.Compare(xElement.Value, PortfolioChartBuilderFactory.chartModePlanner, StringComparison.Ordinal) != 0)
			{
				throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, "Invalid chart mode {0} ", new object[1] { xElement.Value }));
			}
			mode = EfficientFrontierChart.ChartMode.Planner;
		}
		XElement xElement2 = elem.Element(PortfolioChartBuilderFactory.xnAnalysisUid);
		if (xElement2 == null)
		{
			throw new ArgumentException(string.Format(CultureInfo.InvariantCulture, "Element {0} is not present in the xml node", new object[1] { PortfolioChartBuilderFactory.xnAnalysisUid.LocalName }));
		}
		XElement xElement3 = elem.Element(PortfolioChartBuilderFactory.xnSolutionUid);
		if (xElement3 == null)
		{
			throw new ArgumentException(string.Format(CultureInfo.InvariantCulture, "Element {0} is not present in the xml node", new object[1] { PortfolioChartBuilderFactory.xnSolutionUid.LocalName }));
		}
		XElement xElement4 = elem.Element(PortfolioChartBuilderFactory.xnTempSolutionUid);
		if (xElement4 == null)
		{
			throw new ArgumentException(string.Format(CultureInfo.InvariantCulture, "Element {0} is not present in the xml node", new object[1] { PortfolioChartBuilderFactory.xnTempSolutionUid.LocalName }));
		}
		XElement xElement5 = elem.Element(PortfolioChartBuilderFactory.xnWidth);
		if (xElement5 == null)
		{
			throw new ArgumentException(string.Format(CultureInfo.InvariantCulture, "Element {0} is not present in the xml node", new object[1] { PortfolioChartBuilderFactory.xnWidth.LocalName }));
		}
		XElement xElement6 = elem.Element(PortfolioChartBuilderFactory.xnHeight);
		if (xElement6 == null)
		{
			throw new ArgumentException(string.Format(CultureInfo.InvariantCulture, "Element {0} is not present in the xml node", new object[1] { PortfolioChartBuilderFactory.xnHeight.LocalName }));
		}
		return GetInstance(new Guid(xElement2.Value), new Guid(xElement3.Value), new Guid(xElement4.Value), mode, Convert.ToInt32(xElement5.Value, CultureInfo.InvariantCulture), Convert.ToInt32(xElement6.Value, CultureInfo.InvariantCulture));
	}

	internal static EfficientFrontierChartBuilder GetInstance(Guid analysisUid, Guid solutionUid, Guid tempSolutionUid, EfficientFrontierChart.ChartMode mode, int width, int heigth)
	{
		EfficientFrontierChartBuilder efficientFrontierChartBuilder = new EfficientFrontierChartBuilder();
		efficientFrontierChartBuilder.AnalysisUid = analysisUid;
		efficientFrontierChartBuilder.SolutionUid = solutionUid;
		efficientFrontierChartBuilder.TempSolutionUid = tempSolutionUid;
		efficientFrontierChartBuilder.ChartMode = mode;
		efficientFrontierChartBuilder.Width = width;
		efficientFrontierChartBuilder.Height = heigth;
		return efficientFrontierChartBuilder;
	}

	internal override string SerializeToJson()
	{
		EfficientFrontierChart efficientFrontierChart = new EfficientFrontierChart(AnalysisUid, SolutionUid, TempSolutionUid, ChartMode);
		return efficientFrontierChart.RenderForJson(base.Width, base.Height, "Efficient Frontier");
	}
}
