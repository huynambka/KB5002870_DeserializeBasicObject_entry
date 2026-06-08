namespace Cobalt.AllMetrics;

public class BlobStoreMetrics : Metrics
{
	public int Queries { get; set; }

	public int ReadBlobsFound { get; set; }

	public int ReadBlobsNotFound { get; set; }

	public ulong ReadBlobBytes { get; set; }

	public int ChangeQueriedBlobs { get; set; }

	public ulong ChangeQueriedBlobBytes { get; set; }

	public int Updates { get; set; }

	public int WrittenBlobs { get; set; }

	public ulong WrittenBlobBytes { get; set; }

	public int DeletedBlobs { get; set; }

	public int CommittedMultiSessionUpdateBlobs { get; set; }

	public override string DisplayName => "BlobStoreMetrics";

	public BlobStoreMetrics CloneMetrics()
	{
		BlobStoreMetrics blobStoreMetrics = new BlobStoreMetrics();
		blobStoreMetrics.AddFrom(this, copyNonNumericProperties: true);
		return blobStoreMetrics;
	}

	public override object Clone()
	{
		return CloneMetrics();
	}

	public void AddFrom(BlobStoreMetrics source, bool copyNonNumericProperties = false)
	{
		checked
		{
			if (source != null)
			{
				Queries += source.Queries;
				ReadBlobsFound += source.ReadBlobsFound;
				ReadBlobsNotFound += source.ReadBlobsNotFound;
				ReadBlobBytes += source.ReadBlobBytes;
				ChangeQueriedBlobs += source.ChangeQueriedBlobs;
				ChangeQueriedBlobBytes += source.ChangeQueriedBlobBytes;
				Updates += source.Updates;
				WrittenBlobs += source.WrittenBlobs;
				WrittenBlobBytes += source.WrittenBlobBytes;
				DeletedBlobs += source.DeletedBlobs;
				CommittedMultiSessionUpdateBlobs += source.CommittedMultiSessionUpdateBlobs;
			}
		}
	}

	public void Subtract(BlobStoreMetrics source)
	{
		checked
		{
			if (source != null)
			{
				Queries -= source.Queries;
				ReadBlobsFound -= source.ReadBlobsFound;
				ReadBlobsNotFound -= source.ReadBlobsNotFound;
				ReadBlobBytes -= source.ReadBlobBytes;
				ChangeQueriedBlobs -= source.ChangeQueriedBlobs;
				ChangeQueriedBlobBytes -= source.ChangeQueriedBlobBytes;
				Updates -= source.Updates;
				WrittenBlobs -= source.WrittenBlobs;
				WrittenBlobBytes -= source.WrittenBlobBytes;
				DeletedBlobs -= source.DeletedBlobs;
				CommittedMultiSessionUpdateBlobs -= source.CommittedMultiSessionUpdateBlobs;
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
		table.AddRow("Queries", Queries);
		table.AddRow("ReadBlobsFound", ReadBlobsFound);
		table.AddRow("ReadBlobsNotFound", ReadBlobsNotFound);
		table.AddRow("ReadBlobBytes", ReadBlobBytes);
		table.AddRow("ChangeQueriedBlobs", ChangeQueriedBlobs);
		table.AddRow("ChangeQueriedBlobBytes", ChangeQueriedBlobBytes);
		table.AddRow("Updates", Updates);
		table.AddRow("WrittenBlobs", WrittenBlobs);
		table.AddRow("WrittenBlobBytes", WrittenBlobBytes);
		table.AddRow("DeletedBlobs", DeletedBlobs);
		table.AddRow("CommittedMultiSessionUpdateBlobs", CommittedMultiSessionUpdateBlobs);
	}
}
