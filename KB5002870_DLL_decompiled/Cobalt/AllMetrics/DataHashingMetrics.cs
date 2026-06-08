namespace Cobalt.AllMetrics;

public class DataHashingMetrics : Metrics
{
	public int BlobsRead { get; set; }

	public ulong BlobBytesRead { get; set; }

	public long TimeSpentHashingInMilliseconds { get; set; }

	public int DataHashesComputed { get; set; }

	public override string DisplayName => "DataHashingMetrics";

	public DataHashingMetrics CloneMetrics()
	{
		DataHashingMetrics dataHashingMetrics = new DataHashingMetrics();
		dataHashingMetrics.AddFrom(this, copyNonNumericProperties: true);
		return dataHashingMetrics;
	}

	public override object Clone()
	{
		return CloneMetrics();
	}

	public void AddFrom(DataHashingMetrics source, bool copyNonNumericProperties = false)
	{
		checked
		{
			if (source != null)
			{
				BlobsRead += source.BlobsRead;
				BlobBytesRead += source.BlobBytesRead;
				TimeSpentHashingInMilliseconds += source.TimeSpentHashingInMilliseconds;
				DataHashesComputed += source.DataHashesComputed;
			}
		}
	}

	public void Subtract(DataHashingMetrics source)
	{
		checked
		{
			if (source != null)
			{
				BlobsRead -= source.BlobsRead;
				BlobBytesRead -= source.BlobBytesRead;
				TimeSpentHashingInMilliseconds -= source.TimeSpentHashingInMilliseconds;
				DataHashesComputed -= source.DataHashesComputed;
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
		table.AddRow("BlobsRead", BlobsRead);
		table.AddRow("BlobBytesRead", BlobBytesRead);
		table.AddRow("TimeSpentHashingInMilliseconds", TimeSpentHashingInMilliseconds);
		table.AddRow("DataHashesComputed", DataHashesComputed);
	}
}
