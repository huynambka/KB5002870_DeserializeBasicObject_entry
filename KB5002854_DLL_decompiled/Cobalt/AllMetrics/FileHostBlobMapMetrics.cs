namespace Cobalt.AllMetrics;

public class FileHostBlobMapMetrics : Metrics
{
	public ulong QueryCount { get; set; }

	public uint VisitedEntryCount { get; set; }

	public uint TotalEntryCount { get; set; }

	public override string DisplayName => "FileHostBlobMapMetrics";

	public FileHostBlobMapMetrics CloneMetrics()
	{
		FileHostBlobMapMetrics fileHostBlobMapMetrics = new FileHostBlobMapMetrics();
		fileHostBlobMapMetrics.AddFrom(this, copyNonNumericProperties: true);
		return fileHostBlobMapMetrics;
	}

	public override object Clone()
	{
		return CloneMetrics();
	}

	public void AddFrom(FileHostBlobMapMetrics source, bool copyNonNumericProperties = false)
	{
		checked
		{
			if (source != null)
			{
				QueryCount += source.QueryCount;
				VisitedEntryCount += source.VisitedEntryCount;
				TotalEntryCount += source.TotalEntryCount;
			}
		}
	}

	public void Subtract(FileHostBlobMapMetrics source)
	{
		checked
		{
			if (source != null)
			{
				QueryCount -= source.QueryCount;
				VisitedEntryCount -= source.VisitedEntryCount;
				TotalEntryCount -= source.TotalEntryCount;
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
		table.AddRow("QueryCount", QueryCount);
		table.AddRow("VisitedEntryCount", VisitedEntryCount);
		table.AddRow("TotalEntryCount", TotalEntryCount);
	}
}
