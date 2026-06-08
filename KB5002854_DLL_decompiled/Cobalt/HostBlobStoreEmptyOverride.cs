using System;
using System.Collections.Generic;
using System.Linq;
using Cobalt.AllMetrics;
using Cobalt.Base;
using Cobalt.BlobStorage;

namespace Cobalt;

public class HostBlobStoreEmptyOverride : HostBlobStore, ISetOptionsHint
{
	private readonly HostBlobStore _baseStore;

	private bool _returnEmpty;

	private readonly HostBlobStoreMetrics _metrics = new HostBlobStoreMetrics();

	public override ArrayGuid UniqueId => _baseStore.UniqueId;

	public override HostBlobStoreReader Reader
	{
		get
		{
			throw new NotImplementedException();
		}
	}

	public override SupportedQueriesFlags SupportedQueries
	{
		get
		{
			if (!_returnEmpty)
			{
				return _baseStore.SupportedQueries;
			}
			return SupportedQueriesFlags.BlobQuery | SupportedQueriesFlags.ChangesQuery | SupportedQueriesFlags.BackingFileExistsQuery;
		}
	}

	public override HostBlobStoreIds HostBlobStoreIds => _baseStore.HostBlobStoreIds;

	public override bool MultiSessionUpdatesSupported => _baseStore.MultiSessionUpdatesSupported;

	public HostBlobStoreEmptyOverride(HostBlobStore baseStore)
	{
		_baseStore = baseStore;
		_returnEmpty = true;
	}

	public override void ExecuteQuery(IEnumerable<StoreQuery> queries)
	{
		if (!_returnEmpty)
		{
			_baseStore.ExecuteQuery(queries);
			_metrics.AddFrom(_baseStore.GetMetrics());
			return;
		}
		Log.WriteTag(23659742u, ComponentId.HostBlobStoreEmptyOverride, Log.Level.Verbose, "Executing {0} queries, returning empty state", queries.Count());
		checked
		{
			_metrics.Queries++;
			_metrics.Roundtrips++;
			foreach (StoreQuery query in queries)
			{
				if (query is BlobQuery)
				{
					BlobQuery blobQuery = query as BlobQuery;
					_metrics.ReadBlobsNotFound++;
					blobQuery.QueriedBlob = null;
					continue;
				}
				if (query is ChangesQuery)
				{
					ChangesQuery changesQuery = query as ChangesQuery;
					changesQuery.QueriedBlobs = new List<Blob>(0);
					changesQuery.NewWaterlineBsn = (changesQuery.IncludeMultiSessionUpdateHostBlobs ? GetCurrentStoreBsn(TransactionContext.MultiSession) : GetCurrentStoreBsn(TransactionContext.Normal));
					changesQuery.AreChangesIncomplete = false;
					continue;
				}
				if (query is BackingFileExistsQuery)
				{
					BackingFileExistsQuery backingFileExistsQuery = query as BackingFileExistsQuery;
					backingFileExistsQuery.Exists = false;
					continue;
				}
				if (query is ApproxStoreSizeQuery)
				{
					ApproxStoreSizeQuery approxStoreSizeQuery = query as ApproxStoreSizeQuery;
					approxStoreSizeQuery.ApproxSize = 0L;
					continue;
				}
				if (query is ExpectedAccessQuery)
				{
					_baseStore.ExecuteQuery(query);
					continue;
				}
				throw new ArgumentException("Unknown query type to ExecuteQuery.");
			}
		}
	}

	public override Update CreateUpdate(StoreUpdateOptions options = null, IHostBlobStoreIdAllocator idAllocator = null)
	{
		Update update = _baseStore.CreateUpdate(options, idAllocator);
		if (_returnEmpty)
		{
			update.DeleteAllExistingState();
		}
		update.AfterCommitEvent += OnCommitted;
		return update;
	}

	public override IHostBlobStoreIdAllocator CreateIdAllocator(TransactionContext transactionContext = TransactionContext.Normal, HostBlobStoreIds allocatorStartingPoint = null)
	{
		return _baseStore.CreateIdAllocator(transactionContext, allocatorStartingPoint);
	}

	public override IHostBlobStoreIdAllocator CreateIdAllocator(TransactionContext transactionContext, HostBlobStoreIds coherencyIdState, HostBlobStoreIds allocatorStartingPoint)
	{
		return _baseStore.CreateIdAllocator(transactionContext, coherencyIdState, allocatorStartingPoint);
	}

	public override ulong GetTargetBlobSize(BlobChangeFrequency freq, bool isNewFile)
	{
		return _baseStore.GetTargetBlobSize(freq, isNewFile);
	}

	public override ulong GetCurrentStoreBsn(TransactionContext transactionContext)
	{
		return _baseStore.GetCurrentStoreBsn(transactionContext);
	}

	public override HostBlobStoreMetrics GetMetrics()
	{
		return _metrics;
	}

	private void OnCommitted(object sender, EventArgs e)
	{
		_returnEmpty = false;
		_metrics.AddFrom(_baseStore.GetMetrics());
	}

	public void SetOptionsHint(StoreUpdateOptions updateOptions)
	{
		if (_baseStore is ISetOptionsHint setOptionsHint)
		{
			setOptionsHint.SetOptionsHint(updateOptions);
		}
	}
}
