using System;
using Cobalt;
using Cobalt.BlobStorage;
using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.FileStore
{
	// Token: 0x0200114F RID: 4431
	internal class SPStreamStorage : StreamStorageOnBlobStore
	{
		// Token: 0x0600B1B8 RID: 45496 RVA: 0x0047B290 File Offset: 0x00479490
		public static SPStreamStorage Create(DisposalEscrow disposal, SPFile targetFile, SPFileLevel? levelOverride)
		{
			SPWebService contentService = SPWebService.ContentService;
			ulong num = 0UL;
			StreamStorageConfig streamStorageConfig;
			if (contentService == null)
			{
				streamStorageConfig = StreamStorageConfig.Default;
			}
			else
			{
				streamStorageConfig = new StreamStorageConfig(new ulong?((ulong)((long)contentService.SPFileStoreSettings.AlternateStreamPrefetchSize)));
				num = (ulong)((long)contentService.SPFileStoreSettings.PreviewStreamsFlushGenerationNumber);
			}
			return new SPStreamStorage(targetFile, levelOverride, disposal, streamStorageConfig, num);
		}

		// Token: 0x0600B1B9 RID: 45497 RVA: 0x0047B2E5 File Offset: 0x004794E5
		private SPStreamStorage(SPFile targetFile, SPFileLevel? levelOverride, DisposalEscrow disposal, StreamStorageConfig config, ulong flushGenerationNumber)
			: base(config)
		{
			this._targetFile = targetFile;
			this._levelOverride = levelOverride;
			this._disposal = disposal;
			this._flushGenerationNumber = flushGenerationNumber;
		}

		// Token: 0x0600B1BA RID: 45498 RVA: 0x0047B30C File Offset: 0x0047950C
		protected override BxStore GetBxStore(FilePartitionId partitionId, bool nullIfPartitionNotSupported)
		{
			SPFileStreamManager spfileStreamManager = new SPFileStreamManager(this._targetFile.FileFragmentManager.GetFileFragmentPartition(partitionId.GuidId.ToString("D")).privateToByte(), this._targetFile.Web.Site.ContentDatabase.Id, null);
			this._disposal.Add(spfileStreamManager);
			SPFileStreamStore spfileStreamStore = spfileStreamManager.CreateStoreForDoc(this._targetFile, this._levelOverride);
			SPFileStreamHostBlobStore spfileStreamHostBlobStore = new SPFileStreamHostBlobStore(spfileStreamStore, this._disposal, null, null);
			if (partitionId == FilePartitionId.Preview)
			{
				return new BxStoreSelector(spfileStreamHostBlobStore, this._flushGenerationNumber, BxStoreSelectorStrategy.UseBtree, null, SPStreamStorage.BxStoreConfig);
			}
			return new BxStoreSelector(partitionId, spfileStreamHostBlobStore, this._flushGenerationNumber, null, SPStreamStorage.BxStoreConfig);
		}

		// Token: 0x0600B1BB RID: 45499 RVA: 0x0047B3D8 File Offset: 0x004795D8
		protected override BxStore GetEmptyOverrideBxStore(FilePartitionId partitionId, bool nullIfPartitionNotSupported)
		{
			SPFileStreamManager spfileStreamManager = new SPFileStreamManager(this._targetFile.FileFragmentManager.GetFileFragmentPartition(partitionId.GuidId.ToString("D")).privateToByte(), this._targetFile.Web.Site.ContentDatabase.Id, null);
			this._disposal.Add(spfileStreamManager);
			SPFileStreamStore spfileStreamStore = spfileStreamManager.CreateStoreForDoc(this._targetFile, this._levelOverride);
			HostBlobStoreEmptyOverride hostBlobStoreEmptyOverride = new HostBlobStoreEmptyOverride(new SPFileStreamHostBlobStore(spfileStreamStore, this._disposal, null, null));
			if (partitionId == FilePartitionId.Preview)
			{
				return new BxStoreSelector(hostBlobStoreEmptyOverride, this._flushGenerationNumber, BxStoreSelectorStrategy.UseBtree, null, SPStreamStorage.BxStoreConfig);
			}
			return new BxStoreSelector(partitionId, hostBlobStoreEmptyOverride, this._flushGenerationNumber, null, SPStreamStorage.BxStoreConfig);
		}

		// Token: 0x17003553 RID: 13651
		// (get) Token: 0x0600B1BC RID: 45500 RVA: 0x0047B4A8 File Offset: 0x004796A8
		protected override FileType StoreFileType
		{
			get
			{
				return FileType.GetFromFilename(this._targetFile.Name);
			}
		}

		// Token: 0x17003554 RID: 13652
		// (get) Token: 0x0600B1BD RID: 45501 RVA: 0x0047B4BA File Offset: 0x004796BA
		protected override string StoreFilename
		{
			get
			{
				return this._targetFile.Name;
			}
		}

		// Token: 0x0600B1BE RID: 45502 RVA: 0x0047B4C7 File Offset: 0x004796C7
		protected override InstrumentationScope CreateInstrumentationScope()
		{
			return new SPInstrumentationScope();
		}

		// Token: 0x0600B1BF RID: 45503 RVA: 0x0047B4D0 File Offset: 0x004796D0
		protected override void OnAddToOperationResult(StreamStorageOperationResult operationResult)
		{
			SPSupplementalInstrumentation spsupplementalInstrumentation = new SPSupplementalInstrumentation(this._targetFile, SPSupplementalInstrumentation.GetCurrentUserAgent(), this._levelOverride);
			if (operationResult != null)
			{
				operationResult.AddSupplementalInstrumentation(spsupplementalInstrumentation);
			}
		}

		// Token: 0x17003555 RID: 13653
		// (get) Token: 0x0600B1C0 RID: 45504 RVA: 0x0047B500 File Offset: 0x00479700
		private static BxStoreOnBlobStoreNew.Config BxStoreConfig
		{
			get
			{
				if (SPWebService.ContentService != null && SPWebService.ContentService.SPFileStoreSettings != null)
				{
					SPFileStoreSettings spfileStoreSettings = SPWebService.ContentService.SPFileStoreSettings;
					return new BxStoreOnBlobStoreNew.Config(new BPlusTreeConfig(spfileStoreSettings.BlobIndexBranchingFactor, spfileStoreSettings.BlobIndexKeySize, spfileStoreSettings.BlobIndexValueSize), BxStoreOnBlobStoreNew.Config.Default.DefaultIndexConfig);
				}
				return new BxStoreOnBlobStoreNew.Config(new BPlusTreeConfig(800, 24, 82), BxStoreOnBlobStoreNew.Config.Default.DefaultIndexConfig);
			}
		}

		// Token: 0x040065B8 RID: 26040
		private readonly SPFile _targetFile;

		// Token: 0x040065B9 RID: 26041
		private readonly SPFileLevel? _levelOverride;

		// Token: 0x040065BA RID: 26042
		private readonly DisposalEscrow _disposal;

		// Token: 0x040065BB RID: 26043
		private readonly ulong _flushGenerationNumber;
	}
}
