namespace Cobalt.ReportMetrics;

public class CellGraphReportMetrics : Metrics
{
	public override string DisplayName => "CellGraphReportMetrics";

	public CellGraphReportMetrics CloneMetrics()
	{
		CellGraphReportMetrics cellGraphReportMetrics = new CellGraphReportMetrics();
		cellGraphReportMetrics.AddFrom(this, copyNonNumericProperties: true);
		return cellGraphReportMetrics;
	}

	public override object Clone()
	{
		return CloneMetrics();
	}

	public void AddFrom(CellGraphReportMetrics source, bool copyNonNumericProperties = false)
	{
	}

	public void Subtract(CellGraphReportMetrics source)
	{
	}

	public override object ToDiagnosticDump()
	{
		DiagnosticDumpTable diagnosticDumpTable = new DiagnosticDumpTable("Metric", "Value");
		AddToDiagnosticTable(diagnosticDumpTable);
		return diagnosticDumpTable;
	}

	protected void AddToDiagnosticTable(DiagnosticDumpTable table)
	{
	}
}
