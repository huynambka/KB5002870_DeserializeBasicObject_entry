namespace Cobalt.AllMetrics;

public class CobaltFileMetrics : Metrics
{
	public HostBlobStoreMetrics HostBlobStore { get; set; }

	public ShreddedSchemaMetrics ShreddedCobaltSchema { get; set; }

	public override string DisplayName => "CobaltFileMetrics";

	public CobaltFileMetrics()
	{
		HostBlobStore = new HostBlobStoreMetrics();
		ShreddedCobaltSchema = new ShreddedSchemaMetrics();
	}

	public CobaltFileMetrics CloneMetrics()
	{
		CobaltFileMetrics cobaltFileMetrics = new CobaltFileMetrics();
		cobaltFileMetrics.AddFrom(this, copyNonNumericProperties: true);
		return cobaltFileMetrics;
	}

	public override object Clone()
	{
		return CloneMetrics();
	}

	public void AddFrom(CobaltFileMetrics source, bool copyNonNumericProperties = false)
	{
		if (source != null)
		{
			if (HostBlobStore == null)
			{
				HostBlobStore = new HostBlobStoreMetrics();
			}
			HostBlobStore.AddFrom(source.HostBlobStore);
			if (ShreddedCobaltSchema == null)
			{
				ShreddedCobaltSchema = new ShreddedSchemaMetrics();
			}
			ShreddedCobaltSchema.AddFrom(source.ShreddedCobaltSchema);
		}
	}

	public void Subtract(CobaltFileMetrics source)
	{
		if (source != null)
		{
			if (HostBlobStore == null)
			{
				HostBlobStore = new HostBlobStoreMetrics();
			}
			HostBlobStore.Subtract(source.HostBlobStore);
			if (ShreddedCobaltSchema == null)
			{
				ShreddedCobaltSchema = new ShreddedSchemaMetrics();
			}
			ShreddedCobaltSchema.Subtract(source.ShreddedCobaltSchema);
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
		if (HostBlobStore == null)
		{
			table.AddRow(HostBlobStore, "null");
		}
		else
		{
			table.AddRow(HostBlobStore, HostBlobStore);
		}
		if (ShreddedCobaltSchema == null)
		{
			table.AddRow(ShreddedCobaltSchema, "null");
		}
		else
		{
			table.AddRow(ShreddedCobaltSchema, ShreddedCobaltSchema);
		}
	}
}
