namespace Cobalt.AllMetrics;

public class StreamFdaShreddingMetrics : Metrics
{
	public ulong PreviousFileSize { get; set; }

	public ulong NewFileSize { get; set; }

	public ulong ExistingDataMaintained { get; set; }

	public ulong NewDataCopied { get; set; }

	public int ExistingSubgraphsMaintained { get; set; }

	public int NewNodesAdded { get; set; }

	public int FirstLevelUnitsOfChange { get; set; }

	public int TotalUnitsOfChangeCount { get; set; }

	public override string DisplayName => "StreamFdaShreddingMetrics";

	public StreamFdaShreddingMetrics CloneMetrics()
	{
		StreamFdaShreddingMetrics streamFdaShreddingMetrics = new StreamFdaShreddingMetrics();
		streamFdaShreddingMetrics.AddFrom(this, copyNonNumericProperties: true);
		return streamFdaShreddingMetrics;
	}

	public override object Clone()
	{
		return CloneMetrics();
	}

	public void AddFrom(StreamFdaShreddingMetrics source, bool copyNonNumericProperties = false)
	{
		checked
		{
			if (source != null)
			{
				PreviousFileSize += source.PreviousFileSize;
				NewFileSize += source.NewFileSize;
				ExistingDataMaintained += source.ExistingDataMaintained;
				NewDataCopied += source.NewDataCopied;
				ExistingSubgraphsMaintained += source.ExistingSubgraphsMaintained;
				NewNodesAdded += source.NewNodesAdded;
				FirstLevelUnitsOfChange += source.FirstLevelUnitsOfChange;
				TotalUnitsOfChangeCount += source.TotalUnitsOfChangeCount;
			}
		}
	}

	public void Subtract(StreamFdaShreddingMetrics source)
	{
		checked
		{
			if (source != null)
			{
				PreviousFileSize -= source.PreviousFileSize;
				NewFileSize -= source.NewFileSize;
				ExistingDataMaintained -= source.ExistingDataMaintained;
				NewDataCopied -= source.NewDataCopied;
				ExistingSubgraphsMaintained -= source.ExistingSubgraphsMaintained;
				NewNodesAdded -= source.NewNodesAdded;
				FirstLevelUnitsOfChange -= source.FirstLevelUnitsOfChange;
				TotalUnitsOfChangeCount -= source.TotalUnitsOfChangeCount;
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
		table.AddRow("PreviousFileSize", PreviousFileSize);
		table.AddRow("NewFileSize", NewFileSize);
		table.AddRow("ExistingDataMaintained", ExistingDataMaintained);
		table.AddRow("NewDataCopied", NewDataCopied);
		table.AddRow("ExistingSubgraphsMaintained", ExistingSubgraphsMaintained);
		table.AddRow("NewNodesAdded", NewNodesAdded);
		table.AddRow("FirstLevelUnitsOfChange", FirstLevelUnitsOfChange);
		table.AddRow("TotalUnitsOfChangeCount", TotalUnitsOfChangeCount);
	}
}
