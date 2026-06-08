namespace AbsBlobStore;

public enum MetricsType
{
	GetBlobsExecution,
	GetBlobsElapsed,
	WriteBlobsExecution,
	WriteBlobsElapsed,
	Encryption,
	Decryption,
	DeleteBlobsElapsed,
	GetSingleBlobMaxTime,
	WriteSingleBlobMaxTime,
	ApplySiteKeyForGetBlob,
	ApplySiteKeyForWriteBlob,
	SiteKeyConfigLoadForGetBlob,
	SiteKeyConfigLoadForWriteBlob,
	WriteFarBlobsExecutionTime,
	ValidateBlobsElapsed,
	GetBlobsAwaitTime,
	WriteBlobsAwaitTime,
	GetBlobsFirstByteTime,
	WriteBlobsFirstByteTime,
	Compression,
	Decompression,
	BlobsCacheMetrics
}
