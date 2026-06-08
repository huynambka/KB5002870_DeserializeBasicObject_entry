using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using AbsBlobStore;
using Cobalt;
using Cobalt.AllMetrics;
using Cobalt.Base;
using Cobalt.Base.IO;
using Cobalt.BlobStorage;
using Cobalt.PerformanceTracing;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.CoordinatedStreamBuffer;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.FileStore;

internal class SPHostBlobStoreNew : HostBlobStoreUsingApplyUpdate
{
	private class PutStreamsHelper : IAsyncApplyUpdate
	{
		private readonly List<SPHostBlob> _blobsToAdd;

		private readonly List<long> _blobIdsToRemoveFromFile;

		private readonly List<long> _blobIdsToMoveFromAllocPartition;

		private readonly StoreConfig _storeConfig;

		private readonly TransactionContext _transactionContext;

		private readonly long _bnsBump;

		private readonly HostBlobStoreIds _updatedStoreIdState;

		private readonly Dictionary<long, AbsBlobInfo> _writeToAbsInfos;

		private readonly SPHostBlobStoreNew _hostBlobStore;

		private SPDiagnosticsState _diagnosticsState;

		private ConciseFileStateInfo ConciseFileStateInfo => _hostBlobStore.ConciseFileStateInfo;

		public PutStreamsHelper(HostBlobStoreUpdateState updateState, SPHostBlobStoreNew hostBlobStore, SPDiagnosticsState diagnosticsState)
		{
			PutStreamsHelper putStreamsHelper = this;
			_hostBlobStore = hostBlobStore;
			_diagnosticsState = diagnosticsState;
			SPBasePermissions sPBasePermissions = SPBasePermissions.ViewListItems | SPBasePermissions.EditListItems | SPBasePermissions.Open;
			if (sPBasePermissions != (sPBasePermissions & ConciseFileStateInfo.EffectivePermMask))
			{
				SPGlobal.HandleUnauthorizedAccessException(new UnauthorizedAccessException());
			}
			_transactionContext = updateState.TransactionContext;
			_storeConfig = new StoreConfig(SPFarm.Local, ConciseFileStateInfo, ConciseFileStateInfo.Partition == PartitionDefinition.Content);
			_bnsBump = (long)(updateState.IdAllocator.FinishingStoreBsn - updateState.IdAllocator.StartingStoreBsn);
			_updatedStoreIdState = updateState.IdAllocator.UpdatedIdState;
			_writeToAbsInfos = new Dictionary<long, AbsBlobInfo>();
			_blobsToAdd = updateState.UpdatedBlobs.Values.Select((Blob blob) => new SPHostBlob((long)blob.Bsn, (long)blob.HostBlobId, blob.Data, IntegrationUtils.ConvertBlobTagToSPFileStreamType(blob.Tag, ConciseFileStateInfo.StoreSchema), ConciseFileStateInfo.Partition.GetPartitionForTransactionContext(_transactionContext).Expiration)).ToList();
			_blobIdsToRemoveFromFile = ((IEnumerable<ulong>)updateState.Deletes).Select((ulong x) => (long)x).ToList();
			_blobIdsToRemoveFromFile.AddRange(from blob in updateState.UpdatedBlobs.Values
				where blob.HostBlobId <= updateState.IdAllocator.StartingStoreBsn && !updateState.Deletes.Contains(blob.HostBlobId)
				select (long)blob.HostBlobId);
			_blobIdsToMoveFromAllocPartition = ((IEnumerable<ulong>)updateState.CommitMultiSessions).Select((ulong x) => (long)x).ToList();
		}

		public void WriteToAbs()
		{
			try
			{
				if (_blobsToAdd.Count <= 0 || !_storeConfig.DirectWriteToAzureEnabled)
				{
					return;
				}
				foreach (SPHostBlob item in _blobsToAdd)
				{
					_writeToAbsInfos.Add(item.Id, AbsBlobInfo.ForWrite(new StreamFromBytes(item.Data)));
				}
				SPFileStreamStore.WriteToAzure(ConciseFileStateInfo.ConciseFileInfo.SiteId, _writeToAbsInfos.Values.ToList(), _storeConfig.SiteHasSiteKeyEnabled);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(34939012u, ULSCat.msoulscat_WSS_Cobalt, ULSTraceLevel.Medium, "Exception : {0}", ex.ToString());
				ULS.PerfmonIncrement(PCID.PutBlobsFail, 1L);
				throw;
			}
		}

		public void WriteToSql()
		{
			try
			{
				SPStoredProceduresContent.tvpBSNMetadata2 tvpNewBsnData;
				object tvpStreamData;
				SPStoredProceduresContent.tvpBSNMetadata tvpBsnsAdd;
				SPStoredProceduresContent.tvpBSNMetadata tvpBlobIdsDel;
				using (SPSqlCommand sPSqlCommand = GetPutStreamsCommand(_storeConfig, ConciseFileStateInfo, _transactionContext, allowInterleavedPuts: false, _bnsBump, _blobIdsToRemoveFromFile, _blobIdsToMoveFromAllocPartition, out tvpNewBsnData, out tvpStreamData, out tvpBsnsAdd, out tvpBlobIdsDel))
				{
					foreach (SPHostBlob item in _blobsToAdd)
					{
						tvpNewBsnData.Add(ConciseFileStateInfo.ConciseFileInfo.DocId, ConciseFileStateInfo.Partition.GetPartitionForTransactionContext(_transactionContext).SqlId, item.BSN, item.Id, (byte)item.Type, (int)item.Data.Length, item.ExpirationUTC);
						if (_writeToAbsInfos != null && _writeToAbsInfos.ContainsKey(item.Id) && _writeToAbsInfos[item.Id].Result.ErrorCode == ErrorCodes.Nil)
						{
							AbsBlobInfo absBlobInfo = _writeToAbsInfos[item.Id];
							UpdateStreamTVP(item.BSN, null, 0, item.Data.Length, null, new Guid(absBlobInfo.AbsId), absBlobInfo.AbsInfoBytes, absBlobInfo.AbsLocatorId, tvpStreamData);
							ResourceMonitor.AddAbsBlobWrites(1uL);
							continue;
						}
						SPCoordinatedStreamBufferFactory.WriteRemote(ConciseFileStateInfo.ConciseFileInfo.RbsCollectionId, ConciseFileStateInfo.ConciseFileInfo.ContentDatabaseId, new StreamFromBytes(item.Data), ContentStorage.AutoDetect, out var bRemote, out var binaryId);
						if (bRemote)
						{
							UpdateStreamTVP(item.BSN, null, 0, item.Data.Length, binaryId, null, null, null, tvpStreamData);
							continue;
						}
						Bytes data = item.Data;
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
								ULS.SendTraceTag(33690461u, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.High, "Stream read to the end unexpectedly. Stream length:[{0}]; totalOffset:[{1}]; expectedResultBufferSize:[{2}]", item.Data.Length, num, num3);
								throw new EndOfStreamException();
							}
							UpdateStreamTVP(item.BSN, array, num, num4, null, null, null, null, tvpStreamData);
							num += num4;
							num2 -= num4;
						}
						while (num4 > 0 && num2 > 0);
						ResourceMonitor.AddSqlBlobWrites(1uL);
					}
					foreach (long item2 in _blobIdsToRemoveFromFile)
					{
						tvpBlobIdsDel.Add(Guid.Empty, 0, 0L, item2, 0, 0);
					}
					foreach (SPHostBlob item3 in _blobsToAdd)
					{
						tvpBsnsAdd.Add(Guid.Empty, 0, item3.BSN, item3.Id, 0, 0);
					}
					bool bindRequestGuid = ConciseFileStateInfo.ConciseFileInfo.SqlSession.BindRequestGuid;
					try
					{
						ConciseFileStateInfo.ConciseFileInfo.SqlSession.BindRequestGuid = !_storeConfig.NeedRemoveRequestGuid;
						ConciseFileStateInfo.ConciseFileInfo.SqlSession.ExecuteNonQuery(sPSqlCommand);
					}
					finally
					{
						ConciseFileStateInfo.ConciseFileInfo.SqlSession.BindRequestGuid = bindRequestGuid;
					}
					if (sPSqlCommand.ReturnValue != 0)
					{
						ULS.SendTraceTag(33690462u, ULSCat.msoulscat_WSS_Cobalt, ULSTraceLevel.Medium, "NonZeroPutStreamsCmdReturnValue : {0}", sPSqlCommand.ReturnValue);
						throw SPException.FromWin32(sPSqlCommand.ReturnValue);
					}
				}
				_hostBlobStore.ConciseFileStateInfo = _hostBlobStore.ConciseFileStateInfo.GetUpdated(_updatedStoreIdState, null, _transactionContext);
				ULS.PerfmonIncrement(PCID.PutBlobsSuccess, 1L);
			}
			catch (SqlException ex)
			{
				ULS.SendTraceTag(33690463u, ULSCat.msoulscat_WSS_Cobalt, ULSTraceLevel.Medium, "SqlException : {0}", ex.ToString());
				ULS.PerfmonIncrement(PCID.PutBlobsFail, 1L);
				throw SPFileStreamStore.GetSPExceptionFromSqlException(ConciseFileStateInfo.ConciseFileInfo.SqlSession, ex);
			}
			catch (Exception ex2)
			{
				ULS.SendTraceTag(33690464u, ULSCat.msoulscat_WSS_Cobalt, ULSTraceLevel.Medium, "Exception : {0}", ex2.ToString());
				ULS.PerfmonIncrement(PCID.PutBlobsFail, 1L);
				throw;
			}
		}

		void IAsyncApplyUpdate.Finish()
		{
			using (new SPAsyncThreadDiagnosticsContext(_diagnosticsState))
			{
				WriteToSql();
				_hostBlobStore.IncreaseRuntimeChangeCount();
				_writeToAbsInfos.Clear();
			}
		}

		void IAsyncApplyUpdate.CleanUp()
		{
			using (new SPAsyncThreadDiagnosticsContext(_diagnosticsState))
			{
				AbsHostServices instance = AbsHostServices.Instance;
				if (instance != null && _writeToAbsInfos.Any())
				{
					instance.ScheduleBlobsForDeletion(_writeToAbsInfos.Values.ToList());
					_writeToAbsInfos.Clear();
				}
			}
		}

		private static SPSqlCommand GetPutStreamsCommand(StoreConfig storeConfig, ConciseFileStateInfo conciseFileStateInfo, TransactionContext transactionContext, bool allowInterleavedPuts, long bsnBump, List<long> blobIdsToRemoveFromFile, ICollection<long> blobIdsToMoveFromAllocPartition, out SPStoredProceduresContent.tvpBSNMetadata2 tvpNewBsnData, out object tvpStreamData, out SPStoredProceduresContent.tvpBSNMetadata tvpBsnsAdd, out SPStoredProceduresContent.tvpBSNMetadata tvpBlobIdsDel)
		{
			SPStoredProceduresContent.tvpStreamData_WithAbsLocator newStreamData = null;
			SPSqlCommand result;
			if (storeConfig.SupportsPreviewAlloc)
			{
				result = SPStoredProceduresContent.proc_PutStreamsWithPreviewAllocSupport(conciseFileStateInfo.ConciseFileInfo.SiteId, conciseFileStateInfo.ParentId, conciseFileStateInfo.ConciseFileInfo.DocId, conciseFileStateInfo.HistoricalVersion, (byte)conciseFileStateInfo.Level, (conciseFileStateInfo.ContentVersion == -1) ? ((int?)null) : new int?(conciseFileStateInfo.ContentVersion), conciseFileStateInfo.Partition.GetPartitionForTransactionContext(transactionContext).SqlId, allowInterleavedPuts ? ((long?)null) : ((transactionContext == TransactionContext.MultiSession) ? new long?((long)conciseFileStateInfo.HostBlobStoreIds.MultiSessionStoreBsn) : new long?((long)conciseFileStateInfo.HostBlobStoreIds.StoreBsn)), bsnBump, conciseFileStateInfo.UserId, out tvpNewBsnData, out newStreamData, out tvpBsnsAdd, out tvpBlobIdsDel, blobIdsToRemoveFromFile == null, storeConfig.MaxSizePerPartition, out var blobIdsToMoveFromAlloc);
				tvpStreamData = newStreamData;
				if (blobIdsToMoveFromAllocPartition.Count > 0)
				{
					foreach (long item in blobIdsToMoveFromAllocPartition)
					{
						blobIdsToMoveFromAlloc.Add(item);
					}
				}
			}
			else if (storeConfig.EnableAbsLocationIdOnAbsWrite)
			{
				result = SPStoredProceduresContent.proc_PutStreamsWithAbsLocationIdEx(conciseFileStateInfo.ConciseFileInfo.SiteId, conciseFileStateInfo.ParentId, conciseFileStateInfo.ConciseFileInfo.DocId, conciseFileStateInfo.HistoricalVersion, (byte)conciseFileStateInfo.Level, null, conciseFileStateInfo.Partition.GetPartitionForTransactionContext(transactionContext).SqlId, allowInterleavedPuts ? ((long?)null) : new long?((long)conciseFileStateInfo.HostBlobStoreIds.StoreBsn), bsnBump, conciseFileStateInfo.UserId, out tvpNewBsnData, out newStreamData, out tvpBsnsAdd, out tvpBlobIdsDel, blobIdsToRemoveFromFile == null, storeConfig.MaxSizePerPartition);
				tvpStreamData = newStreamData;
			}
			else if (storeConfig.SupportsNonContentDirectWrite)
			{
				result = SPStoredProceduresContent.proc_PutStreamsEx(conciseFileStateInfo.ConciseFileInfo.SiteId, conciseFileStateInfo.ParentId, conciseFileStateInfo.ConciseFileInfo.DocId, conciseFileStateInfo.HistoricalVersion, (byte)conciseFileStateInfo.Level, null, conciseFileStateInfo.Partition.GetPartitionForTransactionContext(transactionContext).SqlId, allowInterleavedPuts ? ((long?)null) : new long?((long)conciseFileStateInfo.HostBlobStoreIds.StoreBsn), bsnBump, conciseFileStateInfo.UserId, out tvpNewBsnData, out var newStreamData2, out tvpBsnsAdd, out tvpBlobIdsDel, blobIdsToRemoveFromFile == null, storeConfig.MaxSizePerPartition);
				tvpStreamData = newStreamData2;
			}
			else
			{
				result = SPStoredProceduresContent.proc_PutStreams(conciseFileStateInfo.ConciseFileInfo.SiteId, conciseFileStateInfo.ParentId, conciseFileStateInfo.ConciseFileInfo.DocId, conciseFileStateInfo.HistoricalVersion, (byte)conciseFileStateInfo.Level, null, conciseFileStateInfo.Partition.GetPartitionForTransactionContext(transactionContext).SqlId, allowInterleavedPuts ? ((long?)null) : new long?((long)conciseFileStateInfo.HostBlobStoreIds.StoreBsn), bsnBump, conciseFileStateInfo.UserId, out tvpNewBsnData, out var newStreamData3, out tvpBsnsAdd, out tvpBlobIdsDel, blobIdsToRemoveFromFile == null, storeConfig.MaxSizePerPartition);
				tvpStreamData = newStreamData3;
			}
			return result;
		}

		private static void UpdateStreamTVP(long? bsn, byte[] data, int? offset, long? length, byte[] rbsId, Guid? absId, byte[] absInfo, string absLocatorId, object streamData)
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
	}

	private HostBlobStoreMetrics _metrics;

	public override ArrayGuid UniqueId => ConciseFileStateInfo.ConciseFileInfo.DocId;

	public override bool MultiSessionUpdatesSupported => true;

	public override SupportedQueriesFlags SupportedQueries => base.SupportedQueries | SupportedQueriesFlags.BackingFileExistsQuery | SupportedQueriesFlags.ApproxStoreSize;

	public override HostBlobStoreIds HostBlobStoreIds => ConciseFileStateInfo.HostBlobStoreIds;

	public ConciseFileStateInfo ConciseFileStateInfo { get; private set; }

	public SPHostBlobStoreNew(ConciseFileStateInfo conciseFileStateInfo)
	{
		ConciseFileStateInfo = conciseFileStateInfo;
		_metrics = new HostBlobStoreMetrics();
	}

	public override void ExecuteQuery(IEnumerable<StoreQuery> queries)
	{
		if (queries == null)
		{
			return;
		}
		_metrics.Roundtrips++;
		_metrics.Queries++;
		try
		{
			foreach (StoreQuery query3 in queries)
			{
				if (query3 is BackingFileExistsQuery backingFileExistsQuery)
				{
					backingFileExistsQuery.Exists = !ConciseFileStateInfo.IsNewFile;
					continue;
				}
				if (query3 is ExpectedAccessQuery)
				{
					throw new NotSupportedException();
				}
				if (query3 is ApproxStoreSizeQuery approxStoreSizeQuery)
				{
					approxStoreSizeQuery.ApproxSize = ConciseFileStateInfo.ContentLength;
				}
				else
				{
					if (!(query3 is ChangesQuery { BlobBytesQuota: var blobBytesQuota } changesQuery))
					{
						continue;
					}
					ulong? quotaInBytes = ((blobBytesQuota == 0 || changesQuery.BlobBytesQuota == (ulong?)ulong.MaxValue) ? ((ulong?)null) : ((!(changesQuery.BlobBytesQuota > int.MaxValue)) ? changesQuery.BlobBytesQuota : new ulong?(ulong.MaxValue)));
					bool moreBlobs;
					List<Blob> blobsAfterBsn = GetBlobsAfterBsn(TransactionContext.Normal, (long)changesQuery.WaterlineBsn, null, doConsistencyCheck: true, out moreBlobs, allowExpiredBlobs: true, quotaInBytes, changesQuery.ExcludeFilter);
					changesQuery.AreChangesIncomplete = moreBlobs;
					changesQuery.NewWaterlineBsn = changesQuery.WaterlineBsn;
					_metrics.ChangeQueriedBlobs += blobsAfterBsn.Count;
					foreach (Blob item in blobsAfterBsn)
					{
						if (changesQuery.NewWaterlineBsn < item.Bsn)
						{
							changesQuery.NewWaterlineBsn = item.Bsn;
						}
						_metrics.ChangeQueriedBlobBytes += (ulong)item.Data.Length;
					}
					if (!moreBlobs && changesQuery.NewWaterlineBsn < ConciseFileStateInfo.HostBlobStoreIds.StoreBsn)
					{
						changesQuery.NewWaterlineBsn = ConciseFileStateInfo.HostBlobStoreIds.StoreBsn;
					}
					if (changesQuery.IncludeMultiSessionUpdateHostBlobs && !changesQuery.AreChangesIncomplete)
					{
						blobsAfterBsn.AddRange(GetBlobsAfterBsn(TransactionContext.MultiSession, (long)changesQuery.WaterlineBsn, null, doConsistencyCheck: true, out moreBlobs, allowExpiredBlobs: true, quotaInBytes, changesQuery.ExcludeFilter));
						changesQuery.AreChangesIncomplete = moreBlobs;
						changesQuery.NewWaterlineBsn = changesQuery.WaterlineBsn;
						_metrics.ChangeQueriedBlobs += blobsAfterBsn.Count;
						foreach (Blob item2 in blobsAfterBsn)
						{
							if (changesQuery.NewWaterlineBsn < item2.Bsn)
							{
								changesQuery.NewWaterlineBsn = item2.Bsn;
							}
							_metrics.ChangeQueriedBlobBytes += (ulong)item2.Data.Length;
						}
						if (!moreBlobs && changesQuery.NewWaterlineBsn < ConciseFileStateInfo.HostBlobStoreIds.MultiSessionStoreBsn)
						{
							changesQuery.NewWaterlineBsn = ConciseFileStateInfo.HostBlobStoreIds.MultiSessionStoreBsn;
						}
					}
					changesQuery.QueriedBlobs = blobsAfterBsn;
				}
			}
			HashSet<long> hashSet = new HashSet<long>();
			HashSet<long> hashSet2 = new HashSet<long>();
			foreach (BlobQuery item3 in queries.OfType<BlobQuery>())
			{
				if (item3.IncludeMultiSessionUpdateHostBlobs)
				{
					hashSet2.Add((long)item3.HostBlobId);
				}
				else
				{
					hashSet.Add((long)item3.HostBlobId);
				}
			}
			if (hashSet.Count <= 0 && hashSet2.Count <= 0)
			{
				return;
			}
			if (hashSet2.Any())
			{
				List<Blob> blobsById = GetBlobsById(TransactionContext.MultiSession, hashSet2.ToList(), doConsistencyCheck: true);
				foreach (BlobQuery query in from q in queries.OfType<BlobQuery>()
					where q.IncludeMultiSessionUpdateHostBlobs
					select q)
				{
					BlobQuery blobQuery = query;
					Predicate<Blob> match = (Blob x) => x.HostBlobId == query.HostBlobId;
					blobQuery.QueriedBlob = blobsById.Find(match);
					if (query.QueriedBlob != null)
					{
						Blob queriedBlob = query.QueriedBlob;
						_metrics.ReadBlobsFound++;
						_metrics.ReadBlobBytes += (ulong)queriedBlob.Data.Length;
						_metrics.EffectiveReadBlobBytes += HostBlobStoreMetricsExt.GetEffectiveSize((ulong)queriedBlob.Data.Length, GetTargetBlobSize(queriedBlob.ChangeFrequency, isNewFile: false));
					}
					else
					{
						hashSet.Add((long)query.HostBlobId);
					}
				}
			}
			if (hashSet.Count <= 0)
			{
				return;
			}
			List<Blob> blobsById2 = GetBlobsById(TransactionContext.Normal, hashSet.ToList(), doConsistencyCheck: true);
			foreach (BlobQuery query2 in from q in queries.OfType<BlobQuery>()
				where !q.IncludeMultiSessionUpdateHostBlobs || q.QueriedBlob == null
				select q)
			{
				BlobQuery blobQuery2 = query2;
				Predicate<Blob> match2 = (Blob x) => x.HostBlobId == query2.HostBlobId;
				blobQuery2.QueriedBlob = blobsById2.Find(match2);
				if (query2.QueriedBlob != null)
				{
					Blob queriedBlob2 = query2.QueriedBlob;
					_metrics.ReadBlobsFound++;
					_metrics.ReadBlobBytes += (ulong)queriedBlob2.Data.Length;
					_metrics.EffectiveReadBlobBytes += HostBlobStoreMetricsExt.GetEffectiveSize((ulong)queriedBlob2.Data.Length, GetTargetBlobSize(queriedBlob2.ChangeFrequency, isNewFile: false));
				}
				else
				{
					_metrics.ReadBlobsNotFound++;
				}
			}
		}
		catch (Exception ex)
		{
			throw new Cobalt.ErrorException(HostServices.MapExceptionToCobaltError(ex, null), ex);
		}
	}

	public override void RefreshCoherentView()
	{
		throw new NotSupportedException();
	}

	public override HostBlobStoreMetrics GetMetrics()
	{
		return new HostBlobStoreMetrics();
	}

	public override void ApplyUpdate(HostBlobStoreUpdateState updateState)
	{
		PutStreamsHelper putStreamsHelper = new PutStreamsHelper(updateState, this, SPDiagnosticsState.Current);
		putStreamsHelper.WriteToAbs();
		putStreamsHelper.WriteToSql();
	}

	public override async Task<IAsyncApplyUpdate> StartApplyUpdateAsync(HostBlobStoreUpdateState updateState)
	{
		SPDiagnosticsState diagnosticsState = SPDiagnosticsState.Current;
		PutStreamsHelper putStreamsHelper = new PutStreamsHelper(updateState, this, diagnosticsState);
		await Task.Run(delegate
		{
			using (new SPAsyncThreadDiagnosticsContext(diagnosticsState))
			{
				putStreamsHelper.WriteToAbs();
			}
		});
		return putStreamsHelper;
	}

	public override ulong GetTargetBlobSize(BlobChangeFrequency freq, bool isNewFile)
	{
		return (ulong)(isNewFile ? IntegrationUtils.GetNewFileTargetBlobSize() : IntegrationUtils.GetTargetBlobSize());
	}

	private void ConvertBlobExclusionToByteTagRange(BlobTagExcludeFilter excludeFilter, out SPFileStreamType? typeGreaterThanOrEqualFilter, out SPFileStreamType? typeLessThanOrEqualFilter)
	{
		if (ConciseFileStateInfo.StoreSchema == HostBlobStoreSchema.PreBeta1Tagging)
		{
			switch (excludeFilter)
			{
			case BlobTagExcludeFilter.ExcludeHashedData:
			case BlobTagExcludeFilter.ExcludeLeafOrOdbData:
			case BlobTagExcludeFilter.ExcludeHashedAndLeafOrOdbData:
				typeGreaterThanOrEqualFilter = SPFileStreamType.NeedForFullFile;
				typeLessThanOrEqualFilter = SPFileStreamType.NeedForFullFile;
				break;
			default:
				typeGreaterThanOrEqualFilter = SPFileStreamType.NeedForFullFile;
				typeLessThanOrEqualFilter = SPFileStreamType.PreBeta1Max;
				break;
			}
			return;
		}
		switch (excludeFilter)
		{
		default:
			typeGreaterThanOrEqualFilter = SPFileStreamType.LeafOrOdbData;
			typeLessThanOrEqualFilter = SPFileStreamType.HashedLeafOrOdbData;
			break;
		case BlobTagExcludeFilter.ExcludeHashedData:
			typeGreaterThanOrEqualFilter = SPFileStreamType.LeafOrOdbData;
			typeLessThanOrEqualFilter = SPFileStreamType.NeedForFullFile2;
			break;
		case BlobTagExcludeFilter.ExcludeLeafOrOdbData:
			typeGreaterThanOrEqualFilter = SPFileStreamType.NeedForFullFile2;
			typeLessThanOrEqualFilter = SPFileStreamType.HashedData;
			break;
		case BlobTagExcludeFilter.ExcludeHashedAndLeafOrOdbData:
			typeGreaterThanOrEqualFilter = SPFileStreamType.NeedForFullFile2;
			typeLessThanOrEqualFilter = SPFileStreamType.NeedForFullFile2;
			break;
		}
	}

	public List<Blob> GetBlobsAfterBsn(TransactionContext transactionContext, long bsnAfter, SPFileStreamType? typeFilter, bool doConsistencyCheck, out bool moreBlobs, bool allowExpiredBlobs = true, ulong? quotaInBytes = null, BlobTagExcludeFilter? blobTagExcludeFilter = null)
	{
		//IL_030c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0318: Unknown result type (might be due to invalid IL or missing references)
		//IL_032c: Unknown result type (might be due to invalid IL or missing references)
		if (ConciseFileStateInfo.IsNewFile)
		{
			moreBlobs = false;
			return new List<Blob>();
		}
		ulong currentStoreBsn = ConciseFileStateInfo.HostBlobStoreIds.GetCurrentStoreBsn(transactionContext);
		PartitionDefinition partitionForTransactionContext = ConciseFileStateInfo.Partition.GetPartitionForTransactionContext(transactionContext);
		BlobCommitType commitType = ((transactionContext == TransactionContext.MultiSession) ? BlobCommitType.MultiSessionUpdateBlob : BlobCommitType.CommittedBlob);
		SPFileStreamType? typeLessThanOrEqualFilter = null;
		SPFileStreamType? typeGreaterThanOrEqualFilter = null;
		if (blobTagExcludeFilter.HasValue)
		{
			ConvertBlobExclusionToByteTagRange(blobTagExcludeFilter.Value, out typeGreaterThanOrEqualFilter, out typeLessThanOrEqualFilter);
		}
		using (ComponentTracer.Create(ComponentId.FsmGetBlobsAfterBSN, Cobalt.Log.Level.Verbose, "GetBlobsAfterBsn", "d:\\dbs\\el\\zlt\\dev\\sts\\stsom\\Cobalt\\SPReadOnlyHostBlobStore.cs", 378))
		{
			try
			{
				if ((!typeLessThanOrEqualFilter.HasValue && typeGreaterThanOrEqualFilter.HasValue) || (typeLessThanOrEqualFilter.HasValue && !typeGreaterThanOrEqualFilter.HasValue))
				{
					throw SPUtility.GetStandardArgumentException("typeLEQFilter");
				}
				moreBlobs = false;
				SPWebService contentService = SPWebService.ContentService;
				int value = ((contentService == null) ? 64320 : contentService.FileReadChunkSize);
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
						SPContentDatabase sPContentDatabase = (SPContentDatabase)local.GetObject(ConciseFileStateInfo.ConciseFileInfo.ContentDatabaseId);
						SPWebApplication webApplication = sPContentDatabase.WebApplication;
						quotaInBytes = Math.Min(quotaInBytes.Value, webApplication.GetMaxFileSizeForExtensionInBytes(ConciseFileStateInfo.FileType.Extension));
						num = (long)(1 + quotaInBytes.Value / GetTargetBlobSize(BlobChangeFrequency.Unknown, ConciseFileStateInfo.IsNewFile));
					}
					else
					{
						num = null;
						quotaInBytes = null;
					}
				}
				using (new SPSecurityOnOperationScope(SPSecurity.SPOperationCode.ReadOnlyOpenPermissionCheck, new SPNoCheckSecurableObject()))
				{
					using SPSqlCommand sPSqlCommand = SPStoredProceduresContent.proc_GetStreamsAfterBSN(ConciseFileStateInfo.ConciseFileInfo.SiteId, ConciseFileStateInfo.ParentId, ConciseFileStateInfo.ConciseFileInfo.DocId, partitionForTransactionContext.SqlId, ConciseFileStateInfo.HistoricalVersion, (byte)ConciseFileStateInfo.Level, null, doConsistencyCheck ? new long?((long)currentStoreBsn) : ((long?)null), bsnAfter, (byte?)typeFilter, (byte?)typeGreaterThanOrEqualFilter, (byte?)typeLessThanOrEqualFilter, allowExpiredBlobs, value, num);
					BlobReader.GetBlobsResult blobsFromReader = BlobReader.GetBlobsFromReader(ConciseFileStateInfo.ConciseFileInfo.SqlSession, sPSqlCommand, CommandBehavior.SequentialAccess, SPDiagnosticsState.Current, quotaInBytes.HasValue ? new long?((long)quotaInBytes.Value) : ((long?)null));
					List<Blob> list = new List<Blob>();
					foreach (BlobReader.BlobReadResult blob in blobsFromReader.Blobs)
					{
						Blob item = new Blob((ulong)blob.DocumentStreamResult.streamId, (ulong)blob.DocumentStreamResult.bsn, blob.BlobData, BlobChangeFrequency.Unknown, IntegrationUtils.ConvertSPFileStreamTypeToBlobTag((SPFileStreamType)blob.DocumentStreamResult.type, ConciseFileStateInfo.StoreSchema), commitType);
						list.Add(item);
					}
					moreBlobs |= blobsFromReader.OverQuota;
					if (sPSqlCommand.ReturnValue != 0)
					{
						throw SPException.FromWin32(sPSqlCommand.ReturnValue);
					}
					moreBlobs |= num == list.Count;
					ULS.PerfmonIncrement(PCID.GetBlobsAfterBSNSuccess, 1L);
					return list;
				}
			}
			catch (SqlException ex)
			{
				ULS.SendTraceTag(25446612u, ULSCat.msoulscat_WSS_Cobalt, ULSTraceLevel.Medium, "SqlException : {0}", ex.ToString());
				ULS.PerfmonIncrement(PCID.GetBlobsAfterBSNFail, 1L);
				throw SPFileStreamStore.GetSPExceptionFromSqlException(ConciseFileStateInfo.ConciseFileInfo.SqlSession, ex);
			}
			catch (Exception ex2)
			{
				ULS.SendTraceTag(25446613u, ULSCat.msoulscat_WSS_Cobalt, ULSTraceLevel.Medium, "Exception : {0}", ex2.ToString());
				ULS.PerfmonIncrement(PCID.GetBlobsAfterBSNFail, 1L);
				throw;
			}
		}
	}

	public List<Blob> GetBlobsById(TransactionContext transactionContext, List<long> streamIds, bool doConsistencyCheck)
	{
		//IL_0255: Unknown result type (might be due to invalid IL or missing references)
		//IL_0261: Unknown result type (might be due to invalid IL or missing references)
		//IL_0275: Unknown result type (might be due to invalid IL or missing references)
		if (ConciseFileStateInfo.IsNewFile)
		{
			return new List<Blob>();
		}
		ulong currentStoreBsn = ConciseFileStateInfo.HostBlobStoreIds.GetCurrentStoreBsn(transactionContext);
		PartitionDefinition partitionForTransactionContext = ConciseFileStateInfo.Partition.GetPartitionForTransactionContext(transactionContext);
		BlobCommitType commitType = ((transactionContext == TransactionContext.MultiSession) ? BlobCommitType.MultiSessionUpdateBlob : BlobCommitType.CommittedBlob);
		using (ComponentTracer.Create(ComponentId.SharePointHostBlobStore, Cobalt.Log.Level.Verbose, "GetBlobsById", "d:\\dbs\\el\\zlt\\dev\\sts\\stsom\\Cobalt\\SPReadOnlyHostBlobStore.cs", 521))
		{
			try
			{
				SPWebService contentService = SPWebService.ContentService;
				int value = ((contentService == null) ? 64320 : contentService.FileReadChunkSize);
				SPSqlCommand sPSqlCommand;
				if (streamIds.Count == 1)
				{
					sPSqlCommand = SPStoredProceduresContent.proc_GetStreamById(ConciseFileStateInfo.ConciseFileInfo.SiteId, ConciseFileStateInfo.ParentId, ConciseFileStateInfo.ConciseFileInfo.DocId, partitionForTransactionContext.SqlId, ConciseFileStateInfo.HistoricalVersion, (byte)ConciseFileStateInfo.Level, null, doConsistencyCheck ? new long?((long)currentStoreBsn) : ((long?)null), streamIds[0], value);
				}
				else
				{
					sPSqlCommand = SPStoredProceduresContent.proc_GetStreamsById(ConciseFileStateInfo.ConciseFileInfo.SiteId, ConciseFileStateInfo.ParentId, ConciseFileStateInfo.ConciseFileInfo.DocId, partitionForTransactionContext.SqlId, ConciseFileStateInfo.HistoricalVersion, (byte)ConciseFileStateInfo.Level, null, doConsistencyCheck ? new long?((long)currentStoreBsn) : ((long?)null), out var StreamIds, value);
					foreach (long streamId in streamIds)
					{
						StreamIds.Add(streamId);
					}
				}
				using (new SPSecurityOnOperationScope(SPSecurity.SPOperationCode.ReadOnlyOpenPermissionCheck, new SPNoCheckSecurableObject()))
				{
					using (sPSqlCommand)
					{
						BlobReader.GetBlobsResult blobsFromReader = BlobReader.GetBlobsFromReader(ConciseFileStateInfo.ConciseFileInfo.SqlSession, sPSqlCommand, CommandBehavior.SequentialAccess, SPDiagnosticsState.Current);
						List<Blob> list = new List<Blob>();
						foreach (BlobReader.BlobReadResult blob in blobsFromReader.Blobs)
						{
							Blob item = new Blob((ulong)blob.DocumentStreamResult.streamId, (ulong)blob.DocumentStreamResult.bsn, blob.BlobData, BlobChangeFrequency.Unknown, IntegrationUtils.ConvertSPFileStreamTypeToBlobTag((SPFileStreamType)blob.DocumentStreamResult.type, ConciseFileStateInfo.StoreSchema), commitType);
							list.Add(item);
						}
						if (sPSqlCommand.ReturnValue != 0)
						{
							throw SPException.FromWin32(sPSqlCommand.ReturnValue);
						}
						ULS.PerfmonIncrement(PCID.GetBlobsByIdSuccess, 1L);
						return list;
					}
				}
			}
			catch (SqlException ex)
			{
				ULS.SendTraceTag(25446614u, ULSCat.msoulscat_WSS_Cobalt, ULSTraceLevel.Medium, "SqlException : {0}", ex.ToString());
				ULS.PerfmonIncrement(PCID.GetBlobsByIdFail, 1L);
				throw SPFileStreamStore.GetSPExceptionFromSqlException(ConciseFileStateInfo.ConciseFileInfo.SqlSession, ex);
			}
			catch (Exception ex2)
			{
				ULS.SendTraceTag(25446615u, ULSCat.msoulscat_WSS_Cobalt, ULSTraceLevel.Medium, "Exception : {0}", ex2.ToString());
				ULS.PerfmonIncrement(PCID.GetBlobsByIdFail, 1L);
				throw;
			}
		}
	}
}
