using Cobalt;
using Cobalt.BlobStorage;
using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.FileStore;

internal class SPStreamStorage : StreamStorageOnBlobStore
{
	private readonly SPFile _targetFile;

	private readonly SPFileLevel? _levelOverride;

	private readonly DisposalEscrow _disposal;

	private readonly ulong _flushGenerationNumber;

	protected override FileType StoreFileType => FileType.GetFromFilename(_targetFile.Name);

	protected override string StoreFilename => _targetFile.Name;

	private static BxStoreOnBlobStoreNew.Config BxStoreConfig
	{
		get
		{
			if (SPWebService.ContentService != null && SPWebService.ContentService.SPFileStoreSettings != null)
			{
				SPFileStoreSettings sPFileStoreSettings = SPWebService.ContentService.SPFileStoreSettings;
				return new BxStoreOnBlobStoreNew.Config(new BPlusTreeConfig(sPFileStoreSettings.BlobIndexBranchingFactor, sPFileStoreSettings.BlobIndexKeySize, sPFileStoreSettings.BlobIndexValueSize), BxStoreOnBlobStoreNew.Config.Default.DefaultIndexConfig);
			}
			return new BxStoreOnBlobStoreNew.Config(new BPlusTreeConfig(800, 24, 82), BxStoreOnBlobStoreNew.Config.Default.DefaultIndexConfig);
		}
	}

	public static SPStreamStorage Create(DisposalEscrow disposal, SPFile targetFile, SPFileLevel? levelOverride)
	{
		SPWebService contentService = SPWebService.ContentService;
		ulong flushGenerationNumber = 0uL;
		StreamStorageConfig config;
		if (contentService == null)
		{
			config = StreamStorageConfig.Default;
		}
		else
		{
			config = new StreamStorageConfig((ulong)contentService.SPFileStoreSettings.AlternateStreamPrefetchSize);
			flushGenerationNumber = (ulong)contentService.SPFileStoreSettings.PreviewStreamsFlushGenerationNumber;
		}
		return new SPStreamStorage(targetFile, levelOverride, disposal, config, flushGenerationNumber);
	}

	private SPStreamStorage(SPFile targetFile, SPFileLevel? levelOverride, DisposalEscrow disposal, StreamStorageConfig config, ulong flushGenerationNumber)
		: base(config)
	{
		_targetFile = targetFile;
		_levelOverride = levelOverride;
		_disposal = disposal;
		_flushGenerationNumber = flushGenerationNumber;
	}

	protected override BxStore GetBxStore(FilePartitionId partitionId, bool nullIfPartitionNotSupported)
	{
		SPFileStreamManager sPFileStreamManager = new SPFileStreamManager(_targetFile.FileFragmentManager.GetFileFragmentPartition(partitionId.GuidId.ToString("D")).privateToByte(), _targetFile.Web.Site.ContentDatabase.Id);
		_disposal.Add(sPFileStreamManager);
		SPFileStreamStore spFileStreamStore = sPFileStreamManager.CreateStoreForDoc(_targetFile, _levelOverride);
		SPFileStreamHostBlobStore hostBlobStore = new SPFileStreamHostBlobStore(spFileStreamStore, _disposal);
		if (partitionId == FilePartitionId.Preview)
		{
			return new BxStoreSelector(hostBlobStore, _flushGenerationNumber, BxStoreSelectorStrategy.UseBtree, null, BxStoreConfig);
		}
		return new BxStoreSelector(partitionId, hostBlobStore, _flushGenerationNumber, null, BxStoreConfig);
	}

	protected override BxStore GetEmptyOverrideBxStore(FilePartitionId partitionId, bool nullIfPartitionNotSupported)
	{
		SPFileStreamManager sPFileStreamManager = new SPFileStreamManager(_targetFile.FileFragmentManager.GetFileFragmentPartition(partitionId.GuidId.ToString("D")).privateToByte(), _targetFile.Web.Site.ContentDatabase.Id);
		_disposal.Add(sPFileStreamManager);
		SPFileStreamStore spFileStreamStore = sPFileStreamManager.CreateStoreForDoc(_targetFile, _levelOverride);
		HostBlobStoreEmptyOverride hostBlobStore = new HostBlobStoreEmptyOverride(new SPFileStreamHostBlobStore(spFileStreamStore, _disposal));
		if (partitionId == FilePartitionId.Preview)
		{
			return new BxStoreSelector(hostBlobStore, _flushGenerationNumber, BxStoreSelectorStrategy.UseBtree, null, BxStoreConfig);
		}
		return new BxStoreSelector(partitionId, hostBlobStore, _flushGenerationNumber, null, BxStoreConfig);
	}

	protected override InstrumentationScope CreateInstrumentationScope()
	{
		return new SPInstrumentationScope();
	}

	protected override void OnAddToOperationResult(StreamStorageOperationResult operationResult)
	{
		SPSupplementalInstrumentation obj = new SPSupplementalInstrumentation(_targetFile, SPSupplementalInstrumentation.GetCurrentUserAgent(), _levelOverride);
		operationResult?.AddSupplementalInstrumentation(obj);
	}
}
