using System;

namespace Cobalt.AllMetrics;

public class TwoPhaseJobMetrics : Metrics
{
	public TimeSpan Phase1StartTime { get; set; }

	public TimeSpan Phase1FinishTime { get; set; }

	public TimeSpan Phase2StartTime { get; set; }

	public TimeSpan Phase2FinishTime { get; set; }

	public override string DisplayName => "TwoPhaseJobMetrics";

	public TwoPhaseJobMetrics CloneMetrics()
	{
		TwoPhaseJobMetrics twoPhaseJobMetrics = new TwoPhaseJobMetrics();
		twoPhaseJobMetrics.AddFrom(this, copyNonNumericProperties: true);
		return twoPhaseJobMetrics;
	}

	public override object Clone()
	{
		return CloneMetrics();
	}

	public void AddFrom(TwoPhaseJobMetrics source, bool copyNonNumericProperties = false)
	{
		if (source != null)
		{
			Phase1StartTime = source.Phase1StartTime;
			Phase1FinishTime = source.Phase1FinishTime;
			Phase2StartTime = source.Phase2StartTime;
			Phase2FinishTime = source.Phase2FinishTime;
			if (!copyNonNumericProperties)
			{
				throw new InvalidOperationException("Cannot add metrics that contain non-numeric values");
			}
		}
	}

	public void Subtract(TwoPhaseJobMetrics source)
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
		table.AddRow("Phase1StartTime", Phase1StartTime);
		table.AddRow("Phase1FinishTime", Phase1FinishTime);
		table.AddRow("Phase2StartTime", Phase2StartTime);
		table.AddRow("Phase2FinishTime", Phase2FinishTime);
	}
}
