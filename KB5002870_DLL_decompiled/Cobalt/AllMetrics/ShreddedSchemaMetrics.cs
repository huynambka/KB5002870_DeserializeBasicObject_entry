namespace Cobalt.AllMetrics;

public class ShreddedSchemaMetrics : Metrics
{
	public BxStoreMetrics BxStore { get; set; }

	public GenericFdaShreddingMetrics GenericFda { get; set; }

	public override string DisplayName => "ShreddedSchemaMetrics";

	public ShreddedSchemaMetrics()
	{
		BxStore = new BxStoreMetrics();
		GenericFda = new GenericFdaShreddingMetrics();
	}

	public ShreddedSchemaMetrics CloneMetrics()
	{
		ShreddedSchemaMetrics shreddedSchemaMetrics = new ShreddedSchemaMetrics();
		shreddedSchemaMetrics.AddFrom(this, copyNonNumericProperties: true);
		return shreddedSchemaMetrics;
	}

	public override object Clone()
	{
		return CloneMetrics();
	}

	public void AddFrom(ShreddedSchemaMetrics source, bool copyNonNumericProperties = false)
	{
		if (source != null)
		{
			if (BxStore == null)
			{
				BxStore = new BxStoreMetrics();
			}
			BxStore.AddFrom(source.BxStore);
			if (GenericFda == null)
			{
				GenericFda = new GenericFdaShreddingMetrics();
			}
			GenericFda.AddFrom(source.GenericFda);
		}
	}

	public void Subtract(ShreddedSchemaMetrics source)
	{
		if (source != null)
		{
			if (BxStore == null)
			{
				BxStore = new BxStoreMetrics();
			}
			BxStore.Subtract(source.BxStore);
			if (GenericFda == null)
			{
				GenericFda = new GenericFdaShreddingMetrics();
			}
			GenericFda.Subtract(source.GenericFda);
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
		if (BxStore == null)
		{
			table.AddRow(BxStore, "null");
		}
		else
		{
			table.AddRow(BxStore, BxStore);
		}
		if (GenericFda == null)
		{
			table.AddRow(GenericFda, "null");
		}
		else
		{
			table.AddRow(GenericFda, GenericFda);
		}
	}
}
