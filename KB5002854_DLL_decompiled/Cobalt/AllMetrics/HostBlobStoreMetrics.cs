namespace Cobalt.AllMetrics;

public class HostBlobStoreMetrics : Metrics
{
	public int Roundtrips { get; set; }

	public int Queries { get; set; }

	public int ReadBlobsFound { get; set; }

	public int ReadBlobsNotFound { get; set; }

	public ulong ReadBlobBytes { get; set; }

	public ulong EffectiveReadBlobBytes { get; set; }

	public ulong TimeToReadBlobsInMilliseconds { get; set; }

	public int ChangeQueriedBlobs { get; set; }

	public ulong ChangeQueriedBlobBytes { get; set; }

	public int Updates { get; set; }

	public int WrittenBlobs { get; set; }

	public ulong WrittenBlobBytes { get; set; }

	public ulong EffectiveWrittenBlobBytes { get; set; }

	public ulong TimeToWriteBlobsInMilliseconds { get; set; }

	public int DeletedBlobs { get; set; }

	public int CommittedMultiSessionUpdateBlobs { get; set; }

	public override string DisplayName => "HostBlobStoreMetrics";

	public HostBlobStoreMetrics CloneMetrics()
	{
		HostBlobStoreMetrics hostBlobStoreMetrics = new HostBlobStoreMetrics();
		hostBlobStoreMetrics.AddFrom(this, copyNonNumericProperties: true);
		return hostBlobStoreMetrics;
	}

	public override object Clone()
	{
		return CloneMetrics();
	}

	public void AddFrom(HostBlobStoreMetrics source, bool copyNonNumericProperties = false)
	{
		checked
		{
			if (source != null)
			{
				Roundtrips += source.Roundtrips;
				Queries += source.Queries;
				ReadBlobsFound += source.ReadBlobsFound;
				ReadBlobsNotFound += source.ReadBlobsNotFound;
				ReadBlobBytes += source.ReadBlobBytes;
				EffectiveReadBlobBytes += source.EffectiveReadBlobBytes;
				TimeToReadBlobsInMilliseconds += source.TimeToReadBlobsInMilliseconds;
				ChangeQueriedBlobs += source.ChangeQueriedBlobs;
				ChangeQueriedBlobBytes += source.ChangeQueriedBlobBytes;
				Updates += source.Updates;
				WrittenBlobs += source.WrittenBlobs;
				WrittenBlobBytes += source.WrittenBlobBytes;
				EffectiveWrittenBlobBytes += source.EffectiveWrittenBlobBytes;
				TimeToWriteBlobsInMilliseconds += source.TimeToWriteBlobsInMilliseconds;
				DeletedBlobs += source.DeletedBlobs;
				CommittedMultiSessionUpdateBlobs += source.CommittedMultiSessionUpdateBlobs;
			}
		}
	}

	public void Subtract(HostBlobStoreMetrics source)
	{
		checked
		{
			if (source != null)
			{
				Roundtrips -= source.Roundtrips;
				Queries -= source.Queries;
				ReadBlobsFound -= source.ReadBlobsFound;
				ReadBlobsNotFound -= source.ReadBlobsNotFound;
				ReadBlobBytes -= source.ReadBlobBytes;
				EffectiveReadBlobBytes -= source.EffectiveReadBlobBytes;
				TimeToReadBlobsInMilliseconds -= source.TimeToReadBlobsInMilliseconds;
				ChangeQueriedBlobs -= source.ChangeQueriedBlobs;
				ChangeQueriedBlobBytes -= source.ChangeQueriedBlobBytes;
				Updates -= source.Updates;
				WrittenBlobs -= source.WrittenBlobs;
				WrittenBlobBytes -= source.WrittenBlobBytes;
				EffectiveWrittenBlobBytes -= source.EffectiveWrittenBlobBytes;
				TimeToWriteBlobsInMilliseconds -= source.TimeToWriteBlobsInMilliseconds;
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
		table.AddRow("Roundtrips", Roundtrips);
		table.AddRow("Queries", Queries);
		table.AddRow("ReadBlobsFound", ReadBlobsFound);
		table.AddRow("ReadBlobsNotFound", ReadBlobsNotFound);
		table.AddRow("ReadBlobBytes", ReadBlobBytes);
		table.AddRow("EffectiveReadBlobBytes", EffectiveReadBlobBytes);
		table.AddRow("TimeToReadBlobsInMilliseconds", TimeToReadBlobsInMilliseconds);
		table.AddRow("ChangeQueriedBlobs", ChangeQueriedBlobs);
		table.AddRow("ChangeQueriedBlobBytes", ChangeQueriedBlobBytes);
		table.AddRow("Updates", Updates);
		table.AddRow("WrittenBlobs", WrittenBlobs);
		table.AddRow("WrittenBlobBytes", WrittenBlobBytes);
		table.AddRow("EffectiveWrittenBlobBytes", EffectiveWrittenBlobBytes);
		table.AddRow("TimeToWriteBlobsInMilliseconds", TimeToWriteBlobsInMilliseconds);
		table.AddRow("DeletedBlobs", DeletedBlobs);
		table.AddRow("CommittedMultiSessionUpdateBlobs", CommittedMultiSessionUpdateBlobs);
	}
}
