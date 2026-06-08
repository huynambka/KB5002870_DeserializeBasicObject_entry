namespace Microsoft.PerformancePoint.Scorecards.ServerCommon.Export;

public interface IOfficeExportWebControl
{
	bool SupportsExportFormat(ExportFormat itemFormat);

	OfficeExportInfo ExportOfficeDocument(ExportSettings exportSettings);
}
