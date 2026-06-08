using System;
using Cobalt.BlobStorage;

namespace Cobalt;

public class StreamStorageOnHostBlobStore : StreamStorageOnBlobStore
{
	private readonly BxStore _contentBxStore;

	private readonly BxStore _previewBxStore;

	private readonly BxStore _durableMetadataBxStore;

	private readonly FileType _fileType;

	private readonly string _filename;

	protected override FileType StoreFileType => _fileType;

	protected override string StoreFilename => _filename;

	public StreamStorageOnHostBlobStore(HostBlobStore contentHostBlobStore = null, HostBlobStore previewHostBlobStore = null, HostBlobStore durableMetadataHostBlobStore = null, FileType fileType = null, string filename = null, StreamStorageConfig config = null, ulong flushGenerationNumber = 0uL)
		: base(config)
	{
		_contentBxStore = ((contentHostBlobStore != null) ? BxStoreOnBlobStore.Create(contentHostBlobStore) : null);
		_previewBxStore = ((previewHostBlobStore != null) ? new BxStoreSelector(FilePartitionId.Preview, previewHostBlobStore, flushGenerationNumber) : null);
		_durableMetadataBxStore = ((durableMetadataHostBlobStore != null) ? new BxStoreSelector(FilePartitionId.DurableMetadata, durableMetadataHostBlobStore, flushGenerationNumber) : null);
		_fileType = fileType ?? FileType.UnknownFileType;
		_filename = filename;
	}

	public StreamStorageOnHostBlobStore(BxStore contentBxStore = null, BxStore previewBxStore = null, BxStore durableMetadataBxStore = null, StreamStorageConfig config = null)
		: base(config)
	{
		_contentBxStore = contentBxStore;
		_previewBxStore = previewBxStore;
		_durableMetadataBxStore = durableMetadataBxStore;
	}

	protected override BxStore GetBxStore(FilePartitionId partitionId, bool nullIfPartitionNotSupported)
	{
		if (partitionId == FilePartitionId.Content && _contentBxStore != null)
		{
			return _contentBxStore;
		}
		if (partitionId == FilePartitionId.Preview && _previewBxStore != null)
		{
			return _previewBxStore;
		}
		if (partitionId == FilePartitionId.DurableMetadata && _durableMetadataBxStore != null)
		{
			return _durableMetadataBxStore;
		}
		if (nullIfPartitionNotSupported)
		{
			return null;
		}
		throw new ErrorExceptionTag(23660556u, ErrorValue.InvalidStreamPath);
	}

	protected override BxStore GetEmptyOverrideBxStore(FilePartitionId partitionId, bool nullIfPartitionNotSupported)
	{
		throw new NotSupportedException();
	}
}
