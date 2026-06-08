namespace Cobalt.AllMetrics;

public class BxStoreOnBlobStoreMetrics : Metrics
{
	public BxStoreMetrics TheBxStoreMetrics { get; set; }

	public int IndexNodeBlobsRead { get; set; }

	public ulong ChangeQueriedTotalBytes { get; set; }

	public ulong ChangeQueriedIndexNodeBytes { get; set; }

	public ulong IndexNodeBlobsWritten { get; set; }

	public BlobStoreMetrics BlobStore { get; set; }

	public override string DisplayName => "BxStoreOnBlobStoreMetrics";

	public BxStoreOnBlobStoreMetrics()
	{
		TheBxStoreMetrics = new BxStoreMetrics();
		BlobStore = new BlobStoreMetrics();
	}

	public BxStoreOnBlobStoreMetrics CloneMetrics()
	{
		BxStoreOnBlobStoreMetrics bxStoreOnBlobStoreMetrics = new BxStoreOnBlobStoreMetrics();
		bxStoreOnBlobStoreMetrics.AddFrom(this, copyNonNumericProperties: true);
		return bxStoreOnBlobStoreMetrics;
	}

	public override object Clone()
	{
		return CloneMetrics();
	}

	public void AddFrom(BxStoreOnBlobStoreMetrics source, bool copyNonNumericProperties = false)
	{
		checked
		{
			if (source != null)
			{
				if (TheBxStoreMetrics == null)
				{
					TheBxStoreMetrics = new BxStoreMetrics();
				}
				TheBxStoreMetrics.AddFrom(source.TheBxStoreMetrics);
				IndexNodeBlobsRead += source.IndexNodeBlobsRead;
				ChangeQueriedTotalBytes += source.ChangeQueriedTotalBytes;
				ChangeQueriedIndexNodeBytes += source.ChangeQueriedIndexNodeBytes;
				IndexNodeBlobsWritten += source.IndexNodeBlobsWritten;
				if (BlobStore == null)
				{
					BlobStore = new BlobStoreMetrics();
				}
				BlobStore.AddFrom(source.BlobStore);
			}
		}
	}

	public void Subtract(BxStoreOnBlobStoreMetrics source)
	{
		checked
		{
			if (source != null)
			{
				if (TheBxStoreMetrics == null)
				{
					TheBxStoreMetrics = new BxStoreMetrics();
				}
				TheBxStoreMetrics.Subtract(source.TheBxStoreMetrics);
				IndexNodeBlobsRead -= source.IndexNodeBlobsRead;
				ChangeQueriedTotalBytes -= source.ChangeQueriedTotalBytes;
				ChangeQueriedIndexNodeBytes -= source.ChangeQueriedIndexNodeBytes;
				IndexNodeBlobsWritten -= source.IndexNodeBlobsWritten;
				if (BlobStore == null)
				{
					BlobStore = new BlobStoreMetrics();
				}
				BlobStore.Subtract(source.BlobStore);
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
		if (TheBxStoreMetrics == null)
		{
			table.AddRow(TheBxStoreMetrics, "null");
		}
		else
		{
			table.AddRow(TheBxStoreMetrics, TheBxStoreMetrics);
		}
		table.AddRow("IndexNodeBlobsRead", IndexNodeBlobsRead);
		table.AddRow("ChangeQueriedTotalBytes", ChangeQueriedTotalBytes);
		table.AddRow("ChangeQueriedIndexNodeBytes", ChangeQueriedIndexNodeBytes);
		table.AddRow("IndexNodeBlobsWritten", IndexNodeBlobsWritten);
		if (BlobStore == null)
		{
			table.AddRow(BlobStore, "null");
		}
		else
		{
			table.AddRow(BlobStore, BlobStore);
		}
	}
}
