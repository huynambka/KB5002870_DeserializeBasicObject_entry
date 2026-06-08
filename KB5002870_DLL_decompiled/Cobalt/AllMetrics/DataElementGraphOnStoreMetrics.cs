namespace Cobalt.AllMetrics;

public class DataElementGraphOnStoreMetrics : Metrics
{
	public int PutDataElements { get; set; }

	public int IndexUpdates { get; set; }

	public BxStoreMetrics BlobAndIndex { get; set; }

	public override string DisplayName => "DataElementGraphOnStoreMetrics";

	public DataElementGraphOnStoreMetrics()
	{
		BlobAndIndex = new BxStoreMetrics();
	}

	public DataElementGraphOnStoreMetrics CloneMetrics()
	{
		DataElementGraphOnStoreMetrics dataElementGraphOnStoreMetrics = new DataElementGraphOnStoreMetrics();
		dataElementGraphOnStoreMetrics.AddFrom(this, copyNonNumericProperties: true);
		return dataElementGraphOnStoreMetrics;
	}

	public override object Clone()
	{
		return CloneMetrics();
	}

	public void AddFrom(DataElementGraphOnStoreMetrics source, bool copyNonNumericProperties = false)
	{
		checked
		{
			if (source != null)
			{
				PutDataElements += source.PutDataElements;
				IndexUpdates += source.IndexUpdates;
				if (BlobAndIndex == null)
				{
					BlobAndIndex = new BxStoreMetrics();
				}
				BlobAndIndex.AddFrom(source.BlobAndIndex);
			}
		}
	}

	public void Subtract(DataElementGraphOnStoreMetrics source)
	{
		checked
		{
			if (source != null)
			{
				PutDataElements -= source.PutDataElements;
				IndexUpdates -= source.IndexUpdates;
				if (BlobAndIndex == null)
				{
					BlobAndIndex = new BxStoreMetrics();
				}
				BlobAndIndex.Subtract(source.BlobAndIndex);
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
		table.AddRow("PutDataElements", PutDataElements);
		table.AddRow("IndexUpdates", IndexUpdates);
		if (BlobAndIndex == null)
		{
			table.AddRow(BlobAndIndex, "null");
		}
		else
		{
			table.AddRow(BlobAndIndex, BlobAndIndex);
		}
	}
}
