namespace Cobalt.AllMetrics;

public class LocalHostBlobStoreMetrics : Metrics
{
	public long TotalSize { get; set; }

	public int NumberOfBlobs { get; set; }

	public long TotalSizeOfBlobsInMemory { get; set; }

	public int NumberOfBlobsInMemory { get; set; }

	public long TotalSizeOfBlobsOnDisk { get; set; }

	public int NumberOfBlobsOnDisk { get; set; }

	public long TotalSizeOfOdbBlobs { get; set; }

	public int NumberOfOdbBlobs { get; set; }

	public int NumberOfMultiSessionBlobs { get; set; }

	public long SizeOfMultiSessionBlobs { get; set; }

	public override string DisplayName => "LocalHostBlobStoreMetrics";

	public LocalHostBlobStoreMetrics CloneMetrics()
	{
		LocalHostBlobStoreMetrics localHostBlobStoreMetrics = new LocalHostBlobStoreMetrics();
		localHostBlobStoreMetrics.AddFrom(this, copyNonNumericProperties: true);
		return localHostBlobStoreMetrics;
	}

	public override object Clone()
	{
		return CloneMetrics();
	}

	public void AddFrom(LocalHostBlobStoreMetrics source, bool copyNonNumericProperties = false)
	{
		checked
		{
			if (source != null)
			{
				TotalSize += source.TotalSize;
				NumberOfBlobs += source.NumberOfBlobs;
				TotalSizeOfBlobsInMemory += source.TotalSizeOfBlobsInMemory;
				NumberOfBlobsInMemory += source.NumberOfBlobsInMemory;
				TotalSizeOfBlobsOnDisk += source.TotalSizeOfBlobsOnDisk;
				NumberOfBlobsOnDisk += source.NumberOfBlobsOnDisk;
				TotalSizeOfOdbBlobs += source.TotalSizeOfOdbBlobs;
				NumberOfOdbBlobs += source.NumberOfOdbBlobs;
				NumberOfMultiSessionBlobs += source.NumberOfMultiSessionBlobs;
				SizeOfMultiSessionBlobs += source.SizeOfMultiSessionBlobs;
			}
		}
	}

	public void Subtract(LocalHostBlobStoreMetrics source)
	{
		checked
		{
			if (source != null)
			{
				TotalSize -= source.TotalSize;
				NumberOfBlobs -= source.NumberOfBlobs;
				TotalSizeOfBlobsInMemory -= source.TotalSizeOfBlobsInMemory;
				NumberOfBlobsInMemory -= source.NumberOfBlobsInMemory;
				TotalSizeOfBlobsOnDisk -= source.TotalSizeOfBlobsOnDisk;
				NumberOfBlobsOnDisk -= source.NumberOfBlobsOnDisk;
				TotalSizeOfOdbBlobs -= source.TotalSizeOfOdbBlobs;
				NumberOfOdbBlobs -= source.NumberOfOdbBlobs;
				NumberOfMultiSessionBlobs -= source.NumberOfMultiSessionBlobs;
				SizeOfMultiSessionBlobs -= source.SizeOfMultiSessionBlobs;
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
		table.AddRow("TotalSize", TotalSize);
		table.AddRow("NumberOfBlobs", NumberOfBlobs);
		table.AddRow("TotalSizeOfBlobsInMemory", TotalSizeOfBlobsInMemory);
		table.AddRow("NumberOfBlobsInMemory", NumberOfBlobsInMemory);
		table.AddRow("TotalSizeOfBlobsOnDisk", TotalSizeOfBlobsOnDisk);
		table.AddRow("NumberOfBlobsOnDisk", NumberOfBlobsOnDisk);
		table.AddRow("TotalSizeOfOdbBlobs", TotalSizeOfOdbBlobs);
		table.AddRow("NumberOfOdbBlobs", NumberOfOdbBlobs);
		table.AddRow("NumberOfMultiSessionBlobs", NumberOfMultiSessionBlobs);
		table.AddRow("SizeOfMultiSessionBlobs", SizeOfMultiSessionBlobs);
	}
}
