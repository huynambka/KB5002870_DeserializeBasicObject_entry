using System;
using System.Globalization;
using System.Xml.Linq;

namespace Microsoft.Office.Project.PWA.CommonControls;

internal class StrategicBusinessAlignmentChartBuilder : PortfolioChartBuilderBase
{
	public Guid SolutionUid { get; private set; }

	protected StrategicBusinessAlignmentChartBuilder()
	{
	}

	internal static PortfolioChartBuilderBase CreateChartBuilder(XElement elem)
	{
		if (elem == null)
		{
			throw new ArgumentNullException("elem", "XElement cannot be null");
		}
		XElement xElement = elem.Element(PortfolioChartBuilderFactory.xnSolutionUid);
		if (xElement == null)
		{
			throw new ArgumentException(string.Format(CultureInfo.InvariantCulture, "Element {0} is not present in the xml node", new object[1] { PortfolioChartBuilderFactory.xnSolutionUid.LocalName }));
		}
		XElement xElement2 = elem.Element(PortfolioChartBuilderFactory.xnWidth);
		if (xElement2 == null)
		{
			throw new ArgumentException(string.Format(CultureInfo.InvariantCulture, "Element {0} is not present in the xml node", new object[1] { PortfolioChartBuilderFactory.xnWidth.LocalName }));
		}
		XElement xElement3 = elem.Element(PortfolioChartBuilderFactory.xnHeight);
		if (xElement3 == null)
		{
			throw new ArgumentException(string.Format(CultureInfo.InvariantCulture, "Element {0} is not present in the xml node", new object[1] { PortfolioChartBuilderFactory.xnHeight.LocalName }));
		}
		return GetInstance(new Guid(xElement.Value), Convert.ToInt32(xElement2.Value, CultureInfo.InvariantCulture), Convert.ToInt32(xElement3.Value, CultureInfo.InvariantCulture));
	}

	internal static StrategicBusinessAlignmentChartBuilder GetInstance(Guid solutionUid, int width, int heigth)
	{
		StrategicBusinessAlignmentChartBuilder strategicBusinessAlignmentChartBuilder = new StrategicBusinessAlignmentChartBuilder();
		strategicBusinessAlignmentChartBuilder.SolutionUid = solutionUid;
		strategicBusinessAlignmentChartBuilder.Width = width;
		strategicBusinessAlignmentChartBuilder.Height = heigth;
		return strategicBusinessAlignmentChartBuilder;
	}

	internal override string SerializeToJson()
	{
		StrategicBusinessAlignmentChart strategicBusinessAlignmentChart = new StrategicBusinessAlignmentChart(SolutionUid);
		return strategicBusinessAlignmentChart.RenderForJson(base.Width, base.Height, "Strategic Alignment");
	}
}
