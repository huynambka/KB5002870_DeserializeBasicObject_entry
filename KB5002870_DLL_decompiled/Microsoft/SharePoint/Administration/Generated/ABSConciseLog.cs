using Cil;

namespace Microsoft.SharePoint.Administration.Generated;

internal class ABSConciseLog : BaseSlapiEvent
{
	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string PartitionKey { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public long GetBlobsElapsedTime { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public long WriteBlobsElapsedTime { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public long GetBlobsExecutionTime { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public long WriteBlobsExecutionTime { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public long GetBlobsCPUCycles { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public long WriteBlobsCPUCycles { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public long EncryptionTime { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public long EncryptionCycles { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public long DecryptionTime { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public long DecryptionCycles { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public int GetBlobsCount { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public int GetBlobsSuccessCount { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public int WriteBlobsCount { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public int WriteBlobsSuccessCount { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public long GetBlobsBytesSuccess { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public long WriteBlobsBytesSuccess { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public long TotalCancelledReadCount { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public long CancelledNearReadCount { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public long DeleteBlobsElapsedTime { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public long DeleteBlobsCount { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public long DeleteBlobsSuccessCount { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public long GetDeletedBlobsCount { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public int GetBlobGroupsCount { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public int GetBlobGroupsSuccessCount { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public int WriteBlobGroupsCount { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public int WriteBlobGroupsSuccessCount { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public long ApplySiteKeyForGetBlobExecutionTime { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public long ApplySiteKeyForWriteBlobExecutionTime { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public long SiteKeyConfigLoadTimeForGetBlob { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public long SiteKeyConfigLoadTimeForWriteBlob { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public long WriteFarBlobsExecutionTime { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public long GetBlobsAwaitTime { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public long WriteBlobsAwaitTime { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public long GetBlobsFirstByteTime { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public long WriteBlobsFirstByteTime { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public int ValidateBlobGroupsCount { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public int ValidateBlobGroupsSuccessCount { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public long ValidateBlobsElapsedTime { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public long DeleteBlobScheduledCount { get; private set; }

	public ABSConciseLog(SPLogEventUsageEntry entry)
		: base(entry)
	{
		if (entry.CustomProperties.TryGetValue("PartitionKey", out var value))
		{
			PartitionKey = value as string;
		}
		if (entry.CustomProperties.TryGetValue("GetBlobsElapsedTime", out value) && value is long)
		{
			GetBlobsElapsedTime = (long)value;
		}
		if (entry.CustomProperties.TryGetValue("WriteBlobsElapsedTime", out value) && value is long)
		{
			WriteBlobsElapsedTime = (long)value;
		}
		if (entry.CustomProperties.TryGetValue("GetBlobsExecutionTime", out value) && value is long)
		{
			GetBlobsExecutionTime = (long)value;
		}
		if (entry.CustomProperties.TryGetValue("WriteBlobsExecutionTime", out value) && value is long)
		{
			WriteBlobsExecutionTime = (long)value;
		}
		if (entry.CustomProperties.TryGetValue("GetBlobsCPUCycles", out value) && value is long)
		{
			GetBlobsCPUCycles = (long)value;
		}
		if (entry.CustomProperties.TryGetValue("WriteBlobsCPUCycles", out value) && value is long)
		{
			WriteBlobsCPUCycles = (long)value;
		}
		if (entry.CustomProperties.TryGetValue("EncryptionTime", out value) && value is long)
		{
			EncryptionTime = (long)value;
		}
		if (entry.CustomProperties.TryGetValue("EncryptionCycles", out value) && value is long)
		{
			EncryptionCycles = (long)value;
		}
		if (entry.CustomProperties.TryGetValue("DecryptionTime", out value) && value is long)
		{
			DecryptionTime = (long)value;
		}
		if (entry.CustomProperties.TryGetValue("DecryptionCycles", out value) && value is long)
		{
			DecryptionCycles = (long)value;
		}
		if (entry.CustomProperties.TryGetValue("GetBlobsCount", out value) && value is int)
		{
			GetBlobsCount = (int)value;
		}
		if (entry.CustomProperties.TryGetValue("GetBlobsSuccessCount", out value) && value is int)
		{
			GetBlobsSuccessCount = (int)value;
		}
		if (entry.CustomProperties.TryGetValue("WriteBlobsCount", out value) && value is int)
		{
			WriteBlobsCount = (int)value;
		}
		if (entry.CustomProperties.TryGetValue("WriteBlobsSuccessCount", out value) && value is int)
		{
			WriteBlobsSuccessCount = (int)value;
		}
		if (entry.CustomProperties.TryGetValue("GetBlobsBytesSuccess", out value) && value is long)
		{
			GetBlobsBytesSuccess = (long)value;
		}
		if (entry.CustomProperties.TryGetValue("WriteBlobsBytesSuccess", out value) && value is long)
		{
			WriteBlobsBytesSuccess = (long)value;
		}
		if (entry.CustomProperties.TryGetValue("TotalCancelledReadCount", out value) && value is long)
		{
			TotalCancelledReadCount = (long)value;
		}
		if (entry.CustomProperties.TryGetValue("CancelledNearReadCount", out value) && value is long)
		{
			CancelledNearReadCount = (long)value;
		}
		if (entry.CustomProperties.TryGetValue("DeleteBlobsElapsedTime", out value) && value is long)
		{
			DeleteBlobsElapsedTime = (long)value;
		}
		if (entry.CustomProperties.TryGetValue("DeleteBlobsCount", out value) && value is long)
		{
			DeleteBlobsCount = (long)value;
		}
		if (entry.CustomProperties.TryGetValue("DeleteBlobsSuccessCount", out value) && value is long)
		{
			DeleteBlobsSuccessCount = (long)value;
		}
		if (entry.CustomProperties.TryGetValue("GetDeletedBlobsCount", out value) && value is long)
		{
			GetDeletedBlobsCount = (long)value;
		}
		if (entry.CustomProperties.TryGetValue("GetBlobGroupsCount", out value) && value is int)
		{
			GetBlobGroupsCount = (int)value;
		}
		if (entry.CustomProperties.TryGetValue("GetBlobGroupsSuccessCount", out value) && value is int)
		{
			GetBlobGroupsSuccessCount = (int)value;
		}
		if (entry.CustomProperties.TryGetValue("WriteBlobGroupsCount", out value) && value is int)
		{
			WriteBlobGroupsCount = (int)value;
		}
		if (entry.CustomProperties.TryGetValue("WriteBlobGroupsSuccessCount", out value) && value is int)
		{
			WriteBlobGroupsSuccessCount = (int)value;
		}
		if (entry.CustomProperties.TryGetValue("ApplySiteKeyForGetBlobExecutionTime", out value) && value is long)
		{
			ApplySiteKeyForGetBlobExecutionTime = (long)value;
		}
		if (entry.CustomProperties.TryGetValue("ApplySiteKeyForWriteBlobExecutionTime", out value) && value is long)
		{
			ApplySiteKeyForWriteBlobExecutionTime = (long)value;
		}
		if (entry.CustomProperties.TryGetValue("SiteKeyConfigLoadTimeForGetBlob", out value) && value is long)
		{
			SiteKeyConfigLoadTimeForGetBlob = (long)value;
		}
		if (entry.CustomProperties.TryGetValue("SiteKeyConfigLoadTimeForWriteBlob", out value) && value is long)
		{
			SiteKeyConfigLoadTimeForWriteBlob = (long)value;
		}
		if (entry.CustomProperties.TryGetValue("WriteFarBlobsExecutionTime", out value) && value is long)
		{
			WriteFarBlobsExecutionTime = (long)value;
		}
		if (entry.CustomProperties.TryGetValue("GetBlobsAwaitTime", out value) && value is long)
		{
			GetBlobsAwaitTime = (long)value;
		}
		if (entry.CustomProperties.TryGetValue("WriteBlobsAwaitTime", out value) && value is long)
		{
			WriteBlobsAwaitTime = (long)value;
		}
		if (entry.CustomProperties.TryGetValue("GetBlobsFirstByteTime", out value) && value is long)
		{
			GetBlobsFirstByteTime = (long)value;
		}
		if (entry.CustomProperties.TryGetValue("WriteBlobsFirstByteTime", out value) && value is long)
		{
			WriteBlobsFirstByteTime = (long)value;
		}
		if (entry.CustomProperties.TryGetValue("ValidateBlobGroupsCount", out value) && value is int)
		{
			ValidateBlobGroupsCount = (int)value;
		}
		if (entry.CustomProperties.TryGetValue("ValidateBlobGroupsSuccessCount", out value) && value is int)
		{
			ValidateBlobGroupsSuccessCount = (int)value;
		}
		if (entry.CustomProperties.TryGetValue("ValidateBlobsElapsedTime", out value) && value is long)
		{
			ValidateBlobsElapsedTime = (long)value;
		}
		if (entry.CustomProperties.TryGetValue("DeleteBlobScheduledCount", out value) && value is long)
		{
			DeleteBlobScheduledCount = (long)value;
		}
	}
}
