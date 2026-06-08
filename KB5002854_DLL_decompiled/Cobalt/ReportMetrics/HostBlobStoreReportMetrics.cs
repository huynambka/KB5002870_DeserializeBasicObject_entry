using System;

namespace Cobalt.ReportMetrics;

public class HostBlobStoreReportMetrics : Metrics
{
	public int HostBlobCount { get; set; }

	public Values<long, ValuesUnits.Bytes> HostBlobSizes { get; set; }

	public int MultiSessionHostBlobCount { get; set; }

	public Values<long, ValuesUnits.Bytes> MultiSessionHostBlobSizes { get; set; }

	public override string DisplayName => "HostBlobStoreReportMetrics";

	public HostBlobStoreReportMetrics()
	{
		HostBlobSizes = new Values<long, ValuesUnits.Bytes>();
		MultiSessionHostBlobSizes = new Values<long, ValuesUnits.Bytes>();
	}

	public HostBlobStoreReportMetrics CloneMetrics()
	{
		HostBlobStoreReportMetrics hostBlobStoreReportMetrics = new HostBlobStoreReportMetrics();
		hostBlobStoreReportMetrics.AddFrom(this, copyNonNumericProperties: true);
		return hostBlobStoreReportMetrics;
	}

	public override object Clone()
	{
		return CloneMetrics();
	}

	public void AddFrom(HostBlobStoreReportMetrics source, bool copyNonNumericProperties = false)
	{
		checked
		{
			if (source != null)
			{
				HostBlobCount += source.HostBlobCount;
				HostBlobSizes = source.HostBlobSizes;
				MultiSessionHostBlobCount += source.MultiSessionHostBlobCount;
				MultiSessionHostBlobSizes = source.MultiSessionHostBlobSizes;
				if (!copyNonNumericProperties)
				{
					throw new InvalidOperationException("Cannot add metrics that contain non-numeric values");
				}
			}
		}
	}

	public void Subtract(HostBlobStoreReportMetrics source)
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
		table.AddRow("HostBlobCount", HostBlobCount);
		table.AddRow("HostBlobSizes", HostBlobSizes);
		table.AddRow("MultiSessionHostBlobCount", MultiSessionHostBlobCount);
		table.AddRow("MultiSessionHostBlobSizes", MultiSessionHostBlobSizes);
	}
}
