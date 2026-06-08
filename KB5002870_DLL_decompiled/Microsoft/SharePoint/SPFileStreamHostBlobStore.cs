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

namespace Microsoft.SharePoint;

internal sealed class SPFileStreamHostBlobStore : SPHostBlobStore
{
	public class Config
	{
		public bool AllowInterleavedPuts { get; set; }
	}

	private sealed class UpdateImpl : Update
	{
		private SPFileStreamHostBlobStore m_blobStore;

		private List<SPHostBlob> m_pendingBlobs = new List<SPHostBlob>();

		private List<long> m_pendingBlobIds = new List<long>();

		private List<long> m_pendingDeletes = new List<long>();

		private List<long> m_pendingMultiSessionCommits = new List<long>();

		private bool m_deleteAllExistingState;

		private DisposalEscrow m_disposalEscrow;

		private StoreUpdateOptions m_options;

		private bool m_allowInterleavedPuts;

		private readonly HostBlobStoreMetrics m_metrics = new HostBlobStoreMetrics();

		private readonly PropertyBag _metricsProperties = new PropertyBag();

		private static readonly Guid BsnExtremeAllocationKillSwitch = new Guid("{240BB601-FF56-4AC8-A696-5DF198E66BF1}");

		public UpdateImpl(SPFileStreamHostBlobStore blobStore, DisposalEscrow disposalEscrow, bool allowInterleavedPuts, StoreUpdateOptions options, IHostBlobStoreIdAllocator idAllocator)
			: base(blobStore, options, idAllocator)
		{
			m_blobStore = blobStore;
			m_disposalEscrow = disposalEscrow;
			m_allowInterleavedPuts = allowInterleavedPuts;
			m_options = options;
			_metricsProperties.NumericIncrement("HostBlobStore.UpdateCount");
		}

		public override ulong GetTargetBlobSize(BlobChangeFrequency freq)
		{
			return m_blobStore.GetTargetBlobSize(freq, isNewFile: false);
		}

		public override ulong GetTargetBlobSize(BlobChangeFrequency freq, bool isNewFile)
		{
			return m_blobStore.GetTargetBlobSize(freq, isNewFile);
		}

		protected override Blob OnPutBlob(ulong hostBlobId, Atom data, BlobChangeFrequency changeFrequency, BlobTag tag)
		{
			if (m_pendingBlobIds.Contains((long)hostBlobId) || m_pendingDeletes.Contains((long)hostBlobId))
			{
				throw new ArgumentException("Specified hostBlobId is already pending update or deletion");
			}
			m_pendingBlobIds.Add((long)hostBlobId);
			DateTime? expiration = PartitionDefinition.Get(m_blobStore.FileStreamStore.Partition).Expiration;
			Blob blob = new Blob(hostBlobId, base.IdAllocator.AllocateBsn(), data, changeFrequency, tag, (m_blobStore.FileStreamStore != null && m_blobStore.FileStreamStore.IsAllocStore) ? BlobCommitType.MultiSessionUpdateBlob : BlobCommitType.CommittedBlob);
			SPHostBlob sPHostBlob = new SPHostBlob((long)blob.Bsn, (long)blob.HostBlobId, data, m_blobStore.ConvertBlobTagToSPFileStreamType(blob.Tag), expiration);
			m_disposalEscrow.Add(sPHostBlob);
			m_pendingBlobs.Add(sPHostBlob);
			if (blob.CommitType != BlobCommitType.MultiSessionUpdateBlob)
			{
				m_metrics.WrittenBlobs++;
				m_metrics.WrittenBlobBytes += (ulong)data.Length;
				m_metrics.EffectiveWrittenBlobBytes += HostBlobStoreMetricsExt.GetEffectiveSize((ulong)data.Length, GetTargetBlobSize(changeFrequency, m_blobStore.NewFile));
			}
			else
			{
				m_metrics.CommittedMultiSessionUpdateBlobs++;
			}
			_metricsProperties.NumericIncrement("HostBlobStore.WrittenBlobs");
			_metricsProperties.NumericAdd("HostBlobStore.WrittenBlobsBytes", data.Length);
			return blob;
		}

		protected override void OnPutBlob(ulong hostBlobId, ulong bsn, Atom data, BlobChangeFrequency changeFrequency, BlobTag tag)
		{
			if (m_pendingBlobIds.Contains((long)hostBlobId) || m_pendingDeletes.Contains((long)hostBlobId))
			{
				throw new ArgumentException("Specified hostBlobId is already pending update or deletion");
			}
			m_pendingBlobIds.Add((long)hostBlobId);
			DateTime? expiration = PartitionDefinition.Get(m_blobStore.FileStreamStore.Partition).Expiration;
			Blob blob = new Blob(hostBlobId, bsn, data, changeFrequency, tag, (m_blobStore.FileStreamStore != null && m_blobStore.FileStreamStore.IsAllocStore) ? BlobCommitType.MultiSessionUpdateBlob : BlobCommitType.CommittedBlob);
			SPHostBlob sPHostBlob = new SPHostBlob((long)blob.Bsn, (long)blob.HostBlobId, data, m_blobStore.ConvertBlobTagToSPFileStreamType(blob.Tag), expiration);
			m_disposalEscrow.Add(sPHostBlob);
			m_pendingBlobs.Add(sPHostBlob);
			if (blob.CommitType != BlobCommitType.MultiSessionUpdateBlob)
			{
				m_metrics.WrittenBlobs++;
				m_metrics.WrittenBlobBytes += (ulong)data.Length;
				m_metrics.EffectiveWrittenBlobBytes += HostBlobStoreMetricsExt.GetEffectiveSize((ulong)data.Length, GetTargetBlobSize(changeFrequency, m_blobStore.NewFile));
			}
			else
			{
				m_metrics.CommittedMultiSessionUpdateBlobs++;
			}
			_metricsProperties.NumericIncrement("HostBlobStore.WrittenBlobs");
			_metricsProperties.NumericAdd("HostBlobStore.WrittenBlobsBytes", data.Length);
		}

		protected override void OnCommitMultiSessionUpdateBlob(ulong hostBlobId)
		{
			m_pendingMultiSessionCommits.Add((long)hostBlobId);
			_metricsProperties.NumericIncrement("HostBlobStore.CommittedMultiSessionUpdateBlobs");
		}

		protected override void OnDeleteBlob(ulong hostBlobId)
		{
			if (m_pendingBlobIds.Contains((long)hostBlobId) || m_pendingDeletes.Contains((long)hostBlobId))
			{
				throw new ArgumentException("Specified hostBlobId is already pending update or deletion");
			}
			m_pendingDeletes.Add((long)hostBlobId);
			m_metrics.DeletedBlobs++;
			_metricsProperties.NumericIncrement("HostBlobStore.DeletedBlobs");
		}

		protected override void OnDeleteAllExistingState()
		{
			m_deleteAllExistingState = true;
		}

		protected override void OnCommit()
		{
			try
			{
				List<long> list = new List<long>();
				foreach (SPHostBlob pendingBlob in m_pendingBlobs)
				{
					list.Add(pendingBlob.BSN);
					if ((ulong)pendingBlob.Id <= base.IdAllocator.StartingStoreBsn && !m_pendingDeletes.Contains(pendingBlob.Id))
					{
						m_pendingDeletes.Add(pendingBlob.Id);
					}
				}
				long bsnBump = (long)(SPKillSwitch.IsActivated(BsnExtremeAllocationKillSwitch, "4/11/2018", "BsnExtremeAllocationKillSwitch") ? (base.IdAllocator.FinishingStoreBsn - base.IdAllocator.CoherencyIdState.StoreBsn) : (base.IdAllocator.FinishingStoreBsn - base.IdAllocator.StartingStoreBsn));
				m_blobStore.FileStreamStore.PutBlobs(bsnBump, m_pendingBlobs, m_deleteAllExistingState ? null : m_pendingDeletes, m_pendingMultiSessionCommits, list, m_pendingBlobIds, m_allowInterleavedPuts);
				m_metrics.Roundtrips++;
				m_metrics.Updates++;
				m_blobStore.m_metrics.AddFrom(m_metrics);
				MetricCollector.NumericAdd(_metricsProperties);
				if (m_allowInterleavedPuts)
				{
					m_blobStore.Zombie();
				}
				Zombie();
			}
			catch (Exception ex)
			{
				Error error = HostServices.MapExceptionToCobaltError(ex, null);
				if (error.ErrorValue == ErrorValue.FileTooLarge && (m_blobStore.FileStreamStore.Partition == PartitionDefinition.Mrt.SqlId || m_blobStore.MultiSessionUpdatesSupported))
				{
					m_blobStore.FileStreamStore.DeleteAllBlobs(allowThrow: false);
					error = new Error(ErrorValue.MrtPartitionReachedQuota);
				}
				throw new ErrorException(error, ex);
			}
		}

		public override void Abort()
		{
			Zombie();
		}

		private void Zombie()
		{
			m_blobStore = null;
			m_pendingBlobs = null;
			m_pendingDeletes = null;
			m_pendingMultiSessionCommits = null;
			m_deleteAllExistingState = false;
			m_disposalEscrow = null;
		}
	}

	public class IdAllocator : IHostBlobStoreIdAllocator, IHostBlobStoreIdAllocatorResult
	{
		private readonly SPFileStreamHostBlobStore _store;

		private readonly TransactionContext _transactionContext;

		public TransactionContext TransactionContext => _transactionContext;

		public ulong StartingStoreBsn => CoherencyIdState.GetCurrentStoreBsn(TransactionContext);

		public ulong FinishingStoreBsn => UpdatedIdState.GetCurrentStoreBsn(TransactionContext);

		public HostBlobStoreIds CoherencyIdState { get; private set; }

		public HostBlobStoreIds UpdatedIdState
		{
			get
			{
				switch (TransactionContext)
				{
				case TransactionContext.Normal:
					return new HostBlobStoreIds(LastBsnAllocated, LastBsnAllocated);
				case TransactionContext.MultiSession:
					if (!SPKillSwitch.IsActivated(HostBlobStoreCommitBufferKillSwitchId, "3/29/2018", "FixIncorrectBsnInFileStreamHostBlobStore"))
					{
						ulong lastBsnAllocated = LastBsnAllocated;
						return new HostBlobStoreIds(_store.m_bsnLast, lastBsnAllocated);
					}
					return new HostBlobStoreIds(_store.m_bsnLast, LastBsnAllocated);
				case TransactionContext.FinalMultiSession:
					return new HostBlobStoreIds(LastBsnAllocated, LastBsnAllocated);
				default:
					throw new MissingCodeException();
				}
			}
		}

		public ulong LastBsnAllocated
		{
			get
			{
				if (_store.m_bsnLast == 0)
				{
					_store.m_bsnLast = _store.CurrentStoreBsn;
				}
				if (_transactionContext == TransactionContext.Normal || _store.IsAllocStore)
				{
					return _store.m_bsnLast;
				}
				if (_store.m_allocBsnLast == 0)
				{
					_store.m_allocBsnLast = Math.Max((ulong)_store.FileStreamStore.CreateForAlloc().CurrentStoreBSN, _store.m_bsnLast);
				}
				return _store.m_allocBsnLast;
			}
		}

		public ulong LastHostBlobIdAllocated => LastBsnAllocated;

		public IdAllocator(SPFileStreamHostBlobStore store, TransactionContext transactionContext)
		{
			_store = store;
			_transactionContext = transactionContext;
			CoherencyIdState = _store.HostBlobStoreIds;
		}

		public ulong AllocateBsn()
		{
			if (_store.m_bsnLast == 0)
			{
				_store.m_bsnLast = _store.CurrentStoreBsn;
			}
			if (_transactionContext == TransactionContext.Normal || _store.IsAllocStore)
			{
				return ++_store.m_bsnLast;
			}
			if (_store.m_allocBsnLast == 0)
			{
				_store.m_allocBsnLast = Math.Max((ulong)_store.FileStreamStore.CreateForAlloc().CurrentStoreBSN, _store.m_bsnLast);
			}
			return ++_store.m_allocBsnLast;
		}

		public void EnsureUpToBsn(ulong bsn)
		{
			if (_store.m_bsnLast == 0)
			{
				_store.m_bsnLast = _store.CurrentStoreBsn;
			}
			if (_transactionContext == TransactionContext.Normal || _store.IsAllocStore)
			{
				_store.m_bsnLast = Math.Max(_store.m_bsnLast, bsn);
				return;
			}
			if (_store.m_allocBsnLast == 0)
			{
				_store.m_allocBsnLast = Math.Max((ulong)_store.FileStreamStore.CreateForAlloc().CurrentStoreBSN, _store.m_bsnLast);
			}
			_store.m_allocBsnLast = Math.Max(_store.m_allocBsnLast, bsn);
		}

		public ulong AllocateHostBlobId()
		{
			return AllocateBsn();
		}

		public void EnsureUpToHostBlobId(ulong hostBlobId)
		{
			EnsureUpToBsn(hostBlobId);
		}

		public IHostBlobStoreIdAllocatorResult GetIdAllocatorUpdate()
		{
			throw new NotImplementedException();
		}

		public IHostBlobStoreIdAllocator CreateForkedAllocator()
		{
			throw new NotSupportedException();
		}
	}

	private SPFileStreamStore m_spFileStreamStore;

	private ulong m_bsnLast;

	private ulong m_allocBsnLast;

	private DisposalEscrow m_disposalEscrow;

	private HostBlobStoreMetrics m_metrics;

	private ulong? m_bsnOverriddenNormal;

	private Config m_config;

	private static readonly Guid HostBlobStoreCommitBufferKillSwitchId = new Guid("{240BB601-FF56-4AC8-A696-5DF198E66BF1}");

	public SPFileStreamStore FileStreamStore => m_spFileStreamStore;

	public bool IsAllocStore => FileStreamStore.IsAllocStore;

	public override bool NewFile => !FileStreamStore.FileExists;

	public override CobaltFilePartition.Schema SourceFileSchema => FileStreamStore.SourceFileSchema;

	public override HostBlobStoreSchema SourceHostBlobStoreSchema => FileStreamStore.SourceHostBlobStoreSchema;

	public override bool SourceCellSchemaIsGenericFda => FileStreamStore.SourceCellSchemaIsGenericFda;

	public override SPFileStreamSchema SourceCellSchema => FileStreamStore.SourceCellSchema;

	public override int HistoricalVersion => FileStreamStore.HistVersion;

	public override SPFileLevel Level => FileStreamStore.Level;

	public override Guid DocumentId => FileStreamStore.DocId;

	public override Guid SiteId => FileStreamStore.SiteId;

	public override ulong CurrentStreamLength => (ulong)FileStreamStore.OldStreamLength;

	public override SqlSession SqlSession => FileStreamStore.SqlSession;

	public override bool InitedFromNativeCode => FileStreamStore.InitedFromNativeCode;

	public override bool SiteHasSiteKeyEnabled => FileStreamStore.SiteHasSiteKeyEnabled;

	public override ConciseFileStateInfo ConciseFileStateInfo => FileStreamStore.ConciseFileStateInfo;

	public override ArrayGuid UniqueId => FileStreamStore.DocId;

	public override SupportedQueriesFlags SupportedQueries => base.SupportedQueries | SupportedQueriesFlags.BackingFileExistsQuery | SupportedQueriesFlags.ApproxStoreSize;

	public override HostBlobStoreIds HostBlobStoreIds
	{
		get
		{
			ulong currentStoreBsn = GetCurrentStoreBsn(TransactionContext.Normal);
			ulong currentStoreBsn2 = GetCurrentStoreBsn(TransactionContext.MultiSession);
			return new HostBlobStoreIds(currentStoreBsn, currentStoreBsn2);
		}
	}

	public override bool MultiSessionUpdatesSupported => m_spFileStreamStore.UseNewMRTStore;

	public SPFileStreamHostBlobStore(SPFileStreamStore spFileStreamStore, Config config = null)
	{
		m_spFileStreamStore = spFileStreamStore;
		m_config = config ?? new Config();
		m_metrics = new HostBlobStoreMetrics();
	}

	public SPFileStreamHostBlobStore(SPFileStreamStore spFileStreamStore, DisposalEscrow disposalEscrow, Config config = null, ulong? bsnOverriddenNormal = null)
		: this(spFileStreamStore, config)
	{
		ConfigureDisposal(disposalEscrow);
		m_bsnOverriddenNormal = bsnOverriddenNormal;
	}

	public override void ConfigureDisposal(DisposalEscrow disposalEscrow)
	{
		m_disposalEscrow = disposalEscrow;
	}

	public override void ExecuteQuery(IEnumerable<StoreQuery> queries)
	{
		ThrowIfDisposalNotConfigured();
		if (queries == null)
		{
			return;
		}
		MetricCollector.NumericIncrement("HostBlobStore.QueryCount");
		m_metrics.Roundtrips++;
		m_metrics.Queries++;
		try
		{
			foreach (StoreQuery query3 in queries)
			{
				if (query3 is BackingFileExistsQuery backingFileExistsQuery)
				{
					backingFileExistsQuery.Exists = !NewFile;
				}
				else if (query3 is ExpectedAccessQuery expectedAccessQuery)
				{
					expectedAccessQuery.ExpectedAccess = FileStreamStore.GetExpectedAccess();
				}
				else if (query3 is ApproxStoreSizeQuery approxStoreSizeQuery)
				{
					approxStoreSizeQuery.ApproxSize = FileStreamStore.OldStreamLength;
				}
				else
				{
					if (!(query3 is ChangesQuery { BlobBytesQuota: var blobBytesQuota } changesQuery))
					{
						continue;
					}
					ulong? quotaInBytes = ((blobBytesQuota == 0 || changesQuery.BlobBytesQuota == (ulong?)ulong.MaxValue) ? ((ulong?)null) : ((!(changesQuery.BlobBytesQuota > int.MaxValue)) ? changesQuery.BlobBytesQuota : new ulong?(ulong.MaxValue)));
					ConvertBlobExclusionToByteTagRange(changesQuery.ExcludeFilter, out var typeGEQFilter, out var typeLEQFilter);
					bool moreBlobs;
					List<Blob> blobsAfterBSN = FileStreamStore.GetBlobsAfterBSN((long)changesQuery.WaterlineBsn, null, doConsistencyCheck: true, out moreBlobs, allowExpiredBlobs: true, quotaInBytes, typeLEQFilter, typeGEQFilter);
					changesQuery.AreChangesIncomplete = moreBlobs;
					changesQuery.NewWaterlineBsn = changesQuery.WaterlineBsn;
					m_metrics.ChangeQueriedBlobs += blobsAfterBSN.Count;
					MetricCollector.NumericAdd("HostBlobStore.ChangeQueriedBlobs", blobsAfterBSN.Count);
					foreach (Blob item in blobsAfterBSN)
					{
						if (changesQuery.NewWaterlineBsn < item.Bsn)
						{
							changesQuery.NewWaterlineBsn = item.Bsn;
						}
						m_metrics.ChangeQueriedBlobBytes += (ulong)item.Data.Length;
						MetricCollector.NumericAdd("HostBlobStore.ChangeQueriedBlobBytes", item.Data.Length);
					}
					if (!moreBlobs && changesQuery.NewWaterlineBsn < (ulong)FileStreamStore.CurrentStoreBSN)
					{
						changesQuery.NewWaterlineBsn = (ulong)FileStreamStore.CurrentStoreBSN;
					}
					if (changesQuery.IncludeMultiSessionUpdateHostBlobs && !changesQuery.AreChangesIncomplete)
					{
						SPFileStreamStore sPFileStreamStore = FileStreamStore.CreateForAlloc();
						blobsAfterBSN.AddRange(sPFileStreamStore.GetBlobsAfterBSN((long)changesQuery.WaterlineBsn, null, doConsistencyCheck: true, out moreBlobs, allowExpiredBlobs: true, quotaInBytes, typeLEQFilter, typeGEQFilter));
						changesQuery.AreChangesIncomplete = moreBlobs;
						changesQuery.NewWaterlineBsn = changesQuery.WaterlineBsn;
						m_metrics.ChangeQueriedBlobs += blobsAfterBSN.Count;
						MetricCollector.NumericAdd("HostBlobStore.ChangeQueriedBlobs", blobsAfterBSN.Count);
						foreach (Blob item2 in blobsAfterBSN)
						{
							if (changesQuery.NewWaterlineBsn < item2.Bsn)
							{
								changesQuery.NewWaterlineBsn = item2.Bsn;
							}
							m_metrics.ChangeQueriedBlobBytes += (ulong)item2.Data.Length;
							MetricCollector.NumericAdd("HostBlobStore.ChangeQueriedBlobBytes", item2.Data.Length);
						}
						if (!moreBlobs && changesQuery.NewWaterlineBsn < (ulong)sPFileStreamStore.CurrentStoreBSN)
						{
							changesQuery.NewWaterlineBsn = (ulong)sPFileStreamStore.CurrentStoreBSN;
						}
					}
					changesQuery.QueriedBlobs = blobsAfterBSN;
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
				SPFileStreamStore sPFileStreamStore2 = FileStreamStore.CreateForAlloc();
				List<Blob> blobsById = sPFileStreamStore2.GetBlobsById(hashSet2.ToList(), doConsistencyCheck: true);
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
						m_metrics.ReadBlobsFound++;
						m_metrics.ReadBlobBytes += (ulong)queriedBlob.Data.Length;
						m_metrics.EffectiveReadBlobBytes += HostBlobStoreMetricsExt.GetEffectiveSize((ulong)queriedBlob.Data.Length, GetTargetBlobSize(queriedBlob.ChangeFrequency, isNewFile: false));
						MetricCollector.NumericIncrement("HostBlobStore.ReadBlobs");
						MetricCollector.NumericAdd("HostBlobStore.ReadBlobsBytes", queriedBlob.Data.Length);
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
			List<Blob> blobsById2 = FileStreamStore.GetBlobsById(hashSet.ToList(), doConsistencyCheck: true);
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
					m_metrics.ReadBlobsFound++;
					m_metrics.ReadBlobBytes += (ulong)queriedBlob2.Data.Length;
					m_metrics.EffectiveReadBlobBytes += HostBlobStoreMetricsExt.GetEffectiveSize((ulong)queriedBlob2.Data.Length, GetTargetBlobSize(queriedBlob2.ChangeFrequency, isNewFile: false));
					MetricCollector.NumericIncrement("HostBlobStore.ReadBlobs");
					MetricCollector.NumericAdd("HostBlobStore.ReadBlobsBytes", queriedBlob2.Data.Length);
				}
				else
				{
					m_metrics.ReadBlobsNotFound++;
					MetricCollector.NumericIncrement("HostBlobStore.ReadBlobsNotFound");
				}
			}
		}
		catch (Exception ex)
		{
			throw new ErrorException(HostServices.MapExceptionToCobaltError(ex, null), ex);
		}
	}

	public override Update CreateUpdate(StoreUpdateOptions options = null, IHostBlobStoreIdAllocator idAllocator = null)
	{
		ThrowIfDisposalNotConfigured();
		if (!MultiSessionUpdatesSupported && options != null && options.TransactionContext != TransactionContext.Normal)
		{
			throw new InvalidOperationException("Store does not support multi-session updates.");
		}
		if (options != null && options.TransactionContext == TransactionContext.MultiSession)
		{
			if (!SPKillSwitch.IsActivated(HostBlobStoreCommitBufferKillSwitchId, "3/29/2018", "HostBlobStoreCommitBufferKillSwitchId"))
			{
				return new UpdateImpl(new SPFileStreamHostBlobStore(FileStreamStore.CreateForAlloc(), m_disposalEscrow, m_config, GetCurrentStoreBsn(TransactionContext.Normal)), m_disposalEscrow, m_config.AllowInterleavedPuts, options, idAllocator);
			}
			return new UpdateImpl(new SPFileStreamHostBlobStore(FileStreamStore.CreateForAlloc(), m_disposalEscrow, m_config), m_disposalEscrow, m_config.AllowInterleavedPuts, options, idAllocator);
		}
		return new UpdateImpl(this, m_disposalEscrow, m_config.AllowInterleavedPuts, options, idAllocator);
	}

	public override ulong GetCurrentStoreBsn(TransactionContext transactionContext)
	{
		if (m_bsnOverriddenNormal.HasValue && transactionContext == TransactionContext.Normal)
		{
			return m_bsnOverriddenNormal.Value;
		}
		ulong num = ((m_bsnLast == 0) ? ((ulong)FileStreamStore.CurrentStoreBSN) : m_bsnLast);
		if (transactionContext == TransactionContext.Normal || IsAllocStore)
		{
			return num;
		}
		if (m_allocBsnLast == 0)
		{
			m_allocBsnLast = (ulong)FileStreamStore.AllocBsn;
		}
		m_allocBsnLast = Math.Max(num, m_allocBsnLast);
		return m_allocBsnLast;
	}

	public override HostBlobStoreMetrics GetMetrics()
	{
		return m_metrics;
	}

	public override IHostBlobStoreIdAllocator CreateIdAllocator(TransactionContext transactionContext = TransactionContext.Normal, HostBlobStoreIds allocatorStartingPoint = null)
	{
		if (allocatorStartingPoint != null && !HostBlobStoreIds.Equals(allocatorStartingPoint))
		{
			throw new NotSupportedException();
		}
		return new IdAllocator(this, transactionContext);
	}

	public override IHostBlobStoreIdAllocator CreateIdAllocator(TransactionContext transactionContext, HostBlobStoreIds coherencyIdState, HostBlobStoreIds allocatorStartingPoint)
	{
		if (coherencyIdState != null && !HostBlobStoreIds.Equals(coherencyIdState))
		{
			throw new NotSupportedException();
		}
		return CreateIdAllocator(transactionContext, allocatorStartingPoint);
	}

	public override ulong GetTargetBlobSize(BlobChangeFrequency freq, bool isNewFile)
	{
		return (ulong)(isNewFile ? FileStreamStore.NewFileTargetBlobSize : FileStreamStore.TargetBlobSize);
	}

	public override ulong GetStartBsn(TransactionContext transactionContext)
	{
		if (transactionContext != TransactionContext.FinalMultiSession)
		{
			return (ulong)FileStreamStore.CurrentStoreBSN;
		}
		return Math.Max((ulong)FileStreamStore.CreateForAlloc().CurrentStoreBSN, (ulong)FileStreamStore.CurrentStoreBSN);
	}

	internal override SPFileStreamType ConvertBlobTagToSPFileStreamType(BlobTag blobTag)
	{
		return m_spFileStreamStore.ConvertBlobTagToSPFileStreamType(blobTag);
	}

	internal override BlobTag ConvertSPFileStreamTypeToBlobTag(SPFileStreamType byteTag)
	{
		return m_spFileStreamStore.ConvertSPFileStreamTypeToBlobTag(byteTag);
	}

	private void ConvertBlobExclusionToByteTagRange(BlobTagExcludeFilter excludeFilter, out SPFileStreamType typeGEQFilter, out SPFileStreamType typeLEQFilter)
	{
		if (m_spFileStreamStore.SourceHostBlobStoreSchema == HostBlobStoreSchema.PreBeta1Tagging)
		{
			switch (excludeFilter)
			{
			case BlobTagExcludeFilter.ExcludeHashedData:
			case BlobTagExcludeFilter.ExcludeLeafOrOdbData:
			case BlobTagExcludeFilter.ExcludeHashedAndLeafOrOdbData:
				typeGEQFilter = SPFileStreamType.NeedForFullFile;
				typeLEQFilter = SPFileStreamType.NeedForFullFile;
				break;
			default:
				typeGEQFilter = SPFileStreamType.NeedForFullFile;
				typeLEQFilter = SPFileStreamType.PreBeta1Max;
				break;
			}
			return;
		}
		switch (excludeFilter)
		{
		default:
			typeGEQFilter = SPFileStreamType.LeafOrOdbData;
			typeLEQFilter = SPFileStreamType.HashedLeafOrOdbData;
			break;
		case BlobTagExcludeFilter.ExcludeHashedData:
			typeGEQFilter = SPFileStreamType.LeafOrOdbData;
			typeLEQFilter = SPFileStreamType.NeedForFullFile2;
			break;
		case BlobTagExcludeFilter.ExcludeLeafOrOdbData:
			typeGEQFilter = SPFileStreamType.NeedForFullFile2;
			typeLEQFilter = SPFileStreamType.HashedData;
			break;
		case BlobTagExcludeFilter.ExcludeHashedAndLeafOrOdbData:
			typeGEQFilter = SPFileStreamType.NeedForFullFile2;
			typeLEQFilter = SPFileStreamType.NeedForFullFile2;
			break;
		}
	}

	private void Zombie()
	{
		m_spFileStreamStore = null;
		m_disposalEscrow = null;
	}

	private void ThrowIfDisposalNotConfigured()
	{
		if (m_disposalEscrow == null)
		{
			throw new InvalidOperationException("Can't use the store without having configured its disposal.");
		}
	}
}
