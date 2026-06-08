namespace Cobalt.ReportMetrics;

public class DataElementGraphReportMetrics : Metrics
{
	public override string DisplayName => "DataElementGraphReportMetrics";

	public DataElementGraphReportMetrics CloneMetrics()
	{
		DataElementGraphReportMetrics dataElementGraphReportMetrics = new DataElementGraphReportMetrics();
		dataElementGraphReportMetrics.AddFrom(this, copyNonNumericProperties: true);
		return dataElementGraphReportMetrics;
	}

	public override object Clone()
	{
		return CloneMetrics();
	}

	public void AddFrom(DataElementGraphReportMetrics source, bool copyNonNumericProperties = false)
	{
	}

	public void Subtract(DataElementGraphReportMetrics source)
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
