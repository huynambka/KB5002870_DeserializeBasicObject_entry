using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Cobalt.AllMetrics;
using Cobalt.Base;
using Cobalt.BlobStorage;

namespace Cobalt;

public class HostBlobStorePreSeeded : HostBlobStore
{
	private readonly HostBlobStore _baseStore;

	private bool _seeded;

	private Dictionary<ulong, Blob> _seededBlobs;

	private ulong _seededFromBsn;

	private ulong _seededToBsn;

	private BlobTagExcludeFilter _seededExclusions;

	public override ArrayGuid UniqueId => _baseStore.UniqueId;

	public override HostBlobStoreReader Reader
	{
		get
		{
			throw new NotImplementedException();
		}
	}

	public override SupportedQueriesFlags SupportedQueries => _baseStore.SupportedQueries;

	public override HostBlobStoreIds HostBlobStoreIds => _baseStore.HostBlobStoreIds;

	public HostBlobStorePreSeeded(HostBlobStore baseStore)
	{
		_baseStore = baseStore;
	}

	public void Seed(IEnumerable<Blob> blobs, BlobTagExcludeFilter seededExclusions, ulong seededFromBsn, ulong seedToBsn)
	{
		if (_seeded)
		{
			throw new InvalidOperationException("Already seeded");
		}
		_seededBlobs = new Dictionary<ulong, Blob>();
		foreach (Blob blob in blobs)
		{
			_seededBlobs[blob.HostBlobId] = blob;
		}
		_seededFromBsn = seededFromBsn;
		_seededToBsn = seedToBsn;
		_seededExclusions = seededExclusions;
		_seeded = true;
	}

	public override void ExecuteQuery(IEnumerable<StoreQuery> queries)
	{
		using (new LogScope(ComponentId.HostBlobStorePreSeeded, Log.Level.Verbose, "HostBlobStorePreSeeded.ExecuteQuery: Executing {0} queries.", queries.Count().ToString(CultureInfo.InvariantCulture)))
		{
			if (!_seeded)
			{
				using (new LogScope(ComponentId.HostBlobStorePreSeeded, Log.Level.Verbose, "Not seeded, forwarding queries to base"))
				{
					_baseStore.ExecuteQuery(queries);
					return;
				}
			}
			List<StoreQuery> list = null;
			foreach (StoreQuery query in queries)
			{
				bool flag = false;
				if (query is BlobQuery)
				{
					BlobQuery blobQuery = query as BlobQuery;
					if (_seededBlobs.TryGetValue(blobQuery.HostBlobId, out var value))
					{
						blobQuery.QueriedBlob = value;
						flag = true;
					}
				}
				else if (query is ChangesQuery)
				{
					ChangesQuery changesQuery = query as ChangesQuery;
					if (changesQuery.WaterlineBsn >= _seededFromBsn && (_seededExclusions == BlobTagExcludeFilter.None || changesQuery.ExcludeFilter switch
					{
						BlobTagExcludeFilter.None => _seededExclusions == BlobTagExcludeFilter.None, 
						BlobTagExcludeFilter.ExcludeHashedData => _seededExclusions == BlobTagExcludeFilter.ExcludeHashedData, 
						BlobTagExcludeFilter.ExcludeLeafOrOdbData => _seededExclusions == BlobTagExcludeFilter.ExcludeLeafOrOdbData, 
						BlobTagExcludeFilter.ExcludeHashedAndLeafOrOdbData => _seededExclusions == BlobTagExcludeFilter.ExcludeHashedAndLeafOrOdbData || _seededExclusions == BlobTagExcludeFilter.ExcludeHashedData, 
						_ => throw new NotSupportedException(), 
					}))
					{
						List<Blob> list2 = new List<Blob>();
						foreach (KeyValuePair<ulong, Blob> seededBlob in _seededBlobs)
						{
							if (seededBlob.Value.Bsn > changesQuery.WaterlineBsn && !changesQuery.ExcludeFilter.ShouldExcludeBlobWithTag(seededBlob.Value.Tag))
							{
								list2.Add(seededBlob.Value);
							}
						}
						changesQuery.QueriedBlobs = list2;
						changesQuery.NewWaterlineBsn = _seededToBsn;
						changesQuery.AreChangesIncomplete = false;
						flag = true;
					}
				}
				else
				{
					if (!(query is BackingFileExistsQuery) && !(query is ExpectedAccessQuery) && !(query is ApproxStoreSizeQuery))
					{
						throw new ArgumentException("Unknown query type to ExecuteQuery.");
					}
					_baseStore.ExecuteQuery(query);
				}
				if (!flag)
				{
					if (list == null)
					{
						list = new List<StoreQuery>();
					}
					list.Add(query);
				}
			}
			if (list != null)
			{
				using (new LogScope(ComponentId.HostBlobStorePreSeeded, Log.Level.Verbose, "Executing base query for {0} non-seeded queries.", list.Count().ToString(CultureInfo.InvariantCulture)))
				{
					_baseStore.ExecuteQuery(list);
					return;
				}
			}
		}
	}

	public override Update CreateUpdate(StoreUpdateOptions options = null, IHostBlobStoreIdAllocator idAllocator = null)
	{
		if (options != null && options.TransactionContext != TransactionContext.Normal)
		{
			throw new NotSupportedException("HostBlobStorePreSeeded does not support updates to persist across runtime sessions.");
		}
		Update update = _baseStore.CreateUpdate(options, idAllocator);
		update.AfterCommitEvent += OnCommitEventHandler;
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
		if (_seededToBsn <= _baseStore.GetCurrentStoreBsn(transactionContext))
		{
			return _baseStore.GetCurrentStoreBsn(transactionContext);
		}
		return _seededToBsn;
	}

	public override void RefreshCoherentView()
	{
		_baseStore.RefreshCoherentView();
	}

	public override HostBlobStoreMetrics GetMetrics()
	{
		return null;
	}

	private void OnCommitEventHandler(object sender, EventArgs e)
	{
		Log.WriteTag(23659743u, ComponentId.HostBlobStorePreSeeded, Log.Level.Verbose, "Successful commit. Invalidating seed caches");
		_seededBlobs = new Dictionary<ulong, Blob>();
		_seededFromBsn = 0uL;
		_seededToBsn = 0uL;
		_seededExclusions = BlobTagExcludeFilter.None;
	}
}
