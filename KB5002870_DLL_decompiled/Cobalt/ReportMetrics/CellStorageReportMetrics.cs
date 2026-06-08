using System;

namespace Cobalt.ReportMetrics;

public class CellStorageReportMetrics : Metrics
{
	public int DataElementCount { get; set; }

	public Values<long, ValuesUnits.Bytes> DataElementSizes { get; set; }

	public int StorageManifestCount { get; set; }

	public int CellManifestCount { get; set; }

	public int RevisionManifestCount { get; set; }

	public int ObjectGroupCount { get; set; }

	public int ObjectDataBlobCount { get; set; }

	public int UniqueObjectIds { get; set; }

	public int UniqueCellIds { get; set; }

	public int TotalObjectRefs { get; set; }

	public int TotalCellRefs { get; set; }

	public override string DisplayName => "CellStorageReportMetrics";

	public CellStorageReportMetrics()
	{
		DataElementSizes = new Values<long, ValuesUnits.Bytes>();
	}

	public CellStorageReportMetrics CloneMetrics()
	{
		CellStorageReportMetrics cellStorageReportMetrics = new CellStorageReportMetrics();
		cellStorageReportMetrics.AddFrom(this, copyNonNumericProperties: true);
		return cellStorageReportMetrics;
	}

	public override object Clone()
	{
		return CloneMetrics();
	}

	public void AddFrom(CellStorageReportMetrics source, bool copyNonNumericProperties = false)
	{
		checked
		{
			if (source != null)
			{
				DataElementCount += source.DataElementCount;
				DataElementSizes = source.DataElementSizes;
				StorageManifestCount += source.StorageManifestCount;
				CellManifestCount += source.CellManifestCount;
				RevisionManifestCount += source.RevisionManifestCount;
				ObjectGroupCount += source.ObjectGroupCount;
				ObjectDataBlobCount += source.ObjectDataBlobCount;
				UniqueObjectIds += source.UniqueObjectIds;
				UniqueCellIds += source.UniqueCellIds;
				TotalObjectRefs += source.TotalObjectRefs;
				TotalCellRefs += source.TotalCellRefs;
				if (!copyNonNumericProperties)
				{
					throw new InvalidOperationException("Cannot add metrics that contain non-numeric values");
				}
			}
		}
	}

	public void Subtract(CellStorageReportMetrics source)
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
		table.AddRow("DataElementCount", DataElementCount);
		table.AddRow("DataElementSizes", DataElementSizes);
		table.AddRow("StorageManifestCount", StorageManifestCount);
		table.AddRow("CellManifestCount", CellManifestCount);
		table.AddRow("RevisionManifestCount", RevisionManifestCount);
		table.AddRow("ObjectGroupCount", ObjectGroupCount);
		table.AddRow("ObjectDataBlobCount", ObjectDataBlobCount);
		table.AddRow("UniqueObjectIds", UniqueObjectIds);
		table.AddRow("UniqueCellIds", UniqueCellIds);
		table.AddRow("TotalObjectRefs", TotalObjectRefs);
		table.AddRow("TotalCellRefs", TotalCellRefs);
	}
}
