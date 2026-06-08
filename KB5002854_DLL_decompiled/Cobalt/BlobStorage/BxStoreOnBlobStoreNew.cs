using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Globalization;
using System.IO;
using System.Linq;
using Cobalt.AllMetrics;
using Cobalt.Base;
using Cobalt.Base.Collections;
using Cobalt.Base.IO;
using Cobalt.PerformanceTracing;

namespace Cobalt.BlobStorage;

public class BxStoreOnBlobStoreNew : BxStore
{
	public class Config
	{
		public static readonly Config Default = new Config(new BPlusTreeConfig(800, 24, 82), new BPlusTreeConfig(800, 24, 64));

		public BPlusTreeConfig BlobCollectionIndexConfig { get; private set; }

		public BPlusTreeConfig DefaultIndexConfig { get; private set; }

		public Config(BPlusTreeConfig blobCollectionIndexConfig, BPlusTreeConfig defaultIndexConfig)
		{
			BlobCollectionIndexConfig = blobCollectionIndexConfig;
			DefaultIndexConfig = defaultIndexConfig;
		}

		public Config(int branchingFactor)
		{
			BlobCollectionIndexConfig = new BPlusTreeConfig(branchingFactor, Default.BlobCollectionIndexConfig.KeyLength, Default.BlobCollectionIndexConfig.ValueLength);
			DefaultIndexConfig = new BPlusTreeConfig(branchingFactor, Default.DefaultIndexConfig.KeyLength, Default.DefaultIndexConfig.ValueLength);
		}
	}

	public class ReaderImpl : BxStoreReader
	{
		private readonly BxStoreOnBlobStoreNew _bxStore;

		public ReaderImpl(BxStoreOnBlobStoreNew bxStore)
		{
			_bxStore = bxStore;
		}

		public override void ExecuteQuery(IEnumerable<StoreQuery> queries, TransactionContext transactionContext = TransactionContext.Normal)
		{
			List<QueryOperation> list = new List<QueryOperation>();
			List<StoreQuery> list2 = new List<StoreQuery>();
			checked
			{
				foreach (StoreQuery item in queries.WhereNotNull())
				{
					_bxStore._metrics.TheBxStoreMetrics.Queries++;
					MetricCollector.NumericIncrement("BxStore.QueryCount");
					if (item is ChangesQuery)
					{
						list.Add(new ChangesQueryOperation(_bxStore, (ChangesQuery)item));
					}
					else if (item is IndexQuery)
					{
						list.Add(new IndexQueryOperation(_bxStore, (IndexQuery)item));
					}
					else if (item is BlobCollectionInfoQuery)
					{
						list.Add(new BlobCollectionInfoQueryOperation(_bxStore, (BlobCollectionInfoQuery)item));
					}
					else if (item is BlobCollectionQuery)
					{
						list.Add(new BlobCollectionQueryOperation(_bxStore, (BlobCollectionQuery)item));
					}
					else if (item is MultiSessionModificationsQuery)
					{
						list.Add(new MultiSessionModificationsQueryOperation(_bxStore, (MultiSessionModificationsQuery)item));
					}
					else
					{
						list2.Add(item);
					}
				}
				QueryOperation.ExecuteQueryOperations(_bxStore._blobStore, list, list2);
			}
		}

		public override ulong GetCurrentStoreBsn(TransactionContext transactionContext)
		{
			return _bxStore._blobStore.Reader.GetCurrentStoreBsn(transactionContext);
		}

		public override IReadOnlyBxIndex GetIndex(BinaryId indexId)
		{
			return _bxStore.GetIndex(indexId);
		}
	}

	public class ChangesQueryOperation : QueryOperation
	{
		private readonly BxStoreOnBlobStoreNew _store;

		private readonly ChangesQuery _query;

		public ChangesQueryOperation(BxStoreOnBlobStoreNew store, ChangesQuery query)
		{
			_store = store;
			_query = query;
		}

		public override IEnumerable<Status> EnumerateDrivenDoWork(Requestor requestor)
		{
			if (_query.IndexChangesOnly)
			{
				using (new PushGlobalGuidTable(requestor.BlobCache.IdCompressionInfo))
				{
					IReadOnlyBxIndex index = _store.GetIndex(_query.IndexIdQuery);
					_query.QueriedIndexChanges = index.QueryChanges(_query.BsnQuery);
					_query.QueriedBlobCollections = new List<BlobCollection>(0);
					_query.UpdatedBsn = _store.Reader.CurrentStoreBsn;
					yield break;
				}
			}
			BlobCollectionDictionary blobCollectionsToReturn = new BlobCollectionDictionary();
			checked
			{
				while (true)
				{
					BlobStore.ChangesQuery blobStoreQuery = new BlobStore.ChangesQuery
					{
						WaterlineBsn = _query.BsnQuery,
						ExcludeFilter = _query.ExcludeFilter,
						BlobBytesQuota = _query.BlobBytesQuota
					};
					requestor.AddQuery(blobStoreQuery);
					if (!requestor.BlobCache.HasIdCompressionInfo)
					{
						requestor.RequestIdCompressionInfo();
					}
					yield return Status.NeedMoreBlobs;
					using (new PushGlobalGuidTable(requestor.BlobCache.IdCompressionInfo))
					{
						if (blobStoreQuery.NewWaterlineBsn < _query.BsnQuery)
						{
							string message = string.Format(CultureInfo.InvariantCulture, "InternalImplementationFailure waterline moved backwards. New BSN {0} < query BSN {1}", new object[2] { blobStoreQuery.NewWaterlineBsn, _query.BsnQuery });
							Log.WriteTag(23861141u, ComponentId.BxStore, Log.Level.Critical, message);
							throw new ErrorExceptionTag(23861142u, ErrorValue.InternalImplementationFailure8, message);
						}
						IReadOnlyBxIndex readOnlyBxIndex = null;
						long num = 0L;
						long num2 = 0L;
						long num3 = 0L;
						long num4 = 0L;
						long num5 = 0L;
						bool flag = false;
						List<IndexEntry> list = new List<IndexEntry>();
						foreach (BlobStore.Blob queriedBlob in blobStoreQuery.QueriedBlobs)
						{
							if (!blobStoreQuery.AreChangesIncomplete && queriedBlob.Bsn > blobStoreQuery.NewWaterlineBsn)
							{
								Log.WriteTag(23861143u, ComponentId.BxStore, Log.Level.Critical, "Backing store failure. Returned complete data, but BSNs exceed new waterline");
							}
							bool flag2 = false;
							if (DataElementGraphOnStore.IsKnownMutableBlob(queriedBlob.BlobId.BinaryId))
							{
								if (readOnlyBxIndex == null)
								{
									readOnlyBxIndex = _store.GetIndex(BlobCollectionIndexId);
								}
								if (readOnlyBxIndex != null && readOnlyBxIndex.TryGetValue(queriedBlob.BlobId.BinaryId, out var value))
								{
									try
									{
										flag2 = ImmutableArrayExtensions.ElementAt<ulong>(BlobCollectionIndexValue.Deserialize(value.Value.ValueData).StorageTokens, (int)queriedBlob.BlobId.Integer) != queriedBlob.StorageToken;
									}
									catch (ArgumentOutOfRangeException)
									{
										flag2 = true;
									}
								}
								else
								{
									flag2 = true;
								}
							}
							if (flag2)
							{
								continue;
							}
							_store._metrics.ChangeQueriedTotalBytes += (ulong)queriedBlob.Data.Length;
							num += queriedBlob.Data.Length;
							switch (unchecked((BlobAndIndexBlobType)queriedBlob.Properties.Type))
							{
							case BlobAndIndexBlobType.BTreeLeafNode:
								_store._metrics.ChangeQueriedIndexNodeBytes += (ulong)queriedBlob.Data.Length;
								num5 += queriedBlob.Data.Length;
								if (!(queriedBlob.BlobId.BinaryId == _query.IndexIdQuery))
								{
									break;
								}
								foreach (KeyValuePair<BinaryId, IndexValueAndBsn> item in BPlusTree<BinaryId, IndexValueAndBsn, uint>.LeafKeyValuePairs(queriedBlob.Data, BinaryId.ToLegacyByteArrayBinarySerializer, null))
								{
									if (item.Value.Bsn > _query.BsnQuery)
									{
										list.Add(new IndexEntry(item.Key, item.Value.Value, item.Value.Bsn));
										_store._metrics.TheBxStoreMetrics.ChangeQueriedIndexEntries++;
										num3++;
									}
								}
								break;
							case BlobAndIndexBlobType.Data:
								blobCollectionsToReturn.AddBlob(queriedBlob);
								_store._metrics.TheBxStoreMetrics.ChangeQueriedBlobs++;
								num4++;
								_store._metrics.TheBxStoreMetrics.ChangeQueriedBlobBytes += (ulong)queriedBlob.Data.Length;
								num2 += queriedBlob.Data.Length;
								flag = true;
								break;
							}
						}
						MetricCollector.NumericAdd("BxStore.ChangeQueriedTotalBytes", num);
						MetricCollector.NumericAdd("BxStore.ChangeQueriedBlobBytes", num2);
						MetricCollector.NumericAdd("BxStore.ChangeQueriedIndexEntries", num3);
						MetricCollector.NumericAdd("BxStore.ChangeQueriedBlobs", num4);
						MetricCollector.NumericAdd("BxStore.ChangeQueriedIndexBytes", num5);
						if (Log.IsEnabled(ComponentId.BxStore, Log.Level.VerboseEx))
						{
							using (new LogScope(ComponentId.BxStore, Log.Level.VerboseEx, "QueryChanges"))
							{
								using (new LogScope(ComponentId.BxStore, Log.Level.VerboseEx, "Changed index entries"))
								{
									foreach (IndexEntry item2 in list)
									{
										Log.WriteTag(23861144u, ComponentId.BxStore, Log.Level.VerboseEx, item2.Key.ToString());
									}
								}
								using (new LogScope(ComponentId.BxStore, Log.Level.VerboseEx, "Changed blob collections"))
								{
									foreach (BlobCollection value2 in blobCollectionsToReturn.Values)
									{
										Log.WriteTag(23861145u, ComponentId.BxStore, Log.Level.VerboseEx, value2.BlobCollectionId.ToString());
									}
								}
							}
						}
						if (!blobStoreQuery.AreChangesIncomplete || flag)
						{
							_query.QueriedBlobCollections = blobCollectionsToReturn.Values;
							_query.QueriedIndexChanges = list;
							_query.UpdatedBsn = blobStoreQuery.NewWaterlineBsn;
							_query.AreChangesIncomplete = blobStoreQuery.AreChangesIncomplete;
							break;
						}
						_query.BsnQuery = blobStoreQuery.NewWaterlineBsn;
					}
				}
			}
		}
	}

	public class IndexQueryOperation : QueryOperation
	{
		private readonly BxStoreOnBlobStoreNew _store;

		private readonly IndexQuery _query;

		public IndexQueryOperation(BxStoreOnBlobStoreNew store, IndexQuery query)
		{
			_store = store;
			_query = query;
		}

		public override IEnumerable<Status> EnumerateDrivenDoWork(Requestor requestor)
		{
			if (!requestor.BlobCache.HasIdCompressionInfo)
			{
				requestor.RequestIdCompressionInfo();
				yield return Status.NeedMoreBlobs;
			}
			checked
			{
				using (new PushGlobalGuidTable(requestor.BlobCache.IdCompressionInfo))
				{
					IReadOnlyBxIndex index = _store.GetIndex(_query.IndexId);
					bool flag = false;
					if (index != null && index.TryGetValue(_query.Key, out var value))
					{
						_query.Entry = new IndexEntry(_query.Key, value.Value, value.Bsn);
					}
					else
					{
						_query.Entry = null;
						flag = true;
					}
					if (flag)
					{
						_store._metrics.TheBxStoreMetrics.ReadIndexEntriesNotFound++;
						MetricCollector.NumericIncrement("BxStore.ReadIndexEntriesNotFound");
					}
					else
					{
						_store._metrics.TheBxStoreMetrics.ReadIndexEntries++;
						MetricCollector.NumericIncrement("BxStore.ReadIndexEntries");
					}
					if (Log.IsEnabled(ComponentId.BxStore, Log.Level.VerboseEx))
					{
						Log.WriteTag(23861146u, ComponentId.BxStore, Log.Level.VerboseEx, "Reading IndexQuery for Key={0}. Value={1}", _query.Key.ToString(), (_query.Entry != null) ? _query.Entry.Value.ToString() : "<not found>");
					}
				}
			}
		}
	}

	public class BlobCollectionInfoQueryOperation : QueryOperation
	{
		private readonly BxStoreOnBlobStoreNew _store;

		private readonly BlobCollectionInfoQuery _query;

		public BlobCollectionInfoQueryOperation(BxStoreOnBlobStoreNew store, BlobCollectionInfoQuery query)
		{
			_store = store;
			_query = query;
		}

		public override IEnumerable<Status> EnumerateDrivenDoWork(Requestor requestor)
		{
			if (!requestor.BlobCache.HasIdCompressionInfo)
			{
				requestor.RequestIdCompressionInfo();
				yield return Status.NeedMoreBlobs;
			}
			checked
			{
				using (new PushGlobalGuidTable(requestor.BlobCache.IdCompressionInfo))
				{
					IReadOnlyBxIndex index = _store.GetIndex(BlobCollectionIndexId);
					bool flag = false;
					if (index != null && index.TryGetValue(_query.BlobCollectionId, out var value))
					{
						_query.BlobCollectionInfo = BlobCollectionIndexValue.Deserialize(value.Value.ValueData).BlobCollectionInfo;
					}
					else
					{
						_query.BlobCollectionInfo = null;
						flag = true;
					}
					if (flag)
					{
						_store._metrics.TheBxStoreMetrics.ReadBlobCollectionInfoEntriesNotFound++;
						MetricCollector.NumericIncrement("BxStore.ReadBlobCollectionInfoEntriesNotFound");
					}
					else
					{
						_store._metrics.TheBxStoreMetrics.ReadBlobCollectionInfoEntries++;
						MetricCollector.NumericIncrement("BxStore.ReadBlobCollectionInfoEntries");
					}
					if (Log.IsEnabled(ComponentId.BxStore, Log.Level.VerboseEx))
					{
						Log.WriteTag(23861147u, ComponentId.BxStore, Log.Level.VerboseEx, "BlobCollectionInfo for BlobCollectionId={0} {1}", _query.BlobCollectionId.ToString(), flag ? "not found" : "found");
					}
				}
			}
		}
	}

	public class BlobCollectionQueryOperation : QueryOperation
	{
		private readonly BxStoreOnBlobStoreNew _store;

		private readonly BlobCollectionQuery _query;

		public BlobCollectionQueryOperation(BxStoreOnBlobStoreNew store, BlobCollectionQuery query)
		{
			_store = store;
			_query = query;
		}

		public override IEnumerable<Status> EnumerateDrivenDoWork(Requestor requestor)
		{
			if (!requestor.BlobCache.HasIdCompressionInfo)
			{
				requestor.RequestIdCompressionInfo();
				yield return Status.NeedMoreBlobs;
			}
			checked
			{
				using DisposablesManager disposablesManager = new DisposablesManager(() => new PushGlobalGuidTable(requestor.BlobCache.IdCompressionInfo));
				IReadOnlyBxIndex blobCollectionIndex = _store.GetIndex(BlobCollectionIndexId);
				BinaryId blobCollectionId = _query.BlobCollectionId;
				if (blobCollectionIndex == null || !blobCollectionIndex.TryGetValue(blobCollectionId, out var blobCollectionEntry) || blobCollectionEntry.Value.IsNil)
				{
					if (Log.IsEnabled(ComponentId.BxStore, Log.Level.VerboseEx))
					{
						Log.WriteTag(23861148u, ComponentId.BxStore, Log.Level.VerboseEx, "BlobCollectionQuery for BlobCollectionId={0} blob not found", blobCollectionId.ToString());
					}
					_query.QueriedBlobCollection = null;
					yield break;
				}
				BlobCollectionIndexValue blobIndexValue = BlobCollectionIndexValue.Deserialize(blobCollectionEntry.Value.ValueData);
				int totalCountOfBlobsInCollection = blobIndexValue.StorageTokens.Length;
				bool reachedQuota = false;
				ulong remainingBlobBytesQuota = ((_query.BlobQuota == 0) ? ulong.MaxValue : _query.BlobQuota);
				HashSet<BlobStore.BlobId> queriedBlobIds = new HashSet<BlobStore.BlobId>();
				Builder<Blob> queriedBlobsBuilder = ImmutableList.CreateBuilder<Blob>();
				BlobChangeFrequency blobCollectionChangeFrequency = BlobChangeFrequency.Unknown;
				while (true)
				{
					bool requestedMoreBlobsNeedAnotherRoundtrip = false;
					uint blobId = 0u;
					ulong bsn = blobIndexValue.BsnBlobsStart;
					Enumerator<ulong> enumerator = blobIndexValue.StorageTokens.GetEnumerator();
					while (enumerator.MoveNext())
					{
						ulong current = enumerator.Current;
						if (bsn == 0 || (bsn > _query.OnlyWithBsnAbove && (_query.BsnsOfBlobsToExclude == null || !_query.BsnsOfBlobsToExclude.Contains(bsn))))
						{
							if (!requestor.BlobCache.TryGetBlob(new BlobStore.BlobId(blobCollectionId, blobId), out var blob))
							{
								if (remainingBlobBytesQuota == 0 && (!_query.AlwaysReturnAtLeastOneBlob || queriedBlobsBuilder.Count > 0))
								{
									reachedQuota = true;
									break;
								}
								BlobStore.BlobId blobId2 = new BlobStore.BlobId(blobCollectionId, blobId);
								if (queriedBlobIds.Contains(blobId2))
								{
									throw new ErrorExceptionTag(23861149u, ErrorValue.BxStoreCorruptBlobCollectionBlobMissing);
								}
								queriedBlobIds.Add(blobId2);
								requestor.RequestBlob(blobId2, current);
								requestedMoreBlobsNeedAnotherRoundtrip = true;
								if (_query.BlobQuota != 0 && _query.BlobQuota != ulong.MaxValue)
								{
									break;
								}
							}
							else
							{
								if (blob == null)
								{
									throw new ErrorExceptionTag(23861150u, ErrorValue.BxStoreCorruptBlobCollectionBlobMissing);
								}
								if (blob.Bsn > _query.OnlyWithBsnAbove && (_query.BsnsOfBlobsToExclude == null || !_query.BsnsOfBlobsToExclude.Contains(blob.Bsn)))
								{
									if (remainingBlobBytesQuota < (ulong)blob.Data.Length && (!_query.AlwaysReturnAtLeastOneBlob || queriedBlobsBuilder.Count > 0))
									{
										reachedQuota = true;
										break;
									}
									queriedBlobsBuilder.Add(new Blob(blob));
									remainingBlobBytesQuota = Utils.SubtractMinZero(remainingBlobBytesQuota, (ulong)blob.Data.Length);
								}
								blobCollectionChangeFrequency = blob.Properties.ChangeFrequency;
							}
						}
						if (bsn != 0)
						{
							bsn++;
						}
						blobId++;
					}
					if (!requestedMoreBlobsNeedAnotherRoundtrip)
					{
						break;
					}
					using (disposablesManager.DisposeAndRecreate())
					{
						yield return Status.NeedMoreBlobs;
					}
				}
				ImmutableList<Blob> blobs = queriedBlobsBuilder.ToImmutable();
				if (blobs.Count > 0)
				{
					_query.QueriedBlobCollection = new BlobCollection(blobCollectionId, blobs, blobCollectionChangeFrequency, blobs.Count != totalCountOfBlobsInCollection);
					_store._metrics.TheBxStoreMetrics.ReadBlobs++;
					MetricCollector.NumericIncrement("BxStore.ReadBlobs");
					ulong num = ((IEnumerable<Blob>)blobs).Aggregate(0uL, (ulong acc, Blob x) => acc + (ulong)x.Data.Length);
					_store._metrics.TheBxStoreMetrics.ReadBlobBytes += num;
					MetricCollector.NumericAdd("BxStore.ReadBlobsBytes", num);
				}
				else
				{
					_store._metrics.TheBxStoreMetrics.ReadBlobsNotFound++;
					MetricCollector.NumericIncrement("BxStore.ReadBlobsNotFound");
					_query.QueriedBlobCollection = null;
				}
				_query.IsIncomplete = reachedQuota;
			}
		}
	}

	public class MultiSessionModificationsQueryOperation : QueryOperation
	{
		private readonly BxStoreOnBlobStoreNew _store;

		private readonly MultiSessionModificationsQuery _query;

		public MultiSessionModificationsQueryOperation(BxStoreOnBlobStoreNew store, MultiSessionModificationsQuery query)
		{
			_store = store;
			_query = query;
		}

		public override IEnumerable<Status> EnumerateDrivenDoWork(Requestor requestor)
		{
			throw new NotImplementedException();
		}
	}

	private class UpdateImpl : Update
	{
		private class IndexUpdateManager
		{
			private class IndexWrapper : IWriteableBxIndex, IReadOnlyBxIndex, ISortedDictionary<BinaryId, IndexValueAndBsn>, IDictionary<BinaryId, IndexValueAndBsn>, ICollection<KeyValuePair<BinaryId, IndexValueAndBsn>>, IEnumerable<KeyValuePair<BinaryId, IndexValueAndBsn>>, IEnumerable
			{
				private BxStoreBTree.BTreeIndexUpdate _bTreeIndexUpdate;

				public BxStoreBTree.BTreeIndexUpdate WrappedIndexUpdate => _bTreeIndexUpdate;

				public int Count => BxStoreBTree.Count;

				public bool IsReadOnly => BxStoreBTree.IsReadOnly;

				public IndexValueAndBsn this[BinaryId key]
				{
					get
					{
						return BxStoreBTree[key];
					}
					set
					{
						BxStoreBTree[key] = value;
					}
				}

				public ICollection<BinaryId> Keys => BxStoreBTree.Keys;

				public ICollection<IndexValueAndBsn> Values => BxStoreBTree.Values;

				private BxStoreBTree BxStoreBTree
				{
					get
					{
						if (_bTreeIndexUpdate == null)
						{
							throw new InvalidOperationException("THe update from which this index was obtained has been committed or aborted");
						}
						return _bTreeIndexUpdate.BxStoreBTree;
					}
				}

				public IndexWrapper(BxStoreBTree.BTreeIndexUpdate bTreeIndexUpdate)
				{
					_bTreeIndexUpdate = bTreeIndexUpdate;
				}

				public void Zombie()
				{
					_bTreeIndexUpdate = null;
				}

				public IEnumerator<KeyValuePair<BinaryId, IndexValueAndBsn>> GetEnumerator()
				{
					return BxStoreBTree.GetEnumerator();
				}

				IEnumerator IEnumerable.GetEnumerator()
				{
					return ((IEnumerable)BxStoreBTree).GetEnumerator();
				}

				public void Add(KeyValuePair<BinaryId, IndexValueAndBsn> item)
				{
					BxStoreBTree.Add(item);
				}

				public void Clear()
				{
					BxStoreBTree.Clear();
				}

				public bool Contains(KeyValuePair<BinaryId, IndexValueAndBsn> item)
				{
					return BxStoreBTree.Contains(item);
				}

				public void CopyTo(KeyValuePair<BinaryId, IndexValueAndBsn>[] array, int arrayIndex)
				{
					BxStoreBTree.CopyTo(array, arrayIndex);
				}

				public bool Remove(KeyValuePair<BinaryId, IndexValueAndBsn> item)
				{
					return BxStoreBTree.Remove(item);
				}

				public bool ContainsKey(BinaryId key)
				{
					return BxStoreBTree.ContainsKey(key);
				}

				public void Add(BinaryId key, IndexValueAndBsn value)
				{
					BxStoreBTree.Add(key, value);
				}

				public bool Remove(BinaryId key)
				{
					return BxStoreBTree.Remove(key);
				}

				public bool TryGetValue(BinaryId key, out IndexValueAndBsn value)
				{
					return BxStoreBTree.TryGetValue(key, out value);
				}

				public KeyValuePair<BinaryId, IndexValueAndBsn> GetAtIndex(int index)
				{
					return BxStoreBTree.GetAtIndex(index);
				}

				public void SetAtIndex(int index, IndexValueAndBsn value)
				{
					BxStoreBTree.SetAtIndex(index, value);
				}

				public int IndexOfKey(BinaryId key)
				{
					return BxStoreBTree.IndexOfKey(key);
				}

				public IEnumerable<KeyValuePair<BinaryId, IndexValueAndBsn>> EnumerateGreaterThanOrEqual(BinaryId key)
				{
					return BxStoreBTree.EnumerateGreaterThanOrEqual(key);
				}

				public IEnumerable<KeyValuePair<BinaryId, IndexValueAndBsn>> EnumerateLessThanOrEqual(BinaryId key)
				{
					return BxStoreBTree.EnumerateLessThanOrEqual(key);
				}

				public IList<IndexEntry> QueryChanges(ulong bsn)
				{
					return BxStoreBTree.QueryChanges(bsn);
				}

				public ulong AllocateBsn()
				{
					return BxStoreBTree.AllocateBsn();
				}
			}

			private readonly BxStoreOnBlobStoreNew _store;

			private readonly BlobStore.Update _blobStoreUpdate;

			private readonly Dictionary<BinaryId, IndexWrapper> _pendingIndexes;

			private readonly HashSet<BinaryId> _deletedIndexes;

			public IndexUpdateManager(BxStoreOnBlobStoreNew store, BlobStore.Update blobStoreUpdate)
			{
				_store = store;
				_blobStoreUpdate = blobStoreUpdate;
				_pendingIndexes = new Dictionary<BinaryId, IndexWrapper>();
				_deletedIndexes = new HashSet<BinaryId>();
			}

			public IWriteableBxIndex GetIndexForWrite(BinaryId indexId, bool createIfNotExist)
			{
				if (_deletedIndexes.Contains(indexId))
				{
					throw new InvalidOperationException("Index has been deleted");
				}
				if (_pendingIndexes.TryGetValue(indexId, out var value))
				{
					return value;
				}
				BxStoreBTree.LoadCreateIfNotExist(_store.GetConfigForIndex(indexId), _store._blobStore, _blobStoreUpdate, indexId, createIfNotExist, out var index, out var update);
				if (index == null)
				{
					return null;
				}
				value = new IndexWrapper(update);
				_pendingIndexes.Add(indexId, value);
				return value;
			}

			public void DeleteIndex(BinaryId indexId)
			{
				if (_pendingIndexes.ContainsKey(indexId))
				{
					throw new InvalidOperationException("Can't delete an index with updates");
				}
				if (!_deletedIndexes.Contains(indexId))
				{
					BxStoreBTree.Delete(_store._blobStore, _blobStoreUpdate, indexId);
					_deletedIndexes.Add(indexId);
				}
			}

			public void Commit(IEnumerable<BlobTag> blobOrdering, IDictionary<ulong, IList<BlobStore.BlobId>> hostBlobMap)
			{
				using (new LogScope(ComponentId.BxStore, Log.Level.Verbose, "Committing indexes"))
				{
					foreach (IndexWrapper value in _pendingIndexes.Values)
					{
						value.WrappedIndexUpdate.Commit();
					}
				}
				BlobStore.Update.FinalizeUpdateResults finalizeUpdateResults;
				using (new LogScope(ComponentId.BxStore, Log.Level.Verbose, "Finalizing b-tree node blobs"))
				{
					finalizeUpdateResults = _blobStoreUpdate.FinalizeBlobGrouping(BTreeNodeBlobsGrouping, blobOrdering, hostBlobMap);
				}
				List<IndexRoot> list = new List<IndexRoot>();
				BlobStore.GetBlobsByStorageToken getBlobsByStorageToken = new BlobStore.GetBlobsByStorageToken();
				getBlobsByStorageToken.StorageToken = 0uL;
				getBlobsByStorageToken.OfBlobType = 2;
				BlobStore.GetBlobsByStorageToken getBlobsByStorageToken2 = getBlobsByStorageToken;
				_store._blobStore.Reader.ExecuteQuery(getBlobsByStorageToken2);
				foreach (BlobStore.Blob queriedBlob in getBlobsByStorageToken2.QueriedBlobs)
				{
					BinaryId indexIdFromIndexRootBlobId = IndexRoot.GetIndexIdFromIndexRootBlobId(queriedBlob.BlobId);
					if (!_pendingIndexes.ContainsKey(indexIdFromIndexRootBlobId) && !_deletedIndexes.Contains(indexIdFromIndexRootBlobId))
					{
						list.Add(new IndexRoot(indexIdFromIndexRootBlobId, queriedBlob));
					}
				}
				using (new LogScope(ComponentId.BxStore, Log.Level.Verbose, "Updating and writing index roots"))
				{
					foreach (IndexWrapper value2 in _pendingIndexes.Values)
					{
						value2.WrappedIndexUpdate.Finish(finalizeUpdateResults);
						value2.Zombie();
					}
					foreach (IndexRoot item in list)
					{
						item.AdjustForRepacking(finalizeUpdateResults)?.PutToBlob(_blobStoreUpdate);
					}
				}
			}

			public void Abort()
			{
				foreach (IndexWrapper value in _pendingIndexes.Values)
				{
					value.Zombie();
				}
			}
		}

		private BxStoreOnBlobStoreNew _store;

		private BlobStore.Update _blobStoreUpdate;

		private readonly TransactionContext _transactionContext;

		private IndexUpdateManager _indexUpdateManager;

		private readonly IDictionary<ulong, IList<BlobStore.BlobId>> _hostBlobMap = new Dictionary<ulong, IList<BlobStore.BlobId>>();

		private readonly BxStoreOnBlobStoreMetrics _metrics = new BxStoreOnBlobStoreMetrics();

		private readonly PropertyBag _metricsProperties = new PropertyBag();

		public override ulong StartBsn => _blobStoreUpdate.StartBsn;

		public override TransactionContext TransactionContext => _transactionContext;

		public override IdCompressionInfo IdCompressionInfo
		{
			get
			{
				return _blobStoreUpdate.IdCompressionInfo;
			}
			set
			{
				_blobStoreUpdate.IdCompressionInfo = value;
			}
		}

		public override BlackBoxWriter BlackBoxWriter => _blobStoreUpdate.BlackBoxWriter;

		public UpdateImpl(BxStoreOnBlobStoreNew store, StoreUpdateOptions options = null)
			: base(store)
		{
			using (ComponentTracer.CreateWithDescriptionFormat(ComponentId.BxStore, Log.Level.Verbose, "Creating update transaction"))
			{
				_store = store;
				_blobStoreUpdate = _store._blobStore.CreateUpdate(options);
				_transactionContext = options?.TransactionContext ?? TransactionContext.Normal;
				_indexUpdateManager = new IndexUpdateManager(_store, _blobStoreUpdate);
			}
		}

		public override IWriteableBxIndex GetIndex(BinaryId indexId)
		{
			return _indexUpdateManager.GetIndexForWrite(indexId, createIfNotExist: true);
		}

		public override void DeleteIndex(BinaryId indexId)
		{
			_indexUpdateManager.DeleteIndex(indexId);
		}

		public override void PutBlobCollection(BinaryId blobCollectionId, ImmutableList<Blob> blobs, BlobChangeFrequency changeFrequency, Atom blobCollectionInfo, bool updateExistingCollection = false)
		{
			//IL_0087: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_008c: Unknown result type (might be due to invalid IL or missing references)
			//IL_008f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0094: Unknown result type (might be due to invalid IL or missing references)
			checked
			{
				using (new PushGlobalGuidTable(_blobStoreUpdate.IdCompressionInfo))
				{
					IWriteableBxIndex indexForWrite = _indexUpdateManager.GetIndexForWrite(BlobCollectionIndexId, createIfNotExist: true);
					BlobCollectionIndexValue blobCollectionIndexValue = default(BlobCollectionIndexValue);
					if (indexForWrite.TryGetValue(blobCollectionId, out var value))
					{
						blobCollectionIndexValue = BlobCollectionIndexValue.Deserialize(value.Value.ValueData);
					}
					Enumerator<ulong> enumerator;
					if (!((System.Collections.Immutable.ImmutableArray<ulong>?)blobCollectionIndexValue.StorageTokens != (System.Collections.Immutable.ImmutableArray<ulong>?)null))
					{
						System.Collections.Immutable.ImmutableArray<ulong> empty = System.Collections.Immutable.ImmutableArray<ulong>.Empty;
						enumerator = empty.GetEnumerator();
					}
					else
					{
						enumerator = blobCollectionIndexValue.StorageTokens.GetEnumerator();
					}
					Enumerator<ulong> val = enumerator;
					Enumerator<Blob> enumerator2 = blobs.GetEnumerator();
					Blob blob = (enumerator2.MoveNext() ? enumerator2.Current : null);
					System.Collections.Immutable.ImmutableArray<ulong>.Builder builder = System.Collections.Immutable.ImmutableArray.CreateBuilder<ulong>(blobs.Count);
					bool flag = false;
					uint num = 0u;
					while (true)
					{
						ulong num2 = 0uL;
						if (val.MoveNext())
						{
							num2 = val.Current;
						}
						if (!updateExistingCollection && blob != null && blob.BlobId != num)
						{
							throw new ArgumentException("When !updateExistingCollection, blobs must be in sequential order from blob id zero");
						}
						if (blob != null && blob.BlobId == num)
						{
							if (flag)
							{
								throw new CatastrophicBugException();
							}
							BlobStore.Blob blob2 = _blobStoreUpdate.PutBlob(new BlobStore.BlobId(blobCollectionId, num), blob.Data, new BlobStore.BlobProperties(blob.Properties, 0, changeFrequency), num2, blob.Bsn);
							builder.Add(blob2.StorageToken);
							_metrics.TheBxStoreMetrics.WrittenBlobBytes += (ulong)blob.Data.Length;
							_metricsProperties.NumericAdd("BxStore.WrittenBlobsBytes", blob.Data.Length);
							blob = (enumerator2.MoveNext() ? enumerator2.Current : null);
							if (blob != null && blob.BlobId <= num)
							{
								throw new ArgumentException("Blobs must be provided in sequential sequential monotonically increasing order");
							}
						}
						else
						{
							if (num2 == 0)
							{
								break;
							}
							if (updateExistingCollection)
							{
								builder.Add(num2);
							}
							else
							{
								_blobStoreUpdate.DeleteBlobs(new BlobIdAndStorageToken(new BlobStore.BlobId(blobCollectionId, num), num2).AsEnumerable());
								flag = true;
							}
						}
						num++;
					}
					if (val.MoveNext())
					{
						throw new CatastrophicBugException();
					}
					if (blob != null)
					{
						throw new ArgumentException("Blobs must append or replace existing blobs sequentially");
					}
					indexForWrite[blobCollectionId] = new IndexValueAndBsn(new IndexValue(new BlobCollectionIndexValue(builder.ToImmutable(), blobCollectionInfo, 0uL).Serialize()), _blobStoreUpdate.AllocateBsn());
					_metrics.TheBxStoreMetrics.WrittenBlobs++;
					_metricsProperties.NumericIncrement("BxStore.WrittenBlobs");
				}
			}
		}

		public override void UpdateBlobCollectionInfo(BinaryId blobCollectionId, Atom blobCollectionInfo)
		{
			checked
			{
				using (new PushGlobalGuidTable(_blobStoreUpdate.IdCompressionInfo))
				{
					IWriteableBxIndex indexForWrite = _indexUpdateManager.GetIndexForWrite(BlobCollectionIndexId, createIfNotExist: false);
					if (indexForWrite == null || !indexForWrite.TryGetValue(blobCollectionId, out var value))
					{
						throw new ErrorExceptionTag(23861151u, ErrorValue.BlobNotFound);
					}
					BlobCollectionIndexValue value2 = BlobCollectionIndexValue.Deserialize(value.Value.ValueData);
					if (value2.BlobCollectionInfo.Equals(blobCollectionInfo))
					{
						Log.WriteTag(23888148u, ComponentId.BxStore, Log.Level.Verbose, "UpdateBlobCollectionInfo was a no-op for {0}", blobCollectionId);
					}
					else
					{
						indexForWrite[blobCollectionId] = new IndexValueAndBsn(new IndexValue(new BlobCollectionIndexValue(value2, blobCollectionInfo).Serialize()), _blobStoreUpdate.AllocateBsn());
						_metrics.TheBxStoreMetrics.WrittenBlobCollectionInfoEntries++;
						_metricsProperties.NumericIncrement("BxStore.WrittenBlobCollectionInfoEntries");
					}
				}
			}
		}

		public override void DeleteBlobCollection(IEnumerable<BinaryId> blobs)
		{
			checked
			{
				using (new PushGlobalGuidTable(_blobStoreUpdate.IdCompressionInfo))
				{
					IWriteableBxIndex indexForWrite = _indexUpdateManager.GetIndexForWrite(BlobCollectionIndexId, createIfNotExist: false);
					if (indexForWrite == null)
					{
						return;
					}
					foreach (BinaryId blob in blobs)
					{
						IEnumerable<ulong> enumerable = null;
						if (indexForWrite.TryGetValue(blob, out var value) && !value.Value.IsNil)
						{
							enumerable = (IEnumerable<ulong>)(object)BlobCollectionIndexValue.Deserialize(value.Value.ValueData).StorageTokens;
						}
						if (enumerable != null)
						{
							uint num = 0u;
							foreach (ulong item in enumerable)
							{
								_blobStoreUpdate.DeleteBlobs(new BlobIdAndStorageToken[1]
								{
									new BlobIdAndStorageToken(new BlobStore.BlobId(blob, num), item)
								});
								num++;
							}
						}
						indexForWrite.Remove(blob);
						_metrics.TheBxStoreMetrics.DeletedBlobs++;
						_metricsProperties.NumericIncrement("BxStore.DeletedBlobs");
					}
				}
			}
		}

		public override void DeleteAllExistingState()
		{
			_blobStoreUpdate.DeleteAllExistingState();
		}

		public override IndexEntry UpdateIndex(BinaryId indexId, BinaryId key, IndexValue value, ulong bsnToAssign = 0uL)
		{
			IWriteableBxIndex indexForWrite = _indexUpdateManager.GetIndexForWrite(indexId, createIfNotExist: true);
			if (bsnToAssign == 0)
			{
				bsnToAssign = _blobStoreUpdate.AllocateBsn();
			}
			indexForWrite[key] = new IndexValueAndBsn(value, bsnToAssign);
			checked
			{
				_metrics.TheBxStoreMetrics.WrittenIndexEntries++;
				_metricsProperties.NumericIncrement("BxStore.WrittenIndexEntries");
				return new IndexEntry(key, value, bsnToAssign);
			}
		}

		public override void CommitMultiSessionUpdateBlob(BinaryId blobCollectionId)
		{
			throw new NotImplementedException();
		}

		public override void CommitMultiSessionIndexUpdate(BinaryId indexId, BinaryId key)
		{
			throw new NotImplementedException();
		}

		public override ulong AllocateBsn()
		{
			return _blobStoreUpdate.AllocateBsn();
		}

		protected override void OnCommit(out ulong bsnStart, out ulong bsnFinish, IEnumerable<BlobTag> blobOrdering = null)
		{
			//IL_0128: Unknown result type (might be due to invalid IL or missing references)
			//IL_012d: Unknown result type (might be due to invalid IL or missing references)
			checked
			{
				using (ComponentTracer.Create(ComponentId.BxStore, Log.Level.VerboseEx, "OnCommit", "d:\\dbs\\el\\zlt\\dev\\cobalt\\CobaltCore\\BlobStorage\\BxStoreNew.cs", 1185))
				{
					using (new PushGlobalGuidTable(_blobStoreUpdate.IdCompressionInfo))
					{
						BlobStore.Update.FinalizeUpdateResults finalizeUpdateResults;
						using (new LogScope(ComponentId.BxStore, Log.Level.Verbose, "Finalizing data blobs"))
						{
							finalizeUpdateResults = _blobStoreUpdate.FinalizeBlobGrouping(BlobCollectionBlobsGrouping, blobOrdering, _hostBlobMap);
						}
						using (new LogScope(ComponentId.BxStore, Log.Level.Verbose, "Updating blob collection index with new/updated storage tokens"))
						{
							if (finalizeUpdateResults.BlobIdToStorageTokens.Count > 0)
							{
								IWriteableBxIndex indexForWrite = _indexUpdateManager.GetIndexForWrite(BlobCollectionIndexId, createIfNotExist: true);
								HashSet<BinaryId> hashSet = new HashSet<BinaryId>(finalizeUpdateResults.BlobIdToStorageTokens.Keys.Select((BlobStore.BlobId x) => x.BinaryId));
								foreach (BinaryId item in hashSet)
								{
									if (!indexForWrite.TryGetValue(item, out var value))
									{
										throw new ShipAssertFailedException();
									}
									BlobCollectionIndexValue value2 = BlobCollectionIndexValue.Deserialize(value.Value.ValueData);
									uint num = 0u;
									System.Collections.Immutable.ImmutableArray<ulong>.Builder builder = System.Collections.Immutable.ImmutableArray.CreateBuilder<ulong>(((IEnumerable<ulong>)(object)value2.StorageTokens).Count());
									Enumerator<ulong> enumerator2 = value2.StorageTokens.GetEnumerator();
									while (enumerator2.MoveNext())
									{
										ulong current2 = enumerator2.Current;
										if (finalizeUpdateResults.BlobIdToStorageTokens.TryGetValue(new BlobStore.BlobId(item, num), out var value3))
										{
											builder.Add(value3);
										}
										else
										{
											builder.Add(current2);
										}
										num++;
									}
									indexForWrite[item] = new IndexValueAndBsn(new IndexValue(new BlobCollectionIndexValue(value2, builder.ToImmutable()).Serialize()), _blobStoreUpdate.AllocateBsn());
								}
							}
						}
						_indexUpdateManager.Commit(blobOrdering, _hostBlobMap);
						using (new LogScope(ComponentId.BxStore, Log.Level.Verbose, "Finalizing root blobs"))
						{
							_blobStoreUpdate.FinalizeBlobGrouping(BlobStore.BlobGrouping.RootGrouping, blobOrdering, _hostBlobMap);
						}
						_blobStoreUpdate.Commit(out bsnStart, out bsnFinish);
						_store.ClearCaches();
						_metrics.TheBxStoreMetrics.Updates++;
						_metricsProperties.NumericIncrement("BxStore.UpdateCount");
						MetricCollector.NumericAdd(_metricsProperties);
						_store._metrics.AddFrom(_metrics);
						_store.RaiseUpdateEvent(base.UpdatingAgent);
						Zombie();
					}
				}
			}
		}

		public override void UpdateSupplementalStoreObject(SupplementalStoreObject supplementalStoreObject)
		{
			_blobStoreUpdate.UpdateSupplementalStoreObject(supplementalStoreObject);
		}

		public override void Abort()
		{
			_indexUpdateManager.Abort();
			_blobStoreUpdate.Abort();
			Zombie();
		}

		private void Zombie()
		{
			_store = null;
			_blobStoreUpdate = null;
			_indexUpdateManager = null;
		}
	}

	internal enum BlobAndIndexBlobType : byte
	{
		Data = 0,
		FlatIndex = 1,
		BTreeRoot = 2,
		BTreeLeafNode = 3,
		BTreeIntermediateNode = 4,
		LastType = 4
	}

	private class BlobCollectionBlobsGroupingImpl : BlobStore.BlobGrouping
	{
		public override bool IsRootBlobGrouping => false;

		public override bool Contains(byte blobType, BlobChangeFrequency blobChangeFrequency, BlobTag blobTag, bool rootBlob)
		{
			if (rootBlob)
			{
				return false;
			}
			if (blobType == 0)
			{
				return true;
			}
			return false;
		}

		public override string ToString()
		{
			return "BlobCollectionBlobsGrouping";
		}
	}

	private class BTreeNodeBlobsGroupingImpl : BlobStore.BlobGrouping
	{
		public override bool IsRootBlobGrouping => false;

		public override bool Contains(byte blobType, BlobChangeFrequency blobChangeFrequency, BlobTag blobTag, bool rootBlob)
		{
			if (rootBlob)
			{
				return false;
			}
			switch ((BlobAndIndexBlobType)blobType)
			{
			case BlobAndIndexBlobType.BTreeLeafNode:
			case BlobAndIndexBlobType.BTreeIntermediateNode:
				return true;
			default:
				return false;
			}
		}

		public override string ToString()
		{
			return "BTreeNodeBlobsGrouping";
		}
	}

	private static readonly BlobStore.BlobGrouping BlobCollectionBlobsGrouping = new BlobCollectionBlobsGroupingImpl();

	private static readonly BlobStore.BlobGrouping BTreeNodeBlobsGrouping = new BTreeNodeBlobsGroupingImpl();

	private static readonly BlobStore.BlobGroupings BlobGroupings = new BlobStore.BlobGroupings(BlobCollectionBlobsGrouping, BTreeNodeBlobsGrouping, BlobStore.BlobGrouping.RootGrouping);

	private readonly BlobStore _blobStore;

	private readonly BxStoreReader _reader;

	private readonly Dictionary<BinaryId, IWriteableBxIndex> _cachedIndexes;

	internal static readonly BinaryId BlobCollectionIndexId = new BinaryId(new ExtendedGuid("{{D3221C9B-BB0C-4305-B258-7635DA2F766A}, 1}"));

	private readonly BxStoreOnBlobStoreMetrics _metrics = new BxStoreOnBlobStoreMetrics();

	public Config TheConfig { get; private set; }

	public override ArrayGuid UniqueId => _blobStore.UniqueId;

	public override BxStoreReader Reader => _reader;

	public override BxStoreMetrics Metrics => _metrics.TheBxStoreMetrics;

	public override BlobStore UnderlyingBlobStoreForTestsOnly => _blobStore;

	public override BxStoreVersionInfo? StoreVersionInfo
	{
		get
		{
			if (_blobStore.VersionInfo.HasValue)
			{
				return new BxStoreVersionInfo(_blobStore.VersionInfo.Value, _cachedIndexes.Values.OfType<BxStoreBTree>().Any() ? BxStoreVersion.BTree : BxStoreVersion.FlatIndex);
			}
			return null;
		}
	}

	public override HostBlobStore UnderlyingHostBlobStore => _blobStore.UnderlyingHostBlobStore;

	public BxStoreOnBlobStoreNew(BlobStore blobStore, Config config = null)
	{
		_blobStore = blobStore;
		_blobStore.SetBlobGroupings(BlobGroupings);
		_reader = new ReaderImpl(this);
		TheConfig = config ?? Config.Default;
		_cachedIndexes = new Dictionary<BinaryId, IWriteableBxIndex>();
		_metrics.BlobStore = _blobStore.Metrics;
	}

	public BxStoreOnBlobStoreNew(HostBlobStore hostBlobStore, BlobAggregatorConfig blobAggregatorConfig = null, Config config = null)
		: this(new BlobAggregatorNew(hostBlobStore, blobAggregatorConfig), config)
	{
	}

	public static bool IsNewStore(HostBlobStore hostBlobStore)
	{
		HostBlobStore.Blob blob = null;
		bool result = false;
		HostBlobStore.BlobQuery blobQuery = new HostBlobStore.BlobQuery();
		blobQuery.HostBlobId = 1uL;
		HostBlobStore.BlobQuery blobQuery2 = blobQuery;
		hostBlobStore.ExecuteQuery(blobQuery2);
		blob = blobQuery2.QueriedBlob;
		if (blob != null)
		{
			result = AggregatorRootHostBlob.IsNewFormat(blob);
		}
		return result;
	}

	public override Update CreateUpdate(StoreUpdateOptions options = null)
	{
		return new UpdateImpl(this, options);
	}

	public override BxStoreReader GetSnapshot()
	{
		return _reader;
	}

	public override void RefreshCoherentView()
	{
		ClearCaches();
		_blobStore.RefreshCoherentView();
	}

	public Atom GetAnalysis()
	{
		AtomBuilder atomBuilder = new AtomBuilder();
		StreamWriter streamWriter = new StreamWriter(atomBuilder);
		BxStoreBTree bxStoreBTree = GetIndex(BlobCollectionIndexId) as BxStoreBTree;
		streamWriter.WriteLine("childId, key, value");
		bxStoreBTree.GetSerializationSizes(out var childIdSizes, out var keySizes, out var valueSizes);
		int num = Math.Max(childIdSizes.Count, Math.Max(keySizes.Count, valueSizes.Count));
		for (int i = 0; i < num; i = checked(i + 1))
		{
			int? num2 = ((i < childIdSizes.Count) ? new int?(childIdSizes[i]) : ((int?)null));
			int? num3 = ((i < keySizes.Count) ? new int?(keySizes[i]) : ((int?)null));
			int? num4 = ((i < valueSizes.Count) ? new int?(valueSizes[i]) : ((int?)null));
			streamWriter.WriteLine(string.Join(", ", num2.HasValue ? num2.ToString() : "", num3.HasValue ? num3.ToString() : "", num4.HasValue ? num4.ToString() : ""));
		}
		streamWriter.Flush();
		return atomBuilder.FinishBuild();
	}

	private IReadOnlyBxIndex GetIndex(BinaryId indexId)
	{
		if (_cachedIndexes.TryGetValue(indexId, out var value))
		{
			return value;
		}
		value = IndexManager.LoadIndex(GetConfigForIndex(indexId), _blobStore, indexId, okIfNotExist: true);
		_cachedIndexes.Add(indexId, value);
		return value;
	}

	private void ClearCaches()
	{
		_cachedIndexes.Clear();
	}

	private BPlusTreeConfig GetConfigForIndex(BinaryId indexId)
	{
		if (indexId == BlobCollectionIndexId)
		{
			return TheConfig.BlobCollectionIndexConfig;
		}
		return TheConfig.DefaultIndexConfig;
	}
}
