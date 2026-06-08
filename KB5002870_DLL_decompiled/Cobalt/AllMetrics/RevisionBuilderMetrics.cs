namespace Cobalt.AllMetrics;

public class RevisionBuilderMetrics : Metrics
{
	public int UnchangedObjects { get; set; }

	public int RegroupedObjects { get; set; }

	public int PendingObjects { get; set; }

	public int CountOfOGs { get; set; }

	public ulong SizeUnchanged { get; set; }

	public ulong SizeRegrouped { get; set; }

	public ulong SizePending { get; set; }

	public override string DisplayName => "RevisionBuilderMetrics";

	public RevisionBuilderMetrics CloneMetrics()
	{
		RevisionBuilderMetrics revisionBuilderMetrics = new RevisionBuilderMetrics();
		revisionBuilderMetrics.AddFrom(this, copyNonNumericProperties: true);
		return revisionBuilderMetrics;
	}

	public override object Clone()
	{
		return CloneMetrics();
	}

	public void AddFrom(RevisionBuilderMetrics source, bool copyNonNumericProperties = false)
	{
		checked
		{
			if (source != null)
			{
				UnchangedObjects += source.UnchangedObjects;
				RegroupedObjects += source.RegroupedObjects;
				PendingObjects += source.PendingObjects;
				CountOfOGs += source.CountOfOGs;
				SizeUnchanged += source.SizeUnchanged;
				SizeRegrouped += source.SizeRegrouped;
				SizePending += source.SizePending;
			}
		}
	}

	public void Subtract(RevisionBuilderMetrics source)
	{
		checked
		{
			if (source != null)
			{
				UnchangedObjects -= source.UnchangedObjects;
				RegroupedObjects -= source.RegroupedObjects;
				PendingObjects -= source.PendingObjects;
				CountOfOGs -= source.CountOfOGs;
				SizeUnchanged -= source.SizeUnchanged;
				SizeRegrouped -= source.SizeRegrouped;
				SizePending -= source.SizePending;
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
		table.AddRow("UnchangedObjects", UnchangedObjects);
		table.AddRow("RegroupedObjects", RegroupedObjects);
		table.AddRow("PendingObjects", PendingObjects);
		table.AddRow("CountOfOGs", CountOfOGs);
		table.AddRow("SizeUnchanged", SizeUnchanged);
		table.AddRow("SizeRegrouped", SizeRegrouped);
		table.AddRow("SizePending", SizePending);
	}
}
