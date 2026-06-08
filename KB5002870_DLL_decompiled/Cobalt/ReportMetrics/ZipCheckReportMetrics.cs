namespace Cobalt.ReportMetrics;

public class ZipCheckReportMetrics : Metrics
{
	public override string DisplayName => "ZipCheckReportMetrics";

	public ZipCheckReportMetrics CloneMetrics()
	{
		ZipCheckReportMetrics zipCheckReportMetrics = new ZipCheckReportMetrics();
		zipCheckReportMetrics.AddFrom(this, copyNonNumericProperties: true);
		return zipCheckReportMetrics;
	}

	public override object Clone()
	{
		return CloneMetrics();
	}

	public void AddFrom(ZipCheckReportMetrics source, bool copyNonNumericProperties = false)
	{
	}

	public void Subtract(ZipCheckReportMetrics source)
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
