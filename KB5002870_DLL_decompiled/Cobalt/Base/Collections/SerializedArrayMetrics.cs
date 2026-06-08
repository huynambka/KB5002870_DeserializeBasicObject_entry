namespace Cobalt.Base.Collections;

public class SerializedArrayMetrics : Metrics
{
	public override string DisplayName => "SerializedArrayMetrics";

	public override FormattedString DiagnosticDumpName => "SerializedArrayMetrics";

	public ulong CountOfElements { get; set; }

	public ulong CountOfOversizeElements { get; set; }

	public ulong ElementBytes { get; set; }

	public ulong FixedBytesAllocated { get; set; }

	public ulong FixedBytesUsed { get; set; }

	public ulong OversizeBytes { get; set; }

	public void AddFrom(SerializedArrayMetrics source, bool copyNonNumericProperties = false)
	{
		checked
		{
			CountOfElements += source.CountOfElements;
			CountOfOversizeElements += source.CountOfOversizeElements;
			ElementBytes += source.ElementBytes;
			FixedBytesAllocated += source.FixedBytesAllocated;
			FixedBytesUsed += source.FixedBytesUsed;
			OversizeBytes += source.OversizeBytes;
		}
	}

	public void Subtract(SerializedArrayMetrics source, bool copyNonNumericProperties)
	{
		checked
		{
			CountOfElements -= source.CountOfElements;
			CountOfOversizeElements -= source.CountOfOversizeElements;
			ElementBytes -= source.ElementBytes;
			FixedBytesAllocated -= source.FixedBytesAllocated;
			FixedBytesUsed -= source.FixedBytesUsed;
			OversizeBytes -= source.OversizeBytes;
		}
	}

	public SerializedArrayMetrics CloneMetrics()
	{
		SerializedArrayMetrics serializedArrayMetrics = new SerializedArrayMetrics();
		serializedArrayMetrics.AddFrom(this, copyNonNumericProperties: true);
		return serializedArrayMetrics;
	}

	public override object Clone()
	{
		return CloneMetrics();
	}

	protected virtual void OnAddToDiagnosticDump(DiagnosticDumpTable table)
	{
	}

	public override object ToDiagnosticDump()
	{
		DiagnosticDumpTable diagnosticDumpTable = new DiagnosticDumpTable();
		diagnosticDumpTable.AddRow("CountOfElements", CountOfElements);
		diagnosticDumpTable.AddRow("CountOfOversizeElements", CountOfOversizeElements);
		diagnosticDumpTable.AddRow("ElementBytes", ElementBytes);
		diagnosticDumpTable.AddRow("FixedBytesAllocated", FixedBytesAllocated);
		diagnosticDumpTable.AddRow("FixedBytesUsed", FixedBytesUsed);
		diagnosticDumpTable.AddRow("OversizeBytes", OversizeBytes);
		return diagnosticDumpTable;
	}
}
