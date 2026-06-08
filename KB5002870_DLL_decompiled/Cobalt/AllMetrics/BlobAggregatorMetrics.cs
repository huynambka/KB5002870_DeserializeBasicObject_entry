namespace Cobalt.AllMetrics;

public class BlobAggregatorMetrics : Metrics
{
	public BlobStoreMetrics TheBlobStoreMetrics { get; set; }

	public HostBlobStoreMetrics BackingStore { get; set; }

	public override string DisplayName => "BlobAggregatorMetrics";

	public BlobAggregatorMetrics()
	{
		TheBlobStoreMetrics = new BlobStoreMetrics();
		BackingStore = new HostBlobStoreMetrics();
	}

	public BlobAggregatorMetrics CloneMetrics()
	{
		BlobAggregatorMetrics blobAggregatorMetrics = new BlobAggregatorMetrics();
		blobAggregatorMetrics.AddFrom(this, copyNonNumericProperties: true);
		return blobAggregatorMetrics;
	}

	public override object Clone()
	{
		return CloneMetrics();
	}

	public void AddFrom(BlobAggregatorMetrics source, bool copyNonNumericProperties = false)
	{
		if (source != null)
		{
			if (TheBlobStoreMetrics == null)
			{
				TheBlobStoreMetrics = new BlobStoreMetrics();
			}
			TheBlobStoreMetrics.AddFrom(source.TheBlobStoreMetrics);
			if (BackingStore == null)
			{
				BackingStore = new HostBlobStoreMetrics();
			}
			BackingStore.AddFrom(source.BackingStore);
		}
	}

	public void Subtract(BlobAggregatorMetrics source)
	{
		if (source != null)
		{
			if (TheBlobStoreMetrics == null)
			{
				TheBlobStoreMetrics = new BlobStoreMetrics();
			}
			TheBlobStoreMetrics.Subtract(source.TheBlobStoreMetrics);
			if (BackingStore == null)
			{
				BackingStore = new HostBlobStoreMetrics();
			}
			BackingStore.Subtract(source.BackingStore);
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
		if (TheBlobStoreMetrics == null)
		{
			table.AddRow(TheBlobStoreMetrics, "null");
		}
		else
		{
			table.AddRow(TheBlobStoreMetrics, TheBlobStoreMetrics);
		}
		if (BackingStore == null)
		{
			table.AddRow(BackingStore, "null");
		}
		else
		{
			table.AddRow(BackingStore, BackingStore);
		}
	}
}
