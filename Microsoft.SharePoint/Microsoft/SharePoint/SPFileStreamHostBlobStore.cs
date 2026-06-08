using System;
using System.Collections.Generic;
using System.Linq;
using Cobalt;
using Cobalt.AllMetrics;
using Cobalt.Base;
using Cobalt.Base.IO;
using Cobalt.BlobStorage;
using Microsoft.SharePoint.FileStore;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint
{
	// Token: 0x0200145B RID: 5211
	internal sealed class SPFileStreamHostBlobStore : SPHostBlobStore
	{
		// Token: 0x0600D1DF RID: 53727 RVA: 0x005364EC File Offset: 0x005346EC
		public SPFileStreamHostBlobStore(SPFileStreamStore spFileStreamStore, SPFileStreamHostBlobStore.Config config = null)
		{
			this.m_spFileStreamStore = spFileStreamStore;
			this.m_config = config ?? new SPFileStreamHostBlobStore.Config();
			this.m_metrics = new HostBlobStoreMetrics();
		}

		// Token: 0x0600D1E0 RID: 53728 RVA: 0x00536516 File Offset: 0x00534716
		public SPFileStreamHostBlobStore(SPFileStreamStore spFileStreamStore, DisposalEscrow disposalEscrow, SPFileStreamHostBlobStore.Config config = null, ulong? bsnOverriddenNormal = null)
			: this(spFileStreamStore, config)
		{
			this.ConfigureDisposal(disposalEscrow);
			this.m_bsnOverriddenNormal = bsnOverriddenNormal;
		}

		// Token: 0x17003FE4 RID: 16356
		// (get) Token: 0x0600D1E1 RID: 53729 RVA: 0x0053652F File Offset: 0x0053472F
		public SPFileStreamStore FileStreamStore
		{
			get
			{
				return this.m_spFileStreamStore;
			}
		}

		// Token: 0x17003FE5 RID: 16357
		// (get) Token: 0x0600D1E2 RID: 53730 RVA: 0x00536537 File Offset: 0x00534737
		public bool IsAllocStore
		{
			get
			{
				return this.FileStreamStore.IsAllocStore;
			}
		}

		// Token: 0x17003FE6 RID: 16358
		// (get) Token: 0x0600D1E3 RID: 53731 RVA: 0x00536544 File Offset: 0x00534744
		public override bool NewFile
		{
			get
			{
				return !this.FileStreamStore.FileExists;
			}
		}

		// Token: 0x17003FE7 RID: 16359
		// (get) Token: 0x0600D1E4 RID: 53732 RVA: 0x00536554 File Offset: 0x00534754
		public override CobaltFilePartition.Schema SourceFileSchema
		{
			get
			{
				return this.FileStreamStore.SourceFileSchema;
			}
		}

		// Token: 0x17003FE8 RID: 16360
		// (get) Token: 0x0600D1E5 RID: 53733 RVA: 0x00536561 File Offset: 0x00534761
		public override HostBlobStoreSchema SourceHostBlobStoreSchema
		{
			get
			{
				return this.FileStreamStore.SourceHostBlobStoreSchema;
			}
		}

		// Token: 0x17003FE9 RID: 16361
		// (get) Token: 0x0600D1E6 RID: 53734 RVA: 0x0053656E File Offset: 0x0053476E
		public override bool SourceCellSchemaIsGenericFda
		{
			get
			{
				return this.FileStreamStore.SourceCellSchemaIsGenericFda;
			}
		}

		// Token: 0x17003FEA RID: 16362
		// (get) Token: 0x0600D1E7 RID: 53735 RVA: 0x0053657B File Offset: 0x0053477B
		public override SPFileStreamSchema SourceCellSchema
		{
			get
			{
				return this.FileStreamStore.SourceCellSchema;
			}
		}

		// Token: 0x17003FEB RID: 16363
		// (get) Token: 0x0600D1E8 RID: 53736 RVA: 0x00536588 File Offset: 0x00534788
		public override int HistoricalVersion
		{
			get
			{
				return this.FileStreamStore.HistVersion;
			}
		}

		// Token: 0x17003FEC RID: 16364
		// (get) Token: 0x0600D1E9 RID: 53737 RVA: 0x00536595 File Offset: 0x00534795
		public override SPFileLevel Level
		{
			get
			{
				return this.FileStreamStore.Level;
			}
		}

		// Token: 0x17003FED RID: 16365
		// (get) Token: 0x0600D1EA RID: 53738 RVA: 0x005365A2 File Offset: 0x005347A2
		public override Guid DocumentId
		{
			get
			{
				return this.FileStreamStore.DocId;
			}
		}

		// Token: 0x17003FEE RID: 16366
		// (get) Token: 0x0600D1EB RID: 53739 RVA: 0x005365AF File Offset: 0x005347AF
		public override Guid SiteId
		{
			get
			{
				return this.FileStreamStore.SiteId;
			}
		}

		// Token: 0x17003FEF RID: 16367
		// (get) Token: 0x0600D1EC RID: 53740 RVA: 0x005365BC File Offset: 0x005347BC
		public override ulong CurrentStreamLength
		{
			get
			{
				return (ulong)this.FileStreamStore.OldStreamLength;
			}
		}

		// Token: 0x17003FF0 RID: 16368
		// (get) Token: 0x0600D1ED RID: 53741 RVA: 0x005365C9 File Offset: 0x005347C9
		public override SqlSession SqlSession
		{
			get
			{
				return this.FileStreamStore.SqlSession;
			}
		}

		// Token: 0x17003FF1 RID: 16369
		// (get) Token: 0x0600D1EE RID: 53742 RVA: 0x005365D6 File Offset: 0x005347D6
		public override bool InitedFromNativeCode
		{
			get
			{
				return this.FileStreamStore.InitedFromNativeCode;
			}
		}

		// Token: 0x17003FF2 RID: 16370
		// (get) Token: 0x0600D1EF RID: 53743 RVA: 0x005365E3 File Offset: 0x005347E3
		public override bool SiteHasSiteKeyEnabled
		{
			get
			{
				return this.FileStreamStore.SiteHasSiteKeyEnabled;
			}
		}

		// Token: 0x0600D1F0 RID: 53744 RVA: 0x005365F0 File Offset: 0x005347F0
		public override void ConfigureDisposal(DisposalEscrow disposalEscrow)
		{
			this.m_disposalEscrow = disposalEscrow;
		}

		// Token: 0x17003FF3 RID: 16371
		// (get) Token: 0x0600D1F1 RID: 53745 RVA: 0x005365F9 File Offset: 0x005347F9
		public override ConciseFileStateInfo ConciseFileStateInfo
		{
			get
			{
				return this.FileStreamStore.ConciseFileStateInfo;
			}
		}

		// Token: 0x17003FF4 RID: 16372
		// (get) Token: 0x0600D1F2 RID: 53746 RVA: 0x00536606 File Offset: 0x00534806
		public override ArrayGuid UniqueId
		{
			get
			{
				return this.FileStreamStore.DocId;
			}
		}

		// Token: 0x17003FF5 RID: 16373
		// (get) Token: 0x0600D1F3 RID: 53747 RVA: 0x00536618 File Offset: 0x00534818
		public override HostBlobStore.SupportedQueriesFlags SupportedQueries
		{
			get
			{
				return base.SupportedQueries | HostBlobStore.SupportedQueriesFlags.BackingFileExistsQuery | HostBlobStore.SupportedQueriesFlags.ApproxStoreSize;
			}
		}

		// Token: 0x0600D1F4 RID: 53748 RVA: 0x0053667C File Offset: 0x0053487C
		public override void ExecuteQuery(IEnumerable<StoreQuery> queries)
		{
			this.ThrowIfDisposalNotConfigured();
			if (queries == null)
			{
				return;
			}
			MetricCollector.NumericIncrement("HostBlobStore.QueryCount");
			this.m_metrics.Roundtrips++;
			this.m_metrics.Queries++;
			try
			{
				foreach (StoreQuery storeQuery in queries)
				{
					HostBlobStore.BackingFileExistsQuery backingFileExistsQuery = storeQuery as HostBlobStore.BackingFileExistsQuery;
					if (backingFileExistsQuery != null)
					{
						backingFileExistsQuery.Exists = !this.NewFile;
					}
					else
					{
						HostBlobStore.ExpectedAccessQuery expectedAccessQuery = storeQuery as HostBlobStore.ExpectedAccessQuery;
						if (expectedAccessQuery != null)
						{
							expectedAccessQuery.ExpectedAccess = this.FileStreamStore.GetExpectedAccess();
						}
						else
						{
							HostBlobStore.ApproxStoreSizeQuery approxStoreSizeQuery = storeQuery as HostBlobStore.ApproxStoreSizeQuery;
							if (approxStoreSizeQuery != null)
							{
								approxStoreSizeQuery.ApproxSize = this.FileStreamStore.OldStreamLength;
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
									SPFileStreamType spfileStreamType;
									SPFileStreamType spfileStreamType2;
									this.ConvertBlobExclusionToByteTagRange(changesQuery.ExcludeFilter, out spfileStreamType, out spfileStreamType2);
									bool flag;
									List<HostBlobStore.Blob> blobsAfterBSN = this.FileStreamStore.GetBlobsAfterBSN((long)changesQuery.WaterlineBsn, null, true, out flag, true, num, new SPFileStreamType?(spfileStreamType2), new SPFileStreamType?(spfileStreamType));
									changesQuery.AreChangesIncomplete = flag;
									changesQuery.NewWaterlineBsn = changesQuery.WaterlineBsn;
									this.m_metrics.ChangeQueriedBlobs += blobsAfterBSN.Count;
									MetricCollector.NumericAdd("HostBlobStore.ChangeQueriedBlobs", (long)blobsAfterBSN.Count);
									foreach (HostBlobStore.Blob blob in blobsAfterBSN)
									{
										if (changesQuery.NewWaterlineBsn < blob.Bsn)
										{
											changesQuery.NewWaterlineBsn = blob.Bsn;
										}
										this.m_metrics.ChangeQueriedBlobBytes += (ulong)blob.Data.Length;
										MetricCollector.NumericAdd("HostBlobStore.ChangeQueriedBlobBytes", blob.Data.Length);
									}
									if (!flag && changesQuery.NewWaterlineBsn < (ulong)this.FileStreamStore.CurrentStoreBSN)
									{
										changesQuery.NewWaterlineBsn = (ulong)this.FileStreamStore.CurrentStoreBSN;
									}
									if (changesQuery.IncludeMultiSessionUpdateHostBlobs && !changesQuery.AreChangesIncomplete)
									{
										SPFileStreamStore spfileStreamStore = this.FileStreamStore.CreateForAlloc();
										blobsAfterBSN.AddRange(spfileStreamStore.GetBlobsAfterBSN((long)changesQuery.WaterlineBsn, null, true, out flag, true, num, new SPFileStreamType?(spfileStreamType2), new SPFileStreamType?(spfileStreamType)));
										changesQuery.AreChangesIncomplete = flag;
										changesQuery.NewWaterlineBsn = changesQuery.WaterlineBsn;
										this.m_metrics.ChangeQueriedBlobs += blobsAfterBSN.Count;
										MetricCollector.NumericAdd("HostBlobStore.ChangeQueriedBlobs", (long)blobsAfterBSN.Count);
										foreach (HostBlobStore.Blob blob2 in blobsAfterBSN)
										{
											if (changesQuery.NewWaterlineBsn < blob2.Bsn)
											{
												changesQuery.NewWaterlineBsn = blob2.Bsn;
											}
											this.m_metrics.ChangeQueriedBlobBytes += (ulong)blob2.Data.Length;
											MetricCollector.NumericAdd("HostBlobStore.ChangeQueriedBlobBytes", blob2.Data.Length);
										}
										if (!flag && changesQuery.NewWaterlineBsn < (ulong)spfileStreamStore.CurrentStoreBSN)
										{
											changesQuery.NewWaterlineBsn = (ulong)spfileStreamStore.CurrentStoreBSN;
										}
									}
									changesQuery.QueriedBlobs = blobsAfterBSN;
								}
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
						SPFileStreamStore spfileStreamStore2 = this.FileStreamStore.CreateForAlloc();
						List<HostBlobStore.Blob> blobsById = spfileStreamStore2.GetBlobsById(hashSet2.ToList<long>(), true);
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
									this.m_metrics.ReadBlobsFound++;
									this.m_metrics.ReadBlobBytes += (ulong)queriedBlob.Data.Length;
									this.m_metrics.EffectiveReadBlobBytes += HostBlobStoreMetricsExt.GetEffectiveSize((ulong)queriedBlob.Data.Length, this.GetTargetBlobSize(queriedBlob.ChangeFrequency, false));
									MetricCollector.NumericIncrement("HostBlobStore.ReadBlobs");
									MetricCollector.NumericAdd("HostBlobStore.ReadBlobsBytes", queriedBlob.Data.Length);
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
						List<HostBlobStore.Blob> blobsById2 = this.FileStreamStore.GetBlobsById(hashSet.ToList<long>(), true);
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
									this.m_metrics.ReadBlobsFound++;
									this.m_metrics.ReadBlobBytes += (ulong)queriedBlob2.Data.Length;
									this.m_metrics.EffectiveReadBlobBytes += HostBlobStoreMetricsExt.GetEffectiveSize((ulong)queriedBlob2.Data.Length, this.GetTargetBlobSize(queriedBlob2.ChangeFrequency, false));
									MetricCollector.NumericIncrement("HostBlobStore.ReadBlobs");
									MetricCollector.NumericAdd("HostBlobStore.ReadBlobsBytes", queriedBlob2.Data.Length);
								}
								else
								{
									this.m_metrics.ReadBlobsNotFound++;
									MetricCollector.NumericIncrement("HostBlobStore.ReadBlobsNotFound");
								}
							}
						}
					}
				}
			}
			catch (Exception ex)
			{
				throw new ErrorException(HostServices.MapExceptionToCobaltError(ex, null), ex, 0U);
			}
		}

		// Token: 0x0600D1F5 RID: 53749 RVA: 0x00536E74 File Offset: 0x00535074
		public override HostBlobStore.Update CreateUpdate(StoreUpdateOptions options = null, IHostBlobStoreIdAllocator idAllocator = null)
		{
			this.ThrowIfDisposalNotConfigured();
			if (!this.MultiSessionUpdatesSupported && options != null && options.TransactionContext != TransactionContext.Normal)
			{
				throw new InvalidOperationException("Store does not support multi-session updates.");
			}
			if (options == null || options.TransactionContext != TransactionContext.MultiSession)
			{
				return new SPFileStreamHostBlobStore.UpdateImpl(this, this.m_disposalEscrow, this.m_config.AllowInterleavedPuts, options, idAllocator);
			}
			if (!SPKillSwitch.IsActivated(SPFileStreamHostBlobStore.HostBlobStoreCommitBufferKillSwitchId, "3/29/2018", "HostBlobStoreCommitBufferKillSwitchId"))
			{
				return new SPFileStreamHostBlobStore.UpdateImpl(new SPFileStreamHostBlobStore(this.FileStreamStore.CreateForAlloc(), this.m_disposalEscrow, this.m_config, new ulong?(this.GetCurrentStoreBsn(TransactionContext.Normal))), this.m_disposalEscrow, this.m_config.AllowInterleavedPuts, options, idAllocator);
			}
			return new SPFileStreamHostBlobStore.UpdateImpl(new SPFileStreamHostBlobStore(this.FileStreamStore.CreateForAlloc(), this.m_disposalEscrow, this.m_config, null), this.m_disposalEscrow, this.m_config.AllowInterleavedPuts, options, idAllocator);
		}

		// Token: 0x17003FF6 RID: 16374
		// (get) Token: 0x0600D1F6 RID: 53750 RVA: 0x00536F68 File Offset: 0x00535168
		public override HostBlobStoreIds HostBlobStoreIds
		{
			get
			{
				ulong currentStoreBsn = this.GetCurrentStoreBsn(TransactionContext.Normal);
				ulong currentStoreBsn2 = this.GetCurrentStoreBsn(TransactionContext.MultiSession);
				return new HostBlobStoreIds(currentStoreBsn, currentStoreBsn2);
			}
		}

		// Token: 0x0600D1F7 RID: 53751 RVA: 0x00536F8C File Offset: 0x0053518C
		public override ulong GetCurrentStoreBsn(TransactionContext transactionContext)
		{
			if (this.m_bsnOverriddenNormal != null && transactionContext == TransactionContext.Normal)
			{
				return this.m_bsnOverriddenNormal.Value;
			}
			ulong num = (ulong)((this.m_bsnLast == 0UL) ? this.FileStreamStore.CurrentStoreBSN : ((long)this.m_bsnLast));
			if (transactionContext == TransactionContext.Normal || this.IsAllocStore)
			{
				return num;
			}
			if (this.m_allocBsnLast == 0UL)
			{
				this.m_allocBsnLast = (ulong)this.FileStreamStore.AllocBsn;
			}
			this.m_allocBsnLast = Math.Max(num, this.m_allocBsnLast);
			return this.m_allocBsnLast;
		}

		// Token: 0x0600D1F8 RID: 53752 RVA: 0x00537013 File Offset: 0x00535213
		public override HostBlobStoreMetrics GetMetrics()
		{
			return this.m_metrics;
		}

		// Token: 0x17003FF7 RID: 16375
		// (get) Token: 0x0600D1F9 RID: 53753 RVA: 0x0053701B File Offset: 0x0053521B
		public override bool MultiSessionUpdatesSupported
		{
			get
			{
				return this.m_spFileStreamStore.UseNewMRTStore;
			}
		}

		// Token: 0x0600D1FA RID: 53754 RVA: 0x00537028 File Offset: 0x00535228
		public override IHostBlobStoreIdAllocator CreateIdAllocator(TransactionContext transactionContext = TransactionContext.Normal, HostBlobStoreIds allocatorStartingPoint = null)
		{
			if (allocatorStartingPoint != null && !this.HostBlobStoreIds.Equals(allocatorStartingPoint))
			{
				throw new NotSupportedException();
			}
			return new SPFileStreamHostBlobStore.IdAllocator(this, transactionContext);
		}

		// Token: 0x0600D1FB RID: 53755 RVA: 0x0053704E File Offset: 0x0053524E
		public override IHostBlobStoreIdAllocator CreateIdAllocator(TransactionContext transactionContext, HostBlobStoreIds coherencyIdState, HostBlobStoreIds allocatorStartingPoint)
		{
			if (coherencyIdState != null && !this.HostBlobStoreIds.Equals(coherencyIdState))
			{
				throw new NotSupportedException();
			}
			return this.CreateIdAllocator(transactionContext, allocatorStartingPoint);
		}

		// Token: 0x0600D1FC RID: 53756 RVA: 0x00537075 File Offset: 0x00535275
		public override ulong GetTargetBlobSize(BlobChangeFrequency freq, bool isNewFile)
		{
			return (ulong)((long)(isNewFile ? this.FileStreamStore.NewFileTargetBlobSize : this.FileStreamStore.TargetBlobSize));
		}

		// Token: 0x0600D1FD RID: 53757 RVA: 0x00537093 File Offset: 0x00535293
		public override ulong GetStartBsn(TransactionContext transactionContext)
		{
			if (transactionContext != TransactionContext.FinalMultiSession)
			{
				return (ulong)this.FileStreamStore.CurrentStoreBSN;
			}
			return Math.Max((ulong)this.FileStreamStore.CreateForAlloc().CurrentStoreBSN, (ulong)this.FileStreamStore.CurrentStoreBSN);
		}

		// Token: 0x0600D1FE RID: 53758 RVA: 0x005370C5 File Offset: 0x005352C5
		internal override SPFileStreamType ConvertBlobTagToSPFileStreamType(BlobTag blobTag)
		{
			return this.m_spFileStreamStore.ConvertBlobTagToSPFileStreamType(blobTag);
		}

		// Token: 0x0600D1FF RID: 53759 RVA: 0x005370D3 File Offset: 0x005352D3
		internal override BlobTag ConvertSPFileStreamTypeToBlobTag(SPFileStreamType byteTag)
		{
			return this.m_spFileStreamStore.ConvertSPFileStreamTypeToBlobTag(byteTag);
		}

		// Token: 0x0600D200 RID: 53760 RVA: 0x005370E4 File Offset: 0x005352E4
		private void ConvertBlobExclusionToByteTagRange(BlobTagExcludeFilter excludeFilter, out SPFileStreamType typeGEQFilter, out SPFileStreamType typeLEQFilter)
		{
			if (this.m_spFileStreamStore.SourceHostBlobStoreSchema == HostBlobStoreSchema.PreBeta1Tagging)
			{
				switch (excludeFilter)
				{
				case BlobTagExcludeFilter.ExcludeHashedData:
				case BlobTagExcludeFilter.ExcludeLeafOrOdbData:
				case BlobTagExcludeFilter.ExcludeHashedAndLeafOrOdbData:
					typeGEQFilter = SPFileStreamType.NeedForFullFile;
					typeLEQFilter = SPFileStreamType.NeedForFullFile;
					return;
				default:
					typeGEQFilter = SPFileStreamType.NeedForFullFile;
					typeLEQFilter = SPFileStreamType.PreBeta1Max;
					return;
				}
			}
			else
			{
				switch (excludeFilter)
				{
				default:
					typeGEQFilter = SPFileStreamType.LeafOrOdbData;
					typeLEQFilter = SPFileStreamType.HashedLeafOrOdbData;
					return;
				case BlobTagExcludeFilter.ExcludeHashedData:
					typeGEQFilter = SPFileStreamType.LeafOrOdbData;
					typeLEQFilter = SPFileStreamType.NeedForFullFile2;
					return;
				case BlobTagExcludeFilter.ExcludeLeafOrOdbData:
					typeGEQFilter = SPFileStreamType.NeedForFullFile2;
					typeLEQFilter = SPFileStreamType.HashedData;
					return;
				case BlobTagExcludeFilter.ExcludeHashedAndLeafOrOdbData:
					typeGEQFilter = SPFileStreamType.NeedForFullFile2;
					typeLEQFilter = SPFileStreamType.NeedForFullFile2;
					return;
				}
			}
		}

		// Token: 0x0600D201 RID: 53761 RVA: 0x0053715F File Offset: 0x0053535F
		private void Zombie()
		{
			this.m_spFileStreamStore = null;
			this.m_disposalEscrow = null;
		}

		// Token: 0x0600D202 RID: 53762 RVA: 0x0053716F File Offset: 0x0053536F
		private void ThrowIfDisposalNotConfigured()
		{
			if (this.m_disposalEscrow == null)
			{
				throw new InvalidOperationException("Can't use the store without having configured its disposal.");
			}
		}

		// Token: 0x04008590 RID: 34192
		private SPFileStreamStore m_spFileStreamStore;

		// Token: 0x04008591 RID: 34193
		private ulong m_bsnLast;

		// Token: 0x04008592 RID: 34194
		private ulong m_allocBsnLast;

		// Token: 0x04008593 RID: 34195
		private DisposalEscrow m_disposalEscrow;

		// Token: 0x04008594 RID: 34196
		private HostBlobStoreMetrics m_metrics;

		// Token: 0x04008595 RID: 34197
		private ulong? m_bsnOverriddenNormal;

		// Token: 0x04008596 RID: 34198
		private SPFileStreamHostBlobStore.Config m_config;

		// Token: 0x04008597 RID: 34199
		private static readonly Guid HostBlobStoreCommitBufferKillSwitchId = new Guid("{240BB601-FF56-4AC8-A696-5DF198E66BF1}");

		// Token: 0x0200145C RID: 5212
		public class Config
		{
			// Token: 0x17003FF8 RID: 16376
			// (get) Token: 0x0600D206 RID: 53766 RVA: 0x00537195 File Offset: 0x00535395
			// (set) Token: 0x0600D207 RID: 53767 RVA: 0x0053719D File Offset: 0x0053539D
			public bool AllowInterleavedPuts { get; set; }
		}

		// Token: 0x0200145D RID: 5213
		private sealed class UpdateImpl : HostBlobStore.Update
		{
			// Token: 0x0600D209 RID: 53769 RVA: 0x005371B0 File Offset: 0x005353B0
			public UpdateImpl(SPFileStreamHostBlobStore blobStore, DisposalEscrow disposalEscrow, bool allowInterleavedPuts, StoreUpdateOptions options, IHostBlobStoreIdAllocator idAllocator)
				: base(blobStore, options, idAllocator)
			{
				this.m_blobStore = blobStore;
				this.m_disposalEscrow = disposalEscrow;
				this.m_allowInterleavedPuts = allowInterleavedPuts;
				this.m_options = options;
				this._metricsProperties.NumericIncrement("HostBlobStore.UpdateCount");
			}

			// Token: 0x0600D20A RID: 53770 RVA: 0x00537237 File Offset: 0x00535437
			public override ulong GetTargetBlobSize(BlobChangeFrequency freq)
			{
				return this.m_blobStore.GetTargetBlobSize(freq, false);
			}

			// Token: 0x0600D20B RID: 53771 RVA: 0x00537246 File Offset: 0x00535446
			public override ulong GetTargetBlobSize(BlobChangeFrequency freq, bool isNewFile)
			{
				return this.m_blobStore.GetTargetBlobSize(freq, isNewFile);
			}

			// Token: 0x0600D20C RID: 53772 RVA: 0x00537258 File Offset: 0x00535458
			protected override HostBlobStore.Blob OnPutBlob(ulong hostBlobId, Atom data, BlobChangeFrequency changeFrequency, BlobTag tag)
			{
				if (this.m_pendingBlobIds.Contains((long)hostBlobId) || this.m_pendingDeletes.Contains((long)hostBlobId))
				{
					throw new ArgumentException("Specified hostBlobId is already pending update or deletion");
				}
				this.m_pendingBlobIds.Add((long)hostBlobId);
				DateTime? expiration = PartitionDefinition.Get(this.m_blobStore.FileStreamStore.Partition).Expiration;
				HostBlobStore.Blob blob = new HostBlobStore.Blob(hostBlobId, base.IdAllocator.AllocateBsn(), data, changeFrequency, tag, (this.m_blobStore.FileStreamStore != null && this.m_blobStore.FileStreamStore.IsAllocStore) ? BlobCommitType.MultiSessionUpdateBlob : BlobCommitType.CommittedBlob);
				SPHostBlob sphostBlob = new SPHostBlob((long)blob.Bsn, (long)blob.HostBlobId, data, this.m_blobStore.ConvertBlobTagToSPFileStreamType(blob.Tag), expiration);
				this.m_disposalEscrow.Add(sphostBlob);
				this.m_pendingBlobs.Add(sphostBlob);
				if (blob.CommitType != BlobCommitType.MultiSessionUpdateBlob)
				{
					this.m_metrics.WrittenBlobs++;
					this.m_metrics.WrittenBlobBytes += (ulong)data.Length;
					this.m_metrics.EffectiveWrittenBlobBytes += HostBlobStoreMetricsExt.GetEffectiveSize((ulong)data.Length, this.GetTargetBlobSize(changeFrequency, this.m_blobStore.NewFile));
				}
				else
				{
					this.m_metrics.CommittedMultiSessionUpdateBlobs++;
				}
				this._metricsProperties.NumericIncrement("HostBlobStore.WrittenBlobs");
				this._metricsProperties.NumericAdd("HostBlobStore.WrittenBlobsBytes", data.Length);
				return blob;
			}

			// Token: 0x0600D20D RID: 53773 RVA: 0x005373C8 File Offset: 0x005355C8
			protected override void OnPutBlob(ulong hostBlobId, ulong bsn, Atom data, BlobChangeFrequency changeFrequency, BlobTag tag)
			{
				if (this.m_pendingBlobIds.Contains((long)hostBlobId) || this.m_pendingDeletes.Contains((long)hostBlobId))
				{
					throw new ArgumentException("Specified hostBlobId is already pending update or deletion");
				}
				this.m_pendingBlobIds.Add((long)hostBlobId);
				DateTime? expiration = PartitionDefinition.Get(this.m_blobStore.FileStreamStore.Partition).Expiration;
				HostBlobStore.Blob blob = new HostBlobStore.Blob(hostBlobId, bsn, data, changeFrequency, tag, (this.m_blobStore.FileStreamStore != null && this.m_blobStore.FileStreamStore.IsAllocStore) ? BlobCommitType.MultiSessionUpdateBlob : BlobCommitType.CommittedBlob);
				SPHostBlob sphostBlob = new SPHostBlob((long)blob.Bsn, (long)blob.HostBlobId, data, this.m_blobStore.ConvertBlobTagToSPFileStreamType(blob.Tag), expiration);
				this.m_disposalEscrow.Add(sphostBlob);
				this.m_pendingBlobs.Add(sphostBlob);
				if (blob.CommitType != BlobCommitType.MultiSessionUpdateBlob)
				{
					this.m_metrics.WrittenBlobs++;
					this.m_metrics.WrittenBlobBytes += (ulong)data.Length;
					this.m_metrics.EffectiveWrittenBlobBytes += HostBlobStoreMetricsExt.GetEffectiveSize((ulong)data.Length, this.GetTargetBlobSize(changeFrequency, this.m_blobStore.NewFile));
				}
				else
				{
					this.m_metrics.CommittedMultiSessionUpdateBlobs++;
				}
				this._metricsProperties.NumericIncrement("HostBlobStore.WrittenBlobs");
				this._metricsProperties.NumericAdd("HostBlobStore.WrittenBlobsBytes", data.Length);
			}

			// Token: 0x0600D20E RID: 53774 RVA: 0x0053752F File Offset: 0x0053572F
			protected override void OnCommitMultiSessionUpdateBlob(ulong hostBlobId)
			{
				this.m_pendingMultiSessionCommits.Add((long)hostBlobId);
				this._metricsProperties.NumericIncrement("HostBlobStore.CommittedMultiSessionUpdateBlobs");
			}

			// Token: 0x0600D20F RID: 53775 RVA: 0x00537550 File Offset: 0x00535750
			protected override void OnDeleteBlob(ulong hostBlobId)
			{
				if (this.m_pendingBlobIds.Contains((long)hostBlobId) || this.m_pendingDeletes.Contains((long)hostBlobId))
				{
					throw new ArgumentException("Specified hostBlobId is already pending update or deletion");
				}
				this.m_pendingDeletes.Add((long)hostBlobId);
				this.m_metrics.DeletedBlobs++;
				this._metricsProperties.NumericIncrement("HostBlobStore.DeletedBlobs");
			}

			// Token: 0x0600D210 RID: 53776 RVA: 0x005375B3 File Offset: 0x005357B3
			protected override void OnDeleteAllExistingState()
			{
				this.m_deleteAllExistingState = true;
			}

			// Token: 0x0600D211 RID: 53777 RVA: 0x005375BC File Offset: 0x005357BC
			protected override void OnCommit()
			{
				try
				{
					List<long> list = new List<long>();
					foreach (SPHostBlob sphostBlob in this.m_pendingBlobs)
					{
						list.Add(sphostBlob.BSN);
						if (sphostBlob.Id <= (long)base.IdAllocator.StartingStoreBsn && !this.m_pendingDeletes.Contains(sphostBlob.Id))
						{
							this.m_pendingDeletes.Add(sphostBlob.Id);
						}
					}
					long num;
					if (!SPKillSwitch.IsActivated(SPFileStreamHostBlobStore.UpdateImpl.BsnExtremeAllocationKillSwitch, "4/11/2018", "BsnExtremeAllocationKillSwitch"))
					{
						num = (long)(base.IdAllocator.FinishingStoreBsn - base.IdAllocator.StartingStoreBsn);
					}
					else
					{
						num = (long)(base.IdAllocator.FinishingStoreBsn - base.IdAllocator.CoherencyIdState.StoreBsn);
					}
					this.m_blobStore.FileStreamStore.PutBlobs(num, this.m_pendingBlobs, this.m_deleteAllExistingState ? null : this.m_pendingDeletes, this.m_pendingMultiSessionCommits, list, this.m_pendingBlobIds, this.m_allowInterleavedPuts);
					this.m_metrics.Roundtrips++;
					this.m_metrics.Updates++;
					this.m_blobStore.m_metrics.AddFrom(this.m_metrics, false);
					MetricCollector.NumericAdd(this._metricsProperties);
					if (this.m_allowInterleavedPuts)
					{
						this.m_blobStore.Zombie();
					}
					this.Zombie();
				}
				catch (Exception ex)
				{
					Error error = HostServices.MapExceptionToCobaltError(ex, null);
					if (error.ErrorValue == ErrorValue.FileTooLarge && (this.m_blobStore.FileStreamStore.Partition == PartitionDefinition.Mrt.SqlId || this.m_blobStore.MultiSessionUpdatesSupported))
					{
						this.m_blobStore.FileStreamStore.DeleteAllBlobs(false);
						error = new Error(ErrorValue.MrtPartitionReachedQuota, 0U);
					}
					throw new ErrorException(error, ex, 0U);
				}
			}

			// Token: 0x0600D212 RID: 53778 RVA: 0x005377C4 File Offset: 0x005359C4
			public override void Abort()
			{
				this.Zombie();
			}

			// Token: 0x0600D213 RID: 53779 RVA: 0x005377CC File Offset: 0x005359CC
			private void Zombie()
			{
				this.m_blobStore = null;
				this.m_pendingBlobs = null;
				this.m_pendingDeletes = null;
				this.m_pendingMultiSessionCommits = null;
				this.m_deleteAllExistingState = false;
				this.m_disposalEscrow = null;
			}

			// Token: 0x0400859B RID: 34203
			private SPFileStreamHostBlobStore m_blobStore;

			// Token: 0x0400859C RID: 34204
			private List<SPHostBlob> m_pendingBlobs = new List<SPHostBlob>();

			// Token: 0x0400859D RID: 34205
			private List<long> m_pendingBlobIds = new List<long>();

			// Token: 0x0400859E RID: 34206
			private List<long> m_pendingDeletes = new List<long>();

			// Token: 0x0400859F RID: 34207
			private List<long> m_pendingMultiSessionCommits = new List<long>();

			// Token: 0x040085A0 RID: 34208
			private bool m_deleteAllExistingState;

			// Token: 0x040085A1 RID: 34209
			private DisposalEscrow m_disposalEscrow;

			// Token: 0x040085A2 RID: 34210
			private StoreUpdateOptions m_options;

			// Token: 0x040085A3 RID: 34211
			private bool m_allowInterleavedPuts;

			// Token: 0x040085A4 RID: 34212
			private readonly HostBlobStoreMetrics m_metrics = new HostBlobStoreMetrics();

			// Token: 0x040085A5 RID: 34213
			private readonly PropertyBag _metricsProperties = new PropertyBag();

			// Token: 0x040085A6 RID: 34214
			private static readonly Guid BsnExtremeAllocationKillSwitch = new Guid("{240BB601-FF56-4AC8-A696-5DF198E66BF1}");
		}

		// Token: 0x0200145E RID: 5214
		public class IdAllocator : IHostBlobStoreIdAllocator, IHostBlobStoreIdAllocatorResult
		{
			// Token: 0x0600D215 RID: 53781 RVA: 0x00537809 File Offset: 0x00535A09
			public IdAllocator(SPFileStreamHostBlobStore store, TransactionContext transactionContext)
			{
				this._store = store;
				this._transactionContext = transactionContext;
				this.CoherencyIdState = this._store.HostBlobStoreIds;
			}

			// Token: 0x17003FF9 RID: 16377
			// (get) Token: 0x0600D216 RID: 53782 RVA: 0x00537830 File Offset: 0x00535A30
			public TransactionContext TransactionContext
			{
				get
				{
					return this._transactionContext;
				}
			}

			// Token: 0x17003FFA RID: 16378
			// (get) Token: 0x0600D217 RID: 53783 RVA: 0x00537838 File Offset: 0x00535A38
			public ulong StartingStoreBsn
			{
				get
				{
					return this.CoherencyIdState.GetCurrentStoreBsn(this.TransactionContext);
				}
			}

			// Token: 0x17003FFB RID: 16379
			// (get) Token: 0x0600D218 RID: 53784 RVA: 0x0053784B File Offset: 0x00535A4B
			public ulong FinishingStoreBsn
			{
				get
				{
					return this.UpdatedIdState.GetCurrentStoreBsn(this.TransactionContext);
				}
			}

			// Token: 0x17003FFC RID: 16380
			// (get) Token: 0x0600D219 RID: 53785 RVA: 0x0053785E File Offset: 0x00535A5E
			// (set) Token: 0x0600D21A RID: 53786 RVA: 0x00537866 File Offset: 0x00535A66
			public HostBlobStoreIds CoherencyIdState { get; private set; }

			// Token: 0x17003FFD RID: 16381
			// (get) Token: 0x0600D21B RID: 53787 RVA: 0x00537870 File Offset: 0x00535A70
			public HostBlobStoreIds UpdatedIdState
			{
				get
				{
					switch (this.TransactionContext)
					{
					case TransactionContext.Normal:
						return new HostBlobStoreIds(this.LastBsnAllocated, this.LastBsnAllocated);
					case TransactionContext.MultiSession:
						if (!SPKillSwitch.IsActivated(SPFileStreamHostBlobStore.HostBlobStoreCommitBufferKillSwitchId, "3/29/2018", "FixIncorrectBsnInFileStreamHostBlobStore"))
						{
							ulong lastBsnAllocated = this.LastBsnAllocated;
							return new HostBlobStoreIds(this._store.m_bsnLast, lastBsnAllocated);
						}
						return new HostBlobStoreIds(this._store.m_bsnLast, this.LastBsnAllocated);
					case TransactionContext.FinalMultiSession:
						return new HostBlobStoreIds(this.LastBsnAllocated, this.LastBsnAllocated);
					default:
						throw new MissingCodeException();
					}
				}
			}

			// Token: 0x0600D21C RID: 53788 RVA: 0x00537908 File Offset: 0x00535B08
			public ulong AllocateBsn()
			{
				if (this._store.m_bsnLast == 0UL)
				{
					this._store.m_bsnLast = this._store.CurrentStoreBsn;
				}
				if (this._transactionContext == TransactionContext.Normal || this._store.IsAllocStore)
				{
					return this._store.m_bsnLast += 1UL;
				}
				if (this._store.m_allocBsnLast == 0UL)
				{
					this._store.m_allocBsnLast = Math.Max((ulong)this._store.FileStreamStore.CreateForAlloc().CurrentStoreBSN, this._store.m_bsnLast);
				}
				return this._store.m_allocBsnLast += 1UL;
			}

			// Token: 0x0600D21D RID: 53789 RVA: 0x005379C0 File Offset: 0x00535BC0
			public void EnsureUpToBsn(ulong bsn)
			{
				if (this._store.m_bsnLast == 0UL)
				{
					this._store.m_bsnLast = this._store.CurrentStoreBsn;
				}
				if (this._transactionContext == TransactionContext.Normal || this._store.IsAllocStore)
				{
					this._store.m_bsnLast = Math.Max(this._store.m_bsnLast, bsn);
					return;
				}
				if (this._store.m_allocBsnLast == 0UL)
				{
					this._store.m_allocBsnLast = Math.Max((ulong)this._store.FileStreamStore.CreateForAlloc().CurrentStoreBSN, this._store.m_bsnLast);
				}
				this._store.m_allocBsnLast = Math.Max(this._store.m_allocBsnLast, bsn);
			}

			// Token: 0x17003FFE RID: 16382
			// (get) Token: 0x0600D21E RID: 53790 RVA: 0x00537A80 File Offset: 0x00535C80
			public ulong LastBsnAllocated
			{
				get
				{
					if (this._store.m_bsnLast == 0UL)
					{
						this._store.m_bsnLast = this._store.CurrentStoreBsn;
					}
					if (this._transactionContext == TransactionContext.Normal || this._store.IsAllocStore)
					{
						return this._store.m_bsnLast;
					}
					if (this._store.m_allocBsnLast == 0UL)
					{
						this._store.m_allocBsnLast = Math.Max((ulong)this._store.FileStreamStore.CreateForAlloc().CurrentStoreBSN, this._store.m_bsnLast);
					}
					return this._store.m_allocBsnLast;
				}
			}

			// Token: 0x0600D21F RID: 53791 RVA: 0x00537B1D File Offset: 0x00535D1D
			public ulong AllocateHostBlobId()
			{
				return this.AllocateBsn();
			}

			// Token: 0x0600D220 RID: 53792 RVA: 0x00537B25 File Offset: 0x00535D25
			public void EnsureUpToHostBlobId(ulong hostBlobId)
			{
				this.EnsureUpToBsn(hostBlobId);
			}

			// Token: 0x0600D221 RID: 53793 RVA: 0x00537B2E File Offset: 0x00535D2E
			public IHostBlobStoreIdAllocatorResult GetIdAllocatorUpdate()
			{
				throw new NotImplementedException();
			}

			// Token: 0x17003FFF RID: 16383
			// (get) Token: 0x0600D222 RID: 53794 RVA: 0x00537B35 File Offset: 0x00535D35
			public ulong LastHostBlobIdAllocated
			{
				get
				{
					return this.LastBsnAllocated;
				}
			}

			// Token: 0x0600D223 RID: 53795 RVA: 0x00537B3D File Offset: 0x00535D3D
			public IHostBlobStoreIdAllocator CreateForkedAllocator()
			{
				throw new NotSupportedException();
			}

			// Token: 0x040085A7 RID: 34215
			private readonly SPFileStreamHostBlobStore _store;

			// Token: 0x040085A8 RID: 34216
			private readonly TransactionContext _transactionContext;
		}
	}
}
