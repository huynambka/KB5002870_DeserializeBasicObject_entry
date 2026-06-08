using System;

namespace Cobalt.ReportMetrics;

public class BlobAggregatorReportMetrics : Metrics
{
	public bool SingleAggregatorMode { get; set; }

	public int AggregatorBlobCount { get; set; }

	public Values<long, ValuesUnits.Bytes> AggregatorBlobSizes { get; set; }

	public Values<long, ValuesUnits.Count> AggregatorBlobsPerHostBlobs { get; set; }

	public int GuidTableSize { get; set; }

	public int AggregatorMultiSessionBlobCount { get; set; }

	public Values<long, ValuesUnits.Bytes> AggregatorMultiSessionBlobSizes { get; set; }

	public Values<long, ValuesUnits.Count> AggregatorMultiSessionBlobsPerHostBlobs { get; set; }

	public int MultiSessionGuidTableSize { get; set; }

	public override string DisplayName => "BlobAggregatorReportMetrics";

	public BlobAggregatorReportMetrics()
	{
		AggregatorBlobSizes = new Values<long, ValuesUnits.Bytes>();
		AggregatorBlobsPerHostBlobs = new Values<long, ValuesUnits.Count>();
		AggregatorMultiSessionBlobSizes = new Values<long, ValuesUnits.Bytes>();
		AggregatorMultiSessionBlobsPerHostBlobs = new Values<long, ValuesUnits.Count>();
	}

	public BlobAggregatorReportMetrics CloneMetrics()
	{
		BlobAggregatorReportMetrics blobAggregatorReportMetrics = new BlobAggregatorReportMetrics();
		blobAggregatorReportMetrics.AddFrom(this, copyNonNumericProperties: true);
		return blobAggregatorReportMetrics;
	}

	public override object Clone()
	{
		return CloneMetrics();
	}

	public void AddFrom(BlobAggregatorReportMetrics source, bool copyNonNumericProperties = false)
	{
		checked
		{
			if (source != null)
			{
				SingleAggregatorMode = source.SingleAggregatorMode;
				AggregatorBlobCount += source.AggregatorBlobCount;
				AggregatorBlobSizes = source.AggregatorBlobSizes;
				AggregatorBlobsPerHostBlobs = source.AggregatorBlobsPerHostBlobs;
				GuidTableSize += source.GuidTableSize;
				AggregatorMultiSessionBlobCount += source.AggregatorMultiSessionBlobCount;
				AggregatorMultiSessionBlobSizes = source.AggregatorMultiSessionBlobSizes;
				AggregatorMultiSessionBlobsPerHostBlobs = source.AggregatorMultiSessionBlobsPerHostBlobs;
				MultiSessionGuidTableSize += source.MultiSessionGuidTableSize;
				if (!copyNonNumericProperties)
				{
					throw new InvalidOperationException("Cannot add metrics that contain non-numeric values");
				}
			}
		}
	}

	public void Subtract(BlobAggregatorReportMetrics source)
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
		table.AddRow("SingleAggregatorMode", SingleAggregatorMode);
		table.AddRow("AggregatorBlobCount", AggregatorBlobCount);
		table.AddRow("AggregatorBlobSizes", AggregatorBlobSizes);
		table.AddRow("AggregatorBlobsPerHostBlobs", AggregatorBlobsPerHostBlobs);
		table.AddRow("GuidTableSize", GuidTableSize);
		table.AddRow("AggregatorMultiSessionBlobCount", AggregatorMultiSessionBlobCount);
		table.AddRow("AggregatorMultiSessionBlobSizes", AggregatorMultiSessionBlobSizes);
		table.AddRow("AggregatorMultiSessionBlobsPerHostBlobs", AggregatorMultiSessionBlobsPerHostBlobs);
		table.AddRow("MultiSessionGuidTableSize", MultiSessionGuidTableSize);
	}
}
