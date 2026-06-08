namespace Cobalt;

public class BPlusTreeMetrics : Metrics
{
	public override string DisplayName => "BPlusTreeMetrics";

	public override FormattedString DiagnosticDumpName => "BPlusTreeMetrics";

	public ulong CountOfNodeLoads { get; set; }

	public ulong NodesSearched { get; set; }

	public void AddFrom(BPlusTreeMetrics source, bool copyNonNumericProperties = false)
	{
		checked
		{
			CountOfNodeLoads += source.CountOfNodeLoads;
			NodesSearched += source.NodesSearched;
		}
	}

	public void Subtract(BPlusTreeMetrics source, bool copyNonNumericProperties)
	{
		checked
		{
			CountOfNodeLoads -= source.CountOfNodeLoads;
			NodesSearched -= source.NodesSearched;
		}
	}

	public BPlusTreeMetrics CloneMetrics()
	{
		BPlusTreeMetrics bPlusTreeMetrics = new BPlusTreeMetrics();
		bPlusTreeMetrics.AddFrom(this, copyNonNumericProperties: true);
		return bPlusTreeMetrics;
	}

	public override object Clone()
	{
		return CloneMetrics();
	}

	protected virtual void OnAddToDiagnosticDump(DiagnosticDumpTable table)
	{
	}

	public override object ToDiagnosticDump()
	{
		DiagnosticDumpTable diagnosticDumpTable = new DiagnosticDumpTable();
		diagnosticDumpTable.AddRow("CountOfNodeLoads", CountOfNodeLoads);
		diagnosticDumpTable.AddRow("NodesSearched", NodesSearched);
		return diagnosticDumpTable;
	}
}
