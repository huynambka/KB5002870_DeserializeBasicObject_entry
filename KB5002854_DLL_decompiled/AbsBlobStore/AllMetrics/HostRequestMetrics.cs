using System;
using System.Collections.Concurrent;

namespace AbsBlobStore.AllMetrics;

public class HostRequestMetrics : Metrics
{
	public string PartitionKey;

	public long GetBlobsElapsedTime;

	public long WriteBlobsElapsedTime;

	public long GetBlobsExecutionTime;

	public long WriteBlobsExecutionTime;

	public long GetBlobsCPUCycles;

	public long WriteBlobsCPUCycles;

	public long EncryptionTime;

	public long EncryptionCycles;

	public long DecryptionTime;

	public long DecryptionCycles;

	public int GetBlobsCount;

	public int GetBlobsSuccessCount;

	public long GetBytesSavedByCompression;

	public long CompressionTime;

	public long DecompressionTime;

	public int WriteBlobsCount;

	public int WriteBlobsSuccessCount;

	public long GetBlobsBytesSuccess;

	public long WriteBlobsBytesSuccess;

	public long TotalCancelledReadCount;

	public long CancelledNearReadCount;

	public long DeleteBlobsElapsedTime;

	public long DeleteBlobsCount;

	public long DeleteBlobsSuccessCount;

	public long GetDeletedBlobsCount;

	public long IncrementalDeletedBlobsReadCount;

	public long DeleteBlobScheduledCount;

	public int GetBlobGroupsCount;

	public int GetBlobGroupsSuccessCount;

	public int WriteBlobGroupsCount;

	public int WriteBlobGroupsSuccessCount;

	public long ApplySiteKeyForGetBlobExecutionTime;

	public long ApplySiteKeyForWriteBlobExecutionTime;

	public long SiteKeyConfigLoadTimeForGetBlob;

	public long SiteKeyConfigLoadTimeForWriteBlob;

	public long WriteFarBlobsExecutionTime;

	public int ValidateBlobGroupsCount;

	public int ValidateBlobGroupsSuccessCount;

	public long ValidateBlobsElapsedTime;

	public long GetBlobsAwaitTime;

	public long WriteBlobsAwaitTime;

	public long GetBlobsFirstByteTime;

	public long WriteBlobsFirstByteTime;

	public long WriteConsistencyCheckCount;

	public ConcurrentDictionary<string, AbsBlobsCacheTimer.AbsBlobsCacheMetrics> BlobsCacheMetrics;

	public override string DisplayName => "HostRequest";

	public override string ShortDisplayName => "HR";

	public override Metrics CloneMetrics()
	{
		HostRequestMetrics hostRequestMetrics = new HostRequestMetrics();
		hostRequestMetrics.PartitionKey = PartitionKey;
		hostRequestMetrics.GetBlobsElapsedTime = GetBlobsElapsedTime;
		hostRequestMetrics.WriteBlobsElapsedTime = WriteBlobsElapsedTime;
		hostRequestMetrics.GetBlobsExecutionTime = GetBlobsExecutionTime;
		hostRequestMetrics.WriteBlobsExecutionTime = WriteBlobsExecutionTime;
		hostRequestMetrics.GetBlobsCPUCycles = GetBlobsCPUCycles;
		hostRequestMetrics.WriteBlobsCPUCycles = WriteBlobsCPUCycles;
		hostRequestMetrics.EncryptionTime = EncryptionTime;
		hostRequestMetrics.EncryptionCycles = EncryptionCycles;
		hostRequestMetrics.DecryptionTime = DecryptionTime;
		hostRequestMetrics.DecryptionCycles = DecryptionCycles;
		hostRequestMetrics.GetBlobsCount = GetBlobsCount;
		hostRequestMetrics.GetBlobsSuccessCount = GetBlobsSuccessCount;
		hostRequestMetrics.GetBytesSavedByCompression = GetBytesSavedByCompression;
		hostRequestMetrics.CompressionTime = CompressionTime;
		hostRequestMetrics.DecompressionTime = DecompressionTime;
		hostRequestMetrics.WriteBlobsCount = WriteBlobsCount;
		hostRequestMetrics.WriteBlobsSuccessCount = WriteBlobsSuccessCount;
		hostRequestMetrics.GetBlobsBytesSuccess = GetBlobsBytesSuccess;
		hostRequestMetrics.WriteBlobsBytesSuccess = WriteBlobsBytesSuccess;
		hostRequestMetrics.TotalCancelledReadCount = TotalCancelledReadCount;
		hostRequestMetrics.CancelledNearReadCount = CancelledNearReadCount;
		hostRequestMetrics.DeleteBlobsElapsedTime = DeleteBlobsElapsedTime;
		hostRequestMetrics.DeleteBlobsCount = DeleteBlobsCount;
		hostRequestMetrics.DeleteBlobsSuccessCount = DeleteBlobsSuccessCount;
		hostRequestMetrics.GetDeletedBlobsCount = GetDeletedBlobsCount;
		hostRequestMetrics.IncrementalDeletedBlobsReadCount = IncrementalDeletedBlobsReadCount;
		hostRequestMetrics.DeleteBlobScheduledCount = DeleteBlobScheduledCount;
		hostRequestMetrics.GetBlobGroupsCount = GetBlobGroupsCount;
		hostRequestMetrics.GetBlobGroupsSuccessCount = GetBlobGroupsSuccessCount;
		hostRequestMetrics.WriteBlobGroupsCount = WriteBlobGroupsCount;
		hostRequestMetrics.WriteBlobGroupsSuccessCount = WriteBlobGroupsSuccessCount;
		hostRequestMetrics.ApplySiteKeyForGetBlobExecutionTime = ApplySiteKeyForGetBlobExecutionTime;
		hostRequestMetrics.ApplySiteKeyForWriteBlobExecutionTime = ApplySiteKeyForWriteBlobExecutionTime;
		hostRequestMetrics.SiteKeyConfigLoadTimeForGetBlob = SiteKeyConfigLoadTimeForGetBlob;
		hostRequestMetrics.SiteKeyConfigLoadTimeForWriteBlob = SiteKeyConfigLoadTimeForWriteBlob;
		hostRequestMetrics.WriteFarBlobsExecutionTime = WriteFarBlobsExecutionTime;
		hostRequestMetrics.ValidateBlobGroupsCount = ValidateBlobGroupsCount;
		hostRequestMetrics.ValidateBlobGroupsSuccessCount = ValidateBlobGroupsSuccessCount;
		hostRequestMetrics.ValidateBlobsElapsedTime = ValidateBlobsElapsedTime;
		hostRequestMetrics.GetBlobsAwaitTime = GetBlobsAwaitTime;
		hostRequestMetrics.WriteBlobsAwaitTime = WriteBlobsAwaitTime;
		hostRequestMetrics.GetBlobsFirstByteTime = GetBlobsFirstByteTime;
		hostRequestMetrics.WriteBlobsFirstByteTime = WriteBlobsFirstByteTime;
		hostRequestMetrics.WriteConsistencyCheckCount = WriteConsistencyCheckCount;
		hostRequestMetrics.BlobsCacheMetrics = BlobsCacheMetrics;
		return hostRequestMetrics;
	}

	public override void MergeFrom(Metrics sourceMetrics)
	{
		throw new InvalidOperationException("Cannot add non-metric values");
	}

	public override void Subtract(Metrics sourceMetrics)
	{
		throw new InvalidOperationException("Cannot add non-metric values");
	}

	public override object ToDiagnosticDump()
	{
		DiagnosticDumpTable diagnosticDumpTable = new DiagnosticDumpTable("Metric", "Value");
		diagnosticDumpTable.AddRow("PartitionKey", PartitionKey);
		if (GetBlobsElapsedTime != 0)
		{
			diagnosticDumpTable.AddRow("GetBlobsElapsedTime", GetBlobsElapsedTime);
		}
		if (WriteBlobsElapsedTime != 0)
		{
			diagnosticDumpTable.AddRow("WriteBlobsElapsedTime", WriteBlobsElapsedTime);
		}
		if (GetBlobsExecutionTime != 0)
		{
			diagnosticDumpTable.AddRow("GetBlobsExecutionTime", GetBlobsExecutionTime);
		}
		if (WriteBlobsExecutionTime != 0)
		{
			diagnosticDumpTable.AddRow("WriteBlobsExecutionTime", WriteBlobsExecutionTime);
		}
		if (GetBlobsCPUCycles != 0)
		{
			diagnosticDumpTable.AddRow("GetBlobsCPUCycles", GetBlobsCPUCycles);
		}
		if (WriteBlobsCPUCycles != 0)
		{
			diagnosticDumpTable.AddRow("WriteBlobsCPUCycles", WriteBlobsCPUCycles);
		}
		if (EncryptionTime != 0)
		{
			diagnosticDumpTable.AddRow("EncryptionTime", EncryptionTime);
		}
		if (EncryptionCycles != 0)
		{
			diagnosticDumpTable.AddRow("EncryptionCycles", EncryptionCycles);
		}
		if (DecryptionTime != 0)
		{
			diagnosticDumpTable.AddRow("DecryptionTime", DecryptionTime);
		}
		if (DecryptionCycles != 0)
		{
			diagnosticDumpTable.AddRow("DecryptionCycles", DecryptionCycles);
		}
		if (GetBlobsCount != 0)
		{
			diagnosticDumpTable.AddRow("GetBlobsCount", GetBlobsCount);
		}
		if (GetBlobsSuccessCount != 0)
		{
			diagnosticDumpTable.AddRow("GetBlobsSuccessCount", GetBlobsSuccessCount);
		}
		if (GetBytesSavedByCompression != 0)
		{
			diagnosticDumpTable.AddRow("GetBytesSavedByCompression", GetBytesSavedByCompression);
		}
		if (CompressionTime != 0)
		{
			diagnosticDumpTable.AddRow("CompressionTime", CompressionTime);
		}
		if (DecompressionTime != 0)
		{
			diagnosticDumpTable.AddRow("DecompressionTime", DecompressionTime);
		}
		if (WriteBlobsCount != 0)
		{
			diagnosticDumpTable.AddRow("WriteBlobsCount", WriteBlobsCount);
		}
		if (WriteBlobsSuccessCount != 0)
		{
			diagnosticDumpTable.AddRow("WriteBlobsSuccessCount", WriteBlobsSuccessCount);
		}
		if (GetBlobsBytesSuccess != 0)
		{
			diagnosticDumpTable.AddRow("GetBlobsBytesSuccess", GetBlobsBytesSuccess);
		}
		if (WriteBlobsBytesSuccess != 0)
		{
			diagnosticDumpTable.AddRow("WriteBlobsBytesSuccess", WriteBlobsBytesSuccess);
		}
		if (TotalCancelledReadCount != 0)
		{
			diagnosticDumpTable.AddRow("TotalCancelledReadCount", TotalCancelledReadCount);
		}
		if (CancelledNearReadCount != 0)
		{
			diagnosticDumpTable.AddRow("CancelledNearReadCount", CancelledNearReadCount);
		}
		if (DeleteBlobsElapsedTime != 0)
		{
			diagnosticDumpTable.AddRow("DeleteBlobsElapsedTime", DeleteBlobsElapsedTime);
		}
		if (DeleteBlobsCount != 0)
		{
			diagnosticDumpTable.AddRow("DeleteBlobsCount", DeleteBlobsCount);
		}
		if (DeleteBlobsSuccessCount != 0)
		{
			diagnosticDumpTable.AddRow("DeleteBlobsSuccessCount", DeleteBlobsSuccessCount);
		}
		if (GetDeletedBlobsCount != 0)
		{
			diagnosticDumpTable.AddRow("GetDeletedBlobsCount", GetDeletedBlobsCount);
		}
		if (IncrementalDeletedBlobsReadCount != 0)
		{
			diagnosticDumpTable.AddRow("IncrementalDeletedBlobsReadCount", IncrementalDeletedBlobsReadCount);
		}
		if (DeleteBlobScheduledCount != 0)
		{
			diagnosticDumpTable.AddRow("DeleteBlobScheduledCount", DeleteBlobScheduledCount);
		}
		if (GetBlobGroupsCount != 0)
		{
			diagnosticDumpTable.AddRow("GetBlobGroupsCount", GetBlobGroupsCount);
		}
		if (GetBlobGroupsSuccessCount != 0)
		{
			diagnosticDumpTable.AddRow("GetBlobGroupsSuccessCount", GetBlobGroupsSuccessCount);
		}
		if (WriteBlobGroupsCount != 0)
		{
			diagnosticDumpTable.AddRow("WriteBlobGroupsCount", WriteBlobGroupsCount);
		}
		if (WriteBlobGroupsSuccessCount != 0)
		{
			diagnosticDumpTable.AddRow("WriteBlobGroupsSuccessCount", WriteBlobGroupsSuccessCount);
		}
		if (ApplySiteKeyForGetBlobExecutionTime != 0)
		{
			diagnosticDumpTable.AddRow("ApplySiteKeyForGetBlobExecutionTime", ApplySiteKeyForGetBlobExecutionTime);
		}
		if (ApplySiteKeyForWriteBlobExecutionTime != 0)
		{
			diagnosticDumpTable.AddRow("ApplySiteKeyForWriteBlobExecutionTime", ApplySiteKeyForWriteBlobExecutionTime);
		}
		if (SiteKeyConfigLoadTimeForGetBlob != 0)
		{
			diagnosticDumpTable.AddRow("SiteKeyConfigLoadTimeForGetBlob", SiteKeyConfigLoadTimeForGetBlob);
		}
		if (SiteKeyConfigLoadTimeForWriteBlob != 0)
		{
			diagnosticDumpTable.AddRow("SiteKeyConfigLoadTimeForWriteBlob", SiteKeyConfigLoadTimeForWriteBlob);
		}
		if (WriteFarBlobsExecutionTime != 0)
		{
			diagnosticDumpTable.AddRow("WriteFarBlobsExecutionTime", WriteFarBlobsExecutionTime);
		}
		if (ValidateBlobGroupsCount != 0)
		{
			diagnosticDumpTable.AddRow("ValidateBlobGroupsCount", ValidateBlobGroupsCount);
		}
		if (ValidateBlobGroupsSuccessCount != 0)
		{
			diagnosticDumpTable.AddRow("ValidateBlobGroupsSuccessCount", ValidateBlobGroupsSuccessCount);
		}
		if (ValidateBlobsElapsedTime != 0)
		{
			diagnosticDumpTable.AddRow("ValidateBlobsElapsedTime", ValidateBlobsElapsedTime);
		}
		if (GetBlobsAwaitTime != 0)
		{
			diagnosticDumpTable.AddRow("GetBlobsAwaitTime", GetBlobsAwaitTime);
		}
		if (WriteBlobsAwaitTime != 0)
		{
			diagnosticDumpTable.AddRow("WriteBlobsAwaitTime", WriteBlobsAwaitTime);
		}
		if (GetBlobsFirstByteTime != 0)
		{
			diagnosticDumpTable.AddRow("GetBlobsFirstByteTime", GetBlobsFirstByteTime);
		}
		if (WriteBlobsFirstByteTime != 0)
		{
			diagnosticDumpTable.AddRow("WriteBlobsFirstByteTime", WriteBlobsFirstByteTime);
		}
		if (WriteConsistencyCheckCount != 0)
		{
			diagnosticDumpTable.AddRow("WriteConsistencyCheckCount", WriteConsistencyCheckCount);
		}
		diagnosticDumpTable.AddRow("BlobsCacheMetrics", BlobsCacheMetrics);
		return diagnosticDumpTable;
	}
}
