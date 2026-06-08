namespace Cobalt.AllMetrics;

public class CommitBufferMetrics : Metrics
{
	public BxStoreMetrics TheBxStoreMetrics { get; set; }

	public BxStoreMetrics MainStore { get; set; }

	public override string DisplayName => "CommitBufferMetrics";

	public CommitBufferMetrics()
	{
		TheBxStoreMetrics = new BxStoreMetrics();
		MainStore = new BxStoreMetrics();
	}

	public CommitBufferMetrics CloneMetrics()
	{
		CommitBufferMetrics commitBufferMetrics = new CommitBufferMetrics();
		commitBufferMetrics.AddFrom(this, copyNonNumericProperties: true);
		return commitBufferMetrics;
	}

	public override object Clone()
	{
		return CloneMetrics();
	}

	public void AddFrom(CommitBufferMetrics source, bool copyNonNumericProperties = false)
	{
		if (source != null)
		{
			if (TheBxStoreMetrics == null)
			{
				TheBxStoreMetrics = new BxStoreMetrics();
			}
			TheBxStoreMetrics.AddFrom(source.TheBxStoreMetrics);
			if (MainStore == null)
			{
				MainStore = new BxStoreMetrics();
			}
			MainStore.AddFrom(source.MainStore);
		}
	}

	public void Subtract(CommitBufferMetrics source)
	{
		if (source != null)
		{
			if (TheBxStoreMetrics == null)
			{
				TheBxStoreMetrics = new BxStoreMetrics();
			}
			TheBxStoreMetrics.Subtract(source.TheBxStoreMetrics);
			if (MainStore == null)
			{
				MainStore = new BxStoreMetrics();
			}
			MainStore.Subtract(source.MainStore);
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
		if (TheBxStoreMetrics == null)
		{
			table.AddRow(TheBxStoreMetrics, "null");
		}
		else
		{
			table.AddRow(TheBxStoreMetrics, TheBxStoreMetrics);
		}
		if (MainStore == null)
		{
			table.AddRow(MainStore, "null");
		}
		else
		{
			table.AddRow(MainStore, MainStore);
		}
	}
}
