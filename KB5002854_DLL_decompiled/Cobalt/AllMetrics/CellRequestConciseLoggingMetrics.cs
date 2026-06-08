using System;
using Cobalt.Base;

namespace Cobalt.AllMetrics;

public class CellRequestConciseLoggingMetrics : Metrics
{
	public long RequestStreamSize { get; set; }

	public long ResponseStreamSize { get; set; }

	public bool WasPartialRequest { get; set; }

	public bool WasMultiSessionTransactionSupported { get; set; }

	public bool NoChanges { get; set; }

	public long? OldFileSize { get; set; }

	public long? NewFileSize { get; set; }

	public bool QueryChangesUsedGraphTraversal { get; set; }

	public ulong RepeatIntervalInSeconds { get; set; }

	public RoundtripClientScenario RoundtripClientScenario { get; set; }

	public ulong MrtId { get; set; }

	public ulong MrtSequenceNumber { get; set; }

	public bool? UpgradeSucceeded { get; set; }

	public double UpgradeDurationInMilliseconds { get; set; }

	public ulong RefactoredDataDownloaded { get; set; }

	public bool RefactoredDataContainsInflectionPoint { get; set; }

	public ulong ChainOptimizeDataRewritten { get; set; }

	public ulong ChainOptimizeDataOptimized { get; set; }

	public ulong InflectionPointDataRewritten { get; set; }

	public ulong InflectionPointDataOptimized { get; set; }

	public ulong AnalyzeInflectionPointInMilliseconds { get; set; }

	public ulong InflectionPointDurationInMilliseconds { get; set; }

	public int DataElementGraphNodeIterationCount { get; set; }

	public ThrottleReason ThrottlingReason { get; set; }

	public int DataElementsReturned { get; set; }

	public int DataElementsWithOnlyHashesReturned { get; set; }

	public int FileHashingBlobsRead { get; set; }

	public ulong FileHashingBlobBytesRead { get; set; }

	public long TimeSpentHashingFileInMilliseconds { get; set; }

	public int FileDataHashesComputed { get; set; }

	public ArrayGuid CoauthSessionID { get; set; }

	public int NumberOfEditors { get; set; }

	public override string DisplayName => "CellRequestConciseLoggingMetrics";

	public CellRequestConciseLoggingMetrics CloneMetrics()
	{
		CellRequestConciseLoggingMetrics cellRequestConciseLoggingMetrics = new CellRequestConciseLoggingMetrics();
		cellRequestConciseLoggingMetrics.AddFrom(this, copyNonNumericProperties: true);
		return cellRequestConciseLoggingMetrics;
	}

	public override object Clone()
	{
		return CloneMetrics();
	}

	public void AddFrom(CellRequestConciseLoggingMetrics source, bool copyNonNumericProperties = false)
	{
		checked
		{
			if (source != null)
			{
				RequestStreamSize += source.RequestStreamSize;
				ResponseStreamSize += source.ResponseStreamSize;
				WasPartialRequest = source.WasPartialRequest;
				WasMultiSessionTransactionSupported = source.WasMultiSessionTransactionSupported;
				NoChanges = source.NoChanges;
				if (OldFileSize.HasValue && source.OldFileSize.HasValue)
				{
					OldFileSize += source.OldFileSize;
				}
				else if (source.OldFileSize.HasValue)
				{
					OldFileSize = source.OldFileSize;
				}
				if (NewFileSize.HasValue && source.NewFileSize.HasValue)
				{
					NewFileSize += source.NewFileSize;
				}
				else if (source.NewFileSize.HasValue)
				{
					NewFileSize = source.NewFileSize;
				}
				QueryChangesUsedGraphTraversal = source.QueryChangesUsedGraphTraversal;
				RepeatIntervalInSeconds += source.RepeatIntervalInSeconds;
				RoundtripClientScenario = source.RoundtripClientScenario;
				MrtId += source.MrtId;
				MrtSequenceNumber += source.MrtSequenceNumber;
				UpgradeSucceeded = source.UpgradeSucceeded;
				UpgradeDurationInMilliseconds += source.UpgradeDurationInMilliseconds;
				RefactoredDataDownloaded += source.RefactoredDataDownloaded;
				RefactoredDataContainsInflectionPoint = source.RefactoredDataContainsInflectionPoint;
				ChainOptimizeDataRewritten += source.ChainOptimizeDataRewritten;
				ChainOptimizeDataOptimized += source.ChainOptimizeDataOptimized;
				InflectionPointDataRewritten += source.InflectionPointDataRewritten;
				InflectionPointDataOptimized += source.InflectionPointDataOptimized;
				AnalyzeInflectionPointInMilliseconds += source.AnalyzeInflectionPointInMilliseconds;
				InflectionPointDurationInMilliseconds += source.InflectionPointDurationInMilliseconds;
				DataElementGraphNodeIterationCount += source.DataElementGraphNodeIterationCount;
				ThrottlingReason = source.ThrottlingReason;
				DataElementsReturned += source.DataElementsReturned;
				DataElementsWithOnlyHashesReturned += source.DataElementsWithOnlyHashesReturned;
				FileHashingBlobsRead += source.FileHashingBlobsRead;
				FileHashingBlobBytesRead += source.FileHashingBlobBytesRead;
				TimeSpentHashingFileInMilliseconds += source.TimeSpentHashingFileInMilliseconds;
				FileDataHashesComputed += source.FileDataHashesComputed;
				CoauthSessionID = source.CoauthSessionID;
				NumberOfEditors += source.NumberOfEditors;
				if (!copyNonNumericProperties)
				{
					throw new InvalidOperationException("Cannot add metrics that contain non-numeric values");
				}
			}
		}
	}

	public void Subtract(CellRequestConciseLoggingMetrics source)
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
		table.AddRow("RequestStreamSize", RequestStreamSize);
		table.AddRow("ResponseStreamSize", ResponseStreamSize);
		table.AddRow("WasPartialRequest", WasPartialRequest);
		table.AddRow("WasMultiSessionTransactionSupported", WasMultiSessionTransactionSupported);
		table.AddRow("NoChanges", NoChanges);
		table.AddRow("OldFileSize", OldFileSize);
		table.AddRow("NewFileSize", NewFileSize);
		table.AddRow("QueryChangesUsedGraphTraversal", QueryChangesUsedGraphTraversal);
		table.AddRow("RepeatIntervalInSeconds", RepeatIntervalInSeconds);
		table.AddRow("RoundtripClientScenario", RoundtripClientScenario);
		table.AddRow("MrtId", MrtId);
		table.AddRow("MrtSequenceNumber", MrtSequenceNumber);
		table.AddRow("UpgradeSucceeded", UpgradeSucceeded);
		table.AddRow("UpgradeDurationInMilliseconds", UpgradeDurationInMilliseconds);
		table.AddRow("RefactoredDataDownloaded", RefactoredDataDownloaded);
		table.AddRow("RefactoredDataContainsInflectionPoint", RefactoredDataContainsInflectionPoint);
		table.AddRow("ChainOptimizeDataRewritten", ChainOptimizeDataRewritten);
		table.AddRow("ChainOptimizeDataOptimized", ChainOptimizeDataOptimized);
		table.AddRow("InflectionPointDataRewritten", InflectionPointDataRewritten);
		table.AddRow("InflectionPointDataOptimized", InflectionPointDataOptimized);
		table.AddRow("AnalyzeInflectionPointInMilliseconds", AnalyzeInflectionPointInMilliseconds);
		table.AddRow("InflectionPointDurationInMilliseconds", InflectionPointDurationInMilliseconds);
		table.AddRow("DataElementGraphNodeIterationCount", DataElementGraphNodeIterationCount);
		table.AddRow("ThrottlingReason", ThrottlingReason);
		table.AddRow("DataElementsReturned", DataElementsReturned);
		table.AddRow("DataElementsWithOnlyHashesReturned", DataElementsWithOnlyHashesReturned);
		table.AddRow("FileHashingBlobsRead", FileHashingBlobsRead);
		table.AddRow("FileHashingBlobBytesRead", FileHashingBlobBytesRead);
		table.AddRow("TimeSpentHashingFileInMilliseconds", TimeSpentHashingFileInMilliseconds);
		table.AddRow("FileDataHashesComputed", FileDataHashesComputed);
		table.AddRow("CoauthSessionID", CoauthSessionID);
		table.AddRow("NumberOfEditors", NumberOfEditors);
	}
}
