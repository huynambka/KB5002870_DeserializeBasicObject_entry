using System;
using System.Collections.Generic;
using System.Linq;
using Cobalt.Base.Collections;

namespace Cobalt.BlobStorage;

public abstract class QueryOperation
{
	public enum Status
	{
		NeedMoreBlobs
	}

	public class Requestor
	{
		private readonly HashSet<BlobIdAndStorageToken> _requestedBlobs;

		private readonly List<StoreQuery> _queries;

		private bool _requestIdCompressionInfo;

		public bool HasRequests
		{
			get
			{
				if (_requestedBlobs.Count <= 0 && _queries.Count <= 0)
				{
					return _requestIdCompressionInfo;
				}
				return true;
			}
		}

		public ICollection<BlobIdAndStorageToken> RequestedBlobs => _requestedBlobs;

		public ICollection<StoreQuery> Queries => _queries;

		public bool IsIdCompressionInfoRequested => _requestIdCompressionInfo;

		public BlobStore.BlobCache BlobCache { get; private set; }

		public Requestor(BlobStore.BlobCache blobCache)
		{
			_requestedBlobs = new HashSet<BlobIdAndStorageToken>();
			_queries = new List<StoreQuery>();
			BlobCache = blobCache;
		}

		public void RequestIdCompressionInfo()
		{
			_requestIdCompressionInfo = true;
		}

		public void RequestBlob(BlobStore.BlobId blobId, ulong storageToken)
		{
			_requestedBlobs.Add(new BlobIdAndStorageToken(blobId, storageToken));
		}

		public void AddQuery(StoreQuery query)
		{
			_queries.Add(query);
		}

		public void ClearRequests()
		{
			_requestedBlobs.Clear();
			_queries.Clear();
			_requestIdCompressionInfo = false;
		}

		public static void Fufil(BlobStore blobStore, IEnumerable<Requestor> requestors, IEnumerable<StoreQuery> additionalQueries)
		{
			HashSet<BlobIdAndStorageToken> hashSet = new HashSet<BlobIdAndStorageToken>();
			bool flag = false;
			foreach (Requestor requestor in requestors)
			{
				hashSet.UnionWith(requestor.RequestedBlobs);
				hashSet.UnionWith(from x in requestor.Queries.OfType<BlobStore.BlobQuery>()
					select new BlobIdAndStorageToken(x.BlobId, x.StorageToken));
				flag |= requestor.IsIdCompressionInfoRequested;
			}
			Dictionary<BlobStore.BlobId, BlobStore.BlobQuery> dictionary = hashSet.ToDictionary((BlobIdAndStorageToken x) => x.BlobId, (BlobIdAndStorageToken x) => new BlobStore.BlobQuery
			{
				BlobId = x.BlobId,
				StorageToken = x.StorageToken
			});
			IEnumerable<StoreQuery> second = requestors.SelectMany((Requestor x) => x.Queries.Where((StoreQuery y) => !(y is BlobStore.BlobQuery)));
			List<StoreQuery> list = dictionary.Values.Concat(second).Concat(additionalQueries).ToList();
			if (flag)
			{
				list.Add(new IdCompressionInfoQuery());
			}
			blobStore.Reader.ExecuteQuery(list);
			foreach (Requestor requestor2 in requestors)
			{
				requestor2.BlobCache = blobStore.Cache;
				foreach (BlobStore.BlobQuery item in requestor2.Queries.OfType<BlobStore.BlobQuery>())
				{
					if (!dictionary.TryGetValue(item.BlobId, out var value))
					{
						throw new ShipAssertFailedException();
					}
					item.QueriedBlob = value.QueriedBlob;
				}
				requestor2.ClearRequests();
			}
		}
	}

	public abstract IEnumerable<Status> EnumerateDrivenDoWork(Requestor requestor);

	public static void ExecuteQueryOperations(BlobStore blobStore, IEnumerable<QueryOperation> operations, IEnumerable<StoreQuery> additionalQueries)
	{
		List<Tuple<QueryOperation, Requestor, IEnumerator<Status>>> list = new List<Tuple<QueryOperation, Requestor, IEnumerator<Status>>>();
		foreach (QueryOperation operation in operations)
		{
			Requestor requestor = new Requestor(blobStore.Cache);
			IEnumerator<Status> enumerator2 = operation.EnumerateDrivenDoWork(requestor).GetEnumerator();
			list.Add(new Tuple<QueryOperation, Requestor, IEnumerator<Status>>(operation, requestor, enumerator2));
		}
		bool flag = false;
		while (true)
		{
			HashSet<QueryOperation> finishedOperations = new HashSet<QueryOperation>(ReferenceEqualityComparer.Instance);
			foreach (Tuple<QueryOperation, Requestor, IEnumerator<Status>> item4 in list)
			{
				QueryOperation item = item4.Item1;
				Requestor item2 = item4.Item2;
				IEnumerator<Status> item3 = item4.Item3;
				if (!item3.MoveNext())
				{
					if (item2.HasRequests)
					{
						throw new ShipAssertFailedException("Operation claimed it was finished, but has added requests");
					}
					finishedOperations.Add(item);
				}
				else if (!item2.HasRequests)
				{
					throw new ShipAssertFailedException("Operation claimed it needed more blobs, but did not request any");
				}
			}
			list.Remove((Tuple<QueryOperation, Requestor, IEnumerator<Status>> x) => finishedOperations.Contains(x.Item1));
			if (list.Count == 0)
			{
				break;
			}
			Requestor.Fufil(blobStore, list.Select((Tuple<QueryOperation, Requestor, IEnumerator<Status>> x) => x.Item2), flag ? Enumerable.Empty<StoreQuery>() : additionalQueries);
			flag = true;
		}
		if (!flag && additionalQueries.Any())
		{
			blobStore.Reader.ExecuteQuery(additionalQueries);
		}
	}
}
