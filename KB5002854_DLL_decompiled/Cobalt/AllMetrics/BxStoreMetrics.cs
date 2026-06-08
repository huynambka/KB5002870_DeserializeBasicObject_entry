namespace Cobalt.AllMetrics;

public class BxStoreMetrics : Metrics
{
	public int Queries { get; set; }

	public int ReadIndexEntries { get; set; }

	public int ReadIndexEntriesNotFound { get; set; }

	public int ReadBlobCollectionInfoEntries { get; set; }

	public int ReadBlobCollectionInfoEntriesNotFound { get; set; }

	public int ReadBlobs { get; set; }

	public int ReadBlobsNotFound { get; set; }

	public ulong ReadBlobBytes { get; set; }

	public int ChangeQueriedIndexEntries { get; set; }

	public int ChangeQueriedBlobs { get; set; }

	public ulong ChangeQueriedBlobBytes { get; set; }

	public int Updates { get; set; }

	public int WrittenIndexEntries { get; set; }

	public int WrittenBlobCollectionInfoEntries { get; set; }

	public int WrittenBlobs { get; set; }

	public ulong WrittenBlobBytes { get; set; }

	public int DeletedBlobs { get; set; }

	public int CommitedMultiSessionBlobs { get; set; }

	public int CommitedMultiSessionIndexEntries { get; set; }

	public override string DisplayName => "BxStoreMetrics";

	public BxStoreMetrics CloneMetrics()
	{
		BxStoreMetrics bxStoreMetrics = new BxStoreMetrics();
		bxStoreMetrics.AddFrom(this, copyNonNumericProperties: true);
		return bxStoreMetrics;
	}

	public override object Clone()
	{
		return CloneMetrics();
	}

	public void AddFrom(BxStoreMetrics source, bool copyNonNumericProperties = false)
	{
		checked
		{
			if (source != null)
			{
				Queries += source.Queries;
				ReadIndexEntries += source.ReadIndexEntries;
				ReadIndexEntriesNotFound += source.ReadIndexEntriesNotFound;
				ReadBlobCollectionInfoEntries += source.ReadBlobCollectionInfoEntries;
				ReadBlobCollectionInfoEntriesNotFound += source.ReadBlobCollectionInfoEntriesNotFound;
				ReadBlobs += source.ReadBlobs;
				ReadBlobsNotFound += source.ReadBlobsNotFound;
				ReadBlobBytes += source.ReadBlobBytes;
				ChangeQueriedIndexEntries += source.ChangeQueriedIndexEntries;
				ChangeQueriedBlobs += source.ChangeQueriedBlobs;
				ChangeQueriedBlobBytes += source.ChangeQueriedBlobBytes;
				Updates += source.Updates;
				WrittenIndexEntries += source.WrittenIndexEntries;
				WrittenBlobCollectionInfoEntries += source.WrittenBlobCollectionInfoEntries;
				WrittenBlobs += source.WrittenBlobs;
				WrittenBlobBytes += source.WrittenBlobBytes;
				DeletedBlobs += source.DeletedBlobs;
				CommitedMultiSessionBlobs += source.CommitedMultiSessionBlobs;
				CommitedMultiSessionIndexEntries += source.CommitedMultiSessionIndexEntries;
			}
		}
	}

	public void Subtract(BxStoreMetrics source)
	{
		checked
		{
			if (source != null)
			{
				Queries -= source.Queries;
				ReadIndexEntries -= source.ReadIndexEntries;
				ReadIndexEntriesNotFound -= source.ReadIndexEntriesNotFound;
				ReadBlobCollectionInfoEntries -= source.ReadBlobCollectionInfoEntries;
				ReadBlobCollectionInfoEntriesNotFound -= source.ReadBlobCollectionInfoEntriesNotFound;
				ReadBlobs -= source.ReadBlobs;
				ReadBlobsNotFound -= source.ReadBlobsNotFound;
				ReadBlobBytes -= source.ReadBlobBytes;
				ChangeQueriedIndexEntries -= source.ChangeQueriedIndexEntries;
				ChangeQueriedBlobs -= source.ChangeQueriedBlobs;
				ChangeQueriedBlobBytes -= source.ChangeQueriedBlobBytes;
				Updates -= source.Updates;
				WrittenIndexEntries -= source.WrittenIndexEntries;
				WrittenBlobCollectionInfoEntries -= source.WrittenBlobCollectionInfoEntries;
				WrittenBlobs -= source.WrittenBlobs;
				WrittenBlobBytes -= source.WrittenBlobBytes;
				DeletedBlobs -= source.DeletedBlobs;
				CommitedMultiSessionBlobs -= source.CommitedMultiSessionBlobs;
				CommitedMultiSessionIndexEntries -= source.CommitedMultiSessionIndexEntries;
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
		table.AddRow("ReadIndexEntries", ReadIndexEntries);
		table.AddRow("ReadIndexEntriesNotFound", ReadIndexEntriesNotFound);
		table.AddRow("ReadBlobCollectionInfoEntries", ReadBlobCollectionInfoEntries);
		table.AddRow("ReadBlobCollectionInfoEntriesNotFound", ReadBlobCollectionInfoEntriesNotFound);
		table.AddRow("ReadBlobs", ReadBlobs);
		table.AddRow("ReadBlobsNotFound", ReadBlobsNotFound);
		table.AddRow("ReadBlobBytes", ReadBlobBytes);
		table.AddRow("ChangeQueriedIndexEntries", ChangeQueriedIndexEntries);
		table.AddRow("ChangeQueriedBlobs", ChangeQueriedBlobs);
		table.AddRow("ChangeQueriedBlobBytes", ChangeQueriedBlobBytes);
		table.AddRow("Updates", Updates);
		table.AddRow("WrittenIndexEntries", WrittenIndexEntries);
		table.AddRow("WrittenBlobCollectionInfoEntries", WrittenBlobCollectionInfoEntries);
		table.AddRow("WrittenBlobs", WrittenBlobs);
		table.AddRow("WrittenBlobBytes", WrittenBlobBytes);
		table.AddRow("DeletedBlobs", DeletedBlobs);
		table.AddRow("CommitedMultiSessionBlobs", CommitedMultiSessionBlobs);
		table.AddRow("CommitedMultiSessionIndexEntries", CommitedMultiSessionIndexEntries);
	}
}
