namespace Microsoft.Office.Project.PWA.CommonControls;

internal abstract class PortfolioChartBuilderBase
{
	public int Width { get; protected set; }

	public int Height { get; protected set; }

	internal abstract string SerializeToJson();
}
