using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using Cobalt.AllMetrics;
using Cobalt.Base;
using Cobalt.BlobStorage;

namespace Cobalt;

public class HostBlobStoreCommitBuffer : HostBlobStoreUsingApplyUpdate, ICommitBuffer
{
	private enum BaseMultiSessionHandling
	{
		PassThrough,
		SomeMultiSessionBlobsCommitted,
		AllMultiSessionStateDeleted
	}

	private readonly HostBlobStore _baseStore;

	private bool _baseDeletedAllState;

	private BaseMultiSessionHandling _baseMultiSessionHandling;

	private readonly HashSet<ulong> _baseCommittedMultiSessionBlobs;

	private readonly HashSet<ulong> _deletedBlobs;

	private LocalHostBlobStore _bufferStore;

	private HostBlobStoreIds _baseIdState;

	public HostBlobStore BaseStore => _baseStore;

	public bool HasBufferedChanges => _bufferStore != null;

	public StoreUpdateOptions CommitBufferUpdateOptions { get; private set; }

	public override ArrayGuid UniqueId => _baseStore.UniqueId;

	public override HostBlobStoreReader Reader
	{
		get
		{
			throw new NotImplementedException();
		}
	}

	public override SupportedQueriesFlags SupportedQueries => SupportedQueriesFlags.BlobQuery | SupportedQueriesFlags.ChangesQuery | SupportedQueriesFlags.ExpectedAccessQuery | SupportedQueriesFlags.ApproxStoreSize;

	public override HostBlobStoreIds HostBlobStoreIds
	{
		get
		{
			if (_bufferStore != null)
			{
				return _bufferStore.HostBlobStoreIds;
			}
			return _baseStore.HostBlobStoreIds;
		}
	}

	public override bool MultiSessionUpdatesSupported => _baseStore.MultiSessionUpdatesSupported;

	public event EventHandler<EventArgs> CommitEvent;

	public HostBlobStoreCommitBuffer(HostBlobStore baseStore)
	{
		if (baseStore == null)
		{
			throw new ArgumentNullException("baseStore");
		}
		_baseStore = baseStore;
		_baseCommittedMultiSessionBlobs = new HashSet<ulong>();
		_deletedBlobs = new HashSet<ulong>();
		Clear();
	}

	protected virtual void OnCommitEvent()
	{
		this.CommitEvent?.Invoke(this, EventArgs.Empty);
	}

	public void Commit()
	{
		if (HasBufferedChanges)
		{
			HostBlobStoreUpdateState commitBufferUpdateState = GetCommitBufferUpdateState();
			commitBufferUpdateState.ApplyToStore(_baseStore);
			Clear();
		}
	}

	public void Clear()
	{
		_baseCommittedMultiSessionBlobs.Clear();
		_deletedBlobs.Clear();
		_baseDeletedAllState = false;
		_baseMultiSessionHandling = BaseMultiSessionHandling.PassThrough;
		CommitBufferUpdateOptions = StoreUpdateOptions.Default;
		_bufferStore = null;
		_baseIdState = null;
	}

	public HostBlobStoreUpdateState GetCommitBufferUpdateState()
	{
		if (!HasBufferedChanges)
		{
			throw new InvalidOperationException();
		}
		TransactionContext transactionContext;
		switch (_baseMultiSessionHandling)
		{
		case BaseMultiSessionHandling.PassThrough:
			transactionContext = (_bufferStore.HasMultiSessionState ? TransactionContext.MultiSession : TransactionContext.Normal);
			break;
		case BaseMultiSessionHandling.SomeMultiSessionBlobsCommitted:
			transactionContext = TransactionContext.FinalMultiSession;
			if (_bufferStore.HasMultiSessionState)
			{
				throw new NotSupportedException();
			}
			break;
		case BaseMultiSessionHandling.AllMultiSessionStateDeleted:
			transactionContext = TransactionContext.Normal;
			if (_bufferStore.HasMultiSessionState)
			{
				throw new NotSupportedException();
			}
			break;
		default:
			throw new MissingCodeException();
		}
		HostBlobStoreUpdateState.Builder builder = new HostBlobStoreUpdateState.Builder(transactionContext, CommitBufferUpdateOptions);
		builder.IdAllocator = new DefaultHostBlobStoreIdAllocator(transactionContext, _baseIdState, _bufferStore.HostBlobStoreIds);
		foreach (LocalHostBlobStoreBase<LocalHostBlobStore.Config, LocalHostBlobStore.LocalStoreBlobImpl>.LocalStoreBlob blob in _bufferStore.GetBlobs(includeMultiSessionUpdateHostBlobs: true))
		{
			builder.PutBlob(blob.HostBlobId, blob.Bsn, blob.Data, blob.ChangeFrequency, blob.Tag);
		}
		if (_baseDeletedAllState)
		{
			builder.DeleteAllExistingState();
		}
		builder.DeleteBlobs(_deletedBlobs);
		builder.CommitMultiSessionUpdateBlobs(_baseCommittedMultiSessionBlobs);
		return builder.ToImmutable();
	}

	public override void ExecuteQuery(IEnumerable<StoreQuery> queries)
	{
		if (!HasBufferedChanges)
		{
			_baseStore.ExecuteQuery(queries);
			return;
		}
		EnsureBaseStoreUnchanged();
		foreach (StoreQuery query in queries)
		{
			if (query is BlobQuery)
			{
				BlobQuery blobQuery = query as BlobQuery;
				LocalHostBlobStoreBase<LocalHostBlobStore.Config, LocalHostBlobStore.LocalStoreBlobImpl>.LocalStoreBlob blob = _bufferStore.GetBlob(blobQuery.HostBlobId, blobQuery.IncludeMultiSessionUpdateHostBlobs);
				if (blob != null)
				{
					blobQuery.QueriedBlob = blob;
				}
				else if (!_baseDeletedAllState && !_deletedBlobs.Contains(blobQuery.HostBlobId))
				{
					bool includeMultiSessionUpdateHostBlobs = _baseMultiSessionHandling switch
					{
						BaseMultiSessionHandling.PassThrough => blobQuery.IncludeMultiSessionUpdateHostBlobs, 
						BaseMultiSessionHandling.SomeMultiSessionBlobsCommitted => _baseCommittedMultiSessionBlobs.Contains(blobQuery.HostBlobId), 
						BaseMultiSessionHandling.AllMultiSessionStateDeleted => false, 
						_ => throw new MissingCodeException(), 
					};
					BlobQuery blobQuery2 = new BlobQuery();
					blobQuery2.HostBlobId = blobQuery.HostBlobId;
					blobQuery2.IncludeMultiSessionUpdateHostBlobs = includeMultiSessionUpdateHostBlobs;
					BlobQuery blobQuery3 = blobQuery2;
					_baseStore.ExecuteQuery(blobQuery3);
					blobQuery.QueriedBlob = blobQuery3.QueriedBlob;
				}
				else
				{
					blobQuery.QueriedBlob = null;
				}
			}
			else if (query is ChangesQuery)
			{
				ChangesQuery changesQuery = query as ChangesQuery;
				TransactionContext transactionContext = (changesQuery.IncludeMultiSessionUpdateHostBlobs ? TransactionContext.MultiSession : TransactionContext.Normal);
				List<Blob> list = new List<Blob>();
				ulong num = changesQuery.WaterlineBsn;
				bool flag = false;
				ulong num2 = (ulong)(((long?)changesQuery.BlobBytesQuota) ?? (-1L));
				checked
				{
					if (!_baseDeletedAllState && changesQuery.WaterlineBsn < _baseStore.HostBlobStoreIds.GetCurrentStoreBsn(transactionContext))
					{
						bool flag2 = false;
						flag2 |= changesQuery.IncludeMultiSessionUpdateHostBlobs && _baseMultiSessionHandling == BaseMultiSessionHandling.PassThrough;
						flag2 |= _baseMultiSessionHandling == BaseMultiSessionHandling.SomeMultiSessionBlobsCommitted;
						ChangesQuery changesQuery2 = new ChangesQuery();
						changesQuery2.WaterlineBsn = num;
						changesQuery2.ExcludeFilter = changesQuery.ExcludeFilter;
						changesQuery2.IncludeMultiSessionUpdateHostBlobs = flag2;
						changesQuery2.BlobBytesQuota = num2;
						ChangesQuery changesQuery3 = changesQuery2;
						_baseStore.ExecuteQuery(changesQuery3);
						list.AddRange(changesQuery3.QueriedBlobs.Where((Blob x) => x.CommitType == BlobCommitType.CommittedBlob || _baseMultiSessionHandling == BaseMultiSessionHandling.PassThrough));
						if (_baseMultiSessionHandling == BaseMultiSessionHandling.SomeMultiSessionBlobsCommitted)
						{
							foreach (Blob item in changesQuery3.QueriedBlobs.Where((Blob x) => x.CommitType == BlobCommitType.MultiSessionUpdateBlob))
							{
								if (_baseCommittedMultiSessionBlobs.Contains(item.HostBlobId))
								{
									list.Add(new Blob(item.HostBlobId, item.Bsn, item.Data, item.ChangeFrequency, item.Tag));
								}
							}
						}
						if (changesQuery3.NewWaterlineBsn < num)
						{
							throw new ErrorExceptionTag(23659740u, ErrorValue.InternalImplementationFailure1);
						}
						num = changesQuery3.NewWaterlineBsn;
						flag = changesQuery3.AreChangesIncomplete;
						ulong num3 = list.Aggregate(0uL, (ulong acc, Blob blob2) => acc + (ulong)blob2.Data.Length);
						num2 = ((num3 < num2) ? (num2 - num3) : 0);
					}
					if (!flag)
					{
						ChangesQuery changesQuery4 = new ChangesQuery();
						changesQuery4.WaterlineBsn = num;
						changesQuery4.ExcludeFilter = changesQuery.ExcludeFilter;
						changesQuery4.IncludeMultiSessionUpdateHostBlobs = changesQuery.IncludeMultiSessionUpdateHostBlobs;
						changesQuery4.BlobBytesQuota = num2;
						changesQuery4.StrictQuota = true;
						ChangesQuery changesQuery5 = changesQuery4;
						_bufferStore.ExecuteQuery(changesQuery5);
						list.AddRange(changesQuery5.QueriedBlobs);
						if (changesQuery5.NewWaterlineBsn < num)
						{
							throw new ErrorExceptionTag(23659741u, ErrorValue.InternalImplementationFailure1);
						}
						num = changesQuery5.NewWaterlineBsn;
						flag = changesQuery5.AreChangesIncomplete;
					}
					changesQuery.QueriedBlobs = list;
					changesQuery.NewWaterlineBsn = num;
					changesQuery.AreChangesIncomplete = flag;
				}
			}
			else if (query is ExpectedAccessQuery)
			{
				ExpectedAccessQuery expectedAccessQuery = (ExpectedAccessQuery)query;
				expectedAccessQuery.ExpectedAccess = ExpectedStoreAccess.FullAccess;
			}
			else
			{
				if (!(query is ApproxStoreSizeQuery))
				{
					throw new ArgumentException("Unknown query type to ExecuteQuery.");
				}
				_baseStore.ExecuteQuery(query);
			}
		}
	}

	public override void ApplyUpdate(HostBlobStoreUpdateState updateState)
	{
		//IL_017e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0183: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d8: Unknown result type (might be due to invalid IL or missing references)
		if (!HasBufferedChanges)
		{
			_bufferStore = new LocalHostBlobStore(hostBlobStoreIds: _baseStore.HostBlobStoreIds, config: new LocalHostBlobStore.Config
			{
				EnableMultiSessionUpdates = true
			});
			_baseIdState = _baseStore.HostBlobStoreIds;
		}
		else
		{
			EnsureBaseStoreUnchanged();
		}
		CommitBufferUpdateOptions = StoreUpdateOptions.Merge(CommitBufferUpdateOptions, updateState.StoreUpdateOptions, ignoreTransactionContext: true);
		Update update = _bufferStore.CreateUpdate(new StoreUpdateOptions(updateState.TransactionContext), updateState.IdAllocator);
		switch (updateState.TransactionContext)
		{
		case TransactionContext.Normal:
			if (_baseMultiSessionHandling == BaseMultiSessionHandling.PassThrough)
			{
				_baseMultiSessionHandling = BaseMultiSessionHandling.AllMultiSessionStateDeleted;
			}
			CommitBufferUpdateOptions = new StoreUpdateOptions(CommitBufferUpdateOptions, TransactionContext.Normal);
			break;
		case TransactionContext.MultiSession:
			CommitBufferUpdateOptions = new StoreUpdateOptions(CommitBufferUpdateOptions, TransactionContext.MultiSession);
			break;
		case TransactionContext.FinalMultiSession:
		{
			if (_baseMultiSessionHandling == BaseMultiSessionHandling.PassThrough && _baseCommittedMultiSessionBlobs.Count > 0)
			{
				throw new CatastrophicBugException();
			}
			Enumerator<ulong> enumerator = updateState.CommitMultiSessions.GetEnumerator();
			try
			{
				while (enumerator.MoveNext())
				{
					ulong current = enumerator.Current;
					LocalHostBlobStoreBase<LocalHostBlobStore.Config, LocalHostBlobStore.LocalStoreBlobImpl>.LocalStoreBlob blob = _bufferStore.GetBlob(current, includeMultiSessionUpdateHostBlobs: true);
					if (blob != null)
					{
						if (blob.CommitType != BlobCommitType.MultiSessionUpdateBlob)
						{
							throw new InvalidOperationException("Attempt to commit a none multi-session blob");
						}
						update.CommitMultiSessionUpdateBlob(current);
					}
					else
					{
						if (_baseMultiSessionHandling != BaseMultiSessionHandling.PassThrough)
						{
							throw new InvalidOperationException("Multi-session blob not found");
						}
						_baseCommittedMultiSessionBlobs.Add(current);
					}
				}
			}
			finally
			{
				((IDisposable)enumerator/*cast due to .constrained prefix*/).Dispose();
			}
			if (_baseMultiSessionHandling == BaseMultiSessionHandling.PassThrough)
			{
				if (_baseCommittedMultiSessionBlobs.Count > 0)
				{
					_baseMultiSessionHandling = BaseMultiSessionHandling.SomeMultiSessionBlobsCommitted;
				}
				else
				{
					_baseMultiSessionHandling = BaseMultiSessionHandling.AllMultiSessionStateDeleted;
				}
			}
			CommitBufferUpdateOptions = new StoreUpdateOptions(CommitBufferUpdateOptions, TransactionContext.FinalMultiSession);
			break;
		}
		}
		foreach (Blob value in updateState.UpdatedBlobs.Values)
		{
			update.PutBlob(value.HostBlobId, value.Bsn, value.Data, value.ChangeFrequency, value.Tag);
		}
		_deletedBlobs.UnionWith((IEnumerable<ulong>)updateState.Deletes);
		Enumerator<ulong> enumerator3 = updateState.Deletes.GetEnumerator();
		try
		{
			while (enumerator3.MoveNext())
			{
				ulong current3 = enumerator3.Current;
				update.DeleteBlob(current3);
			}
		}
		finally
		{
			((IDisposable)enumerator3/*cast due to .constrained prefix*/).Dispose();
		}
		if (updateState.DeleteAllExistingState)
		{
			update.DeleteAllExistingState();
			_baseDeletedAllState = true;
		}
		update.Commit();
		if (_baseStore is ISetOptionsHint setOptionsHint)
		{
			setOptionsHint.SetOptionsHint(CommitBufferUpdateOptions);
		}
		OnCommitEvent();
	}

	public override IHostBlobStoreIdAllocator CreateIdAllocator(TransactionContext transactionContext, HostBlobStoreIds coherencyIdState, HostBlobStoreIds allocatorStartingPoint)
	{
		if (_bufferStore != null)
		{
			return _bufferStore.CreateIdAllocator(transactionContext, coherencyIdState, allocatorStartingPoint);
		}
		return new DefaultHostBlobStoreIdAllocator(_baseStore.CreateIdAllocator(transactionContext, coherencyIdState, allocatorStartingPoint));
	}

	public override ulong GetTargetBlobSize(BlobChangeFrequency freq, bool isNewFile)
	{
		return _baseStore.GetTargetBlobSize(freq, isNewFile);
	}

	public override HostBlobStoreMetrics GetMetrics()
	{
		return new HostBlobStoreMetrics();
	}

	private void EnsureBaseStoreUnchanged()
	{
		if (_baseStore.HostBlobStoreIds != _baseIdState)
		{
			throw new InvalidOperationException("Base store has changed state");
		}
	}
}
