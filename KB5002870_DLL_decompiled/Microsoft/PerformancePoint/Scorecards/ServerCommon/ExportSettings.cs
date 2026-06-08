namespace Microsoft.PerformancePoint.Scorecards.ServerCommon;

[Record]
public sealed class ExportSettings
{
	[PreserveCase]
	public string WebPartTitle;

	[PreserveCase]
	public string PageTitle;

	[PreserveCase]
	public ExportFormat ExportFormat;

	[PreserveCase]
	public string DashboardLink;

	[PreserveCase]
	public string ViewWidth;

	[PreserveCase]
	public string ViewHeight;
}
