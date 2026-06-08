using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Cobalt.AllMetrics;
using Cobalt.Base;
using Cobalt.BlobStorage;

namespace Cobalt;

public class ParallelHostBlobStore : HostBlobStoreUsingApplyUpdate
{
	private class TwoPhaseCommitJob : ITwoPhaseJob
	{
		private readonly ParallelHostBlobStore _parent;

		private readonly HostBlobStoreUpdateState _updateState;

		public int Id { get; set; }

		public TwoPhaseCommitJob(ParallelHostBlobStore parent, HostBlobStoreUpdateState updateState)
		{
			_parent = parent;
			_updateState = updateState;
		}

		public async Task<object> ExecutePhase1()
		{
			Log.WriteTag(34719120u, ComponentId.ParallelHostBlobStore, Log.Level.Verbose, "ParallelHostBlobStore: Job #{0}: Starting phase 1 commit.", Id);
			IAsyncApplyUpdate asyncApplyUpdate = await _parent._underlyingStore.StartApplyUpdateAsync(_updateState);
			Log.WriteTag(34719121u, ComponentId.ParallelHostBlobStore, Log.Level.Verbose, "ParallelHostBlobStore: Job #{0}: Phase 1 commit completed.", Id);
			return asyncApplyUpdate;
		}

		public void ExecutePhase2(object jobData)
		{
			if (_parent._underlyingStore.RuntimeChangeCount != _parent._underlyingStoreChangeCount)
			{
				throw new InvalidOperationException("Underlying store has changed state");
			}
			if (!(jobData is IAsyncApplyUpdate asyncApplyUpdate))
			{
				throw new ArgumentException("Invalid job. It need to be a IAsyncApplyUpdate.");
			}
			checked
			{
				using (new LogScope(ComponentId.ParallelHostBlobStore, Log.Level.Verbose, "ParallelHostBlobStore: Job #{0}: Executing phase 2 commit.", Id))
				{
					lock (_parent._underlyingStoreOperationLock)
					{
						asyncApplyUpdate.Finish();
					}
					_parent._underlyingStoreChangeCount++;
				}
			}
		}

		public void CleanUp(object jobData)
		{
			if (!(jobData is IAsyncApplyUpdate asyncApplyUpdate))
			{
				throw new ArgumentException("Invalid job. It need to be a IAsyncApplyUpdate.");
			}
			using (new LogScope(ComponentId.ParallelHostBlobStore, Log.Level.Verbose, "ParallelHostBlobStore: Job #{0}: Abort", Id))
			{
				lock (_parent._underlyingStoreOperationLock)
				{
					asyncApplyUpdate.CleanUp();
				}
			}
		}
	}

	private readonly HostBlobStore _underlyingStore;

	private readonly LocalHostBlobStore _bufferStore;

	private readonly HostBlobStoreIds _initialBufferStoreHostBlobIds;

	private readonly HostBlobStoreMetrics _metrics;

	private int _underlyingStoreChangeCount;

	private readonly TwoPhaseJobQueue _jobQueue;

	private readonly object _underlyingStoreOperationLock;

	public int JobsInQueue => _jobQueue.Count;

	public TwoPhaseJobQueueMetrics CommitMetrics => _jobQueue.Metrics;

	public override ArrayGuid UniqueId => _underlyingStore.UniqueId;

	public override HostBlobStoreReader Reader
	{
		get
		{
			throw new NotImplementedException();
		}
	}

	public override SupportedQueriesFlags SupportedQueries => _underlyingStore.SupportedQueries;

	public override bool MultiSessionUpdatesSupported => _underlyingStore.MultiSessionUpdatesSupported;

	public override ulong MaxStoreSize => _underlyingStore.MaxStoreSize;

	public override HostBlobStoreIds HostBlobStoreIds => _bufferStore.HostBlobStoreIds;

	public ParallelHostBlobStore(HostBlobStore underlyingStore)
	{
		_underlyingStore = underlyingStore;
		_underlyingStoreChangeCount = _underlyingStore.RuntimeChangeCount;
		_metrics = _underlyingStore.GetMetrics().CloneMetrics();
		_underlyingStoreOperationLock = new object();
		_bufferStore = new LocalHostBlobStore(hostBlobStoreIds: _underlyingStore.HostBlobStoreIds, config: new LocalHostBlobStore.Config
		{
			ExternalCreateIdAllocator = _underlyingStore.CreateIdAllocator,
			EnableMultiSessionUpdates = _underlyingStore.MultiSessionUpdatesSupported,
			InitialMemoryBudgetInBytes = 268435456L
		});
		_initialBufferStoreHostBlobIds = _bufferStore.HostBlobStoreIds;
		_jobQueue = new TwoPhaseJobQueue();
	}

	public override IHostBlobStoreIdAllocator CreateIdAllocator(TransactionContext transactionContext = TransactionContext.Normal, HostBlobStoreIds allocatorStartingPoint = null)
	{
		return _bufferStore.CreateIdAllocator(transactionContext, allocatorStartingPoint);
	}

	public override IHostBlobStoreIdAllocator CreateIdAllocator(TransactionContext transactionContext, HostBlobStoreIds coherencyIdState, HostBlobStoreIds allocatorStartingPoint)
	{
		return _bufferStore.CreateIdAllocator(transactionContext, coherencyIdState, allocatorStartingPoint);
	}

	public override void ApplyUpdate(HostBlobStoreUpdateState updateState)
	{
		updateState.ApplyToStore(_bufferStore);
		_jobQueue.EnqueueJob(new TwoPhaseCommitJob(this, updateState));
		checked
		{
			_metrics.Roundtrips++;
			_metrics.Updates++;
			_metrics.WrittenBlobs += updateState.UpdatedBlobs.Count;
			_metrics.WrittenBlobBytes += (ulong)updateState.UpdatedBlobs.Values.Sum((Blob b) => b.Data.Length);
			_metrics.DeletedBlobs += updateState.Deletes.Count;
			_metrics.CommittedMultiSessionUpdateBlobs += updateState.CommitMultiSessions.Count;
		}
	}

	public override void ExecuteQuery(IEnumerable<StoreQuery> queries)
	{
		foreach (ChangesQuery item in queries.OfType<ChangesQuery>())
		{
			HandleChangesQuery(item);
		}
		HandleOtherQueries(queries.Where((StoreQuery q) => !(q is ChangesQuery)));
		checked
		{
			_metrics.Roundtrips++;
			_metrics.Queries++;
		}
	}

	public override ulong GetCurrentStoreBsn(TransactionContext transactionContext)
	{
		return _bufferStore.GetCurrentStoreBsn(transactionContext);
	}

	public override void RefreshCoherentView()
	{
		throw new NotSupportedException();
	}

	public override HostBlobStoreMetrics GetMetrics()
	{
		HostBlobStoreMetrics hostBlobStoreMetrics = _metrics.CloneMetrics();
		checked
		{
			hostBlobStoreMetrics.TimeToReadBlobsInMilliseconds = _bufferStore.GetMetrics().TimeToReadBlobsInMilliseconds + _underlyingStore.GetMetrics().TimeToReadBlobsInMilliseconds;
			hostBlobStoreMetrics.TimeToWriteBlobsInMilliseconds = _bufferStore.GetMetrics().TimeToWriteBlobsInMilliseconds + _underlyingStore.GetMetrics().TimeToWriteBlobsInMilliseconds;
			return hostBlobStoreMetrics;
		}
	}

	public override ulong GetTargetBlobSize(BlobChangeFrequency freq, bool isNewFile)
	{
		return _underlyingStore.GetTargetBlobSize(freq, isNewFile);
	}

	public void WaitForApplyUpdateJobsToFinish()
	{
		_jobQueue.WaitForJobs();
	}

	private void HandleChangesQuery(ChangesQuery changesQuery)
	{
		Dictionary<ulong, Blob> dictionary = new Dictionary<ulong, Blob>();
		ulong num = changesQuery.WaterlineBsn;
		bool flag = false;
		bool strictQuota = changesQuery.StrictQuota;
		ulong num2 = (ulong)(((long?)changesQuery.BlobBytesQuota) ?? (-1L));
		TransactionContext transactionContext = (changesQuery.IncludeMultiSessionUpdateHostBlobs ? TransactionContext.MultiSession : TransactionContext.Normal);
		checked
		{
			if (num < _initialBufferStoreHostBlobIds.GetCurrentStoreBsn(transactionContext))
			{
				ChangesQuery changesQuery2 = new ChangesQuery();
				changesQuery2.WaterlineBsn = num;
				changesQuery2.ExcludeFilter = changesQuery.ExcludeFilter;
				changesQuery2.IncludeMultiSessionUpdateHostBlobs = changesQuery.IncludeMultiSessionUpdateHostBlobs;
				changesQuery2.BlobBytesQuota = num2;
				changesQuery2.StrictQuota = strictQuota;
				ChangesQuery changesQuery3 = changesQuery2;
				ExecuteUnderlyingStoreQuery(new ChangesQuery[1] { changesQuery3 });
				foreach (Blob queriedBlob in changesQuery3.QueriedBlobs)
				{
					dictionary.Add(queriedBlob.HostBlobId, queriedBlob);
				}
				if (changesQuery3.NewWaterlineBsn < num)
				{
					throw new ErrorExceptionTag(34719118u, ErrorValue.InternalImplementationFailure1);
				}
				num = changesQuery3.NewWaterlineBsn;
				flag = changesQuery3.AreChangesIncomplete;
				ulong num3 = changesQuery3.QueriedBlobs.Aggregate(0uL, (ulong acc, Blob blob) => acc + (ulong)blob.Data.Length);
				num2 = ((num3 < num2) ? (num2 - num3) : 0);
				strictQuota = dictionary.Count > 0;
			}
			if (!flag)
			{
				ChangesQuery changesQuery4 = new ChangesQuery();
				changesQuery4.WaterlineBsn = num;
				changesQuery4.ExcludeFilter = changesQuery.ExcludeFilter;
				changesQuery4.IncludeMultiSessionUpdateHostBlobs = changesQuery.IncludeMultiSessionUpdateHostBlobs;
				changesQuery4.BlobBytesQuota = num2;
				changesQuery4.StrictQuota = strictQuota;
				ChangesQuery changesQuery5 = changesQuery4;
				_bufferStore.ExecuteQuery(changesQuery5);
				foreach (Blob queriedBlob2 in changesQuery5.QueriedBlobs)
				{
					dictionary[queriedBlob2.HostBlobId] = queriedBlob2;
				}
				if (changesQuery5.NewWaterlineBsn < num)
				{
					throw new ErrorExceptionTag(34719119u, ErrorValue.InternalImplementationFailure1);
				}
				num = changesQuery5.NewWaterlineBsn;
				flag = changesQuery5.AreChangesIncomplete;
			}
			changesQuery.QueriedBlobs = dictionary.Values;
			changesQuery.NewWaterlineBsn = num;
			changesQuery.AreChangesIncomplete = flag;
			_metrics.ChangeQueriedBlobs += changesQuery.QueriedBlobs.Count;
			_metrics.ChangeQueriedBlobBytes += (ulong)changesQuery.QueriedBlobs.Sum((Blob b) => b.Data.Length);
		}
	}

	private void HandleOtherQueries(IEnumerable<StoreQuery> queries)
	{
		List<StoreQuery> list = new List<StoreQuery>();
		foreach (StoreQuery query in queries)
		{
			if (query is BlobQuery blobQuery)
			{
				LocalHostBlobStoreBase<LocalHostBlobStore.Config, LocalHostBlobStore.LocalStoreBlobImpl>.LocalStoreBlob blob = _bufferStore.GetBlob(blobQuery.HostBlobId, blobQuery.IncludeMultiSessionUpdateHostBlobs);
				if (blob != null)
				{
					blobQuery.QueriedBlob = blob;
				}
				else
				{
					list.Add(blobQuery);
				}
			}
			else
			{
				list.Add(query);
			}
		}
		ExecuteUnderlyingStoreQuery(list);
		checked
		{
			foreach (BlobQuery item in queries.OfType<BlobQuery>())
			{
				if (item.QueriedBlob != null)
				{
					_metrics.ReadBlobsFound++;
					_metrics.ReadBlobBytes += (ulong)item.QueriedBlob.Data.Length;
				}
				else
				{
					_metrics.ReadBlobsNotFound++;
				}
			}
		}
	}

	private void ExecuteUnderlyingStoreQuery(IEnumerable<StoreQuery> queries)
	{
		using (new LogScope(ComponentId.ParallelHostBlobStore, Log.Level.Verbose, "ParallelHostBlobStore: Execute underlying store query: {0}", string.Join(", ", queries.Select((StoreQuery q) => q.GetType().Name).ToArray())))
		{
			lock (_underlyingStoreOperationLock)
			{
				_underlyingStore.ExecuteQuery(queries);
			}
		}
	}
}
