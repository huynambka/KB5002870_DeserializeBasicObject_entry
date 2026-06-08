using System;
using System.Globalization;
using System.Linq;
using System.Runtime.InteropServices;
using Cobalt;
using Cobalt.AllMetrics;
using Cobalt.BlobStorage;
using Cobalt.PerformanceTracing;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.CoordinatedStreamBuffer;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.FileStore;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint
{
	// Token: 0x0200146B RID: 5227
	internal static class IntegrationUtils
	{
		// Token: 0x0600D32E RID: 54062 RVA: 0x0053D740 File Offset: 0x0053B940
		internal static void ConfigureCobaltFilePartition(CobaltFilePartition cobaltFilePartition, HostBlobStore hostBlobStore, BlobStore mrtStore, CobaltFilePartition.Schema schema, bool newFile, Guid newDocId, bool? cellSchemaIsGenericFdaHint = null, CellStorageConfig.AllocateHashesDelegate allocateHashesDelegate = null, CobaltFilePartition.FileDataExclusion fileDataExclusion = CobaltFilePartition.FileDataExclusion.NoExclusion, bool useWaterlineGuidForSerialNumberKnowledge = false, bool computeDataHashes = false, DataHashingMetrics metrics = null, HostMetadataStore metadataStore = null)
		{
			cobaltFilePartition.Configure(null, hostBlobStore, mrtStore, schema, newFile, cellSchemaIsGenericFdaHint, IntegrationUtils.GetCellStorageConfig(hostBlobStore, allocateHashesDelegate, newDocId, useWaterlineGuidForSerialNumberKnowledge, false, false, computeDataHashes), fileDataExclusion, metrics, metadataStore, IntegrationUtils.GetStreamStorageConfig());
		}

		// Token: 0x0600D32F RID: 54063 RVA: 0x0053D784 File Offset: 0x0053B984
		internal static void ConfigureCobaltFilePartition(SPCobaltFilePartitionPullCommitWrapper cobaltFilePartition, HostBlobStore hostBlobStore, IHostBlobStoreUpdateCallback callback, BlobStore mrtStore, CobaltFilePartition.Schema schema, bool newFile, Guid newDocId, bool? cellSchemaIsGenericFdaHint = null, CellStorageConfig.AllocateHashesDelegate allocateHashesDelegate = null, CobaltFilePartition.FileDataExclusion fileDataExclusion = CobaltFilePartition.FileDataExclusion.NoExclusion, object safeToReturnUpdatedWaterlinesForPutChanges = null, bool notPersistChangeToMainStore = false, bool computeDataHashes = false, DataHashingMetrics metrics = null, HostMetadataStore metadataStore = null)
		{
			cobaltFilePartition.Configure(null, hostBlobStore, mrtStore, schema, newFile, cellSchemaIsGenericFdaHint, IntegrationUtils.GetCellStorageConfig(hostBlobStore, allocateHashesDelegate, newDocId, null, false, notPersistChangeToMainStore, computeDataHashes), fileDataExclusion, metrics, metadataStore, IntegrationUtils.GetStreamStorageConfig());
			cobaltFilePartition.Callback = callback;
		}

		// Token: 0x0600D330 RID: 54064 RVA: 0x0053D7CC File Offset: 0x0053B9CC
		internal static StreamStorageConfig GetStreamStorageConfig()
		{
			SPWebService contentService = SPWebService.ContentService;
			if (contentService == null)
			{
				return StreamStorageConfig.Default;
			}
			return new StreamStorageConfig(new ulong?((ulong)((long)contentService.SPFileStoreSettings.StreamPrefetchSize)));
		}

		// Token: 0x0600D331 RID: 54065 RVA: 0x0053D810 File Offset: 0x0053BA10
		internal static CellStorageConfig GetCellStorageConfig(HostBlobStore store, CellStorageConfig.AllocateHashesDelegate allocateHashesDelegate, Guid newDocId, object safeToReturnUpdatedWaterlinesForPutChanges = null, bool useWaterlineGuidForSerialNumberKnowledge = false, bool notPersistChangeToMainStore = false, bool computeDataHashes = false)
		{
			SPHostBlobStore sphostBlobStore = store as SPHostBlobStore;
			Guid guid = ((sphostBlobStore == null || sphostBlobStore.NewFile) ? newDocId : sphostBlobStore.DocumentId);
			CellStorageConfig cellStorageConfig = new CellStorageConfig();
			cellStorageConfig.StoreFragmentSize = 1048576UL;
			cellStorageConfig.WaterlineGuid = new Guid((from b in guid.ToByteArray()
				select b ^ byte.MaxValue).ToArray<byte>());
			cellStorageConfig.AllocateHashes = allocateHashesDelegate;
			cellStorageConfig.UseWaterlineGuidForSerialNumberKnowledge = useWaterlineGuidForSerialNumberKnowledge;
			cellStorageConfig.O15SharePointHackMainStoreChangeNotPersisted = notPersistChangeToMainStore;
			cellStorageConfig.ComputeDataHashes = computeDataHashes;
			return cellStorageConfig;
		}

		// Token: 0x0600D332 RID: 54066 RVA: 0x0053D8AC File Offset: 0x0053BAAC
		internal static bool AreHostBlobStoresEqual(SPHostBlobStore store1, SPHostBlobStore store2)
		{
			if (store1.DocumentId == store2.DocumentId && store1.HistoricalVersion == store2.HistoricalVersion && store1.Level == store2.Level)
			{
				ULS.SendTraceTag(800416U, ULSCat.msoulscat_WSS_Cobalt, ULSTraceLevel.Verbose, "Equal blob stores: DocId({2}) Version({0}) Level({1})", new object[] { store1.HistoricalVersion, store1.Level, store1.DocumentId });
				return true;
			}
			ULS.SendTraceTag(815125U, ULSCat.msoulscat_WSS_Cobalt, ULSTraceLevel.Verbose, "Different blob stores: DocId({4}, {5}) Version({0}, {1}) Level({2}, {3})", new object[] { store1.HistoricalVersion, store2.HistoricalVersion, store1.Level, store2.Level, store1.DocumentId, store2.DocumentId });
			return false;
		}

		// Token: 0x0600D333 RID: 54067 RVA: 0x0053D9A8 File Offset: 0x0053BBA8
		public static SPFileStreamSchema ConvertToSPSchema(CobaltFilePartition.Schema fileSchema, SPFileStreamSchema cellSchema, HostBlobStoreSchema hostBlobStoreSchema)
		{
			if (!cellSchema.IsCellSchema())
			{
				throw new ArgumentException("Incorrect cell schema parameter for ConvertToSPSchema.");
			}
			SPFileStreamSchema spfileStreamSchema;
			switch (fileSchema)
			{
			case CobaltFilePartition.Schema.StreamBlob:
				spfileStreamSchema = SPFileStreamSchema.FileSchemaNative;
				break;
			case CobaltFilePartition.Schema.ShreddedCobalt:
				spfileStreamSchema = SPFileStreamSchema.FileSchemaShredded;
				break;
			case CobaltFilePartition.Schema.StreamBlobVirtual:
				spfileStreamSchema = SPFileStreamSchema.FileSchemaNoStream;
				break;
			default:
			{
				string text = string.Format(CultureInfo.InvariantCulture, "Trying to convert unknown Cobalt file schema {0}", new object[] { fileSchema });
				throw IntegrationUtils.CreateAndLogCriticalErrorException(ErrorValue.UnspecifiedHostImplementationError, text);
			}
			}
			spfileStreamSchema |= cellSchema;
			switch (hostBlobStoreSchema)
			{
			case HostBlobStoreSchema.PreBeta1Tagging:
				spfileStreamSchema = spfileStreamSchema;
				break;
			case HostBlobStoreSchema.RtmTagging:
				spfileStreamSchema |= SPFileStreamSchema.HostBlobStoreSchemaRtmTagging;
				break;
			default:
			{
				string text2 = string.Format(CultureInfo.InvariantCulture, "Trying to convert unknown Cobalt host blob store schema {0}", new object[] { hostBlobStoreSchema });
				throw IntegrationUtils.CreateAndLogCriticalErrorException(ErrorValue.UnspecifiedHostImplementationError, text2);
			}
			}
			return spfileStreamSchema;
		}

		// Token: 0x0600D334 RID: 54068 RVA: 0x0053DA70 File Offset: 0x0053BC70
		internal static SPFileStreamType ConvertBlobTagToSPFileStreamType(BlobTag blobTag, HostBlobStoreSchema sourceHostBlobStoreSchema)
		{
			if (sourceHostBlobStoreSchema != HostBlobStoreSchema.PreBeta1Tagging)
			{
				switch (blobTag)
				{
				case BlobTag.General:
					return SPFileStreamType.NeedForFullFile2;
				case BlobTag.HashedData:
					return SPFileStreamType.HashedData;
				case BlobTag.LeafOrOdbData:
					return SPFileStreamType.LeafOrOdbData;
				case BlobTag.HashedData | BlobTag.LeafOrOdbData:
					return SPFileStreamType.HashedLeafOrOdbData;
				}
				return SPFileStreamType.NeedForFullFile2;
			}
			if (blobTag == BlobTag.LeafOrOdbData)
			{
				return SPFileStreamType.LeafData;
			}
			return SPFileStreamType.NeedForFullFile;
		}

		// Token: 0x0600D335 RID: 54069 RVA: 0x0053DABC File Offset: 0x0053BCBC
		internal static BlobTag ConvertSPFileStreamTypeToBlobTag(SPFileStreamType byteTag, HostBlobStoreSchema sourceHostBlobStoreSchema)
		{
			if (sourceHostBlobStoreSchema != HostBlobStoreSchema.PreBeta1Tagging)
			{
				switch (byteTag)
				{
				case SPFileStreamType.LeafOrOdbData:
					return BlobTag.LeafOrOdbData;
				case SPFileStreamType.HashedData:
					return BlobTag.HashedData;
				case SPFileStreamType.HashedLeafOrOdbData:
					return BlobTag.HashedData | BlobTag.LeafOrOdbData;
				}
				return BlobTag.General;
			}
			switch (byteTag)
			{
			default:
				return BlobTag.General;
			case SPFileStreamType.LeafData:
				return BlobTag.LeafOrOdbData;
			}
		}

		// Token: 0x0600D336 RID: 54070 RVA: 0x0053DB04 File Offset: 0x0053BD04
		internal static ILockBytes CreateEmptyLockBytes(long cbHint, DisposalEscrow disposalEscrow = null)
		{
			SPCoordinatedStreamBuffer spcoordinatedStreamBuffer = SPCoordinatedStreamBufferFactory.CreateEmptyRaw(cbHint);
			spcoordinatedStreamBuffer.SetFullFileFilled();
			ILockBytes lockBytes = spcoordinatedStreamBuffer.GetLockBytes();
			if (disposalEscrow != null)
			{
				disposalEscrow.Add(new DisposableLockBytes(lockBytes));
			}
			return lockBytes;
		}

		// Token: 0x0600D337 RID: 54071 RVA: 0x0053DB38 File Offset: 0x0053BD38
		internal unsafe static void CopyLockBytes(ILockBytes src, ILockBytes dest)
		{
			byte[] array = new byte[64320];
			GCHandle gchandle = GCHandle.Alloc(array, GCHandleType.Pinned);
			try
			{
				using (ComponentTracer.Create(ComponentId.FsmCopyLockBytes, Log.Level.Verbose, "CopyLockBytes", "d:\\dbs\\el\\zlt\\dev\\sts\\stsom\\Core\\spfilestreammanager.cs", 6345))
				{
					using (SPMonitoredScopeFactory.Create(0U, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Verbose, "CopyLockBytes: Copy"))
					{
						int num = 0;
						uint num2;
						do
						{
							src.ReadAt((long)num, (byte*)(void*)gchandle.AddrOfPinnedObject(), (uint)array.Length, out num2);
							if (num2 > 0U)
							{
								uint num3;
								dest.WriteAt((long)num, (byte*)(void*)gchandle.AddrOfPinnedObject(), num2, out num3);
								num += (int)num3;
							}
						}
						while (num2 > 0U);
					}
				}
			}
			finally
			{
				using (SPMonitoredScopeFactory.Create(0U, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Verbose, "CopyLockBytes: Free buffer"))
				{
					gchandle.Free();
				}
			}
		}

		// Token: 0x0600D338 RID: 54072 RVA: 0x0053DC48 File Offset: 0x0053BE48
		internal static ErrorException CreateAndLogCriticalErrorException(ErrorValue error, string message)
		{
			ULS.SendTraceTag(2413905U, ULSCat.msoulscat_WSS_Cobalt, ULSTraceLevel.High, message);
			return new ErrorException(error, message, 0U);
		}

		// Token: 0x0600D339 RID: 54073 RVA: 0x0053DC64 File Offset: 0x0053BE64
		public static int GetNewFileTargetBlobSize()
		{
			SPWebService contentService = SPWebService.ContentService;
			int num = 4 * ((contentService == null) ? 64320 : contentService.FileWriteChunkSize);
			return Math.Min(2097152, num);
		}

		// Token: 0x0600D33A RID: 54074 RVA: 0x0053DC9C File Offset: 0x0053BE9C
		public static int GetTargetBlobSize()
		{
			SPWebService contentService = SPWebService.ContentService;
			int num = ((contentService == null) ? 64320 : contentService.FileWriteChunkSize);
			return Math.Min(2097152, num);
		}

		// Token: 0x0400860A RID: 34314
		private const int NewFileWriteChunkSizeMultiplier = 4;
	}
}
