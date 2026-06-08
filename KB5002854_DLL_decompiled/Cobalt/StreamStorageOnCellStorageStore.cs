using System;
using Cobalt.BlobStorage;

namespace Cobalt;

public class StreamStorageOnCellStorageStore : StreamStorageOnBlobStore
{
	private readonly CellStorageStore _cellStorageStore;

	private readonly FileType _fileType;

	private readonly string _filename;

	protected override FileType StoreFileType => _fileType;

	protected override string StoreFilename => _filename;

	public StreamStorageOnCellStorageStore(CellStorageStore cellStorageStore, FileType fileType = null, string filename = null, StreamStorageConfig config = null)
		: base(config)
	{
		_cellStorageStore = cellStorageStore;
		_fileType = fileType ?? FileType.UnknownFileType;
		_filename = filename;
	}

	protected override BxStore GetBxStore(FilePartitionId partitionId, bool nullIfPartitionNotSupported)
	{
		if (!_cellStorageStore.PartitionId.HasValue || _cellStorageStore.PartitionId == partitionId)
		{
			return _cellStorageStore.TheBxStore;
		}
		if (nullIfPartitionNotSupported)
		{
			return null;
		}
		throw new ErrorExceptionTag(23660557u, ErrorValue.InvalidStreamPath);
	}

	protected override BxStore GetEmptyOverrideBxStore(FilePartitionId partitionId, bool nullIfPartitionNotSupported)
	{
		throw new NotSupportedException();
	}

	protected override void OnBxStoreOperation()
	{
		base.OnBxStoreOperation();
		_cellStorageStore.InvalidateGraph();
	}
}
