using System;

namespace Cobalt.ReportMetrics;

public class CellStorageOnBxStoreMetrics : Metrics
{
	public Values<long, ValuesUnits.Bytes> DataElementSizes { get; set; }

	public int ExtendedCoherencyOrphanedDataElements { get; set; }

	public Values<long, ValuesUnits.Bytes> ExtendedCoherencyOrphanedDataElementSizes { get; set; }

	public override string DisplayName => "CellStorageOnBxStoreMetrics";

	public CellStorageOnBxStoreMetrics()
	{
		DataElementSizes = new Values<long, ValuesUnits.Bytes>();
		ExtendedCoherencyOrphanedDataElementSizes = new Values<long, ValuesUnits.Bytes>();
	}

	public CellStorageOnBxStoreMetrics CloneMetrics()
	{
		CellStorageOnBxStoreMetrics cellStorageOnBxStoreMetrics = new CellStorageOnBxStoreMetrics();
		cellStorageOnBxStoreMetrics.AddFrom(this, copyNonNumericProperties: true);
		return cellStorageOnBxStoreMetrics;
	}

	public override object Clone()
	{
		return CloneMetrics();
	}

	public void AddFrom(CellStorageOnBxStoreMetrics source, bool copyNonNumericProperties = false)
	{
		checked
		{
			if (source != null)
			{
				DataElementSizes = source.DataElementSizes;
				ExtendedCoherencyOrphanedDataElements += source.ExtendedCoherencyOrphanedDataElements;
				ExtendedCoherencyOrphanedDataElementSizes = source.ExtendedCoherencyOrphanedDataElementSizes;
				if (!copyNonNumericProperties)
				{
					throw new InvalidOperationException("Cannot add metrics that contain non-numeric values");
				}
			}
		}
	}

	public void Subtract(CellStorageOnBxStoreMetrics source)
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
		table.AddRow("DataElementSizes", DataElementSizes);
		table.AddRow("ExtendedCoherencyOrphanedDataElements", ExtendedCoherencyOrphanedDataElements);
		table.AddRow("ExtendedCoherencyOrphanedDataElementSizes", ExtendedCoherencyOrphanedDataElementSizes);
	}
}
