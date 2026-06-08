using System;

namespace Cobalt.ReportMetrics;

public class BxStoreReportMetrics : Metrics
{
	public int IndexCount { get; set; }

	public int BlobCollectionCount { get; set; }

	public Values<long, ValuesUnits.Bytes> BlobCollectionInfoSizes { get; set; }

	public Values<long, ValuesUnits.Count> BlobsPerBlobCollections { get; set; }

	public Values<long, ValuesUnits.Bytes> BlobSizes { get; set; }

	public Values<long, ValuesUnits.Count> IndexEntriesPerIndex { get; set; }

	public Values<long, ValuesUnits.Count> IndexEntrySizes { get; set; }

	public override string DisplayName => "BxStoreReportMetrics";

	public BxStoreReportMetrics()
	{
		BlobCollectionInfoSizes = new Values<long, ValuesUnits.Bytes>();
		BlobsPerBlobCollections = new Values<long, ValuesUnits.Count>();
		BlobSizes = new Values<long, ValuesUnits.Bytes>();
		IndexEntriesPerIndex = new Values<long, ValuesUnits.Count>();
		IndexEntrySizes = new Values<long, ValuesUnits.Count>();
	}

	public BxStoreReportMetrics CloneMetrics()
	{
		BxStoreReportMetrics bxStoreReportMetrics = new BxStoreReportMetrics();
		bxStoreReportMetrics.AddFrom(this, copyNonNumericProperties: true);
		return bxStoreReportMetrics;
	}

	public override object Clone()
	{
		return CloneMetrics();
	}

	public void AddFrom(BxStoreReportMetrics source, bool copyNonNumericProperties = false)
	{
		checked
		{
			if (source != null)
			{
				IndexCount += source.IndexCount;
				BlobCollectionCount += source.BlobCollectionCount;
				BlobCollectionInfoSizes = source.BlobCollectionInfoSizes;
				BlobsPerBlobCollections = source.BlobsPerBlobCollections;
				BlobSizes = source.BlobSizes;
				IndexEntriesPerIndex = source.IndexEntriesPerIndex;
				IndexEntrySizes = source.IndexEntrySizes;
				if (!copyNonNumericProperties)
				{
					throw new InvalidOperationException("Cannot add metrics that contain non-numeric values");
				}
			}
		}
	}

	public void Subtract(BxStoreReportMetrics source)
	{
		throw new InvalidOperationException("Cannot subtract metrics that contain non-numeric values");
	}

	public override object ToDiagnosticDump()
	{
		DiagnosticDumpTable diagnosticDumpTable = new DiagnosticDumpTable("Metric", "Value");
		AddToDiagnosticTable(diagnosticDumpTable);
		return diagnosticDumpTable;
	}

	protected void AddToDiagnosticTable(DiagnosticDumpTable table)
	{
		table.AddRow("IndexCount", IndexCount);
		table.AddRow("BlobCollectionCount", BlobCollectionCount);
		table.AddRow("BlobCollectionInfoSizes", BlobCollectionInfoSizes);
		table.AddRow("BlobsPerBlobCollections", BlobsPerBlobCollections);
		table.AddRow("BlobSizes", BlobSizes);
		table.AddRow("IndexEntriesPerIndex", IndexEntriesPerIndex);
		table.AddRow("IndexEntrySizes", IndexEntrySizes);
	}
}
