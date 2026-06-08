using System;
using System.Collections.Generic;
using System.Linq;
using Cobalt;
using Cobalt.AllMetrics;
using Cobalt.Base;
using Cobalt.Base.IO;
using Cobalt.BlobStorage;

namespace CellStorage;

public class CacheHostBlobStore : HostBlobStore
{
	private class UpdateImpl : Update
	{
		private readonly Update _update;

		private readonly CacheHostBlobStore _hostBlobStore;

		public override bool IsExceedingHostBlobTargetSizeFatal => _update.IsExceedingHostBlobTargetSizeFatal;

		public UpdateImpl(CacheHostBlobStore hostBlobStore, StoreUpdateOptions options, Update underlyingUpdate)
			: base(underlyingUpdate.HostBlobStore, options, underlyingUpdate.IdAllocator)
		{
			_update = underlyingUpdate;
			_hostBlobStore = hostBlobStore;
		}

		public override void Abort()
		{
			_update.Abort();
		}

		public override ulong GetTargetBlobSize(BlobChangeFrequency freq)
		{
			return _update.GetTargetBlobSize(freq);
		}

		public override ulong GetTargetBlobSize(BlobChangeFrequency freq, bool isNewFile)
		{
			return _update.GetTargetBlobSize(freq, isNewFile);
		}

		protected override void OnCommitMultiSessionUpdateBlobs(IEnumerable<ulong> hostBlobIds)
		{
			_update.CommitMultiSessionUpdateBlobs(hostBlobIds);
		}

		protected override void OnDeleteBlobs(IEnumerable<ulong> hostBlobIds)
		{
			Log.WriteTag(34719113u, ComponentId.CacheHostBlobStore, Log.Level.Verbose, "CacheHostBlobStore: Deleting blobs {0}.", string.Join(", ", hostBlobIds.Select((ulong x) => x.ToString()).ToArray()));
			_update.DeleteBlobs(hostBlobIds);
			foreach (ulong hostBlobId in hostBlobIds)
			{
				_hostBlobStore._cachedHostBlobs[hostBlobId] = null;
			}
		}

		protected override void OnCommit()
		{
			_update.Commit();
		}

		protected override void OnCommitMultiSessionUpdateBlob(ulong hostBlobId)
		{
			_update.CommitMultiSessionUpdateBlob(hostBlobId);
		}

		protected override void OnDeleteAllExistingState()
		{
			Log.WriteTag(34719114u, ComponentId.CacheHostBlobStore, Log.Level.Verbose, "CacheHostBlobStore: Deleting all existing state.");
			_update.DeleteAllExistingState();
			_hostBlobStore._cachedHostBlobs.Clear();
		}

		protected override void OnDeleteBlob(ulong hostBlobId)
		{
			Log.WriteTag(34719115u, ComponentId.CacheHostBlobStore, Log.Level.Verbose, "CacheHostBlobStore: Deleting blob {0}.", hostBlobId);
			_update.DeleteBlob(hostBlobId);
			_hostBlobStore._cachedHostBlobs[hostBlobId] = null;
		}

		protected override Blob OnPutBlob(ulong hostBlobId, Atom data, BlobChangeFrequency changeFrequency = BlobChangeFrequency.Unknown, BlobTag tag = BlobTag.General)
		{
			Log.WriteTag(34719116u, ComponentId.CacheHostBlobStore, Log.Level.Verbose, "CacheHostBlobStore: Putting blob {0}.", hostBlobId);
			Blob blob = _update.PutBlob(hostBlobId, data, changeFrequency, tag);
			if (_hostBlobStore.ShouldCache(blob))
			{
				_hostBlobStore._cachedHostBlobs[hostBlobId] = blob;
			}
			return blob;
		}

		protected override void OnPutBlob(ulong hostBlobId, ulong bsn, Atom data, BlobChangeFrequency changeFrequency = BlobChangeFrequency.Unknown, BlobTag tag = BlobTag.General)
		{
			Log.WriteTag(34719117u, ComponentId.CacheHostBlobStore, Log.Level.Verbose, "CacheHostBlobStore: Putting blob {0}.", hostBlobId);
			Blob blob = new Blob(hostBlobId, bsn, data, changeFrequency, tag, (base.TransactionContext == TransactionContext.MultiSession) ? BlobCommitType.MultiSessionUpdateBlob : BlobCommitType.CommittedBlob);
			_update.PutBlob(hostBlobId, bsn, data, changeFrequency, tag);
			if (_hostBlobStore.ShouldCache(blob))
			{
				_hostBlobStore._cachedHostBlobs[hostBlobId] = blob;
			}
		}
	}

	private readonly HostBlobStore _hostBlobStore;

	private readonly Dictionary<ulong, Blob> _cachedHostBlobs;

	private ulong _minChangesQueryWaterlineBsn = ulong.MaxValue;

	private readonly BlobTagExcludeFilter _excludeFilter;

	public override HostBlobStore UnderlyingHostBlobStore => _hostBlobStore;

	public override ArrayGuid UniqueId => _hostBlobStore.UniqueId;

	public override HostBlobStoreReader Reader
	{
		get
		{
			throw new NotImplementedException();
		}
	}

	public override SupportedQueriesFlags SupportedQueries => _hostBlobStore.SupportedQueries;

	public override HostBlobStoreIds HostBlobStoreIds => _hostBlobStore.HostBlobStoreIds;

	public override bool MultiSessionUpdatesSupported => _hostBlobStore.MultiSessionUpdatesSupported;

	public override ulong MaxStoreSize => _hostBlobStore.MaxStoreSize;

	public CacheHostBlobStore(HostBlobStore underlyingHostBlobStore, BlobTagExcludeFilter excludeFilter = BlobTagExcludeFilter.None)
	{
		_hostBlobStore = underlyingHostBlobStore;
		_excludeFilter = excludeFilter;
		_cachedHostBlobs = new Dictionary<ulong, Blob>();
		Log.WriteTag(34719107u, ComponentId.CacheHostBlobStore, Log.Level.Verbose, "CacheHostBlobStore: Created with exclude filter '{0}'.", excludeFilter.ToString());
	}

	public override void ExecuteQuery(IEnumerable<StoreQuery> queries)
	{
		HandleChangesQueries(queries.OfType<ChangesQuery>());
		HandleBlobAndOtherQueries(queries.Where((StoreQuery q) => !(q is ChangesQuery)));
	}

	public override ulong GetCurrentStoreBsn(TransactionContext transactionContext)
	{
		return _hostBlobStore.GetCurrentStoreBsn(transactionContext);
	}

	public override void RefreshCoherentView()
	{
		_cachedHostBlobs.Clear();
		_hostBlobStore.RefreshCoherentView();
	}

	public override HostBlobStoreMetrics GetMetrics()
	{
		return _hostBlobStore.GetMetrics();
	}

	public override IHostBlobStoreIdAllocator CreateIdAllocator(TransactionContext transactionContext, HostBlobStoreIds allocatorStartingPoint)
	{
		return _hostBlobStore.CreateIdAllocator(transactionContext, allocatorStartingPoint);
	}

	public override IHostBlobStoreIdAllocator CreateIdAllocator(TransactionContext transactionContext, HostBlobStoreIds coherencyIdState, HostBlobStoreIds allocatorStartingPoint)
	{
		return _hostBlobStore.CreateIdAllocator(transactionContext, coherencyIdState, allocatorStartingPoint);
	}

	public override void ApplyUpdate(HostBlobStoreUpdateState updateState)
	{
		_hostBlobStore.ApplyUpdate(updateState);
	}

	public override Update CreateUpdate(StoreUpdateOptions options = null, IHostBlobStoreIdAllocator idAllocator = null)
	{
		Update underlyingUpdate = _hostBlobStore.CreateUpdate(options, idAllocator);
		return new UpdateImpl(this, options, underlyingUpdate);
	}

	public override ulong GetTargetBlobSize(BlobChangeFrequency freq, bool isNewFile)
	{
		return _hostBlobStore.GetTargetBlobSize(freq, isNewFile);
	}

	public bool ShouldCache(Blob blob)
	{
		return !_excludeFilter.ShouldExcludeBlobWithTag(blob.Tag);
	}

	private void HandleChangesQueries(IEnumerable<ChangesQuery> queries)
	{
		List<ChangesQuery> list = new List<ChangesQuery>();
		foreach (ChangesQuery changesQuery in queries)
		{
			bool flag = changesQuery.ExcludeFilter.Contains(_excludeFilter);
			bool flag2 = _minChangesQueryWaterlineBsn <= changesQuery.WaterlineBsn;
			if (flag && flag2)
			{
				changesQuery.AreChangesIncomplete = false;
				changesQuery.NewWaterlineBsn = changesQuery.WaterlineBsn;
				List<Blob> list2 = new List<Blob>();
				bool flag3 = changesQuery.StrictQuota;
				ulong num = (ulong)(((long?)changesQuery.BlobBytesQuota) ?? (-1L));
				IOrderedEnumerable<Blob> orderedEnumerable = from b in _cachedHostBlobs.Values
					where b != null && !changesQuery.ExcludeFilter.ShouldExcludeBlobWithTag(b.Tag) && b.Bsn > changesQuery.WaterlineBsn && (changesQuery.IncludeMultiSessionUpdateHostBlobs || b.CommitType == BlobCommitType.CommittedBlob)
					orderby b.Bsn
					select b;
				checked
				{
					foreach (Blob item in orderedEnumerable)
					{
						if (!flag3 || num >= (ulong)item.Data.Length)
						{
							list2.Add(item);
							changesQuery.NewWaterlineBsn = item.Bsn;
							flag3 = true;
							num = Utils.SubtractMinZero(num, (ulong)item.Data.Length);
							continue;
						}
						changesQuery.AreChangesIncomplete = true;
						break;
					}
					list2.Sort((Blob x, Blob y) => (int)x.Bsn - (int)y.Bsn);
					changesQuery.QueriedBlobs = list2.ToArray();
					Log.WriteTag(34719108u, ComponentId.CacheHostBlobStore, Log.Level.Verbose, "CacheHostBlobStore: Short-circuited changes query. WaterlineBsn={0}. Blobs: {1}.", changesQuery.WaterlineBsn, string.Join(", ", list2.Select((Blob b) => b.HostBlobId.ToString())));
				}
			}
			else
			{
				Log.WriteTag(34719109u, ComponentId.CacheHostBlobStore, Log.Level.Verbose, "CacheHostBlobStore: Forwarding changes query. WaterlineBsn={0}. ExcludeFilterMatches={1}. HasKnowledge={2}.", changesQuery.WaterlineBsn, flag, flag2);
				list.Add(changesQuery);
			}
		}
		if (list.Count > 0)
		{
			_hostBlobStore.ExecuteQuery(list);
		}
		foreach (ChangesQuery item2 in list)
		{
			if (item2.WaterlineBsn < _minChangesQueryWaterlineBsn && !item2.AreChangesIncomplete)
			{
				_minChangesQueryWaterlineBsn = item2.WaterlineBsn;
			}
			foreach (Blob queriedBlob in item2.QueriedBlobs)
			{
				if (queriedBlob != null && ShouldCache(queriedBlob))
				{
					_cachedHostBlobs[queriedBlob.HostBlobId] = queriedBlob;
				}
			}
		}
	}

	private void HandleBlobAndOtherQueries(IEnumerable<StoreQuery> queries)
	{
		List<StoreQuery> list = new List<StoreQuery>();
		foreach (StoreQuery query in queries)
		{
			if (query is BlobQuery blobQuery)
			{
				if (_cachedHostBlobs.TryGetValue(blobQuery.HostBlobId, out var value))
				{
					blobQuery.QueriedBlob = value;
					Log.WriteTag(34719110u, ComponentId.CacheHostBlobStore, Log.Level.Verbose, "CacheHostBlobStore: Short-circuited blob query. BlobId={0}.", blobQuery.HostBlobId);
				}
				else
				{
					list.Add(blobQuery);
					Log.WriteTag(34719111u, ComponentId.CacheHostBlobStore, Log.Level.Verbose, "CacheHostBlobStore: Forwarding blob query. BlobId={0}.", blobQuery.HostBlobId);
				}
			}
			else
			{
				list.Add(query);
				Log.WriteTag(34719112u, ComponentId.CacheHostBlobStore, Log.Level.Verbose, "CacheHostBlobStore: Forwarding query {0}.", query.GetType().Name);
			}
		}
		if (list.Count > 0)
		{
			_hostBlobStore.ExecuteQuery(list);
		}
		foreach (BlobQuery item in list.OfType<BlobQuery>())
		{
			Blob queriedBlob = item.QueriedBlob;
			if (queriedBlob == null || ShouldCache(queriedBlob))
			{
				_cachedHostBlobs[item.HostBlobId] = item.QueriedBlob;
			}
		}
	}
}
