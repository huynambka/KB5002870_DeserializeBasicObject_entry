using System;

namespace Cobalt.ReportMetrics;

public class StreamGraphReportMetrics : Metrics
{
	public ulong CountOfObjects { get; set; }

	public Values<long, ValuesUnits.Bytes> StreamLengths { get; set; }

	public override string DisplayName => "StreamGraphReportMetrics";

	public StreamGraphReportMetrics()
	{
		StreamLengths = new Values<long, ValuesUnits.Bytes>();
	}

	public StreamGraphReportMetrics CloneMetrics()
	{
		StreamGraphReportMetrics streamGraphReportMetrics = new StreamGraphReportMetrics();
		streamGraphReportMetrics.AddFrom(this, copyNonNumericProperties: true);
		return streamGraphReportMetrics;
	}

	public override object Clone()
	{
		return CloneMetrics();
	}

	public void AddFrom(StreamGraphReportMetrics source, bool copyNonNumericProperties = false)
	{
		checked
		{
			if (source != null)
			{
				CountOfObjects += source.CountOfObjects;
				StreamLengths = source.StreamLengths;
				if (!copyNonNumericProperties)
				{
					throw new InvalidOperationException("Cannot add metrics that contain non-numeric values");
				}
			}
		}
	}

	public void Subtract(StreamGraphReportMetrics source)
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
		table.AddRow("CountOfObjects", CountOfObjects);
		table.AddRow("StreamLengths", StreamLengths);
	}
}
