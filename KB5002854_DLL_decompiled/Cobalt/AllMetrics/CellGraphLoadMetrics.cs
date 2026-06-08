namespace Cobalt.AllMetrics;

public class CellGraphLoadMetrics : Metrics
{
	public int ObjectNodesLoaded { get; set; }

	public override string DisplayName => "CellGraphLoadMetrics";

	public CellGraphLoadMetrics CloneMetrics()
	{
		CellGraphLoadMetrics cellGraphLoadMetrics = new CellGraphLoadMetrics();
		cellGraphLoadMetrics.AddFrom(this, copyNonNumericProperties: true);
		return cellGraphLoadMetrics;
	}

	public override object Clone()
	{
		return CloneMetrics();
	}

	public void AddFrom(CellGraphLoadMetrics source, bool copyNonNumericProperties = false)
	{
		checked
		{
			if (source != null)
			{
				ObjectNodesLoaded += source.ObjectNodesLoaded;
			}
		}
	}

	public void Subtract(CellGraphLoadMetrics source)
	{
		checked
		{
			if (source != null)
			{
				ObjectNodesLoaded -= source.ObjectNodesLoaded;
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
		table.AddRow("ObjectNodesLoaded", ObjectNodesLoaded);
	}
}
