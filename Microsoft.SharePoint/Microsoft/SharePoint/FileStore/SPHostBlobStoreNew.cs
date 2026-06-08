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

namespace Microsoft.SharePoint.FileStore
{
	// Token: 0x0200113B RID: 4411
	internal class SPHostBlobStoreNew : HostBlobStoreUsingApplyUpdate
	{
		// Token: 0x0600B0D1 RID: 45265 RVA: 0x00471275 File Offset: 0x0046F475
		public SPHostBlobStoreNew(ConciseFileStateInfo conciseFileStateInfo)
		{
			this.ConciseFileStateInfo = conciseFileStateInfo;
			this._metrics = new HostBlobStoreMetrics();
		}

		// Token: 0x17003530 RID: 13616
		// (get) Token: 0x0600B0D2 RID: 45266 RVA: 0x0047128F File Offset: 0x0046F48F
		public override ArrayGuid UniqueId
		{
			get
			{
				return this.ConciseFileStateInfo.ConciseFileInfo.DocId;
			}
		}

		// Token: 0x17003531 RID: 13617
		// (get) Token: 0x0600B0D3 RID: 45267 RVA: 0x004712A6 File Offset: 0x0046F4A6
		public override bool MultiSessionUpdatesSupported
		{
			get
			{
				return true;
			}
		}

		// Token: 0x17003532 RID: 13618
		// (get) Token: 0x0600B0D4 RID: 45268 RVA: 0x004712A9 File Offset: 0x0046F4A9
		public override HostBlobStore.SupportedQueriesFlags SupportedQueries
		{
			get
			{
				return base.SupportedQueries | HostBlobStore.SupportedQueriesFlags.BackingFileExistsQuery | HostBlobStore.SupportedQueriesFlags.ApproxStoreSize;
			}
		}

		// Token: 0x0600B0D5 RID: 45269 RVA: 0x00471310 File Offset: 0x0046F510
		public override void ExecuteQuery(IEnumerable<StoreQuery> queries)
		{
			if (queries == null)
			{
				return;
			}
			this._metrics.Roundtrips++;
			this._metrics.Queries++;
			try
			{
				foreach (StoreQuery storeQuery in queries)
				{
					HostBlobStore.BackingFileExistsQuery backingFileExistsQuery = storeQuery as HostBlobStore.BackingFileExistsQuery;
					if (backingFileExistsQuery != null)
					{
						backingFileExistsQuery.Exists = !this.ConciseFileStateInfo.IsNewFile;
					}
					else
					{
						HostBlobStore.ExpectedAccessQuery expectedAccessQuery = storeQuery as HostBlobStore.ExpectedAccessQuery;
						if (expectedAccessQuery != null)
						{
							throw new NotSupportedException();
						}
						HostBlobStore.ApproxStoreSizeQuery approxStoreSizeQuery = storeQuery as HostBlobStore.ApproxStoreSizeQuery;
						if (approxStoreSizeQuery != null)
						{
							approxStoreSizeQuery.ApproxSize = this.ConciseFileStateInfo.ContentLength;
						}
						else
						{
							HostBlobStore.ChangesQuery changesQuery = storeQuery as HostBlobStore.ChangesQuery;
							if (changesQuery != null)
							{
								ulong? num;
								if (changesQuery.BlobBytesQuota == 0UL || changesQuery.BlobBytesQuota == 18446744073709551615UL)
								{
									num = null;
								}
								else if (changesQuery.BlobBytesQuota > 2147483647UL)
								{
									num = new ulong?(ulong.MaxValue);
								}
								else
								{
									num = changesQuery.BlobBytesQuota;
								}
								bool flag;
								List<HostBlobStore.Blob> blobsAfterBsn = this.GetBlobsAfterBsn(TransactionContext.Normal, (long)changesQuery.WaterlineBsn, null, true, out flag, true, num, new BlobTagExcludeFilter?(changesQuery.ExcludeFilter));
								changesQuery.AreChangesIncomplete = flag;
								changesQuery.NewWaterlineBsn = changesQuery.WaterlineBsn;
								this._metrics.ChangeQueriedBlobs += blobsAfterBsn.Count;
								foreach (HostBlobStore.Blob blob in blobsAfterBsn)
								{
									if (changesQuery.NewWaterlineBsn < blob.Bsn)
									{
										changesQuery.NewWaterlineBsn = blob.Bsn;
									}
									this._metrics.ChangeQueriedBlobBytes += (ulong)blob.Data.Length;
								}
								if (!flag && changesQuery.NewWaterlineBsn < this.ConciseFileStateInfo.HostBlobStoreIds.StoreBsn)
								{
									changesQuery.NewWaterlineBsn = this.ConciseFileStateInfo.HostBlobStoreIds.StoreBsn;
								}
								if (changesQuery.IncludeMultiSessionUpdateHostBlobs && !changesQuery.AreChangesIncomplete)
								{
									blobsAfterBsn.AddRange(this.GetBlobsAfterBsn(TransactionContext.MultiSession, (long)changesQuery.WaterlineBsn, null, true, out flag, true, num, new BlobTagExcludeFilter?(changesQuery.ExcludeFilter)));
									changesQuery.AreChangesIncomplete = flag;
									changesQuery.NewWaterlineBsn = changesQuery.WaterlineBsn;
									this._metrics.ChangeQueriedBlobs += blobsAfterBsn.Count;
									foreach (HostBlobStore.Blob blob2 in blobsAfterBsn)
									{
										if (changesQuery.NewWaterlineBsn < blob2.Bsn)
										{
											changesQuery.NewWaterlineBsn = blob2.Bsn;
										}
										this._metrics.ChangeQueriedBlobBytes += (ulong)blob2.Data.Length;
									}
									if (!flag && changesQuery.NewWaterlineBsn < this.ConciseFileStateInfo.HostBlobStoreIds.MultiSessionStoreBsn)
									{
										changesQuery.NewWaterlineBsn = this.ConciseFileStateInfo.HostBlobStoreIds.MultiSessionStoreBsn;
									}
								}
								changesQuery.QueriedBlobs = blobsAfterBsn;
							}
						}
					}
				}
				HashSet<long> hashSet = new HashSet<long>();
				HashSet<long> hashSet2 = new HashSet<long>();
				foreach (HostBlobStore.BlobQuery blobQuery in queries.OfType<HostBlobStore.BlobQuery>())
				{
					if (blobQuery.IncludeMultiSessionUpdateHostBlobs)
					{
						hashSet2.Add((long)blobQuery.HostBlobId);
					}
					else
					{
						hashSet.Add((long)blobQuery.HostBlobId);
					}
				}
				if (hashSet.Count > 0 || hashSet2.Count > 0)
				{
					if (hashSet2.Any<long>())
					{
						List<HostBlobStore.Blob> blobsById = this.GetBlobsById(TransactionContext.MultiSession, hashSet2.ToList<long>(), true);
						using (IEnumerator<HostBlobStore.BlobQuery> enumerator5 = (from q in queries.OfType<HostBlobStore.BlobQuery>()
							where q.IncludeMultiSessionUpdateHostBlobs
							select q).GetEnumerator())
						{
							while (enumerator5.MoveNext())
							{
								HostBlobStore.BlobQuery query2 = enumerator5.Current;
								query2.QueriedBlob = blobsById.Find((HostBlobStore.Blob x) => x.HostBlobId == query2.HostBlobId);
								if (query2.QueriedBlob != null)
								{
									HostBlobStore.Blob queriedBlob = query2.QueriedBlob;
									this._metrics.ReadBlobsFound++;
									this._metrics.ReadBlobBytes += (ulong)queriedBlob.Data.Length;
									this._metrics.EffectiveReadBlobBytes += HostBlobStoreMetricsExt.GetEffectiveSize((ulong)queriedBlob.Data.Length, this.GetTargetBlobSize(queriedBlob.ChangeFrequency, false));
								}
								else
								{
									hashSet.Add((long)query2.HostBlobId);
								}
							}
						}
					}
					if (hashSet.Count > 0)
					{
						List<HostBlobStore.Blob> blobsById2 = this.GetBlobsById(TransactionContext.Normal, hashSet.ToList<long>(), true);
						using (IEnumerator<HostBlobStore.BlobQuery> enumerator6 = (from q in queries.OfType<HostBlobStore.BlobQuery>()
							where !q.IncludeMultiSessionUpdateHostBlobs || q.QueriedBlob == null
							select q).GetEnumerator())
						{
							while (enumerator6.MoveNext())
							{
								HostBlobStore.BlobQuery query = enumerator6.Current;
								query.QueriedBlob = blobsById2.Find((HostBlobStore.Blob x) => x.HostBlobId == query.HostBlobId);
								if (query.QueriedBlob != null)
								{
									HostBlobStore.Blob queriedBlob2 = query.QueriedBlob;
									this._metrics.ReadBlobsFound++;
									this._metrics.ReadBlobBytes += (ulong)queriedBlob2.Data.Length;
									this._metrics.EffectiveReadBlobBytes += HostBlobStoreMetricsExt.GetEffectiveSize((ulong)queriedBlob2.Data.Length, this.GetTargetBlobSize(queriedBlob2.ChangeFrequency, false));
								}
								else
								{
									this._metrics.ReadBlobsNotFound++;
								}
							}
						}
					}
				}
			}
			catch (Exception ex)
			{
				throw new global::Cobalt.ErrorException(Microsoft.SharePoint.HostServices.MapExceptionToCobaltError(ex, null), ex, 0U);
			}
		}

		// Token: 0x17003533 RID: 13619
		// (get) Token: 0x0600B0D6 RID: 45270 RVA: 0x00471A30 File Offset: 0x0046FC30
		public override HostBlobStoreIds HostBlobStoreIds
		{
			get
			{
				return this.ConciseFileStateInfo.HostBlobStoreIds;
			}
		}

		// Token: 0x0600B0D7 RID: 45271 RVA: 0x00471A3D File Offset: 0x0046FC3D
		public override void RefreshCoherentView()
		{
			throw new NotSupportedException();
		}

		// Token: 0x0600B0D8 RID: 45272 RVA: 0x00471A44 File Offset: 0x0046FC44
		public override HostBlobStoreMetrics GetMetrics()
		{
			return new HostBlobStoreMetrics();
		}

		// Token: 0x0600B0D9 RID: 45273 RVA: 0x00471A4C File Offset: 0x0046FC4C
		public override void ApplyUpdate(HostBlobStoreUpdateState updateState)
		{
			SPHostBlobStoreNew.PutStreamsHelper putStreamsHelper = new SPHostBlobStoreNew.PutStreamsHelper(updateState, this, SPDiagnosticsState.Current);
			putStreamsHelper.WriteToAbs();
			putStreamsHelper.WriteToSql();
		}

		// Token: 0x0600B0DA RID: 45274 RVA: 0x00471BEC File Offset: 0x0046FDEC
		public override async Task<IAsyncApplyUpdate> StartApplyUpdateAsync(HostBlobStoreUpdateState updateState)
		{
			SPDiagnosticsState diagnosticsState = SPDiagnosticsState.Current;
			SPHostBlobStoreNew.PutStreamsHelper putStreamsHelper = new SPHostBlobStoreNew.PutStreamsHelper(updateState, this, diagnosticsState);
			await Task.Run(delegate
			{
				using (new SPAsyncThreadDiagnosticsContext(diagnosticsState))
				{
					putStreamsHelper.WriteToAbs();
				}
			});
			return putStreamsHelper;
		}

		// Token: 0x0600B0DB RID: 45275 RVA: 0x00471C3A File Offset: 0x0046FE3A
		public override ulong GetTargetBlobSize(BlobChangeFrequency freq, bool isNewFile)
		{
			return (ulong)((long)(isNewFile ? IntegrationUtils.GetNewFileTargetBlobSize() : IntegrationUtils.GetTargetBlobSize()));
		}

		// Token: 0x0600B0DC RID: 45276 RVA: 0x00471C4C File Offset: 0x0046FE4C
		private void ConvertBlobExclusionToByteTagRange(BlobTagExcludeFilter excludeFilter, out SPFileStreamType? typeGreaterThanOrEqualFilter, out SPFileStreamType? typeLessThanOrEqualFilter)
		{
			if (this.ConciseFileStateInfo.StoreSchema == HostBlobStoreSchema.PreBeta1Tagging)
			{
				switch (excludeFilter)
				{
				case BlobTagExcludeFilter.ExcludeHashedData:
				case BlobTagExcludeFilter.ExcludeLeafOrOdbData:
				case BlobTagExcludeFilter.ExcludeHashedAndLeafOrOdbData:
					typeGreaterThanOrEqualFilter = new SPFileStreamType?(SPFileStreamType.NeedForFullFile);
					typeLessThanOrEqualFilter = new SPFileStreamType?(SPFileStreamType.NeedForFullFile);
					return;
				default:
					typeGreaterThanOrEqualFilter = new SPFileStreamType?(SPFileStreamType.NeedForFullFile);
					typeLessThanOrEqualFilter = new SPFileStreamType?(SPFileStreamType.PreBeta1Max);
					return;
				}
			}
			else
			{
				switch (excludeFilter)
				{
				default:
					typeGreaterThanOrEqualFilter = new SPFileStreamType?(SPFileStreamType.LeafOrOdbData);
					typeLessThanOrEqualFilter = new SPFileStreamType?(SPFileStreamType.HashedLeafOrOdbData);
					return;
				case BlobTagExcludeFilter.ExcludeHashedData:
					typeGreaterThanOrEqualFilter = new SPFileStreamType?(SPFileStreamType.LeafOrOdbData);
					typeLessThanOrEqualFilter = new SPFileStreamType?(SPFileStreamType.NeedForFullFile2);
					return;
				case BlobTagExcludeFilter.ExcludeLeafOrOdbData:
					typeGreaterThanOrEqualFilter = new SPFileStreamType?(SPFileStreamType.NeedForFullFile2);
					typeLessThanOrEqualFilter = new SPFileStreamType?(SPFileStreamType.HashedData);
					return;
				case BlobTagExcludeFilter.ExcludeHashedAndLeafOrOdbData:
					typeGreaterThanOrEqualFilter = new SPFileStreamType?(SPFileStreamType.NeedForFullFile2);
					typeLessThanOrEqualFilter = new SPFileStreamType?(SPFileStreamType.NeedForFullFile2);
					return;
				}
			}
		}

		// Token: 0x0600B0DD RID: 45277 RVA: 0x00471D34 File Offset: 0x0046FF34
		public List<HostBlobStore.Blob> GetBlobsAfterBsn(TransactionContext transactionContext, long bsnAfter, SPFileStreamType? typeFilter, bool doConsistencyCheck, out bool moreBlobs, bool allowExpiredBlobs = true, ulong? quotaInBytes = null, BlobTagExcludeFilter? blobTagExcludeFilter = null)
		{
			if (this.ConciseFileStateInfo.IsNewFile)
			{
				moreBlobs = false;
				return new List<HostBlobStore.Blob>();
			}
			ulong currentStoreBsn = this.ConciseFileStateInfo.HostBlobStoreIds.GetCurrentStoreBsn(transactionContext);
			PartitionDefinition partitionForTransactionContext = this.ConciseFileStateInfo.Partition.GetPartitionForTransactionContext(transactionContext);
			BlobCommitType blobCommitType = ((transactionContext == TransactionContext.MultiSession) ? BlobCommitType.MultiSessionUpdateBlob : BlobCommitType.CommittedBlob);
			SPFileStreamType? spfileStreamType = null;
			SPFileStreamType? spfileStreamType2 = null;
			if (blobTagExcludeFilter != null)
			{
				this.ConvertBlobExclusionToByteTagRange(blobTagExcludeFilter.Value, out spfileStreamType2, out spfileStreamType);
			}
			List<HostBlobStore.Blob> list2;
			using (ComponentTracer.Create(ComponentId.FsmGetBlobsAfterBSN, global::Cobalt.Log.Level.Verbose, "GetBlobsAfterBsn", "d:\\dbs\\el\\zlt\\dev\\sts\\stsom\\Cobalt\\SPReadOnlyHostBlobStore.cs", 378))
			{
				try
				{
					if ((spfileStreamType == null && spfileStreamType2 != null) || (spfileStreamType != null && spfileStreamType2 == null))
					{
						throw SPUtility.GetStandardArgumentException("typeLEQFilter");
					}
					moreBlobs = false;
					SPWebService contentService = SPWebService.ContentService;
					int num = ((contentService == null) ? 64320 : contentService.FileReadChunkSize);
					long? num2;
					if (quotaInBytes == null)
					{
						num2 = null;
					}
					else
					{
						SPFarm local = SPFarm.Local;
						if (local != null)
						{
							SPContentDatabase spcontentDatabase = (SPContentDatabase)local.GetObject(this.ConciseFileStateInfo.ConciseFileInfo.ContentDatabaseId);
							SPWebApplication webApplication = spcontentDatabase.WebApplication;
							quotaInBytes = new ulong?(Math.Min(quotaInBytes.Value, webApplication.GetMaxFileSizeForExtensionInBytes(this.ConciseFileStateInfo.FileType.Extension)));
							num2 = new long?((long)(1UL + quotaInBytes.Value / this.GetTargetBlobSize(BlobChangeFrequency.Unknown, this.ConciseFileStateInfo.IsNewFile)));
						}
						else
						{
							num2 = null;
							quotaInBytes = null;
						}
					}
					using (new SPSecurityOnOperationScope(SPSecurity.SPOperationCode.ReadOnlyOpenPermissionCheck, new SPNoCheckSecurableObject()))
					{
						Guid? guid = new Guid?(this.ConciseFileStateInfo.ConciseFileInfo.SiteId);
						Guid? guid2 = new Guid?(this.ConciseFileStateInfo.ParentId);
						Guid? guid3 = new Guid?(this.ConciseFileStateInfo.ConciseFileInfo.DocId);
						byte? b = new byte?(partitionForTransactionContext.SqlId);
						int? num3 = new int?(this.ConciseFileStateInfo.HistoricalVersion);
						byte? b2 = new byte?((byte)this.ConciseFileStateInfo.Level);
						int? num4 = null;
						long? num5 = (doConsistencyCheck ? new long?((long)currentStoreBsn) : null);
						long? num6 = new long?(bsnAfter);
						SPFileStreamType? spfileStreamType3 = typeFilter;
						byte? b3 = ((spfileStreamType3 != null) ? new byte?((byte)spfileStreamType3.GetValueOrDefault()) : null);
						SPFileStreamType? spfileStreamType4 = spfileStreamType2;
						byte? b4 = ((spfileStreamType4 != null) ? new byte?((byte)spfileStreamType4.GetValueOrDefault()) : null);
						SPFileStreamType? spfileStreamType5 = spfileStreamType;
						using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_GetStreamsAfterBSN(guid, guid2, guid3, b, num3, b2, num4, num5, num6, b3, b4, (spfileStreamType5 != null) ? new byte?((byte)spfileStreamType5.GetValueOrDefault()) : null, new bool?(allowExpiredBlobs), new int?(num), num2))
						{
							BlobReader.GetBlobsResult blobsFromReader = BlobReader.GetBlobsFromReader(this.ConciseFileStateInfo.ConciseFileInfo.SqlSession, spsqlCommand, CommandBehavior.SequentialAccess, SPDiagnosticsState.Current, (quotaInBytes != null) ? new long?((long)quotaInBytes.Value) : null);
							List<HostBlobStore.Blob> list = new List<HostBlobStore.Blob>();
							foreach (BlobReader.BlobReadResult blobReadResult in blobsFromReader.Blobs)
							{
								HostBlobStore.Blob blob = new HostBlobStore.Blob((ulong)blobReadResult.DocumentStreamResult.streamId, (ulong)blobReadResult.DocumentStreamResult.bsn, blobReadResult.BlobData, BlobChangeFrequency.Unknown, IntegrationUtils.ConvertSPFileStreamTypeToBlobTag((SPFileStreamType)blobReadResult.DocumentStreamResult.type, this.ConciseFileStateInfo.StoreSchema), blobCommitType);
								list.Add(blob);
							}
							moreBlobs |= blobsFromReader.OverQuota;
							if (spsqlCommand.ReturnValue != 0)
							{
								throw SPException.FromWin32(spsqlCommand.ReturnValue);
							}
							moreBlobs |= num2 == (long)list.Count;
							ULS.PerfmonIncrement(PCID.GetBlobsAfterBSNSuccess, 1L);
							list2 = list;
						}
					}
				}
				catch (SqlException ex)
				{
					ULS.SendTraceTag(25446612U, ULSCat.msoulscat_WSS_Cobalt, ULSTraceLevel.Medium, "SqlException : {0}", new object[] { ex.ToString() });
					ULS.PerfmonIncrement(PCID.GetBlobsAfterBSNFail, 1L);
					throw SPFileStreamStore.GetSPExceptionFromSqlException(this.ConciseFileStateInfo.ConciseFileInfo.SqlSession, ex);
				}
				catch (Exception ex2)
				{
					ULS.SendTraceTag(25446613U, ULSCat.msoulscat_WSS_Cobalt, ULSTraceLevel.Medium, "Exception : {0}", new object[] { ex2.ToString() });
					ULS.PerfmonIncrement(PCID.GetBlobsAfterBSNFail, 1L);
					throw;
				}
			}
			return list2;
		}

		// Token: 0x0600B0DE RID: 45278 RVA: 0x00472258 File Offset: 0x00470458
		public List<HostBlobStore.Blob> GetBlobsById(TransactionContext transactionContext, List<long> streamIds, bool doConsistencyCheck)
		{
			if (this.ConciseFileStateInfo.IsNewFile)
			{
				return new List<HostBlobStore.Blob>();
			}
			ulong currentStoreBsn = this.ConciseFileStateInfo.HostBlobStoreIds.GetCurrentStoreBsn(transactionContext);
			PartitionDefinition partitionForTransactionContext = this.ConciseFileStateInfo.Partition.GetPartitionForTransactionContext(transactionContext);
			BlobCommitType blobCommitType = ((transactionContext == TransactionContext.MultiSession) ? BlobCommitType.MultiSessionUpdateBlob : BlobCommitType.CommittedBlob);
			List<HostBlobStore.Blob> list2;
			using (ComponentTracer.Create(ComponentId.SharePointHostBlobStore, global::Cobalt.Log.Level.Verbose, "GetBlobsById", "d:\\dbs\\el\\zlt\\dev\\sts\\stsom\\Cobalt\\SPReadOnlyHostBlobStore.cs", 521))
			{
				try
				{
					SPWebService contentService = SPWebService.ContentService;
					int num = ((contentService == null) ? 64320 : contentService.FileReadChunkSize);
					SPSqlCommand spsqlCommand;
					if (streamIds.Count == 1)
					{
						spsqlCommand = SPStoredProceduresContent.proc_GetStreamById(new Guid?(this.ConciseFileStateInfo.ConciseFileInfo.SiteId), new Guid?(this.ConciseFileStateInfo.ParentId), new Guid?(this.ConciseFileStateInfo.ConciseFileInfo.DocId), new byte?(partitionForTransactionContext.SqlId), new int?(this.ConciseFileStateInfo.HistoricalVersion), new byte?((byte)this.ConciseFileStateInfo.Level), null, doConsistencyCheck ? new long?((long)currentStoreBsn) : null, new long?(streamIds[0]), new int?(num));
					}
					else
					{
						SPStoredProceduresContent.tvpArrayOfBigInts tvpArrayOfBigInts;
						spsqlCommand = SPStoredProceduresContent.proc_GetStreamsById(new Guid?(this.ConciseFileStateInfo.ConciseFileInfo.SiteId), new Guid?(this.ConciseFileStateInfo.ParentId), new Guid?(this.ConciseFileStateInfo.ConciseFileInfo.DocId), new byte?(partitionForTransactionContext.SqlId), new int?(this.ConciseFileStateInfo.HistoricalVersion), new byte?((byte)this.ConciseFileStateInfo.Level), null, doConsistencyCheck ? new long?((long)currentStoreBsn) : null, out tvpArrayOfBigInts, new int?(num));
						foreach (long num2 in streamIds)
						{
							tvpArrayOfBigInts.Add(new long?(num2));
						}
					}
					using (new SPSecurityOnOperationScope(SPSecurity.SPOperationCode.ReadOnlyOpenPermissionCheck, new SPNoCheckSecurableObject()))
					{
						using (spsqlCommand)
						{
							BlobReader.GetBlobsResult blobsFromReader = BlobReader.GetBlobsFromReader(this.ConciseFileStateInfo.ConciseFileInfo.SqlSession, spsqlCommand, CommandBehavior.SequentialAccess, SPDiagnosticsState.Current, null);
							List<HostBlobStore.Blob> list = new List<HostBlobStore.Blob>();
							foreach (BlobReader.BlobReadResult blobReadResult in blobsFromReader.Blobs)
							{
								HostBlobStore.Blob blob = new HostBlobStore.Blob((ulong)blobReadResult.DocumentStreamResult.streamId, (ulong)blobReadResult.DocumentStreamResult.bsn, blobReadResult.BlobData, BlobChangeFrequency.Unknown, IntegrationUtils.ConvertSPFileStreamTypeToBlobTag((SPFileStreamType)blobReadResult.DocumentStreamResult.type, this.ConciseFileStateInfo.StoreSchema), blobCommitType);
								list.Add(blob);
							}
							if (spsqlCommand.ReturnValue != 0)
							{
								throw SPException.FromWin32(spsqlCommand.ReturnValue);
							}
							ULS.PerfmonIncrement(PCID.GetBlobsByIdSuccess, 1L);
							list2 = list;
						}
					}
				}
				catch (SqlException ex)
				{
					ULS.SendTraceTag(25446614U, ULSCat.msoulscat_WSS_Cobalt, ULSTraceLevel.Medium, "SqlException : {0}", new object[] { ex.ToString() });
					ULS.PerfmonIncrement(PCID.GetBlobsByIdFail, 1L);
					throw SPFileStreamStore.GetSPExceptionFromSqlException(this.ConciseFileStateInfo.ConciseFileInfo.SqlSession, ex);
				}
				catch (Exception ex2)
				{
					ULS.SendTraceTag(25446615U, ULSCat.msoulscat_WSS_Cobalt, ULSTraceLevel.Medium, "Exception : {0}", new object[] { ex2.ToString() });
					ULS.PerfmonIncrement(PCID.GetBlobsByIdFail, 1L);
					throw;
				}
			}
			return list2;
		}

		// Token: 0x17003534 RID: 13620
		// (get) Token: 0x0600B0DF RID: 45279 RVA: 0x004726A8 File Offset: 0x004708A8
		// (set) Token: 0x0600B0E0 RID: 45280 RVA: 0x004726B0 File Offset: 0x004708B0
		public ConciseFileStateInfo ConciseFileStateInfo { get; private set; }

		// Token: 0x04006563 RID: 25955
		private HostBlobStoreMetrics _metrics;

		// Token: 0x0200113C RID: 4412
		private class PutStreamsHelper : IAsyncApplyUpdate
		{
			// Token: 0x17003535 RID: 13621
			// (get) Token: 0x0600B0E3 RID: 45283 RVA: 0x004726B9 File Offset: 0x004708B9
			private ConciseFileStateInfo ConciseFileStateInfo
			{
				get
				{
					return this._hostBlobStore.ConciseFileStateInfo;
				}
			}

			// Token: 0x0600B0E4 RID: 45284 RVA: 0x00472768 File Offset: 0x00470968
			public PutStreamsHelper(HostBlobStoreUpdateState updateState, SPHostBlobStoreNew hostBlobStore, SPDiagnosticsState diagnosticsState)
			{
				SPHostBlobStoreNew.PutStreamsHelper <>4__this = this;
				this._hostBlobStore = hostBlobStore;
				this._diagnosticsState = diagnosticsState;
				SPBasePermissions spbasePermissions = SPBasePermissions.ViewListItems | SPBasePermissions.EditListItems | SPBasePermissions.Open;
				SPBasePermissions spbasePermissions2 = spbasePermissions;
				if (spbasePermissions2 != (spbasePermissions & this.ConciseFileStateInfo.EffectivePermMask))
				{
					SPGlobal.HandleUnauthorizedAccessException(new UnauthorizedAccessException(), false);
				}
				this._transactionContext = updateState.TransactionContext;
				this._storeConfig = new StoreConfig(SPFarm.Local, this.ConciseFileStateInfo, this.ConciseFileStateInfo.Partition == PartitionDefinition.Content);
				this._bnsBump = (long)(updateState.IdAllocator.FinishingStoreBsn - updateState.IdAllocator.StartingStoreBsn);
				this._updatedStoreIdState = updateState.IdAllocator.UpdatedIdState;
				this._writeToAbsInfos = new Dictionary<long, AbsBlobInfo>();
				this._blobsToAdd = updateState.UpdatedBlobs.Values.Select<HostBlobStore.Blob, SPHostBlob>((HostBlobStore.Blob blob) => new SPHostBlob((long)blob.Bsn, (long)blob.HostBlobId, blob.Data, IntegrationUtils.ConvertBlobTagToSPFileStreamType(blob.Tag, this.ConciseFileStateInfo.StoreSchema), this.ConciseFileStateInfo.Partition.GetPartitionForTransactionContext(this._transactionContext).Expiration)).ToList<SPHostBlob>();
				this._blobIdsToRemoveFromFile = updateState.Deletes.Select<ulong, long>((ulong x) => (long)x).ToList<long>();
				this._blobIdsToRemoveFromFile.AddRange(from blob in updateState.UpdatedBlobs.Values
					where blob.HostBlobId <= updateState.IdAllocator.StartingStoreBsn && !updateState.Deletes.Contains(blob.HostBlobId)
					select (long)blob.HostBlobId);
				this._blobIdsToMoveFromAllocPartition = updateState.CommitMultiSessions.Select<ulong, long>((ulong x) => (long)x).ToList<long>();
			}

			// Token: 0x0600B0E5 RID: 45285 RVA: 0x0047297C File Offset: 0x00470B7C
			public void WriteToAbs()
			{
				try
				{
					if (this._blobsToAdd.Count > 0 && this._storeConfig.DirectWriteToAzureEnabled)
					{
						foreach (SPHostBlob sphostBlob in this._blobsToAdd)
						{
							this._writeToAbsInfos.Add(sphostBlob.Id, AbsBlobInfo.ForWrite(new StreamFromBytes(sphostBlob.Data, default(PositiveInt), false)));
						}
						SPFileStreamStore.WriteToAzure(this.ConciseFileStateInfo.ConciseFileInfo.SiteId, this._writeToAbsInfos.Values.ToList<AbsBlobInfo>(), this._storeConfig.SiteHasSiteKeyEnabled);
					}
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(34939012U, ULSCat.msoulscat_WSS_Cobalt, ULSTraceLevel.Medium, "Exception : {0}", new object[] { ex.ToString() });
					ULS.PerfmonIncrement(PCID.PutBlobsFail, 1L);
					throw;
				}
			}

			// Token: 0x0600B0E6 RID: 45286 RVA: 0x00472A8C File Offset: 0x00470C8C
			public void WriteToSql()
			{
				try
				{
					SPStoredProceduresContent.tvpBSNMetadata2 tvpBSNMetadata;
					object obj;
					SPStoredProceduresContent.tvpBSNMetadata tvpBSNMetadata2;
					SPStoredProceduresContent.tvpBSNMetadata tvpBSNMetadata3;
					using (SPSqlCommand putStreamsCommand = SPHostBlobStoreNew.PutStreamsHelper.GetPutStreamsCommand(this._storeConfig, this.ConciseFileStateInfo, this._transactionContext, false, this._bnsBump, this._blobIdsToRemoveFromFile, this._blobIdsToMoveFromAllocPartition, out tvpBSNMetadata, out obj, out tvpBSNMetadata2, out tvpBSNMetadata3))
					{
						foreach (SPHostBlob sphostBlob in this._blobsToAdd)
						{
							tvpBSNMetadata.Add(new Guid?(this.ConciseFileStateInfo.ConciseFileInfo.DocId), new byte?(this.ConciseFileStateInfo.Partition.GetPartitionForTransactionContext(this._transactionContext).SqlId), new long?(sphostBlob.BSN), new long?(sphostBlob.Id), new byte?((byte)sphostBlob.Type), new int?((int)sphostBlob.Data.Length), sphostBlob.ExpirationUTC);
							if (this._writeToAbsInfos != null && this._writeToAbsInfos.ContainsKey(sphostBlob.Id) && this._writeToAbsInfos[sphostBlob.Id].Result.ErrorCode == ErrorCodes.Nil)
							{
								AbsBlobInfo absBlobInfo = this._writeToAbsInfos[sphostBlob.Id];
								SPHostBlobStoreNew.PutStreamsHelper.UpdateStreamTVP(new long?(sphostBlob.BSN), null, new int?(0), new long?(sphostBlob.Data.Length), null, new Guid?(new Guid(absBlobInfo.AbsId)), absBlobInfo.AbsInfoBytes, absBlobInfo.AbsLocatorId, obj);
								ResourceMonitor.AddAbsBlobWrites(1UL);
							}
							else
							{
								bool flag;
								byte[] array;
								SPCoordinatedStreamBufferFactory.WriteRemote(this.ConciseFileStateInfo.ConciseFileInfo.RbsCollectionId, this.ConciseFileStateInfo.ConciseFileInfo.ContentDatabaseId, new StreamFromBytes(sphostBlob.Data, default(PositiveInt), false), ContentStorage.AutoDetect, out flag, out array);
								if (flag)
								{
									SPHostBlobStoreNew.PutStreamsHelper.UpdateStreamTVP(new long?(sphostBlob.BSN), null, new int?(0), new long?(sphostBlob.Data.Length), array, null, null, null, obj);
								}
								else
								{
									Bytes data = sphostBlob.Data;
									int num = 0;
									int num2 = (int)data.Length;
									int num3;
									for (;;)
									{
										num3 = Math.Min(num2, 64320);
										byte[] array2 = new byte[num3];
										int num4 = data.ReadIfPossible((long)num, array2, 0, array2.Length);
										if (array2.Length != num4)
										{
											break;
										}
										SPHostBlobStoreNew.PutStreamsHelper.UpdateStreamTVP(new long?(sphostBlob.BSN), array2, new int?(num), new long?((long)num4), null, null, null, null, obj);
										num += num4;
										num2 -= num4;
										if (num4 <= 0 || num2 <= 0)
										{
											goto IL_02D7;
										}
									}
									ULS.SendTraceTag(33690461U, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.High, "Stream read to the end unexpectedly. Stream length:[{0}]; totalOffset:[{1}]; expectedResultBufferSize:[{2}]", new object[]
									{
										sphostBlob.Data.Length,
										num,
										num3
									});
									throw new EndOfStreamException();
									IL_02D7:
									ResourceMonitor.AddSqlBlobWrites(1UL);
								}
							}
						}
						foreach (long num5 in this._blobIdsToRemoveFromFile)
						{
							tvpBSNMetadata3.Add(new Guid?(Guid.Empty), new byte?(0), new long?(0L), new long?(num5), new byte?(0), new int?(0));
						}
						foreach (SPHostBlob sphostBlob2 in this._blobsToAdd)
						{
							tvpBSNMetadata2.Add(new Guid?(Guid.Empty), new byte?(0), new long?(sphostBlob2.BSN), new long?(sphostBlob2.Id), new byte?(0), new int?(0));
						}
						bool bindRequestGuid = this.ConciseFileStateInfo.ConciseFileInfo.SqlSession.BindRequestGuid;
						try
						{
							this.ConciseFileStateInfo.ConciseFileInfo.SqlSession.BindRequestGuid = !this._storeConfig.NeedRemoveRequestGuid;
							this.ConciseFileStateInfo.ConciseFileInfo.SqlSession.ExecuteNonQuery(putStreamsCommand);
						}
						finally
						{
							this.ConciseFileStateInfo.ConciseFileInfo.SqlSession.BindRequestGuid = bindRequestGuid;
						}
						if (putStreamsCommand.ReturnValue != 0)
						{
							ULS.SendTraceTag(33690462U, ULSCat.msoulscat_WSS_Cobalt, ULSTraceLevel.Medium, "NonZeroPutStreamsCmdReturnValue : {0}", new object[] { putStreamsCommand.ReturnValue });
							throw SPException.FromWin32(putStreamsCommand.ReturnValue);
						}
					}
					this._hostBlobStore.ConciseFileStateInfo = this._hostBlobStore.ConciseFileStateInfo.GetUpdated(this._updatedStoreIdState, null, this._transactionContext);
					ULS.PerfmonIncrement(PCID.PutBlobsSuccess, 1L);
				}
				catch (SqlException ex)
				{
					ULS.SendTraceTag(33690463U, ULSCat.msoulscat_WSS_Cobalt, ULSTraceLevel.Medium, "SqlException : {0}", new object[] { ex.ToString() });
					ULS.PerfmonIncrement(PCID.PutBlobsFail, 1L);
					throw SPFileStreamStore.GetSPExceptionFromSqlException(this.ConciseFileStateInfo.ConciseFileInfo.SqlSession, ex);
				}
				catch (Exception ex2)
				{
					ULS.SendTraceTag(33690464U, ULSCat.msoulscat_WSS_Cobalt, ULSTraceLevel.Medium, "Exception : {0}", new object[] { ex2.ToString() });
					ULS.PerfmonIncrement(PCID.PutBlobsFail, 1L);
					throw;
				}
			}

			// Token: 0x0600B0E7 RID: 45287 RVA: 0x004730A0 File Offset: 0x004712A0
			void IAsyncApplyUpdate.Finish()
			{
				using (new SPAsyncThreadDiagnosticsContext(this._diagnosticsState))
				{
					this.WriteToSql();
					this._hostBlobStore.IncreaseRuntimeChangeCount();
					this._writeToAbsInfos.Clear();
				}
			}

			// Token: 0x0600B0E8 RID: 45288 RVA: 0x004730F4 File Offset: 0x004712F4
			void IAsyncApplyUpdate.CleanUp()
			{
				using (new SPAsyncThreadDiagnosticsContext(this._diagnosticsState))
				{
					AbsHostServices instance = AbsHostServices.Instance;
					if (instance != null && this._writeToAbsInfos.Any<KeyValuePair<long, AbsBlobInfo>>())
					{
						instance.ScheduleBlobsForDeletion(this._writeToAbsInfos.Values.ToList<AbsBlobInfo>());
						this._writeToAbsInfos.Clear();
					}
				}
			}

			// Token: 0x0600B0E9 RID: 45289 RVA: 0x00473160 File Offset: 0x00471360
			private static SPSqlCommand GetPutStreamsCommand(StoreConfig storeConfig, ConciseFileStateInfo conciseFileStateInfo, TransactionContext transactionContext, bool allowInterleavedPuts, long bsnBump, List<long> blobIdsToRemoveFromFile, ICollection<long> blobIdsToMoveFromAllocPartition, out SPStoredProceduresContent.tvpBSNMetadata2 tvpNewBsnData, out object tvpStreamData, out SPStoredProceduresContent.tvpBSNMetadata tvpBsnsAdd, out SPStoredProceduresContent.tvpBSNMetadata tvpBlobIdsDel)
			{
				SPStoredProceduresContent.tvpStreamData_WithAbsLocator tvpStreamData_WithAbsLocator = null;
				SPSqlCommand spsqlCommand;
				if (storeConfig.SupportsPreviewAlloc)
				{
					SPStoredProceduresContent.tvpArrayOfBigInts tvpArrayOfBigInts;
					spsqlCommand = SPStoredProceduresContent.proc_PutStreamsWithPreviewAllocSupport(new Guid?(conciseFileStateInfo.ConciseFileInfo.SiteId), new Guid?(conciseFileStateInfo.ParentId), new Guid?(conciseFileStateInfo.ConciseFileInfo.DocId), new int?(conciseFileStateInfo.HistoricalVersion), new byte?((byte)conciseFileStateInfo.Level), (conciseFileStateInfo.ContentVersion == -1) ? null : new int?(conciseFileStateInfo.ContentVersion), new byte?(conciseFileStateInfo.Partition.GetPartitionForTransactionContext(transactionContext).SqlId), allowInterleavedPuts ? null : ((transactionContext == TransactionContext.MultiSession) ? new long?((long)conciseFileStateInfo.HostBlobStoreIds.MultiSessionStoreBsn) : new long?((long)conciseFileStateInfo.HostBlobStoreIds.StoreBsn)), new long?(bsnBump), new int?(conciseFileStateInfo.UserId), out tvpNewBsnData, out tvpStreamData_WithAbsLocator, out tvpBsnsAdd, out tvpBlobIdsDel, new bool?(blobIdsToRemoveFromFile == null), new long?(storeConfig.MaxSizePerPartition), out tvpArrayOfBigInts);
					tvpStreamData = tvpStreamData_WithAbsLocator;
					if (blobIdsToMoveFromAllocPartition.Count <= 0)
					{
						return spsqlCommand;
					}
					using (IEnumerator<long> enumerator = blobIdsToMoveFromAllocPartition.GetEnumerator())
					{
						while (enumerator.MoveNext())
						{
							long num = enumerator.Current;
							tvpArrayOfBigInts.Add(new long?(num));
						}
						return spsqlCommand;
					}
				}
				if (storeConfig.EnableAbsLocationIdOnAbsWrite)
				{
					spsqlCommand = SPStoredProceduresContent.proc_PutStreamsWithAbsLocationIdEx(new Guid?(conciseFileStateInfo.ConciseFileInfo.SiteId), new Guid?(conciseFileStateInfo.ParentId), new Guid?(conciseFileStateInfo.ConciseFileInfo.DocId), new int?(conciseFileStateInfo.HistoricalVersion), new byte?((byte)conciseFileStateInfo.Level), null, new byte?(conciseFileStateInfo.Partition.GetPartitionForTransactionContext(transactionContext).SqlId), allowInterleavedPuts ? null : new long?((long)conciseFileStateInfo.HostBlobStoreIds.StoreBsn), new long?(bsnBump), new int?(conciseFileStateInfo.UserId), out tvpNewBsnData, out tvpStreamData_WithAbsLocator, out tvpBsnsAdd, out tvpBlobIdsDel, new bool?(blobIdsToRemoveFromFile == null), new long?(storeConfig.MaxSizePerPartition));
					tvpStreamData = tvpStreamData_WithAbsLocator;
				}
				else if (storeConfig.SupportsNonContentDirectWrite)
				{
					SPStoredProceduresContent.tvpStreamData2 tvpStreamData2;
					spsqlCommand = SPStoredProceduresContent.proc_PutStreamsEx(new Guid?(conciseFileStateInfo.ConciseFileInfo.SiteId), new Guid?(conciseFileStateInfo.ParentId), new Guid?(conciseFileStateInfo.ConciseFileInfo.DocId), new int?(conciseFileStateInfo.HistoricalVersion), new byte?((byte)conciseFileStateInfo.Level), null, new byte?(conciseFileStateInfo.Partition.GetPartitionForTransactionContext(transactionContext).SqlId), allowInterleavedPuts ? null : new long?((long)conciseFileStateInfo.HostBlobStoreIds.StoreBsn), new long?(bsnBump), new int?(conciseFileStateInfo.UserId), out tvpNewBsnData, out tvpStreamData2, out tvpBsnsAdd, out tvpBlobIdsDel, new bool?(blobIdsToRemoveFromFile == null), new long?(storeConfig.MaxSizePerPartition));
					tvpStreamData = tvpStreamData2;
				}
				else
				{
					SPStoredProceduresContent.tvpStreamData tvpStreamData3;
					spsqlCommand = SPStoredProceduresContent.proc_PutStreams(new Guid?(conciseFileStateInfo.ConciseFileInfo.SiteId), new Guid?(conciseFileStateInfo.ParentId), new Guid?(conciseFileStateInfo.ConciseFileInfo.DocId), new int?(conciseFileStateInfo.HistoricalVersion), new byte?((byte)conciseFileStateInfo.Level), null, new byte?(conciseFileStateInfo.Partition.GetPartitionForTransactionContext(transactionContext).SqlId), allowInterleavedPuts ? null : new long?((long)conciseFileStateInfo.HostBlobStoreIds.StoreBsn), new long?(bsnBump), new int?(conciseFileStateInfo.UserId), out tvpNewBsnData, out tvpStreamData3, out tvpBsnsAdd, out tvpBlobIdsDel, new bool?(blobIdsToRemoveFromFile == null), new long?(storeConfig.MaxSizePerPartition));
					tvpStreamData = tvpStreamData3;
				}
				return spsqlCommand;
			}

			// Token: 0x0600B0EA RID: 45290 RVA: 0x00473508 File Offset: 0x00471708
			private static void UpdateStreamTVP(long? bsn, byte[] data, int? offset, long? length, byte[] rbsId, Guid? absId, byte[] absInfo, string absLocatorId, object streamData)
			{
				if (!(streamData is SPStoredProceduresContent.tvpStreamData) && !(streamData is SPStoredProceduresContent.tvpStreamData2) && !(streamData is SPStoredProceduresContent.tvpStreamData_WithAbsLocator))
				{
					throw new InvalidOperationException(string.Format("streamData is of wrong type: {0}", streamData.GetType()));
				}
				if ((absId != null && absInfo == null) || (absId == null && absInfo != null))
				{
					throw new ArgumentException(string.Format("Exactly one of absId / absInfo is null. absId: {0} absInfo: {1}", absId == null, absInfo == null));
				}
				if (data == null && absId == null && rbsId == null)
				{
					throw new ArgumentException("All content / absId / rbsId are null.");
				}
				if (streamData is SPStoredProceduresContent.tvpStreamData2)
				{
					SPStoredProceduresContent.tvpStreamData2 tvpStreamData = streamData as SPStoredProceduresContent.tvpStreamData2;
					int? num = offset;
					tvpStreamData.Add(bsn, data, (num != null) ? new long?((long)num.GetValueOrDefault()) : null, length, rbsId, absId, absInfo);
					return;
				}
				if (streamData is SPStoredProceduresContent.tvpStreamData)
				{
					SPStoredProceduresContent.tvpStreamData tvpStreamData2 = streamData as SPStoredProceduresContent.tvpStreamData;
					int? num2 = offset;
					tvpStreamData2.Add(bsn, data, (num2 != null) ? new long?((long)num2.GetValueOrDefault()) : null, length, rbsId);
					return;
				}
				SPStoredProceduresContent.tvpStreamData_WithAbsLocator tvpStreamData_WithAbsLocator = streamData as SPStoredProceduresContent.tvpStreamData_WithAbsLocator;
				int? num3 = offset;
				tvpStreamData_WithAbsLocator.Add(bsn, data, (num3 != null) ? new long?((long)num3.GetValueOrDefault()) : null, length, rbsId, absId, absInfo, absLocatorId);
			}

			// Token: 0x04006567 RID: 25959
			private readonly List<SPHostBlob> _blobsToAdd;

			// Token: 0x04006568 RID: 25960
			private readonly List<long> _blobIdsToRemoveFromFile;

			// Token: 0x04006569 RID: 25961
			private readonly List<long> _blobIdsToMoveFromAllocPartition;

			// Token: 0x0400656A RID: 25962
			private readonly StoreConfig _storeConfig;

			// Token: 0x0400656B RID: 25963
			private readonly TransactionContext _transactionContext;

			// Token: 0x0400656C RID: 25964
			private readonly long _bnsBump;

			// Token: 0x0400656D RID: 25965
			private readonly HostBlobStoreIds _updatedStoreIdState;

			// Token: 0x0400656E RID: 25966
			private readonly Dictionary<long, AbsBlobInfo> _writeToAbsInfos;

			// Token: 0x0400656F RID: 25967
			private readonly SPHostBlobStoreNew _hostBlobStore;

			// Token: 0x04006570 RID: 25968
			private SPDiagnosticsState _diagnosticsState;
		}
	}
}
