using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.IO;
using System.Linq;
using AbsBlobStore;
using Cobalt;
using Cobalt.Base.IO;
using Cobalt.BlobStorage;
using Cobalt.PerformanceTracing;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.CoordinatedStreamBuffer;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.FileStore;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Library;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.Win32;

namespace Microsoft.SharePoint;

internal class SPFileStreamStore
{
	internal const long BSN_UNASSIGNED = 11L;

	internal const long STREAMID_UNASSIGNED = 10L;

	internal const long V_NEXTBSN_INITIALVALUE = 100L;

	internal const byte CONTENT_PARTITION = 0;

	private bool m_initedFromNativeCode;

	private ISPFileStreamStoreDataSource m_dataSource;

	internal static readonly Guid GetBlobsAfterBSNKillSwitch = new Guid("{81187821-757F-4EA1-9311-668FF033BA34}");

	internal ConciseFileStateInfo ConciseFileStateInfo { get; private set; }

	internal long AllocBsn
	{
		get
		{
			if (Partition == PartitionDefinition.Content.SqlId)
			{
				return m_dataSource.ContentAllocBsn;
			}
			if (Partition == PartitionDefinition.Preview.SqlId)
			{
				return m_dataSource.PreviewAllocBsn;
			}
			return CurrentStoreBSN;
		}
	}

	public bool FilePropertiesAndSqlAvailable
	{
		get
		{
			if (SqlSession != null)
			{
				return Level != (SPFileLevel)0;
			}
			return false;
		}
	}

	public long OldStreamLength
	{
		get
		{
			if (Partition != 0)
			{
				return 0L;
			}
			return m_dataSource.OldStreamLength;
		}
	}

	public string ServerRelativeUrl => m_dataSource.ServerRelativeUrl;

	public string FileExtension => m_dataSource.FileExtension;

	public SPBasePermissions EffectivePermMask => m_dataSource.EffectivePermMask;

	public int? UserId => m_dataSource.UserId;

	public string UserName => m_dataSource.UserName;

	internal SPRbsCollectionId RbsCollectionId => m_dataSource.RbsCollectionId;

	internal bool UseNewMRTStore
	{
		get
		{
			SPFarm local = SPFarm.Local;
			if (local != null)
			{
				SPContentDatabase sPContentDatabase = (SPContentDatabase)local.GetObject(DatabaseId);
				if (sPContentDatabase != null && sPContentDatabase.SupportsNextBSNAllocated)
				{
					return SupportsMultiSessionUpdates;
				}
				return false;
			}
			return true;
		}
	}

	public Guid DatabaseId => m_dataSource.DatabaseId;

	public Guid SiteId => m_dataSource.SiteId;

	public Guid DocId => m_dataSource.DocId;

	public Guid ParentId => m_dataSource.ParentId;

	public bool IsAllocStore => PartitionDefinition.Get(Partition).IsAllocPartition;

	public bool SupportsMultiSessionUpdates => PartitionDefinition.Get(Partition).SupportsMultiSessionUpdates;

	public byte Partition { get; private set; }

	public int HistVersion => m_dataSource.HistVersion;

	public SPFileLevel Level => m_dataSource.Level;

	public int? ContentVersion => m_dataSource.ContentVersion;

	public bool FileExists => m_dataSource.FileExists;

	public long CurrentStoreBSN => m_dataSource.GetCurrentStoreBSN(Partition);

	public HostBlobStoreSchema SourceHostBlobStoreSchema => m_dataSource.StreamSchema.GetHostBlobStoreSchema();

	public CobaltFilePartition.Schema SourceFileSchema => m_dataSource.StreamSchema.GetCobaltFileSchema();

	public bool SourceCellSchemaIsGenericFda
	{
		get
		{
			if (SourceCellSchemaIsGenericFdaOverride.HasValue)
			{
				return SourceCellSchemaIsGenericFdaOverride.Value;
			}
			return m_dataSource.StreamSchema.GetCellSchemaIsGenericFda();
		}
	}

	internal SPFileStreamSchema SourceCellSchema => m_dataSource.StreamSchema.GetCellSchema();

	internal bool? SourceCellSchemaIsGenericFdaOverride { get; set; }

	internal SqlSession SqlSession => m_dataSource.SqlSession;

	public int TargetBlobSize => IntegrationUtils.GetTargetBlobSize();

	public int NewFileTargetBlobSize => IntegrationUtils.GetNewFileTargetBlobSize();

	internal bool InitedFromNativeCode => m_initedFromNativeCode;

	internal bool SiteHasSiteKeyEnabled => m_dataSource.SiteHasSiteKeyEnabled;

	internal SPFileStreamStore(bool initedFromNativeCode, Guid databaseId)
	{
		m_dataSource = new SPFileStreamStoreDataSource(databaseId);
		m_initedFromNativeCode = initedFromNativeCode;
	}

	internal SPFileStreamStore(ref SPFileInfo fileInfo, byte partition, SqlSession session, bool initedFromNativeCode)
		: this(fileInfo.databaseId, fileInfo.siteId, fileInfo.parentId, fileInfo.docId, fileInfo.serverRelUrl, SPUtility.GetUrlLeafExtension(fileInfo.serverRelUrl), fileInfo.oldStreamLen, partition, fileInfo.histVersion, (SPFileLevel)fileInfo.level, (fileInfo.contentVer == -1) ? ((int?)null) : new int?(fileInfo.contentVer), fileInfo.fileExists != 0, fileInfo.nextBSN, fileInfo.nextBSNAllocated, (SPFileStreamSchema)fileInfo.streamSchema, new SPRbsCollectionId(fileInfo.rbsCollectionId), (fileInfo.userId == -1) ? ((int?)null) : new int?(fileInfo.userId), SPBasePermissions.FullMask, session, initedFromNativeCode, SPUtility.GetBoolFromVariantBool(fileInfo.siteHasSiteKeyEnabled))
	{
		ConciseFileInfo conciseFileInfo = ConciseFileInfo.Get(session, ref fileInfo);
		ConciseFileStateInfo = conciseFileInfo.GetConciseFileStateInfo(PartitionDefinition.Get(partition));
	}

	internal SPFileStreamStore(Guid databaseId, Guid siteId, Guid parentId, Guid docId, string servRelUrl, string fileExtension, long oldStreamLen, byte partition, int histVersion, SPFileLevel level, int? contentVersion, bool fileExists, long nextBSNContent, long nextBSNContentAlloc, SPFileStreamSchema sourceSchema, SPRbsCollectionId rbsCollId, int? userId, SPBasePermissions perms, SqlSession session, bool initedFromNativeCode, bool siteHasSiteKeyEnabled)
	{
		if (nextBSNContent < 100)
		{
			string message = string.Format(CultureInfo.InvariantCulture, "Creating a SPFileStreamStore with a nextBsn of {0}", new object[1] { nextBSNContent });
			throw IntegrationUtils.CreateAndLogCriticalErrorException(ErrorValue.UnspecifiedHostImplementationError, message);
		}
		byte[] acceptablePartitions;
		if (partition == 0 || partition == PartitionDefinition.ContentAlloc.SqlId)
		{
			acceptablePartitions = new byte[2]
			{
				0,
				PartitionDefinition.ContentAlloc.SqlId
			};
		}
		else if (partition == PartitionDefinition.Preview.SqlId || partition == PartitionDefinition.PreviewAlloc.SqlId)
		{
			acceptablePartitions = new byte[2]
			{
				PartitionDefinition.Preview.SqlId,
				PartitionDefinition.PreviewAlloc.SqlId
			};
		}
		else
		{
			if (partition != PartitionDefinition.DurableStreamMetadata.SqlId)
			{
				throw new InvalidOperationException("SPFileStreamStore ctor() without SPFile should only be used for content, content alloc, preview or preview alloc");
			}
			acceptablePartitions = new byte[1] { PartitionDefinition.DurableStreamMetadata.SqlId };
		}
		m_dataSource = new SPFileStreamStoreDataSource(databaseId, siteId, parentId, docId, servRelUrl, fileExtension, oldStreamLen, histVersion, level, contentVersion, fileExists, nextBSNContent, nextBSNContentAlloc, -1L, -1L, -1L, -1L, -1L, sourceSchema, rbsCollId, userId, perms, session, acceptablePartitions, siteHasSiteKeyEnabled);
		Partition = partition;
		m_initedFromNativeCode = initedFromNativeCode;
	}

	internal SPFileStreamStore(ConciseFileStateInfo conciseFileStateInfo, SPBasePermissions perms, SqlSession sqlSession, TransactionContext transactionContext)
		: this(conciseFileStateInfo.ConciseFileInfo.ContentDatabaseId, conciseFileStateInfo.ConciseFileInfo.SiteId, conciseFileStateInfo.ParentId, conciseFileStateInfo.ConciseFileInfo.DocId, conciseFileStateInfo.ServerRelativePath, conciseFileStateInfo.FileType.Extension, conciseFileStateInfo.ContentLength, conciseFileStateInfo.Partition.GetPartitionForTransactionContext(transactionContext).SqlId, 0, SPFileLevel.Published, null, !conciseFileStateInfo.IsNewFile, (long)conciseFileStateInfo.HostBlobStoreIds.StoreBsn, (long)conciseFileStateInfo.HostBlobStoreIds.MultiSessionStoreBsn, conciseFileStateInfo.StreamSchema, conciseFileStateInfo.ConciseFileInfo.RbsCollectionId, null, perms, sqlSession, initedFromNativeCode: false, conciseFileStateInfo.ConciseFileInfo.SiteHasSiteKeyEnabled)
	{
		ConciseFileStateInfo = conciseFileStateInfo;
	}

	internal SPFileStreamStore(byte partition, ISPFileStreamStoreDataSource storeDataSource, bool initedFromNativeCode)
	{
		if (storeDataSource == null)
		{
			SPUtility.ThrowArgumentExceptionWithTraceTag(7120216u, ULSCat.msoulscat_WSS_Files, "storeHost", typeof(ArgumentNullException));
		}
		if (!storeDataSource.DoesSupportPartition(partition))
		{
			SPUtility.ThrowArgumentExceptionWithTraceTag(7120217u, ULSCat.msoulscat_WSS_Files, "storeHost", typeof(ArgumentNullException));
		}
		long currentStoreBSN = storeDataSource.GetCurrentStoreBSN(partition);
		if (currentStoreBSN < 100)
		{
			string message = string.Format(CultureInfo.InvariantCulture, "Creating a SPFileStreamStore with a next store BSN of {0} for partitiion {1}", new object[2] { currentStoreBSN, partition });
			throw IntegrationUtils.CreateAndLogCriticalErrorException(ErrorValue.UnspecifiedHostImplementationError, message);
		}
		m_dataSource = storeDataSource;
		m_initedFromNativeCode = initedFromNativeCode;
		Partition = partition;
	}

	internal ExpectedStoreAccess GetExpectedAccess()
	{
		return m_dataSource.GetExpectedAccess();
	}

	internal SPFileStreamStore CreateForAlloc()
	{
		if (Partition == PartitionDefinition.Content.SqlId)
		{
			return m_dataSource.CreateFileStreamStoreForContentAlloc(m_initedFromNativeCode);
		}
		if (Partition == PartitionDefinition.Preview.SqlId)
		{
			return m_dataSource.CreateFileStreamStoreForPreviewAlloc(m_initedFromNativeCode);
		}
		throw new InvalidOperationException("Cannot create Alloc store on non-MRT capable partition store");
	}

	internal void Log(string caller)
	{
		if (ULS.ShouldTrace(ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Verbose))
		{
			ULS.SendTraceTag(1120223u, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Verbose, "SPFileStream at {9}: [Url={7}] [StreamSize={8}] [DocId={0}] [Partition={1}] [HistVer={2}] [Level={3}] [ContentVer={4}] [NextBSN={5}] [SourceSchema={6}]", DocId, Partition, HistVersion, Level, ContentVersion, CurrentStoreBSN, SourceFileSchema, ServerRelativeUrl, OldStreamLength, caller);
		}
	}

	internal static bool ShouldUseNewMRTStore(SPFile file)
	{
		return file.Web.Site.ContentDatabase.SupportsNextBSNAllocated;
	}

	internal long GetRestoredTimeTicks()
	{
		SPFarm local = SPFarm.Local;
		if (local == null)
		{
			return DateTime.MinValue.Ticks;
		}
		return ((SPContentDatabase)local.GetObject(DatabaseId)).LastModifiedTimeForSync.Ticks;
	}

	public void UpdateProperties(long newCurrentStoreBSN)
	{
		m_dataSource.UpdateBSN(newCurrentStoreBSN, Partition);
	}

	internal SPFileStreamType ConvertBlobTagToSPFileStreamType(BlobTag blobTag)
	{
		return IntegrationUtils.ConvertBlobTagToSPFileStreamType(blobTag, SourceHostBlobStoreSchema);
	}

	internal BlobTag ConvertSPFileStreamTypeToBlobTag(SPFileStreamType byteTag)
	{
		return IntegrationUtils.ConvertSPFileStreamTypeToBlobTag(byteTag, SourceHostBlobStoreSchema);
	}

	internal static SPException GetSPExceptionFromSqlException(SqlSession session, SqlException se)
	{
		Exception ex = null;
		if (SqlSession.ShouldRetryForException(session?.IsSqlAzure ?? false, se))
		{
			ex = new SPException(SPResource.GetString("SaveConflict"), (int)SPWin32ErrorHelper.HresultFromWin32(1150u));
		}
		else
		{
			int number = se.Number;
			ex = ((number != 1205 && number != 2601 && number != 2627) ? new SPException(SPResource.GetString("GenericUnexpectedError")) : new SPException(SPResource.GetString("SaveConflict"), (int)SPWin32ErrorHelper.HresultFromWin32(1150u)));
		}
		ULS.SendTraceTag(4023749u, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Medium, "Translated SqlException [{0}] --> [{1}]", se, ex);
		throw ex;
	}

	private static int GetMaxMillisecondsDuration(IEnumerable<AbsBlobInfo> blobInfos)
	{
		long num = blobInfos.Sum((AbsBlobInfo blobInfo) => Math.Max(blobInfo.Data.Length >> 20, 1L) * 600);
		return Math.Max((int)num, 2500);
	}

	private static bool IsDirectWriteToAzureEnabledForPartition(byte partition)
	{
		if (CobaltUtils.IsMetadataBlobsDirectWriteToAzureEnabled())
		{
			return true;
		}
		return PartitionDefinition.Get(partition).WriteDirectToAzure;
	}

	internal static bool IsDirectWriteToAzureEnabled(SPFarm farm, Guid databaseId, long? fileLength, byte partition, string fileExtension, out string disabledMessage)
	{
		disabledMessage = null;
		if (fileLength.HasValue && fileLength.Value < 0)
		{
			return false;
		}
		if (farm == null)
		{
			return false;
		}
		if (farm.ServerDebugFlags.Contains(6000))
		{
			disabledMessage = "DisableDirectWriteToAbs=On";
			return false;
		}
		if (!IsDirectWriteToAzureEnabledForPartition(partition))
		{
			disabledMessage = string.Format(CultureInfo.InvariantCulture, "Disabled for partition:{0}", new object[1] { partition });
			return false;
		}
		if ((partition == PartitionDefinition.Preview.SqlId || partition == PartitionDefinition.DocVizPreview.SqlId || partition == PartitionDefinition.DeprecatedPreview.SqlId) && fileLength.HasValue && fileLength.Value <= 262144)
		{
			disabledMessage = "DisableDirectWriteToAbsForSmallSizePreviewFiles=On";
			return false;
		}
		if (fileExtension != null && (fileExtension.Equals("themedbmp", StringComparison.OrdinalIgnoreCase) || fileExtension.Equals("themedcss", StringComparison.OrdinalIgnoreCase) || fileExtension.Equals("themedgif", StringComparison.OrdinalIgnoreCase) || fileExtension.Equals("themedjpg", StringComparison.OrdinalIgnoreCase) || fileExtension.Equals("themedpng", StringComparison.OrdinalIgnoreCase)))
		{
			disabledMessage = string.Format(CultureInfo.InvariantCulture, "Disabled for extension:{0}", new object[1] { fileExtension });
			return false;
		}
		bool flag = PartitionDefinition.Get(partition).Id == PartitionDefinition.Content.Id;
		if (!flag && farm.ServerDebugFlags.Contains(6003))
		{
			disabledMessage = "DisableNonContentDirectWriteToAbs=On";
			return false;
		}
		SPContentDatabase sPContentDatabase = (SPContentDatabase)farm.GetObject(databaseId);
		if (sPContentDatabase == null)
		{
			return false;
		}
		if (flag)
		{
			if (!sPContentDatabase.SupportsDirectWriteToAzure)
			{
				disabledMessage = string.Format(CultureInfo.InvariantCulture, "db:{0} has SupportsDirectWriteToAzure=Off", new object[1] { sPContentDatabase.Id });
				return false;
			}
			if (!sPContentDatabase.EnableDirectWriteToAbs)
			{
				disabledMessage = string.Format(CultureInfo.InvariantCulture, "db:{0} has EnableDirectWriteToAbs=Off", new object[1] { sPContentDatabase.Id });
				return false;
			}
			return true;
		}
		if (!sPContentDatabase.SupportsNonContentDirectWriteToAzure)
		{
			disabledMessage = string.Format(CultureInfo.InvariantCulture, "db:{0} has SupportsNonContentDirectWriteToAzure=Off", new object[1] { sPContentDatabase.Id });
			return false;
		}
		if (!sPContentDatabase.EnableNonContentDirectWriteToAbs)
		{
			disabledMessage = string.Format(CultureInfo.InvariantCulture, "db:{0} has EnableNonContentDirectWriteToAbs=Off", new object[1] { sPContentDatabase.Id });
			return false;
		}
		return true;
	}

	internal static void WriteToAzure(Guid siteId, IList<AbsBlobInfo> writeBlobInfos, bool useSiteKey)
	{
		using (ComponentTracer.Create(ComponentId.SharePointHostBlobStore, Cobalt.Log.Level.Verbose, "WriteToAzure", "d:\\dbs\\el\\zlt\\dev\\sts\\stsom\\Core\\spfilestreammanager.cs", 3645))
		{
			AbsBlobStore.BlobStore currentContentAbsStore = AbsHostServices.GetCurrentContentAbsStore();
			if (currentContentAbsStore == null)
			{
				return;
			}
			Guid guid = ULS.CorrelationGetVisibleID();
			RequestConditions requestConditions = AbsHostServices.Instance.GetRequestConditions();
			if (requestConditions == null)
			{
				requestConditions = new RequestConditions();
			}
			requestConditions.MaxDuration = GetMaxMillisecondsDuration(writeBlobInfos);
			string partitionKey = siteId.ToString();
			requestConditions.UseSiteKeyData = useSiteKey;
			requestConditions.DeleteUploadedBlobOnFailure = true;
			RequestInfo requestInfo = new RequestInfo(requestConditions, guid);
			using (ComponentTracer.CreateWithDescriptionFormat(ComponentId.AzureBlobWrite, "ABS Blob Transmission"))
			{
				using (AbsHostServices.CreateAbsMetricsProvider(guid, siteId.ToString()))
				{
					currentContentAbsStore.WriteBlobs(partitionKey, writeBlobInfos, requestInfo);
					int num = writeBlobInfos.Count((AbsBlobInfo wb) => wb.Result.ErrorCode == ErrorCodes.Nil);
					ULS.PerfmonIncrement(PCID.ABSBlobWriteSuccess, num);
					int num2 = writeBlobInfos.Count - num;
					ULS.PerfmonIncrement(PCID.ABSBlobWriteFailures, num2);
				}
			}
		}
	}

	private SPSqlCommand GetPutStreamsCommand(bool allowInterleavedPuts, long bsnBump, List<long> blobIdsToRemoveFromFile, List<long> blobIdsToMoveFromAllocPartition, long maxSizePerPartition, bool bSupportsNonContentDirectWrite, bool bSupportAbsLocationIdOnAbsWrite, bool bSupportsPreviewAlloc, out SPStoredProceduresContent.tvpBSNMetadata2 tvpNewBsnData, out object tvpStreamData, out SPStoredProceduresContent.tvpBSNMetadata tvpBsnsAdd, out SPStoredProceduresContent.tvpBSNMetadata tvpBlobIdsDel)
	{
		SPStoredProceduresContent.tvpStreamData newStreamData = null;
		SPStoredProceduresContent.tvpStreamData2 newStreamData2 = null;
		SPStoredProceduresContent.tvpStreamData_WithAbsLocator newStreamData3 = null;
		SPStoredProceduresContent.tvpArrayOfBigInts blobIdsToMoveFromAlloc = null;
		SPSqlCommand result;
		if (bSupportsPreviewAlloc)
		{
			result = SPStoredProceduresContent.proc_PutStreamsWithPreviewAllocSupport(SiteId, ParentId, DocId, HistVersion, (byte)Level, allowInterleavedPuts ? ((int?)null) : ContentVersion, Partition, allowInterleavedPuts ? ((long?)null) : new long?(CurrentStoreBSN), bsnBump, UserId, out tvpNewBsnData, out newStreamData3, out tvpBsnsAdd, out tvpBlobIdsDel, blobIdsToRemoveFromFile == null, maxSizePerPartition, out blobIdsToMoveFromAlloc);
			tvpStreamData = newStreamData3;
			if (blobIdsToMoveFromAllocPartition.Count > 0)
			{
				foreach (long item in blobIdsToMoveFromAllocPartition)
				{
					blobIdsToMoveFromAlloc.Add(item);
				}
			}
		}
		else if (bSupportAbsLocationIdOnAbsWrite)
		{
			result = SPStoredProceduresContent.proc_PutStreamsWithAbsLocationIdEx(SiteId, ParentId, DocId, HistVersion, (byte)Level, allowInterleavedPuts ? ((int?)null) : ContentVersion, Partition, allowInterleavedPuts ? ((long?)null) : new long?(CurrentStoreBSN), bsnBump, UserId, out tvpNewBsnData, out newStreamData3, out tvpBsnsAdd, out tvpBlobIdsDel, blobIdsToRemoveFromFile == null, maxSizePerPartition);
			tvpStreamData = newStreamData3;
		}
		else if (bSupportsNonContentDirectWrite)
		{
			result = SPStoredProceduresContent.proc_PutStreamsEx(SiteId, ParentId, DocId, HistVersion, (byte)Level, allowInterleavedPuts ? ((int?)null) : ContentVersion, Partition, allowInterleavedPuts ? ((long?)null) : new long?(CurrentStoreBSN), bsnBump, UserId, out tvpNewBsnData, out newStreamData2, out tvpBsnsAdd, out tvpBlobIdsDel, blobIdsToRemoveFromFile == null, maxSizePerPartition);
			tvpStreamData = newStreamData2;
		}
		else
		{
			result = SPStoredProceduresContent.proc_PutStreams(SiteId, ParentId, DocId, HistVersion, (byte)Level, allowInterleavedPuts ? ((int?)null) : ContentVersion, Partition, allowInterleavedPuts ? ((long?)null) : new long?(CurrentStoreBSN), bsnBump, UserId, out tvpNewBsnData, out newStreamData, out tvpBsnsAdd, out tvpBlobIdsDel, blobIdsToRemoveFromFile == null, maxSizePerPartition);
			tvpStreamData = newStreamData;
		}
		return result;
	}

	private void UpdateStreamTVP<T>(long? bsn, byte[] data, int? offset, long? length, byte[] rbsId, Guid? absId, byte[] absInfo, string absLocatorId, T streamData)
	{
		if (!(streamData is SPStoredProceduresContent.tvpStreamData) && !(streamData is SPStoredProceduresContent.tvpStreamData2) && !(streamData is SPStoredProceduresContent.tvpStreamData_WithAbsLocator))
		{
			throw new InvalidOperationException($"streamData is of wrong type: {streamData.GetType()}");
		}
		if ((absId.HasValue && absInfo == null) || (!absId.HasValue && absInfo != null))
		{
			throw new ArgumentException($"Exactly one of absId / absInfo is null. absId: {!absId.HasValue} absInfo: {absInfo == null}");
		}
		if (data == null && !absId.HasValue && rbsId == null)
		{
			throw new ArgumentException("All content / absId / rbsId are null.");
		}
		if (streamData is SPStoredProceduresContent.tvpStreamData2)
		{
			(streamData as SPStoredProceduresContent.tvpStreamData2).Add(bsn, data, offset, length, rbsId, absId, absInfo);
		}
		else if (streamData is SPStoredProceduresContent.tvpStreamData)
		{
			(streamData as SPStoredProceduresContent.tvpStreamData).Add(bsn, data, offset, length, rbsId);
		}
		else
		{
			(streamData as SPStoredProceduresContent.tvpStreamData_WithAbsLocator).Add(bsn, data, offset, length, rbsId, absId, absInfo, absLocatorId);
		}
	}

	public List<HostBlobStore.Blob> GetBlobsById(List<long> streamIds, bool doConsistencyCheck)
	{
		//IL_0244: Unknown result type (might be due to invalid IL or missing references)
		//IL_0250: Unknown result type (might be due to invalid IL or missing references)
		//IL_0265: Unknown result type (might be due to invalid IL or missing references)
		List<HostBlobStore.Blob> list = null;
		using (new SPMonitoredScope("SPFileStreamStore.GetBlobsById", TraceSeverity.Medium, new SPRequestUsageCounter(0), new SPSqlQueryCounter(0), new SPMemoryCounter(SPCoordinatedStreamBufferFactory.LargestMemoryBufferedFile), new SPCPUCycleCounter(), new SPExecutionTimeCounter(500u)))
		{
			using (ComponentTracer.Create(ComponentId.SharePointHostBlobStore, Cobalt.Log.Level.Verbose, "GetBlobsById", "d:\\dbs\\el\\zlt\\dev\\sts\\stsom\\Core\\spfilestreammanager.cs", 3884))
			{
				try
				{
					if (!FilePropertiesAndSqlAvailable)
					{
						throw new InvalidOperationException();
					}
					list = new List<HostBlobStore.Blob>();
					SPWebService contentService = SPWebService.ContentService;
					int value = ((contentService == null) ? 64320 : contentService.FileReadChunkSize);
					new List<SPCoordinatedStreamBuffer>();
					SPSqlCommand sPSqlCommand = null;
					try
					{
						if (streamIds.Count == 1)
						{
							sPSqlCommand = SPStoredProceduresContent.proc_GetStreamById(SiteId, ParentId, DocId, Partition, HistVersion, (byte)Level, doConsistencyCheck ? ContentVersion : ((int?)null), doConsistencyCheck ? new long?(CurrentStoreBSN) : ((long?)null), streamIds[0], value);
						}
						else
						{
							sPSqlCommand = SPStoredProceduresContent.proc_GetStreamsById(SiteId, ParentId, DocId, Partition, HistVersion, (byte)Level, doConsistencyCheck ? ContentVersion : ((int?)null), doConsistencyCheck ? new long?(CurrentStoreBSN) : ((long?)null), out var StreamIds, value);
							foreach (long streamId in streamIds)
							{
								StreamIds.Add(streamId);
							}
						}
						using (new SPSecurityOnOperationScope(SPSecurity.SPOperationCode.ReadOnlyOpenPermissionCheck, new SPNoCheckSecurableObject()))
						{
							BlobReader.GetBlobsResult blobsFromReader = BlobReader.GetBlobsFromReader(SqlSession, sPSqlCommand, CommandBehavior.SequentialAccess, SPDiagnosticsState.Current);
							foreach (BlobReader.BlobReadResult blob in blobsFromReader.Blobs)
							{
								HostBlobStore.Blob item = new HostBlobStore.Blob((ulong)blob.DocumentStreamResult.streamId, (ulong)blob.DocumentStreamResult.bsn, blob.BlobData, BlobChangeFrequency.Unknown, ConvertSPFileStreamTypeToBlobTag((SPFileStreamType)blob.DocumentStreamResult.type), IsAllocStore ? BlobCommitType.MultiSessionUpdateBlob : BlobCommitType.CommittedBlob);
								list.Add(item);
							}
						}
						if (sPSqlCommand.ReturnValue != 0)
						{
							throw SPException.FromWin32(sPSqlCommand.ReturnValue);
						}
					}
					catch (SqlException se)
					{
						throw GetSPExceptionFromSqlException(SqlSession, se);
					}
					finally
					{
						sPSqlCommand?.Dispose();
					}
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(22677538u, ULSCat.msoulscat_WSS_Cobalt, ULSTraceLevel.Medium, "Exception : {0}", ex.ToString());
					ULS.PerfmonIncrement(PCID.GetBlobsByIdFail, 1L);
					throw;
				}
				ULS.PerfmonIncrement(PCID.GetBlobsByIdSuccess, 1L);
				return list;
			}
		}
	}

	public List<HostBlobStore.Blob> GetBlobsAfterBSN(long bsnAfter, SPFileStreamType? typeFilter, bool doConsistencyCheck, out bool moreBlobs, bool allowExpiredBlobs = true, ulong? quotaInBytes = null, SPFileStreamType? typeLEQFilter = null, SPFileStreamType? typeGEQFilter = null)
	{
		if (SPKillSwitch.IsActivated(GetBlobsAfterBSNKillSwitch, "7/27/2017", "GetBlobsAfterBSNKillSwitch"))
		{
			return GetBlobsAfterBSN_KillSwitchVersion(bsnAfter, typeFilter, doConsistencyCheck, out moreBlobs, allowExpiredBlobs, quotaInBytes, typeLEQFilter, typeGEQFilter);
		}
		return GetBlobsAfterBSN_NewVersion(bsnAfter, typeFilter, doConsistencyCheck, out moreBlobs, allowExpiredBlobs, quotaInBytes, typeLEQFilter, typeGEQFilter);
	}

	public List<HostBlobStore.Blob> GetBlobsAfterBSN_NewVersion(long bsnAfter, SPFileStreamType? typeFilter, bool doConsistencyCheck, out bool moreBlobs, bool allowExpiredBlobs = true, ulong? quotaInBytes = null, SPFileStreamType? typeLEQFilter = null, SPFileStreamType? typeGEQFilter = null)
	{
		//IL_02dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02fd: Unknown result type (might be due to invalid IL or missing references)
		List<HostBlobStore.Blob> list = null;
		using (ComponentTracer.Create(ComponentId.FsmGetBlobsAfterBSN, Cobalt.Log.Level.Verbose, "GetBlobsAfterBSN_NewVersion", "d:\\dbs\\el\\zlt\\dev\\sts\\stsom\\Core\\spfilestreammanager.cs", 4044))
		{
			using (new SPMonitoredScope("SPFileStreamStore.GetBlobsAfterBsn", TraceSeverity.Medium, new SPRequestUsageCounter(0), new SPSqlQueryCounter(0), new SPMemoryCounter(SPCoordinatedStreamBufferFactory.LargestMemoryBufferedFile), new SPCPUCycleCounter(), new SPExecutionTimeCounter(500u)))
			{
				using (ComponentTracer.Create(ComponentId.SharePointHostBlobStore, Cobalt.Log.Level.Verbose, "GetBlobsAfterBSN_NewVersion", "d:\\dbs\\el\\zlt\\dev\\sts\\stsom\\Core\\spfilestreammanager.cs", 4051))
				{
					try
					{
						if (!FilePropertiesAndSqlAvailable)
						{
							throw new InvalidOperationException();
						}
						if ((!typeLEQFilter.HasValue && typeGEQFilter.HasValue) || (typeLEQFilter.HasValue && !typeGEQFilter.HasValue))
						{
							throw SPUtility.GetStandardArgumentException("typeLEQFilter");
						}
						moreBlobs = false;
						list = new List<HostBlobStore.Blob>();
						SPWebService contentService = SPWebService.ContentService;
						int value = ((contentService == null) ? 64320 : contentService.FileReadChunkSize);
						new List<SPCoordinatedStreamBuffer>();
						long? num;
						if (!quotaInBytes.HasValue)
						{
							num = null;
						}
						else
						{
							SPFarm local = SPFarm.Local;
							if (local != null)
							{
								SPContentDatabase sPContentDatabase = (SPContentDatabase)local.GetObject(DatabaseId);
								SPWebApplication webApplication = sPContentDatabase.WebApplication;
								quotaInBytes = Math.Min(quotaInBytes.Value, webApplication.GetMaxFileSizeForExtensionInBytes(FileExtension));
								num = (long)(1 + quotaInBytes.Value / (ulong)TargetBlobSize);
							}
							else
							{
								num = null;
								quotaInBytes = null;
							}
						}
						try
						{
							using SPSqlCommand sPSqlCommand = SPStoredProceduresContent.proc_GetStreamsAfterBSN(SiteId, ParentId, DocId, Partition, HistVersion, (byte)Level, doConsistencyCheck ? ContentVersion : ((int?)null), doConsistencyCheck ? new long?(CurrentStoreBSN) : ((long?)null), bsnAfter, (byte?)typeFilter, (byte?)typeGEQFilter, (byte?)typeLEQFilter, allowExpiredBlobs, value, num);
							using (new SPSecurityOnOperationScope(SPSecurity.SPOperationCode.ReadOnlyOpenPermissionCheck, new SPNoCheckSecurableObject()))
							{
								BlobReader.GetBlobsResult blobsFromReader = BlobReader.GetBlobsFromReader(SqlSession, sPSqlCommand, CommandBehavior.SequentialAccess, SPDiagnosticsState.Current, quotaInBytes.HasValue ? new long?((long)quotaInBytes.Value) : ((long?)null));
								foreach (BlobReader.BlobReadResult blob in blobsFromReader.Blobs)
								{
									HostBlobStore.Blob item = new HostBlobStore.Blob((ulong)blob.DocumentStreamResult.streamId, (ulong)blob.DocumentStreamResult.bsn, blob.BlobData, BlobChangeFrequency.Unknown, ConvertSPFileStreamTypeToBlobTag((SPFileStreamType)blob.DocumentStreamResult.type), IsAllocStore ? BlobCommitType.MultiSessionUpdateBlob : BlobCommitType.CommittedBlob);
									list.Add(item);
								}
								moreBlobs |= blobsFromReader.OverQuota;
							}
							if (sPSqlCommand.ReturnValue != 0)
							{
								throw SPException.FromWin32(sPSqlCommand.ReturnValue);
							}
						}
						catch (SqlException se)
						{
							throw GetSPExceptionFromSqlException(SqlSession, se);
						}
						moreBlobs |= num == list.Count;
					}
					catch (Exception ex)
					{
						ULS.SendTraceTag(5251164u, ULSCat.msoulscat_WSS_Cobalt, ULSTraceLevel.Medium, "Exception : {0}", ex.ToString());
						ULS.PerfmonIncrement(PCID.GetBlobsAfterBSNFail, 1L);
						throw;
					}
					ULS.PerfmonIncrement(PCID.GetBlobsAfterBSNSuccess, 1L);
					return list;
				}
			}
		}
	}

	public List<HostBlobStore.Blob> GetBlobsAfterBSN_KillSwitchVersion(long bsnAfter, SPFileStreamType? typeFilter, bool doConsistencyCheck, out bool moreBlobs, bool allowExpiredBlobs = true, ulong? quotaInBytes = null, SPFileStreamType? typeLEQFilter = null, SPFileStreamType? typeGEQFilter = null)
	{
		//IL_02e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_0301: Unknown result type (might be due to invalid IL or missing references)
		List<HostBlobStore.Blob> list = null;
		using (ComponentTracer.Create(ComponentId.FsmGetBlobsAfterBSN, Cobalt.Log.Level.Verbose, "GetBlobsAfterBSN_KillSwitchVersion", "d:\\dbs\\el\\zlt\\dev\\sts\\stsom\\Core\\spfilestreammanager.cs", 4189))
		{
			using (new SPMonitoredScope("SPFileStreamStore.GetBlobsAfterBsn", TraceSeverity.Medium, new SPRequestUsageCounter(0), new SPSqlQueryCounter(0), new SPMemoryCounter(SPCoordinatedStreamBufferFactory.LargestMemoryBufferedFile), new SPCPUCycleCounter(), new SPExecutionTimeCounter(500u)))
			{
				using (ComponentTracer.Create(ComponentId.SharePointHostBlobStore, Cobalt.Log.Level.Verbose, "GetBlobsAfterBSN_KillSwitchVersion", "d:\\dbs\\el\\zlt\\dev\\sts\\stsom\\Core\\spfilestreammanager.cs", 4196))
				{
					try
					{
						if (!FilePropertiesAndSqlAvailable)
						{
							throw new InvalidOperationException();
						}
						if ((!typeLEQFilter.HasValue && typeGEQFilter.HasValue) || (typeLEQFilter.HasValue && !typeGEQFilter.HasValue))
						{
							throw SPUtility.GetStandardArgumentException("typeLEQFilter");
						}
						moreBlobs = true;
						list = new List<HostBlobStore.Blob>();
						SPWebService contentService = SPWebService.ContentService;
						int value = ((contentService == null) ? 64320 : contentService.FileReadChunkSize);
						new List<SPCoordinatedStreamBuffer>();
						long? num;
						if (!quotaInBytes.HasValue)
						{
							num = null;
						}
						else
						{
							SPFarm local = SPFarm.Local;
							if (local != null)
							{
								SPContentDatabase sPContentDatabase = (SPContentDatabase)local.GetObject(DatabaseId);
								SPWebApplication webApplication = sPContentDatabase.WebApplication;
								quotaInBytes = Math.Min(quotaInBytes.Value, webApplication.GetMaxFileSizeForExtensionInBytes(FileExtension));
								num = (long)(1 + quotaInBytes.Value / (ulong)TargetBlobSize);
							}
							else
							{
								num = null;
								quotaInBytes = null;
							}
						}
						ulong num2 = 0uL;
						try
						{
							using SPSqlCommand sPSqlCommand = SPStoredProceduresContent.proc_GetStreamsAfterBSN(SiteId, ParentId, DocId, Partition, HistVersion, (byte)Level, doConsistencyCheck ? ContentVersion : ((int?)null), doConsistencyCheck ? new long?(CurrentStoreBSN) : ((long?)null), bsnAfter, (byte?)typeFilter, (byte?)typeGEQFilter, (byte?)typeLEQFilter, allowExpiredBlobs, value, num);
							using (new SPSecurityOnOperationScope(SPSecurity.SPOperationCode.ReadOnlyOpenPermissionCheck, new SPNoCheckSecurableObject()))
							{
								BlobReader.GetBlobsResult blobsFromReader = BlobReader.GetBlobsFromReader(SqlSession, sPSqlCommand, CommandBehavior.SequentialAccess, SPDiagnosticsState.Current, quotaInBytes.HasValue ? new long?((long)quotaInBytes.Value) : ((long?)null));
								foreach (BlobReader.BlobReadResult blob in blobsFromReader.Blobs)
								{
									HostBlobStore.Blob item = new HostBlobStore.Blob((ulong)blob.DocumentStreamResult.streamId, (ulong)blob.DocumentStreamResult.bsn, blob.BlobData, BlobChangeFrequency.Unknown, ConvertSPFileStreamTypeToBlobTag((SPFileStreamType)blob.DocumentStreamResult.type), IsAllocStore ? BlobCommitType.MultiSessionUpdateBlob : BlobCommitType.CommittedBlob);
									list.Add(item);
								}
							}
							if (sPSqlCommand.ReturnValue != 0)
							{
								throw SPException.FromWin32(sPSqlCommand.ReturnValue);
							}
						}
						catch (SqlException se)
						{
							throw GetSPExceptionFromSqlException(SqlSession, se);
						}
						if (!num.HasValue)
						{
							moreBlobs = false;
						}
						else
						{
							moreBlobs = quotaInBytes <= num2 || num == list.Count;
						}
					}
					catch (Exception ex)
					{
						ULS.SendTraceTag(23978530u, ULSCat.msoulscat_WSS_Cobalt, ULSTraceLevel.Medium, "Exception : {0}", ex.ToString());
						ULS.PerfmonIncrement(PCID.GetBlobsAfterBSNFail, 1L);
						throw;
					}
					ULS.PerfmonIncrement(PCID.GetBlobsAfterBSNSuccess, 1L);
					return list;
				}
			}
		}
	}

	public void DeleteAllBlobs(bool allowThrow = true)
	{
		try
		{
			List<SPHostBlob> blobsToAdd = new List<SPHostBlob>();
			List<long> bsnsToAddToFile = new List<long>();
			List<long> blobIdsToAddToFile = new List<long>();
			List<long> blobIdsToMoveFromAllocPartition = new List<long>();
			PutBlobs(1L, blobsToAdd, null, blobIdsToMoveFromAllocPartition, bsnsToAddToFile, blobIdsToAddToFile);
		}
		catch (Exception ex)
		{
			if (allowThrow)
			{
				throw;
			}
			ULS.SendTraceTag(2187934u, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Verbose, "DeleteAllBlobs failure ignored. Exception is {0}", ex.ToString());
		}
	}

	public void CommitHostBlobStoreUpdateState(HostBlobStoreUpdateState updateState)
	{
		DateTime? expirationTime = PartitionDefinition.Get(Partition).Expiration;
		List<SPHostBlob> list = updateState.UpdatedBlobs.Values.Select((HostBlobStore.Blob blob) => new SPHostBlob((long)blob.Bsn, (long)blob.HostBlobId, blob.Data, ConvertBlobTagToSPFileStreamType(blob.Tag), expirationTime)).ToList();
		HashSet<long> hashSet = new HashSet<long>(((IEnumerable<ulong>)updateState.Deletes).Select((ulong x) => (long)x));
		List<long> list2 = new List<long>();
		foreach (SPHostBlob item in list)
		{
			list2.Add(item.BSN);
			if ((ulong)item.Id <= updateState.IdAllocator.StartingStoreBsn && !updateState.Deletes.Contains((ulong)item.Id))
			{
				hashSet.Add(item.Id);
			}
		}
		PutBlobs((long)(updateState.IdAllocator.FinishingStoreBsn - updateState.IdAllocator.StartingStoreBsn), list, hashSet.ToList(), ((IEnumerable)updateState.CommitMultiSessions).Cast<long>().ToList(), list.Select((SPHostBlob x) => x.BSN).ToList(), list.Select((SPHostBlob x) => x.Id).ToList());
	}

	public void PutBlobs(long bsnBump, List<SPHostBlob> blobsToAdd, List<long> blobIdsToRemoveFromFile, List<long> blobIdsToMoveFromAllocPartition, List<long> bsnsToAddToFile, List<long> blobIdsToAddToFile, bool allowInterleavedPuts = false)
	{
		using (ComponentTracer.Create(ComponentId.SharePointHostBlobStore, Cobalt.Log.Level.Verbose, "PutBlobs", "d:\\dbs\\el\\zlt\\dev\\sts\\stsom\\Core\\spfilestreammanager.cs", 4397))
		{
			try
			{
				if (!FilePropertiesAndSqlAvailable)
				{
					throw new InvalidOperationException();
				}
				if (bsnsToAddToFile.Count != blobIdsToAddToFile.Count)
				{
					throw SPUtility.GetStandardArgumentException("bsnsToAddToFile");
				}
				if (bsnBump < 0)
				{
					throw SPUtility.GetStandardArgumentException("bsnBump");
				}
				SPBasePermissions sPBasePermissions = SPBasePermissions.ViewListItems | SPBasePermissions.EditListItems | SPBasePermissions.Open;
				if (sPBasePermissions != (sPBasePermissions & EffectivePermMask))
				{
					SPGlobal.HandleUnauthorizedAccessException(new UnauthorizedAccessException());
				}
				SPFarm local = SPFarm.Local;
				long maxSizePerPartition = long.MaxValue;
				bool flag = true;
				bool flag2 = false;
				bool flag3 = false;
				bool bSupportAbsLocationIdOnAbsWrite = false;
				bool bSupportsPreviewAlloc = false;
				bool flag4 = false;
				bool flag5 = SiteHasSiteKeyEnabled;
				if (local != null)
				{
					SPContentDatabase sPContentDatabase = local.GetObject(DatabaseId) as SPContentDatabase;
					if (sPContentDatabase != null)
					{
						flag = !sPContentDatabase.SupportsABSForDocStreams;
						maxSizePerPartition = (long)sPContentDatabase.WebApplication.GetMaxFileSizeForExtensionInBytes(FileExtension);
						flag2 = sPContentDatabase.SupportsNonContentDirectWriteToAzure;
						flag3 = sPContentDatabase.EnableNonContentDirectWriteToAbs;
						bSupportAbsLocationIdOnAbsWrite = sPContentDatabase.SupportsAbsDirectWriteWithAbsLocator;
						bSupportsPreviewAlloc = sPContentDatabase.SupportsPreviewAlloc;
						flag4 = sPContentDatabase.SupportsNewSiteKeyNotification;
					}
				}
				try
				{
					if (!SPKillSwitch.IsActivated(new Guid("b7313e1b-20f0-4a08-8683-6cbb21f1c0f5"), "6/18/2017", "SiteKey Enabled on Site"))
					{
						if (!flag4 && !flag5)
						{
							flag5 = SPFileStreamManager.ForceCheckSiteForSiteKeyEnabled(SiteId);
						}
					}
					else
					{
						flag5 = SPFileStreamManager.ForceCheckSiteForSiteKeyEnabled(SiteId);
					}
					Dictionary<long, AbsBlobInfo> dictionary = null;
					string disabledMessage = null;
					if (blobsToAdd != null && blobsToAdd.Count > 0 && flag2 && flag3 && IsDirectWriteToAzureEnabled(local, DatabaseId, null, Partition, FileExtension, out disabledMessage))
					{
						dictionary = new Dictionary<long, AbsBlobInfo>();
						foreach (SPHostBlob item in blobsToAdd)
						{
							dictionary.Add(item.Id, AbsBlobInfo.ForWrite(new StreamFromBytes(item.Data)));
						}
						WriteToAzure(SiteId, dictionary.Values.ToList(), flag5);
					}
					else if (disabledMessage != null)
					{
						ULS.SendTraceTag(18093892u, ULSCat.msoulscat_WSS_Abs, ULSTraceLevel.Medium, "Abs direct write disabled: {0}", disabledMessage);
					}
					SPStoredProceduresContent.tvpBSNMetadata2 tvpNewBsnData;
					object tvpStreamData;
					SPStoredProceduresContent.tvpBSNMetadata tvpBsnsAdd;
					SPStoredProceduresContent.tvpBSNMetadata tvpBlobIdsDel;
					using SPSqlCommand sPSqlCommand = GetPutStreamsCommand(allowInterleavedPuts, bsnBump, blobIdsToRemoveFromFile, blobIdsToMoveFromAllocPartition, maxSizePerPartition, flag2, bSupportAbsLocationIdOnAbsWrite, bSupportsPreviewAlloc, out tvpNewBsnData, out tvpStreamData, out tvpBsnsAdd, out tvpBlobIdsDel);
					foreach (SPHostBlob item2 in blobsToAdd)
					{
						tvpNewBsnData.Add(DocId, Partition, item2.BSN, item2.Id, (byte)item2.Type, (int)item2.Data.Length, item2.ExpirationUTC);
						bool bRemote = false;
						byte[] binaryId = null;
						if (dictionary != null && dictionary.ContainsKey(item2.Id) && dictionary[item2.Id].Result.ErrorCode == ErrorCodes.Nil)
						{
							AbsBlobInfo absBlobInfo = dictionary[item2.Id];
							UpdateStreamTVP(item2.BSN, null, 0, item2.Data.Length, null, new Guid(absBlobInfo.AbsId), absBlobInfo.AbsInfoBytes, absBlobInfo.AbsLocatorId, tvpStreamData);
							ResourceMonitor.AddAbsBlobWrites(1uL);
							continue;
						}
						SPCoordinatedStreamBufferFactory.WriteRemote(RbsCollectionId, DatabaseId, new StreamFromBytes(item2.Data), ContentStorage.AutoDetect, out bRemote, out binaryId);
						if (bRemote)
						{
							UpdateStreamTVP(item2.BSN, null, 0, item2.Data.Length, binaryId, null, null, null, tvpStreamData);
							continue;
						}
						Bytes data = item2.Data;
						int num = 0;
						int num2 = (int)data.Length;
						int num4;
						do
						{
							int num3 = Math.Min(num2, 64320);
							byte[] array = new byte[num3];
							num4 = data.ReadIfPossible(num, array, 0, array.Length);
							if (array.Length != num4)
							{
								ULS.SendTraceTag(6350279u, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.High, "Stream read to the end unexpectedly. Stream length:[{0}]; totalOffset:[{1}]; expectedResultBufferSize:[{2}]", item2.Data.Length, num, num3);
								throw new EndOfStreamException();
							}
							UpdateStreamTVP(item2.BSN, array, num, num4, null, null, null, null, tvpStreamData);
							num += num4;
							num2 -= num4;
						}
						while (num4 > 0 && num2 > 0);
						ResourceMonitor.AddSqlBlobWrites(1uL);
					}
					if (blobIdsToRemoveFromFile != null)
					{
						foreach (long item3 in blobIdsToRemoveFromFile)
						{
							tvpBlobIdsDel.Add(Guid.Empty, 0, 0L, item3, 0, 0);
						}
					}
					for (int i = 0; i < bsnsToAddToFile.Count; i++)
					{
						tvpBsnsAdd.Add(Guid.Empty, 0, bsnsToAddToFile[i], blobIdsToAddToFile[i], 0, 0);
					}
					bool bindRequestGuid = SqlSession.BindRequestGuid;
					try
					{
						SqlSession.BindRequestGuid = !flag;
						SqlSession.ExecuteNonQuery(sPSqlCommand);
					}
					finally
					{
						SqlSession.BindRequestGuid = bindRequestGuid;
					}
					if (sPSqlCommand.ReturnValue != 0)
					{
						ULS.SendTraceTag(24926296u, ULSCat.msoulscat_WSS_Cobalt, ULSTraceLevel.Medium, "NonZeroPutStreamsCmdReturnValue : {0}", sPSqlCommand.ReturnValue);
						throw SPException.FromWin32(sPSqlCommand.ReturnValue);
					}
				}
				catch (SqlException se)
				{
					throw GetSPExceptionFromSqlException(SqlSession, se);
				}
				UpdateProperties(CurrentStoreBSN + bsnBump);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(4573333u, ULSCat.msoulscat_WSS_Cobalt, ULSTraceLevel.Medium, "Exception : {0}", ex.ToString());
				ULS.PerfmonIncrement(PCID.PutBlobsFail, 1L);
				throw;
			}
			ULS.PerfmonIncrement(PCID.PutBlobsSuccess, 1L);
		}
	}
}
