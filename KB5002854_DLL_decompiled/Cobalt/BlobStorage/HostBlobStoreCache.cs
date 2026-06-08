using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using Cobalt.Base.Collections;

namespace Cobalt.BlobStorage;

public class HostBlobStoreCache
{
	public class CacheFillRequest
	{
		private readonly HashSet<ulong> _requestedBlobs;

		private readonly List<StoreQuery> _queries;

		public bool HasRequests
		{
			get
			{
				if (_requestedBlobs.Count <= 0)
				{
					return _queries.Count > 0;
				}
				return true;
			}
		}

		public ICollection<ulong> RequestedBlobIds => _requestedBlobs;

		public ICollection<StoreQuery> Queries => _queries;

		public CacheFillRequest()
		{
			_requestedBlobs = new HashSet<ulong>();
			_queries = new List<StoreQuery>();
		}

		public void RequestRootBlob(TransactionContext transactionContext)
		{
			RequestBlob(BlobAggregatorNew.GetRootHostBlobId(transactionContext));
		}

		public void RequestBlob(ulong id)
		{
			_requestedBlobs.Add(id);
		}

		public void RequestBlobs(IEnumerable<ulong> ids)
		{
			_requestedBlobs.UnionWith(ids);
		}

		public void AddQuery(StoreQuery query)
		{
			if (query is HostBlobStore.BlobQuery)
			{
				throw new ArgumentException("BlobQuery not supported, use RequestBlob instead");
			}
			_queries.Add(query);
		}
	}

	private readonly HostBlobStore _hostBlobStore;

	private readonly Dictionary<ulong, AggregatorHostBlob> _blobs;

	public HostBlobStoreCache(HostBlobStore hostBlobStore)
	{
		_hostBlobStore = hostBlobStore;
		_blobs = new Dictionary<ulong, AggregatorHostBlob>();
	}

	public HostBlobStoreCache(HostBlobStoreCache hostBlobStoreCache)
	{
		_hostBlobStore = hostBlobStoreCache._hostBlobStore;
		_blobs = hostBlobStoreCache._blobs.ToDictionary((KeyValuePair<ulong, AggregatorHostBlob> kv) => kv.Key, (KeyValuePair<ulong, AggregatorHostBlob> kv) => kv.Value);
	}

	public CacheFillRequest CreateCacheFillRequest()
	{
		return new CacheFillRequest();
	}

	public void Fill(TransactionContext transactionContext, IEnumerable<CacheFillRequest> cacheFillRequests, IEnumerable<StoreQuery> additionalQueries = null)
	{
		additionalQueries = additionalQueries ?? Enumerable.Empty<StoreQuery>();
		HashSet<ulong> hashSet = new HashSet<ulong>();
		foreach (CacheFillRequest cacheFillRequest in cacheFillRequests)
		{
			hashSet.UnionWith(cacheFillRequest.RequestedBlobIds.Where((ulong x) => !_blobs.ContainsKey(x)));
		}
		if (!_blobs.ContainsKey(1uL))
		{
			hashSet.Add(1uL);
		}
		if (transactionContext != TransactionContext.Normal && !_blobs.ContainsKey(2uL))
		{
			hashSet.Add(2uL);
		}
		SortedDictionary<ulong, HostBlobStore.BlobQuery> sortedDictionary = new SortedDictionary<ulong, HostBlobStore.BlobQuery>();
		foreach (ulong item in hashSet)
		{
			sortedDictionary.Add(item, new HostBlobStore.BlobQuery
			{
				HostBlobId = item,
				IncludeMultiSessionUpdateHostBlobs = (transactionContext != TransactionContext.Normal)
			});
		}
		IEnumerable<StoreQuery> second = cacheFillRequests.SelectMany((CacheFillRequest x) => x.Queries);
		List<StoreQuery> queries = sortedDictionary.Values.Concat(second).Concat(additionalQueries).ToList();
		_hostBlobStore.ExecuteQuery(queries);
		AddFromQueryResults(queries);
	}

	public void EnsureBlobsCached(IEnumerable<ulong> ids, TransactionContext transactionContext)
	{
		CacheFillRequest cacheFillRequest = new CacheFillRequest();
		cacheFillRequest.RequestBlobs(ids);
		Fill(transactionContext, cacheFillRequest.AsEnumerable());
	}

	public AggregatorRootHostBlob GetRootHostBlob(TransactionContext transactionContext)
	{
		ulong rootHostBlobId = BlobAggregatorNew.GetRootHostBlobId(transactionContext);
		EnsureBlobsCached(rootHostBlobId.AsEnumerable(), transactionContext);
		AggregatorRootHostBlob aggregatorRootHostBlob = TryGetRootHostBlob(transactionContext);
		if (aggregatorRootHostBlob == null)
		{
			throw new ShipAssertFailedException();
		}
		return aggregatorRootHostBlob;
	}

	private void AddFromQueryResults(IEnumerable<StoreQuery> queries)
	{
		foreach (HostBlobStore.BlobQuery item in queries.OfType<HostBlobStore.BlobQuery>())
		{
			if (item.QueriedBlob != null)
			{
				AddBlob(item.QueriedBlob);
			}
			else if (BlobAggregatorNew.IsRootHostBlob(item.HostBlobId))
			{
				AddBlob(AggregatorRootHostBlob.CreateEmptyRoot(item.HostBlobId, BlobCommitType.CommittedBlob), allowUpdate: false);
			}
			else
			{
				AddBlob(AggregatorHostBlob.CreateEmpty(item.HostBlobId, BlobCommitType.CommittedBlob), allowUpdate: false);
			}
		}
		foreach (HostBlobStore.ChangesQuery item2 in queries.OfType<HostBlobStore.ChangesQuery>())
		{
			foreach (HostBlobStore.Blob queriedBlob in item2.QueriedBlobs)
			{
				AddBlob(queriedBlob);
			}
		}
	}

	private void AddBlob(HostBlobStore.Blob blob)
	{
		if (_blobs.TryGetValue(blob.HostBlobId, out var value))
		{
			return;
		}
		if (BlobAggregatorNew.IsRootHostBlob(blob.HostBlobId))
		{
			value = AggregatorRootHostBlob.LoadExistingRoot(blob);
		}
		else
		{
			AggregatorRootHostBlob aggregatorRootHostBlob = TryGetRootHostBlob(blob.CommitType);
			if (aggregatorRootHostBlob == null)
			{
				throw new InvalidOperationException("Roots must be cached first");
			}
			value = AggregatorHostBlob.LoadExisting(blob, aggregatorRootHostBlob.IdCompressionInfo);
		}
		AddBlob(value, allowUpdate: false);
	}

	public void AddBlob(AggregatorHostBlob hostBlob, bool allowUpdate)
	{
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		if (hostBlob == null)
		{
			throw new ArgumentNullException();
		}
		if (!allowUpdate)
		{
			if (!_blobs.TryGetValue(hostBlob.HostBlobId, out var _))
			{
				_blobs.Add(hostBlob.HostBlobId, hostBlob);
			}
		}
		else
		{
			_blobs[hostBlob.HostBlobId] = hostBlob;
		}
		if (!(hostBlob is AggregatorRootHostBlob { Embedded: not null } aggregatorRootHostBlob))
		{
			return;
		}
		Enumerator<AggregatorHostBlob> enumerator = aggregatorRootHostBlob.Embedded.GetEnumerator();
		try
		{
			while (enumerator.MoveNext())
			{
				AggregatorHostBlob current = enumerator.Current;
				AddBlob(current, allowUpdate);
			}
		}
		finally
		{
			((IDisposable)enumerator/*cast due to .constrained prefix*/).Dispose();
		}
	}

	public void RemoveBlob(ulong hostBlobId)
	{
		_blobs.Remove(hostBlobId);
	}

	public AggregatorHostBlob TryGetBlob(ulong blobId)
	{
		if (!_blobs.TryGetValue(blobId, out var value))
		{
			return null;
		}
		return value;
	}

	public AggregatorHostBlob GetBlobExpect(ulong blobId)
	{
		AggregatorHostBlob aggregatorHostBlob = TryGetBlob(blobId);
		if (aggregatorHostBlob == null)
		{
			throw new ShipAssertFailedException();
		}
		return aggregatorHostBlob;
	}

	public bool ContainsBlob(ulong blobId)
	{
		return _blobs.ContainsKey(blobId);
	}

	public AggregatorRootHostBlob TryGetRootHostBlob(TransactionContext transactionContext)
	{
		if (!_blobs.TryGetValue(BlobAggregatorNew.GetRootHostBlobId(transactionContext), out var value))
		{
			return null;
		}
		if (!(value is AggregatorRootHostBlob result))
		{
			throw new ShipAssertFailedException("Root mismanagement in HostBlobStoreCache");
		}
		return result;
	}

	public AggregatorRootHostBlob TryGetRootHostBlob(BlobCommitType blobCommitType)
	{
		if (!_blobs.TryGetValue(BlobAggregatorNew.GetRootHostBlobId(blobCommitType), out var value))
		{
			return null;
		}
		if (!(value is AggregatorRootHostBlob result))
		{
			throw new ShipAssertFailedException("Root mismanagement in HostBlobStoreCache");
		}
		return result;
	}
}
