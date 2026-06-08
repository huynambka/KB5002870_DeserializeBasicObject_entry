namespace Cobalt.ReportMetrics;

public class GenericFdaReportMetrics : Metrics
{
	public double Entropy { get; set; }

	public ulong Length { get; set; }

	public override string DisplayName => "GenericFdaReportMetrics";

	public GenericFdaReportMetrics CloneMetrics()
	{
		GenericFdaReportMetrics genericFdaReportMetrics = new GenericFdaReportMetrics();
		genericFdaReportMetrics.AddFrom(this, copyNonNumericProperties: true);
		return genericFdaReportMetrics;
	}

	public override object Clone()
	{
		return CloneMetrics();
	}

	public void AddFrom(GenericFdaReportMetrics source, bool copyNonNumericProperties = false)
	{
		checked
		{
			if (source != null)
			{
				Entropy += source.Entropy;
				Length += source.Length;
			}
		}
	}

	public void Subtract(GenericFdaReportMetrics source)
	{
		checked
		{
			if (source != null)
			{
				Entropy -= source.Entropy;
				Length -= source.Length;
			}
		}
	}

	public override object ToDiagnosticDump()
	{
		DiagnosticDumpTable diagnosticDumpTable = new DiagnosticDumpTable("Metric", "Value");
		AddToDiagnosticTable(diagnosticDumpTable);
		return diagnosticDumpTable;
	}

	protected void AddToDiagnosticTable(DiagnosticDumpTable table)
	{
		table.AddRow("Entropy", Entropy);
		table.AddRow("Length", Length);
	}
}
