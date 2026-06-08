using System;
using Cobalt.Base;

namespace Cobalt.AllMetrics;

public class CellStorageMetrics : Metrics
{
	public ArrayGuid? LastObservedSchemaId { get; set; }

	public override string DisplayName => "CellStorageMetrics";

	public CellStorageMetrics CloneMetrics()
	{
		CellStorageMetrics cellStorageMetrics = new CellStorageMetrics();
		cellStorageMetrics.AddFrom(this, copyNonNumericProperties: true);
		return cellStorageMetrics;
	}

	public override object Clone()
	{
		return CloneMetrics();
	}

	public void AddFrom(CellStorageMetrics source, bool copyNonNumericProperties = false)
	{
		if (source != null)
		{
			LastObservedSchemaId = source.LastObservedSchemaId;
			if (!copyNonNumericProperties)
			{
				throw new InvalidOperationException("Cannot add metrics that contain non-numeric values");
			}
		}
	}

	public void Subtract(CellStorageMetrics source)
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
		table.AddRow("LastObservedSchemaId", LastObservedSchemaId);
	}
}
