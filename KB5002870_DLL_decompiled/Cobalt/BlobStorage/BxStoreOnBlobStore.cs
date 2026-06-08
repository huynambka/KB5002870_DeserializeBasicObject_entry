using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Globalization;
using System.Linq;
using Cobalt.AllMetrics;
using Cobalt.Base;
using Cobalt.Base.Collections;
using Cobalt.Base.IO;
using Cobalt.PerformanceTracing;
using Cobalt.Serialization;
using Cobalt.SerializationElements.BxStoreOnBlobStore.Index;

namespace Cobalt.BlobStorage;

public class BxStoreOnBlobStore : BxStore
{
	public class ReaderImplX : BxStoreReader
	{
		private readonly BxStoreOnBlobStore _bxStore;

		public ReaderImplX(BxStoreOnBlobStore bxStore)
		{
			_bxStore = bxStore;
		}

		public override void ExecuteQuery(IEnumerable<StoreQuery> queries, TransactionContext transactionContext = TransactionContext.Normal)
		{
			_bxStore.EnsureCacheForTransactionContext(transactionContext);
			checked
			{
				using (ComponentTracer.Create(ComponentId.BxStore, new VerbosityMessage(Log.Level.VerboseEx, "BxStoreOnBlobStore.ExecuteQuery: Executing {0} queries.", queries.Count().ToString(CultureInfo.InvariantCulture)), "ExecuteQuery", "d:\\dbs\\el\\zlt\\dev\\cobalt\\CobaltCore\\Legacy\\BxStore.cs", 124))
				{
					_bxStore._metrics.TheBxStoreMetrics.Queries++;
					MetricCollector.NumericIncrement("BxStore.QueryCount");
					Dictionary<StoreQuery, object> dictionary = new Dictionary<StoreQuery, object>();
					HashSet<StoreQuery> finishedQueries = new HashSet<StoreQuery>();
					int num = 0;
					bool flag;
					do
					{
						flag = false;
						CachePopulateOperation cachePopulateOperation = new CachePopulateOperation(_bxStore, transactionContext);
						foreach (StoreQuery item in queries.Where((StoreQuery x) => x != null && !finishedQueries.Contains(x)))
						{
							dictionary.TryGetValue(item, out var value);
							bool complete;
							if (item is ChangesQuery)
							{
								_bxStore.OnProcessChangesQuery((ChangesQuery)item, cachePopulateOperation, ref value, num, out complete);
							}
							else if (item is IndexQuery)
							{
								_bxStore.OnProcessIndexQuery((IndexQuery)item, cachePopulateOperation, num, out complete);
							}
							else if (item is BlobCollectionInfoQuery)
							{
								_bxStore.OnProcessBlobCollectionInfoQuery((BlobCollectionInfoQuery)item, cachePopulateOperation, num, out complete);
							}
							else if (item is BlobCollectionQuery)
							{
								_bxStore.OnProcessBlobCollectionQuery((BlobCollectionQuery)item, cachePopulateOperation, ref value, num, out complete);
							}
							else if (item is MultiSessionModificationsQuery)
							{
								_bxStore.OnProcessMultiSessionModificationsQuery((MultiSessionModificationsQuery)item, cachePopulateOperation, num, out complete);
							}
							else
							{
								cachePopulateOperation.AddQuery(item);
								complete = true;
							}
							if (complete)
							{
								finishedQueries.Add(item);
								continue;
							}
							dictionary[item] = value;
							flag = true;
						}
						cachePopulateOperation.Execute();
						num++;
					}
					while (flag);
				}
			}
		}

		public override ulong GetCurrentStoreBsn(TransactionContext transactionContext)
		{
			return _bxStore._blobStore.Reader.GetCurrentStoreBsn(transactionContext);
		}

		public override IReadOnlyBxIndex GetIndex(BinaryId indexId)
		{
			if (!_bxStore.GetIndex(indexId, out var index))
			{
				IndexQuery indexQuery = new IndexQuery();
				indexQuery.IndexId = indexId;
				IndexQuery item = indexQuery;
				ExecuteQuery(item.AsEnumerable());
				if (!_bxStore.GetIndex(indexId, out index))
				{
					throw new ShipAssertFailedException();
				}
			}
			if (index == null)
			{
				return EmptyReadOnlyBxIndex.Empty;
			}
			return index.AsReadOnly;
		}
	}

	private class ChangesQueryState
	{
		public BlobStore.ChangesQuery BlobStoreChangesQuery { get; set; }
	}

	private class UpdateImpl : Update
	{
		public class WriteableIndex : IWriteableBxIndex, IReadOnlyBxIndex, ISortedDictionary<BinaryId, IndexValueAndBsn>, IDictionary<BinaryId, IndexValueAndBsn>, ICollection<KeyValuePair<BinaryId, IndexValueAndBsn>>, IEnumerable<KeyValuePair<BinaryId, IndexValueAndBsn>>, IEnumerable
		{
			private readonly UpdateImpl _update;

			private readonly BinaryId _indexId;

			public int Count
			{
				get
				{
					throw new NotSupportedException();
				}
			}

			public bool IsReadOnly => false;

			IndexValueAndBsn IDictionary<BinaryId, IndexValueAndBsn>.this[BinaryId key]
			{
				get
				{
					throw new NotImplementedException();
				}
				set
				{
					_update.UpdateIndex(_indexId, key, value.Value, value.Bsn);
				}
			}

			public ICollection<BinaryId> Keys
			{
				get
				{
					throw new NotImplementedException();
				}
			}

			public ICollection<IndexValueAndBsn> Values
			{
				get
				{
					throw new NotImplementedException();
				}
			}

			public WriteableIndex(UpdateImpl update, BinaryId indexId)
			{
				_update = update;
				_indexId = indexId;
			}

			public IEnumerator<KeyValuePair<BinaryId, IndexValueAndBsn>> GetEnumerator()
			{
				Index.Builder index = _update.GetIndexForWrite(_indexId, createIfNotExist: false);
				if (index == null)
				{
					yield break;
				}
				foreach (IndexEntry entry in index.Entries)
				{
					yield return new KeyValuePair<BinaryId, IndexValueAndBsn>(entry.Key, new IndexValueAndBsn(entry.Value, entry.Bsn));
				}
			}

			IEnumerator IEnumerable.GetEnumerator()
			{
				return GetEnumerator();
			}

			public void Add(KeyValuePair<BinaryId, IndexValueAndBsn> item)
			{
				throw new NotImplementedException();
			}

			public void Clear()
			{
				throw new NotImplementedException();
			}

			public bool Contains(KeyValuePair<BinaryId, IndexValueAndBsn> item)
			{
				throw new NotImplementedException();
			}

			public void CopyTo(KeyValuePair<BinaryId, IndexValueAndBsn>[] array, int arrayIndex)
			{
				throw new NotImplementedException();
			}

			public bool Remove(KeyValuePair<BinaryId, IndexValueAndBsn> item)
			{
				throw new NotImplementedException();
			}

			public bool ContainsKey(BinaryId key)
			{
				throw new NotImplementedException();
			}

			public void Add(BinaryId key, IndexValueAndBsn value)
			{
				throw new NotImplementedException();
			}

			public bool Remove(BinaryId key)
			{
				_update.UpdateIndex(_indexId, key, IndexValue.Nil, AllocateBsn());
				return true;
			}

			public bool TryGetValue(BinaryId key, out IndexValueAndBsn value)
			{
				throw new NotImplementedException();
			}

			public KeyValuePair<BinaryId, IndexValueAndBsn> GetAtIndex(int index)
			{
				throw new NotImplementedException();
			}

			public void SetAtIndex(int index, IndexValueAndBsn value)
			{
				throw new NotImplementedException();
			}

			public int IndexOfKey(BinaryId key)
			{
				throw new NotImplementedException();
			}

			public IEnumerable<KeyValuePair<BinaryId, IndexValueAndBsn>> EnumerateGreaterThanOrEqual(BinaryId key)
			{
				throw new NotImplementedException();
			}

			public IEnumerable<KeyValuePair<BinaryId, IndexValueAndBsn>> EnumerateLessThanOrEqual(BinaryId key)
			{
				throw new NotImplementedException();
			}

			public IList<IndexEntry> QueryChanges(ulong bsn)
			{
				throw new NotImplementedException();
			}

			public ulong AllocateBsn()
			{
				return _update.AllocateBsn();
			}
		}

		private BxStoreOnBlobStore _store;

		private BlobStore.Update _blobStoreUpdate;

		private readonly TransactionContext _transactionContext;

		private Dictionary<BinaryId, Index.Builder> _pendingIndexes = new Dictionary<BinaryId, Index.Builder>();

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

		public UpdateImpl(BxStoreOnBlobStore store, StoreUpdateOptions options = null)
			: base(store)
		{
			//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
			using (ComponentTracer.CreateWithDescriptionFormat(ComponentId.BxStore, Log.Level.Verbose, "Creating update transaction"))
			{
				_store = store;
				_blobStoreUpdate = _store._blobStore.CreateUpdate(options);
				_transactionContext = options?.TransactionContext ?? TransactionContext.Normal;
				if (_transactionContext != TransactionContext.FinalMultiSession)
				{
					return;
				}
				_hostBlobMap = new Dictionary<ulong, IList<BlobStore.BlobId>>();
				Index.Builder indexForWrite = GetIndexForWrite(BlobCollectionIndexId, createIfNotExist: true);
				foreach (IndexEntry item in indexForWrite.Entries.Where((IndexEntry e) => !e.Value.IsNil))
				{
					BlobCollectionIndexValue blobCollectionIndexValue = BlobCollectionIndexValue.Deserialize(item.Value.ValueData);
					uint num = 0u;
					Enumerator<ulong> enumerator2 = blobCollectionIndexValue.StorageTokens.GetEnumerator();
					while (enumerator2.MoveNext())
					{
						ulong current2 = enumerator2.Current;
						_hostBlobMap.GetAddIfNot(current2, (Func<IList<BlobStore.BlobId>>)(() => new List<BlobStore.BlobId>())).Add(new BlobStore.BlobId(item.Key, num));
						num = checked(num + 1);
					}
				}
			}
		}

		public override IWriteableBxIndex GetIndex(BinaryId indexId)
		{
			return new WriteableIndex(this, indexId);
		}

		public override void DeleteIndex(BinaryId indexId)
		{
			throw new NotSupportedException();
		}

		public override void PutBlobCollection(BinaryId blobCollectionId, ImmutableList<Blob> blobs, BlobChangeFrequency changeFrequency, Atom blobCollectionInfo, bool updateExistingCollection = false)
		{
			//IL_0086: Unknown result type (might be due to invalid IL or missing references)
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_008b: Unknown result type (might be due to invalid IL or missing references)
			//IL_008e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0093: Unknown result type (might be due to invalid IL or missing references)
			checked
			{
				using (new PushGlobalGuidTable(_blobStoreUpdate.IdCompressionInfo.GuidTable))
				{
					Index.Builder indexForWrite = GetIndexForWrite(BlobCollectionIndexId, createIfNotExist: true);
					BlobCollectionIndexValue blobCollectionIndexValue = default(BlobCollectionIndexValue);
					if (indexForWrite.TryGetEntry(blobCollectionId, out var indexEntry))
					{
						blobCollectionIndexValue = BlobCollectionIndexValue.Deserialize(indexEntry.Value.ValueData);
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
							BlobStore.Blob blob2 = _blobStoreUpdate.PutBlob(new BlobStore.BlobId(blobCollectionId, num), blob.Data, new BlobStore.BlobProperties(0, changeFrequency, blob.Properties.Tag, storeInRoot: blob.Properties.IsMutable, localityId: blob.Properties.LocalityId, nonAggregatable: blob.Properties.NonAggregatable, readLatencyPriority: blob.Properties.ReadLatencyPriority), num2, blob.Bsn);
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
					indexForWrite.UpdateEntry(_blobStoreUpdate.AllocateBsn(), blobCollectionId, new IndexValue(new BlobCollectionIndexValue(builder.ToImmutable(), blobCollectionInfo, 0uL).Serialize()));
					if (_transactionContext == TransactionContext.FinalMultiSession)
					{
						indexForWrite.MarkPending(blobCollectionId);
					}
					_metrics.TheBxStoreMetrics.WrittenBlobs++;
					_metricsProperties.NumericIncrement("BxStore.WrittenBlobs");
				}
			}
		}

		public override void UpdateBlobCollectionInfo(BinaryId blobCollectionId, Atom blobCollectionInfo)
		{
			checked
			{
				using (new PushGlobalGuidTable(_blobStoreUpdate.IdCompressionInfo.GuidTable))
				{
					Index.Builder indexForWrite = GetIndexForWrite(BlobCollectionIndexId, createIfNotExist: false);
					if (indexForWrite == null || !indexForWrite.TryGetEntry(blobCollectionId, out var indexEntry))
					{
						throw new ErrorExceptionTag(35767971u, ErrorValue.BlobNotFound);
					}
					BlobCollectionIndexValue value = BlobCollectionIndexValue.Deserialize(indexEntry.Value.ValueData);
					indexForWrite.UpdateEntry(_blobStoreUpdate.AllocateBsn(), blobCollectionId, new IndexValue(new BlobCollectionIndexValue(value, blobCollectionInfo).Serialize()));
					if (_transactionContext == TransactionContext.FinalMultiSession)
					{
						indexForWrite.MarkPending(blobCollectionId);
					}
					_metrics.TheBxStoreMetrics.WrittenBlobCollectionInfoEntries++;
					_metricsProperties.NumericIncrement("BxStore.WrittenBlobCollectionInfoEntries");
				}
			}
		}

		public override void DeleteBlobCollection(IEnumerable<BinaryId> blobs)
		{
			checked
			{
				using (new PushGlobalGuidTable(_blobStoreUpdate.IdCompressionInfo.GuidTable))
				{
					Index.Builder indexForWrite = GetIndexForWrite(BlobCollectionIndexId, createIfNotExist: false);
					if (indexForWrite == null)
					{
						return;
					}
					foreach (BinaryId blob in blobs)
					{
						IEnumerable<ulong> enumerable = null;
						if (indexForWrite.TryGetEntry(blob, out var indexEntry) && !indexEntry.Value.IsNil)
						{
							enumerable = (IEnumerable<ulong>)(object)BlobCollectionIndexValue.Deserialize(indexEntry.Value.ValueData).StorageTokens;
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
						indexForWrite.UpdateEntry(_blobStoreUpdate.AllocateBsn(), blob, IndexValue.Nil);
						if (_transactionContext == TransactionContext.FinalMultiSession)
						{
							indexForWrite.MarkPending(blob);
						}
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
			Index.Builder indexForWrite = GetIndexForWrite(indexId, createIfNotExist: true);
			if (bsnToAssign == 0)
			{
				bsnToAssign = _blobStoreUpdate.AllocateBsn();
			}
			indexForWrite.UpdateEntry(bsnToAssign, key, value);
			if (_transactionContext == TransactionContext.FinalMultiSession)
			{
				indexForWrite.MarkPending(key);
			}
			checked
			{
				_metrics.TheBxStoreMetrics.WrittenIndexEntries++;
				_metricsProperties.NumericIncrement("BxStore.WrittenIndexEntries");
				return new IndexEntry(key, value, bsnToAssign);
			}
		}

		public override void CommitMultiSessionUpdateBlob(BinaryId blobCollectionId)
		{
			checked
			{
				using (new PushGlobalGuidTable(_blobStoreUpdate.IdCompressionInfo.GuidTable))
				{
					Index.Builder indexForWrite = GetIndexForWrite(BlobCollectionIndexId, createIfNotExist: true);
					indexForWrite.MarkPending(blobCollectionId);
					IEnumerable<ulong> enumerable = null;
					if (indexForWrite.TryGetEntry(blobCollectionId, out var indexEntry) && !indexEntry.Value.IsNil)
					{
						enumerable = (IEnumerable<ulong>)(object)BlobCollectionIndexValue.Deserialize(indexEntry.Value.ValueData).StorageTokens;
					}
					if (enumerable != null)
					{
						uint num = 0u;
						foreach (ulong item in enumerable)
						{
							_blobStoreUpdate.CommitMultiSessionUpdateBlob(new BlobIdAndStorageToken[1]
							{
								new BlobIdAndStorageToken(new BlobStore.BlobId(blobCollectionId, num), item)
							});
							num++;
						}
					}
				}
				_metrics.TheBxStoreMetrics.CommitedMultiSessionBlobs++;
				_metricsProperties.NumericIncrement("BxStore.CommitedMultiSessionBlobs");
			}
		}

		public override void CommitMultiSessionIndexUpdate(BinaryId indexId, BinaryId key)
		{
			Index.Builder indexForWrite = GetIndexForWrite(indexId, createIfNotExist: false);
			if (indexForWrite == null)
			{
				throw new ArgumentException("Index does not exist", "indexId");
			}
			indexForWrite.MarkPending(key);
		}

		public override ulong AllocateBsn()
		{
			return _blobStoreUpdate.AllocateBsn();
		}

		protected override void OnCommit(out ulong bsnStart, out ulong bsnFinish, IEnumerable<BlobTag> blobOrdering = null)
		{
			//IL_0103: Unknown result type (might be due to invalid IL or missing references)
			//IL_0108: Unknown result type (might be due to invalid IL or missing references)
			checked
			{
				using (ComponentTracer.Create(ComponentId.BxStore, Log.Level.VerboseEx, "OnCommit", "d:\\dbs\\el\\zlt\\dev\\cobalt\\CobaltCore\\Legacy\\BxStore.cs", 1339))
				{
					using (new PushGlobalGuidTable(_blobStoreUpdate.IdCompressionInfo.GuidTable))
					{
						BlobStore.Update.FinalizeUpdateResults finalizeUpdateResults = _blobStoreUpdate.FinalizeBlobGrouping(BlobStore.BlobGrouping.NonRootGrouping, blobOrdering, _hostBlobMap);
						if (finalizeUpdateResults.BlobIdToStorageTokens.Count > 0)
						{
							Index.Builder indexForWrite = GetIndexForWrite(BlobCollectionIndexId, createIfNotExist: true);
							List<IndexEntry> list = new List<IndexEntry>();
							IEnumerable<IndexEntry> source = ((_transactionContext != TransactionContext.FinalMultiSession) ? indexForWrite.Entries : indexForWrite.MultiSessionCommitEntries);
							foreach (IndexEntry item in source.Where((IndexEntry e) => !e.Value.IsNil))
							{
								BinaryId key = item.Key;
								BlobCollectionIndexValue value = BlobCollectionIndexValue.Deserialize(item.Value.ValueData);
								uint num = 0u;
								System.Collections.Immutable.ImmutableArray<ulong>.Builder builder = System.Collections.Immutable.ImmutableArray.CreateBuilder<ulong>(((IEnumerable<ulong>)(object)value.StorageTokens).Count());
								Enumerator<ulong> enumerator2 = value.StorageTokens.GetEnumerator();
								while (enumerator2.MoveNext())
								{
									ulong current2 = enumerator2.Current;
									if (finalizeUpdateResults.BlobIdToStorageTokens.TryGetValue(new BlobStore.BlobId(key, num), out var value2))
									{
										builder.Add(value2);
									}
									else
									{
										builder.Add(current2);
									}
									num++;
								}
								list.Add(new IndexEntry(item.Key, new IndexValue(new BlobCollectionIndexValue(value, builder.ToImmutable()).Serialize()), _blobStoreUpdate.AllocateBsn()));
							}
							foreach (IndexEntry item2 in list)
							{
								indexForWrite.UpdateEntry(item2.Bsn, item2.Key, item2.Value);
								if (_transactionContext == TransactionContext.FinalMultiSession)
								{
									indexForWrite.MarkPending(item2.Key);
								}
							}
						}
						foreach (KeyValuePair<BinaryId, Index.Builder> pendingIndex in _pendingIndexes)
						{
							Atom atom = Index.SaveToBlob(pendingIndex.Value, _transactionContext == TransactionContext.MultiSession);
							if (Log.IsEnabled(ComponentId.BxStore, Log.Level.VerboseEx))
							{
								Log.WriteTag(35768000u, ComponentId.BxStore, Log.Level.VerboseEx, "PutBlob for index {0}, size={1}", pendingIndex.Key.ToString(), atom.Length.ToString(CultureInfo.InvariantCulture));
							}
							_blobStoreUpdate.PutBlob(BlobIdFromIndexId(pendingIndex.Key), atom, new BlobStore.BlobProperties(1, BlobChangeFrequency.Frequent, BlobTag.General, nonAggregatable: false, storeInRoot: true), 0uL, 0uL);
							_metrics.IndexNodeBlobsWritten += (ulong)atom.Length;
							_metricsProperties.NumericAdd("BxStore.WrittenIndexBlobBytes", atom.Length);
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
			_blobStoreUpdate.Abort();
			Zombie();
		}

		private void Zombie()
		{
			_store = null;
			_blobStoreUpdate = null;
			_pendingIndexes = null;
		}

		private Index.Builder GetIndexForWrite(BinaryId indexId, bool createIfNotExist)
		{
			if (_pendingIndexes.TryGetValue(indexId, out var value))
			{
				return value;
			}
			if (!_store._storeBlobCache.TryGetBlob(indexId, out Index index))
			{
				CachePopulateOperation cachePopulateOperation = new CachePopulateOperation(_store, _transactionContext);
				cachePopulateOperation.QueueCacheBlob(BlobIdFromIndexId(indexId), 0uL, cacheNotFound: true);
				cachePopulateOperation.Execute();
				if (!_store._storeBlobCache.TryGetBlob(indexId, out index))
				{
					Log.WriteTag(35768001u, ComponentId.BxStore, Log.Level.Critical, "GetIndexForWrite: request to cache blob succeeded, but then it couldn't be found");
					throw new ErrorExceptionTag(35768002u, ErrorValue.InternalImplementationFailure6, "GetIndexForWrite: request to cache blob succeeded, but then it couldn't be found");
				}
			}
			if (index == null && !createIfNotExist)
			{
				return null;
			}
			value = new Index.Builder(index, _transactionContext);
			_pendingIndexes.Add(indexId, value);
			return value;
		}
	}

	internal interface IBxIndex
	{
		TransactionContext TransactionContext { get; }

		IReadOnlyDictionary<BinaryId, IndexEntry> Entries { get; }

		ISortedDictionary<BinaryId, IndexValueAndBsn> ReadOnlyEntries { get; }

		IReadOnlyDictionary<BinaryId, IndexEntry> PreviousCommittedEntries { get; }

		ISet<BinaryId> PendingMultiSession { get; }
	}

	internal sealed class Index : IBxIndex
	{
		public class ReadOnlyEntriesImpl : IReadOnlyBxIndex, ISortedDictionary<BinaryId, IndexValueAndBsn>, IDictionary<BinaryId, IndexValueAndBsn>, ICollection<KeyValuePair<BinaryId, IndexValueAndBsn>>, IEnumerable<KeyValuePair<BinaryId, IndexValueAndBsn>>, IEnumerable
		{
			private readonly ImmutableDictionary<BinaryId, IndexEntry> _entries;

			public int Count => _entries.Count;

			public bool IsReadOnly => true;

			public IndexValueAndBsn this[BinaryId key]
			{
				get
				{
					if (TryGetValue(key, out var value))
					{
						return value;
					}
					throw new KeyNotFoundException();
				}
				set
				{
					throw new NotSupportedException();
				}
			}

			public ICollection<BinaryId> Keys
			{
				get
				{
					throw new NotImplementedException();
				}
			}

			public ICollection<IndexValueAndBsn> Values
			{
				get
				{
					throw new NotImplementedException();
				}
			}

			public ReadOnlyEntriesImpl(ImmutableDictionary<BinaryId, IndexEntry> entries)
			{
				_entries = entries;
			}

			public IEnumerator<KeyValuePair<BinaryId, IndexValueAndBsn>> GetEnumerator()
			{
				return ((IEnumerable<KeyValuePair<BinaryId, IndexEntry>>)_entries).Select((KeyValuePair<BinaryId, IndexEntry> x) => new KeyValuePair<BinaryId, IndexValueAndBsn>(x.Key, new IndexValueAndBsn(x.Value.Value, x.Value.Bsn))).GetEnumerator();
			}

			IEnumerator IEnumerable.GetEnumerator()
			{
				return GetEnumerator();
			}

			public void Add(KeyValuePair<BinaryId, IndexValueAndBsn> item)
			{
				throw new NotSupportedException();
			}

			public void Clear()
			{
				throw new NotSupportedException();
			}

			public bool Contains(KeyValuePair<BinaryId, IndexValueAndBsn> item)
			{
				throw new NotImplementedException();
			}

			public void CopyTo(KeyValuePair<BinaryId, IndexValueAndBsn>[] array, int arrayIndex)
			{
				throw new NotImplementedException();
			}

			public bool Remove(KeyValuePair<BinaryId, IndexValueAndBsn> item)
			{
				throw new NotSupportedException();
			}

			public bool ContainsKey(BinaryId key)
			{
				return _entries.ContainsKey(key);
			}

			public void Add(BinaryId key, IndexValueAndBsn value)
			{
				throw new NotSupportedException();
			}

			public bool Remove(BinaryId key)
			{
				throw new NotSupportedException();
			}

			public bool TryGetValue(BinaryId key, out IndexValueAndBsn value)
			{
				IndexEntry indexEntry = default(IndexEntry);
				if (!_entries.TryGetValue(key, ref indexEntry))
				{
					value = default(IndexValueAndBsn);
					return false;
				}
				value = new IndexValueAndBsn(indexEntry.Value, indexEntry.Bsn);
				return true;
			}

			public KeyValuePair<BinaryId, IndexValueAndBsn> GetAtIndex(int index)
			{
				throw new NotSupportedException();
			}

			public void SetAtIndex(int index, IndexValueAndBsn value)
			{
				throw new NotSupportedException();
			}

			public int IndexOfKey(BinaryId key)
			{
				throw new NotSupportedException();
			}

			public IEnumerable<KeyValuePair<BinaryId, IndexValueAndBsn>> EnumerateGreaterThanOrEqual(BinaryId key)
			{
				throw new NotImplementedException();
			}

			public IEnumerable<KeyValuePair<BinaryId, IndexValueAndBsn>> EnumerateLessThanOrEqual(BinaryId key)
			{
				throw new NotImplementedException();
			}

			public IList<IndexEntry> QueryChanges(ulong bsn)
			{
				throw new NotSupportedException();
			}
		}

		public class Builder : IBxIndex
		{
			private readonly TransactionContext _transactionContext;

			private readonly Builder<BinaryId, IndexEntry> _entries;

			private readonly Builder<BinaryId, IndexEntry> _previousCommittedEntries;

			private readonly bool _isMultiSession;

			private Builder<BinaryId> _pendingMultiSession;

			public IEnumerable<IndexEntry> Entries => _entries.Values;

			public IDictionary<BinaryId, IndexValueAndBsn> ReadOnlyEntries
			{
				get
				{
					throw new NotSupportedException();
				}
			}

			public bool IsMultiSession => _isMultiSession;

			public IEnumerable<IndexEntry> MultiSessionCommitEntries
			{
				get
				{
					IndexEntry previousEntry = default(IndexEntry);
					foreach (IndexEntry entry in _entries.Values)
					{
						if (!IsMultiSession || (_pendingMultiSession != null && _pendingMultiSession.Contains(entry.Key)))
						{
							yield return entry;
						}
						else if (_previousCommittedEntries != null && _previousCommittedEntries.TryGetValue(entry.Key, ref previousEntry))
						{
							yield return entry;
						}
					}
				}
			}

			public TransactionContext TransactionContext => _transactionContext;

			IReadOnlyDictionary<BinaryId, IndexEntry> IBxIndex.Entries => (IReadOnlyDictionary<BinaryId, IndexEntry>)_entries;

			public IReadOnlyDictionary<BinaryId, IndexEntry> PreviousCommittedEntries => (IReadOnlyDictionary<BinaryId, IndexEntry>)_previousCommittedEntries;

			public ISet<BinaryId> PendingMultiSession => (ISet<BinaryId>)_pendingMultiSession;

			ISortedDictionary<BinaryId, IndexValueAndBsn> IBxIndex.ReadOnlyEntries
			{
				get
				{
					throw new NotImplementedException();
				}
			}

			public Builder(Index indexToCopy, TransactionContext transactionContext)
			{
				_transactionContext = transactionContext;
				_isMultiSession = transactionContext != TransactionContext.Normal;
				if (indexToCopy != null)
				{
					_entries = indexToCopy._entries.ToBuilder();
					if (transactionContext == TransactionContext.Normal)
					{
						if (indexToCopy.IsMultiSession || indexToCopy._previousCommittedEntries != null)
						{
							throw new ErrorExceptionTag(35768006u, ErrorValue.InternalImplementationFailure35, "Multi-session transaction data exists, but we're not in a multi-session transaction");
						}
						return;
					}
					ImmutableDictionary<BinaryId, IndexEntry> val = (indexToCopy.IsMultiSession ? indexToCopy._previousCommittedEntries : indexToCopy._entries);
					if (val != null)
					{
						_previousCommittedEntries = val.ToBuilder();
					}
					else
					{
						_previousCommittedEntries = ImmutableDictionary.CreateBuilder<BinaryId, IndexEntry>();
					}
				}
				else
				{
					_entries = ImmutableDictionary.CreateBuilder<BinaryId, IndexEntry>();
				}
			}

			public bool TryGetEntry(BinaryId key, out IndexEntry indexEntry)
			{
				if (!_entries.TryGetValue(key, ref indexEntry))
				{
					return false;
				}
				return !indexEntry.Value.IsNil;
			}

			public void UpdateEntry(ulong bsn, BinaryId key, IndexValue newValue)
			{
				_entries[key] = new IndexEntry(key, newValue, bsn);
			}

			public void MarkPending(BinaryId key)
			{
				if (_transactionContext == TransactionContext.Normal)
				{
					throw new InvalidOperationException("Not in the context of a multi-session transactions");
				}
				if (_pendingMultiSession == null)
				{
					_pendingMultiSession = ImmutableHashSet.CreateBuilder<BinaryId>();
				}
				_pendingMultiSession.Add(key);
			}
		}

		internal static readonly IdNamespace IdNamespace = new IdNamespace
		{
			{
				typeof(IndexLeafElement),
				1
			},
			{
				typeof(IndexLeafEntriesElement),
				2
			},
			{
				typeof(IndexLeafEntryElement),
				3
			},
			{
				typeof(IndexLeafEntry2Element),
				4
			},
			{
				typeof(IndexLeafEntry3Element),
				5
			},
			{
				typeof(IndexLeafTombstoneEntryElement),
				6
			},
			{
				typeof(IndexLeafTombstoneEntry2Element),
				7
			},
			{
				typeof(IndexLeafTombstoneEntry3Element),
				8
			},
			{
				typeof(PreviousCommittedIndexLeafElement),
				9
			}
		};

		private readonly TransactionContext _transactionContext;

		private readonly ImmutableDictionary<BinaryId, IndexEntry> _entries;

		private readonly ImmutableDictionary<BinaryId, IndexEntry> _previousCommittedEntries;

		private readonly bool _isMultiSession;

		private readonly ReadOnlyEntriesImpl _readOnlyEntriesImpl;

		public IEnumerable<IndexEntry> Entries => _entries.Values;

		public bool IsMultiSession => _isMultiSession;

		public IEnumerable<IndexEntry> ChangedMultiSessionEntries
		{
			get
			{
				if (!IsMultiSession)
				{
					yield break;
				}
				IndexEntry previousEntry = default(IndexEntry);
				foreach (IndexEntry entry in _entries.Values)
				{
					if (_previousCommittedEntries != null && _previousCommittedEntries.TryGetValue(entry.Key, ref previousEntry))
					{
						if (!entry.Equals(previousEntry))
						{
							yield return entry;
						}
					}
					else
					{
						yield return entry;
					}
				}
			}
		}

		public IEnumerable<IndexEntry> AddedMultiSessionEntries
		{
			get
			{
				if (!IsMultiSession)
				{
					yield break;
				}
				foreach (IndexEntry entry in _entries.Values)
				{
					if (_previousCommittedEntries == null || !_previousCommittedEntries.ContainsKey(entry.Key))
					{
						yield return entry;
					}
				}
			}
		}

		public IReadOnlyBxIndex AsReadOnly => _readOnlyEntriesImpl;

		public TransactionContext TransactionContext => _transactionContext;

		IReadOnlyDictionary<BinaryId, IndexEntry> IBxIndex.Entries => (IReadOnlyDictionary<BinaryId, IndexEntry>)_entries;

		public ISortedDictionary<BinaryId, IndexValueAndBsn> ReadOnlyEntries => _readOnlyEntriesImpl;

		public IReadOnlyDictionary<BinaryId, IndexEntry> PreviousCommittedEntries => (IReadOnlyDictionary<BinaryId, IndexEntry>)_previousCommittedEntries;

		public ISet<BinaryId> PendingMultiSession
		{
			get
			{
				throw new NotSupportedException();
			}
		}

		public Index(TransactionContext transactionContext)
		{
			_transactionContext = transactionContext;
			_isMultiSession = transactionContext != TransactionContext.Normal;
			_entries = ImmutableDictionary<BinaryId, IndexEntry>.Empty;
			_readOnlyEntriesImpl = new ReadOnlyEntriesImpl(_entries);
		}

		public static Index LoadFromBlob(BlobStore.Blob blob, TransactionContext transactionContext)
		{
			if (blob == null)
			{
				return new Index(transactionContext);
			}
			if (blob.Properties.Type != 1)
			{
				throw new ArgumentException("Blob must be of type 'Index'");
			}
			Builder<BinaryId, IndexEntry> val = null;
			Builder<BinaryId, IndexEntry> val2 = null;
			bool isMultiSession;
			using (new PushIdNamespace(IdNamespace))
			{
				IndexLeafElement indexLeafElement = IndexLeafElement.Read(blob.Data, 0uL);
				isMultiSession = indexLeafElement.IsMultiSession;
				foreach (SerializationElement child in indexLeafElement.Children)
				{
					if (child is IndexLeafEntriesElement entriesElement)
					{
						if (val != null)
						{
							throw new ErrorExceptionTag(35768003u, ErrorValue.InvalidSerialization, "Multiple entry collections");
						}
						val = ImmutableDictionary.CreateBuilder<BinaryId, IndexEntry>();
						ReadEntries(entriesElement, val);
					}
					if (child is PreviousCommittedIndexLeafElement entriesElement2)
					{
						if (val2 != null)
						{
							throw new ErrorExceptionTag(35768004u, ErrorValue.InvalidSerialization, "Multiple previous committed entry collections");
						}
						val2 = ImmutableDictionary.CreateBuilder<BinaryId, IndexEntry>();
						ReadEntries(entriesElement2, val2);
					}
				}
				if (val == null)
				{
					throw new ErrorExceptionTag(35768005u, ErrorValue.InvalidSerialization, "Entry collection not found");
				}
			}
			return new Index(val.ToImmutable(), val2?.ToImmutable(), isMultiSession, transactionContext);
		}

		public static Atom SaveToBlob(IBxIndex index, bool maintainMultiSession)
		{
			if (maintainMultiSession && index.TransactionContext != TransactionContext.MultiSession)
			{
				throw new InvalidOperationException("Maintain multi-session cannot be true when not in the context of a multi-session transaction");
			}
			using (new PushIdNamespace(IdNamespace))
			{
				AtomBuilder atomBuilder = new AtomBuilder();
				BinarySerializationWriter binarySerializationWriter = new BinarySerializationWriter(atomBuilder);
				IndexLeafElement indexLeafElement = new IndexLeafElement();
				indexLeafElement.IsMultiSession = maintainMultiSession;
				IndexLeafElement element = indexLeafElement;
				binarySerializationWriter.WriteStart(element);
				if (index.TransactionContext == TransactionContext.Normal)
				{
					IndexLeafEntriesElement indexLeafEntriesElement = new IndexLeafEntriesElement();
					indexLeafEntriesElement.EntryCount = index.Entries.Count;
					IndexLeafEntriesElement element2 = indexLeafEntriesElement;
					binarySerializationWriter.WriteStart(element2);
					foreach (IndexEntry value2 in index.Entries.Values)
					{
						WriteEntry(value2, binarySerializationWriter, writeTombstones: false);
					}
					binarySerializationWriter.WriteEnd(element2);
				}
				else if (maintainMultiSession)
				{
					IndexLeafEntriesElement indexLeafEntriesElement2 = new IndexLeafEntriesElement();
					indexLeafEntriesElement2.EntryCount = index.Entries.Count;
					IndexLeafEntriesElement element3 = indexLeafEntriesElement2;
					binarySerializationWriter.WriteStart(element3);
					foreach (IndexEntry value3 in index.Entries.Values)
					{
						WriteEntry(value3, binarySerializationWriter, writeTombstones: true);
					}
					binarySerializationWriter.WriteEnd(element3);
					if (index.PreviousCommittedEntries != null)
					{
						PreviousCommittedIndexLeafElement previousCommittedIndexLeafElement = new PreviousCommittedIndexLeafElement();
						previousCommittedIndexLeafElement.EntryCount = index.PreviousCommittedEntries.Count;
						PreviousCommittedIndexLeafElement element4 = previousCommittedIndexLeafElement;
						binarySerializationWriter.WriteStart(element4);
						foreach (IndexEntry value4 in index.PreviousCommittedEntries.Values)
						{
							WriteEntry(value4, binarySerializationWriter, writeTombstones: false);
						}
						binarySerializationWriter.WriteEnd(element4);
					}
				}
				else
				{
					IndexLeafEntriesElement indexLeafEntriesElement3 = new IndexLeafEntriesElement();
					indexLeafEntriesElement3.EntryCount = index.Entries.Count;
					IndexLeafEntriesElement element5 = indexLeafEntriesElement3;
					binarySerializationWriter.WriteStart(element5);
					foreach (IndexEntry value5 in index.Entries.Values)
					{
						IndexEntry value;
						if (index.PendingMultiSession != null && index.PendingMultiSession.Contains(value5.Key))
						{
							if (value5.Value.ValueData != null)
							{
								WriteEntry(value5, binarySerializationWriter, writeTombstones: false);
							}
						}
						else if (index.PreviousCommittedEntries != null && index.PreviousCommittedEntries.TryGetValue(value5.Key, out value))
						{
							WriteEntry(value, binarySerializationWriter, writeTombstones: false);
						}
					}
					binarySerializationWriter.WriteEnd(element5);
				}
				binarySerializationWriter.WriteEnd(element);
				binarySerializationWriter.Flush();
				return atomBuilder.FinishBuild();
			}
		}

		private static void WriteEntry(IndexEntry entry, SerializationWriter writer, bool writeTombstones)
		{
			if (entry.Key.IsExtendedGuid)
			{
				if (entry.Value.IsNil)
				{
					if (writeTombstones)
					{
						writer.Write(new IndexLeafTombstoneEntry2Element
						{
							KeyExtendedGuid1 = entry.Key.AsExtendedGuid,
							Bsn = entry.Bsn
						});
					}
				}
				else
				{
					writer.Write(new IndexLeafEntry2Element
					{
						KeyExtendedGuid1 = entry.Key.AsExtendedGuid,
						Value = entry.Value.ValueData,
						Bsn = entry.Bsn
					});
				}
			}
			else if (entry.Key.IsExtendedGuidPair)
			{
				Tuple<ExtendedGuid, ExtendedGuid> tuple = entry.Key.AsExtendedGuidPair();
				if (entry.Value.IsNil)
				{
					if (writeTombstones)
					{
						writer.Write(new IndexLeafTombstoneEntry3Element
						{
							KeyExtendedGuid1 = tuple.Item1,
							KeyExtendedGuid2 = tuple.Item2,
							Bsn = entry.Bsn
						});
					}
				}
				else
				{
					writer.Write(new IndexLeafEntry3Element
					{
						KeyExtendedGuid1 = tuple.Item1,
						KeyExtendedGuid2 = tuple.Item2,
						Value = entry.Value.ValueData,
						Bsn = entry.Bsn
					});
				}
			}
			else if (entry.Value.IsNil)
			{
				if (writeTombstones)
				{
					writer.Write(new IndexLeafTombstoneEntryElement
					{
						Key = entry.Key.ToLegacyByteArray(),
						Bsn = entry.Bsn
					});
				}
			}
			else
			{
				writer.Write(new IndexLeafEntryElement
				{
					Key = entry.Key.ToLegacyByteArray(),
					Value = entry.Value.ValueData,
					Bsn = entry.Bsn
				});
			}
		}

		internal static void ReadEntries(SerializationElement entriesElement, Builder<BinaryId, IndexEntry> entries)
		{
			SerializationElement[] preAllocSerializationElements = new SerializationElement[3]
			{
				new IndexLeafEntryElement(),
				new IndexLeafEntry2Element(),
				new IndexLeafEntry3Element()
			};
			SerializationElement nextChild;
			while ((nextChild = entriesElement.GetNextChild(preAllocSerializationElements)) != null)
			{
				if (nextChild is IndexLeafEntryElement indexLeafEntryElement)
				{
					BinaryId binaryId = BinaryId.FromGuidFollowedByUInt32Postfix(indexLeafEntryElement.Key);
					entries.Add(binaryId, new IndexEntry(binaryId, new IndexValue(indexLeafEntryElement.Value), indexLeafEntryElement.Bsn));
				}
				if (nextChild is IndexLeafEntry2Element indexLeafEntry2Element)
				{
					BinaryId binaryId2 = new BinaryId(indexLeafEntry2Element.KeyExtendedGuid1);
					entries.Add(binaryId2, new IndexEntry(binaryId2, new IndexValue(indexLeafEntry2Element.Value), indexLeafEntry2Element.Bsn));
				}
				if (nextChild is IndexLeafEntry3Element indexLeafEntry3Element)
				{
					BinaryId binaryId3 = new BinaryId(indexLeafEntry3Element.KeyExtendedGuid1, indexLeafEntry3Element.KeyExtendedGuid2);
					entries.Add(binaryId3, new IndexEntry(binaryId3, new IndexValue(indexLeafEntry3Element.Value), indexLeafEntry3Element.Bsn));
				}
				if (nextChild is IndexLeafTombstoneEntryElement indexLeafTombstoneEntryElement)
				{
					BinaryId binaryId4 = new BinaryId(indexLeafTombstoneEntryElement.Key);
					entries.Add(binaryId4, new IndexEntry(binaryId4, new IndexValue(null), indexLeafTombstoneEntryElement.Bsn));
				}
				if (nextChild is IndexLeafTombstoneEntry2Element indexLeafTombstoneEntry2Element)
				{
					BinaryId binaryId5 = new BinaryId(indexLeafTombstoneEntry2Element.KeyExtendedGuid1);
					entries.Add(binaryId5, new IndexEntry(binaryId5, new IndexValue(null), indexLeafTombstoneEntry2Element.Bsn));
				}
				if (nextChild is IndexLeafTombstoneEntry3Element indexLeafTombstoneEntry3Element)
				{
					BinaryId binaryId6 = new BinaryId(indexLeafTombstoneEntry3Element.KeyExtendedGuid1, indexLeafTombstoneEntry3Element.KeyExtendedGuid2);
					entries.Add(binaryId6, new IndexEntry(binaryId6, new IndexValue(null), indexLeafTombstoneEntry3Element.Bsn));
				}
			}
		}

		public bool TryGetEntry(BinaryId key, out IndexEntry indexEntry)
		{
			if (!_entries.TryGetValue(key, ref indexEntry))
			{
				return false;
			}
			return !indexEntry.Value.IsNil;
		}

		private Index(ImmutableDictionary<BinaryId, IndexEntry> entries, ImmutableDictionary<BinaryId, IndexEntry> previousCommittedEntries, bool isMultiSession, TransactionContext transactionContext)
		{
			if (transactionContext == TransactionContext.Normal && previousCommittedEntries != null)
			{
				throw new ArgumentException("previousCommittedEntries cannot be specified for a non multi-session update");
			}
			_transactionContext = transactionContext;
			_entries = entries;
			_previousCommittedEntries = previousCommittedEntries;
			_isMultiSession = isMultiSession;
			_readOnlyEntriesImpl = new ReadOnlyEntriesImpl(_entries);
			if (_previousCommittedEntries != null && _previousCommittedEntries.Keys.Any((BinaryId key) => !_entries.ContainsKey(key)))
			{
				throw new ErrorExceptionTag(35768007u, ErrorValue.MultiSessionIndexValuesAreNotSuperSetOfCommitted);
			}
		}
	}

	internal enum BlobAndIndexBlobType : byte
	{
		Data,
		Index
	}

	private sealed class CachePopulateOperation
	{
		private BxStoreOnBlobStore _store;

		private readonly TransactionContext _transactionContext;

		private List<StoreQuery> _queries = new List<StoreQuery>();

		private HashSet<BlobStore.BlobId> _blobsToFetch = new HashSet<BlobStore.BlobId>();

		private HashSet<BlobStore.BlobId> _cacheNotFound = new HashSet<BlobStore.BlobId>();

		public CachePopulateOperation(BxStoreOnBlobStore store, TransactionContext transactionContext)
		{
			_store = store;
			_transactionContext = transactionContext;
		}

		public void QueueCacheBlob(BlobStore.BlobId blobId, ulong storageToken, bool cacheNotFound)
		{
			if (Log.IsEnabled(ComponentId.BxStore, Log.Level.VerboseEx))
			{
				Log.WriteTag(35768008u, ComponentId.BxStore, Log.Level.VerboseEx, "Queuing cache of BlobId={0}", blobId.ToString());
			}
			if (!_blobsToFetch.Contains(blobId))
			{
				BlobStore.BlobQuery blobQuery = new BlobStore.BlobQuery();
				blobQuery.BlobId = blobId;
				blobQuery.StorageToken = storageToken;
				BlobStore.BlobQuery item = blobQuery;
				_queries.Add(item);
				_blobsToFetch.Add(blobId);
			}
			if (cacheNotFound)
			{
				_cacheNotFound.Add(blobId);
			}
		}

		public void AddQuery(StoreQuery query)
		{
			_queries.Add(query);
		}

		public void Execute()
		{
			if (_queries.Count == 0)
			{
				return;
			}
			using (ComponentTracer.Create(ComponentId.BxStore, Log.Level.VerboseEx, "Execute", "d:\\dbs\\el\\zlt\\dev\\cobalt\\CobaltCore\\Legacy\\BxStore.cs", 2424))
			{
				BlobCache.Builder builder = new BlobCache.Builder(_store._storeBlobCache);
				IdCompressionInfoQuery idCompressionInfoQuery = null;
				if (_store.CachedIdCompressionInfo == null)
				{
					idCompressionInfoQuery = new IdCompressionInfoQuery();
					_queries.Add(idCompressionInfoQuery);
				}
				if (_queries.OfType<BlobStore.ChangesQuery>().Any() && !builder.ContainsBlobId(BlobCollectionIndexId))
				{
					QueueCacheBlob(BlobIdFromIndexId(BlobCollectionIndexId), 0uL, cacheNotFound: true);
				}
				Log.WriteTag(35768009u, ComponentId.BxStore, Log.Level.VerboseEx, "Executing BlobStore query for blob cache populate");
				_store._blobStore.Reader.ExecuteQuery(_queries, _transactionContext);
				if (idCompressionInfoQuery != null)
				{
					_store._cachedIdCompressionInfo = idCompressionInfoQuery.IdCompressionInfo;
				}
				foreach (BlobStore.BlobQuery item in _queries.OfType<BlobStore.BlobQuery>())
				{
					if (item.QueriedBlob == null)
					{
						if (_cacheNotFound.Contains(item.BlobId))
						{
							builder.AddMissing(item.BlobId.BinaryId);
						}
					}
					else
					{
						_store.DeserializeAndCacheBlob(builder, item.QueriedBlob, _transactionContext);
					}
				}
				foreach (StoreQuery query in _queries)
				{
					if (query is BlobStore.BlobQuery || !(query is BlobStore.ChangesQuery))
					{
						continue;
					}
					BlobStore.ChangesQuery changesQuery = (BlobStore.ChangesQuery)query;
					if (!builder.TryGetBlob(BlobCollectionIndexId, out Index index))
					{
						throw new ErrorExceptionTag(35768010u, ErrorValue.InternalImplementationFailure7, "CachePopulateOperation.Execute cached index, but then didn't have any record of the cache operation");
					}
					if (changesQuery.NewWaterlineBsn < changesQuery.WaterlineBsn)
					{
						string message = string.Format(CultureInfo.InvariantCulture, "InternalImplementationFailure waterline moved backwards. New BSN {0} < query BSN {1}", new object[2] { changesQuery.NewWaterlineBsn, changesQuery.WaterlineBsn });
						Log.WriteTag(35768011u, ComponentId.BxStore, Log.Level.Critical, message);
						throw new ErrorExceptionTag(35768012u, ErrorValue.InternalImplementationFailure8, message);
					}
					List<BlobStore.Blob> list = new List<BlobStore.Blob>();
					foreach (BlobStore.Blob queriedBlob in changesQuery.QueriedBlobs)
					{
						if (!changesQuery.AreChangesIncomplete && queriedBlob.Bsn > changesQuery.NewWaterlineBsn)
						{
							Log.WriteTag(35768013u, ComponentId.BxStore, Log.Level.Critical, "Backing store failure. Returned complete data, but BSNs exceed new waterline");
						}
						bool flag = false;
						if (DataElementGraphOnStore.IsKnownMutableBlob(queriedBlob.BlobId.BinaryId))
						{
							if (index != null && index.TryGetEntry(queriedBlob.BlobId.BinaryId, out var indexEntry))
							{
								try
								{
									flag = ImmutableArrayExtensions.ElementAt<ulong>(BlobCollectionIndexValue.Deserialize(indexEntry.Value.ValueData).StorageTokens, checked((int)queriedBlob.BlobId.Integer)) != queriedBlob.StorageToken;
								}
								catch (ArgumentOutOfRangeException)
								{
									flag = true;
								}
							}
							else
							{
								flag = true;
							}
						}
						if (!flag)
						{
							_store.DeserializeAndCacheBlob(builder, queriedBlob, _transactionContext);
							list.Add(queriedBlob);
						}
					}
					changesQuery.QueriedBlobs = list;
				}
				_store._storeBlobCache = builder.ToImmutable();
				_store._cacheTransactionContext = _transactionContext;
				_store = null;
				_queries = null;
				_blobsToFetch = null;
			}
		}
	}

	internal class BlobCache
	{
		public class Builder
		{
			private readonly Builder<BinaryId, Index> _indexBlobs;

			private readonly Builder<BinaryId, BlobCollection> _blobCollections;

			private readonly Builder<BinaryId> _notFoundBlobs;

			public Builder(BlobCache blobCache)
			{
				_indexBlobs = blobCache._indexBlobs.ToBuilder();
				_blobCollections = blobCache._blobCollections.ToBuilder();
				_notFoundBlobs = blobCache._notFoundBlobs.ToBuilder();
			}

			public BlobCache ToImmutable()
			{
				return new BlobCache(_indexBlobs.ToImmutable(), _blobCollections.ToImmutable(), _notFoundBlobs.ToImmutable());
			}

			public void Add(BinaryId blobId, Index index, bool okToReplace)
			{
				if (index == null)
				{
					throw new ArgumentNullException();
				}
				if (_blobCollections.ContainsKey(blobId))
				{
					throw new ArgumentException(okToReplace ? "Trying to replace a blob collection with an index blob" : "A blob for this index already exists in the cache");
				}
				if (okToReplace)
				{
					_indexBlobs.Remove(blobId);
					_indexBlobs[blobId] = index;
				}
				else
				{
					_indexBlobs.Add(blobId, index);
				}
				_notFoundBlobs.Remove(blobId);
			}

			public void Add(BinaryId blobId, BlobCollection blobCollection, bool okToReplace)
			{
				if (blobCollection == null)
				{
					throw new ArgumentNullException();
				}
				if (_indexBlobs.ContainsKey(blobId))
				{
					throw new ArgumentException(okToReplace ? "Trying to replace an index blob with a blob collection" : "A blob for this blob collection already exists in the cache");
				}
				if (okToReplace)
				{
					_blobCollections.Remove(blobId);
					_blobCollections[blobId] = blobCollection;
				}
				else
				{
					_blobCollections.Add(blobId, blobCollection);
				}
				_notFoundBlobs.Remove(blobId);
			}

			public void AddMissing(BinaryId blobId)
			{
				_notFoundBlobs.Add(blobId);
			}

			public bool TryGetBlob(BinaryId blobId, out Index index)
			{
				if (_indexBlobs.TryGetValue(blobId, ref index))
				{
					return true;
				}
				return _notFoundBlobs.Contains(blobId);
			}

			public bool TryGetBlob(BinaryId blobId, out BlobCollection blobCollection)
			{
				if (_blobCollections.TryGetValue(blobId, ref blobCollection))
				{
					return true;
				}
				return _notFoundBlobs.Contains(blobId);
			}

			public bool ContainsBlobId(BinaryId blobId)
			{
				if (!_indexBlobs.ContainsKey(blobId) && !_blobCollections.ContainsKey(blobId))
				{
					return _notFoundBlobs.Contains(blobId);
				}
				return true;
			}
		}

		private readonly ImmutableDictionary<BinaryId, Index> _indexBlobs;

		private readonly ImmutableDictionary<BinaryId, BlobCollection> _blobCollections;

		private readonly ImmutableHashSet<BinaryId> _notFoundBlobs;

		public BlobCache()
			: this(ImmutableDictionary<BinaryId, Index>.Empty, ImmutableDictionary<BinaryId, BlobCollection>.Empty, ImmutableHashSet<BinaryId>.Empty)
		{
		}

		public BlobCache(ImmutableDictionary<BinaryId, Index> indexBlobs, ImmutableDictionary<BinaryId, BlobCollection> blobCollections, ImmutableHashSet<BinaryId> notFoundBlobs)
		{
			_indexBlobs = indexBlobs;
			_blobCollections = blobCollections;
			_notFoundBlobs = notFoundBlobs;
		}

		public bool TryGetBlob(BinaryId blobId, out Index index)
		{
			if (_indexBlobs.TryGetValue(blobId, ref index))
			{
				return true;
			}
			return _notFoundBlobs.Contains(blobId);
		}

		public bool TryGetBlob(BinaryId blobId, out BlobCollection blobCollection)
		{
			if (_blobCollections.TryGetValue(blobId, ref blobCollection))
			{
				return true;
			}
			return _notFoundBlobs.Contains(blobId);
		}

		public bool ContainsBlobId(BinaryId blobId)
		{
			if (!_indexBlobs.ContainsKey(blobId) && !_blobCollections.ContainsKey(blobId))
			{
				return _notFoundBlobs.Contains(blobId);
			}
			return true;
		}
	}

	private readonly BlobStore _blobStore;

	private readonly BxStoreReader _reader;

	private BlobCache _storeBlobCache = new BlobCache();

	private TransactionContext _cacheTransactionContext;

	private IdCompressionInfo _cachedIdCompressionInfo;

	private readonly BxStoreOnBlobStoreMetrics _metrics = new BxStoreOnBlobStoreMetrics();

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
				return new BxStoreVersionInfo(_blobStore.VersionInfo.Value, BxStoreVersion.FlatIndex);
			}
			return null;
		}
	}

	public override HostBlobStore UnderlyingHostBlobStore => _blobStore.UnderlyingHostBlobStore;

	private IdCompressionInfo CachedIdCompressionInfo => _cachedIdCompressionInfo;

	internal static BinaryId BlobCollectionIndexId => BxStoreOnBlobStoreNew.BlobCollectionIndexId;

	public static BxStore Create(HostBlobStore hostBlobStore, BlobAggregatorConfig blobAggregatorConfig = null)
	{
		if (BxStoreOnBlobStoreNew.IsNewStore(hostBlobStore))
		{
			return new BxStoreOnBlobStoreNew(hostBlobStore, blobAggregatorConfig);
		}
		return new BxStoreOnBlobStore(hostBlobStore, blobAggregatorConfig);
	}

	public BxStoreOnBlobStore(BlobStore blobStore)
	{
		_blobStore = blobStore;
		_reader = new ReaderImplX(this);
		_metrics.BlobStore = _blobStore.Metrics;
	}

	private BxStoreOnBlobStore(HostBlobStore hostBlobStore, BlobAggregatorConfig blobAggregatorConfig = null)
		: this(new BlobAggregator(hostBlobStore, blobAggregatorConfig))
	{
	}

	public override BxStoreReader GetSnapshot()
	{
		return _reader;
	}

	public override Update CreateUpdate(StoreUpdateOptions options = null)
	{
		return new UpdateImpl(this, options);
	}

	public override void RefreshCoherentView()
	{
		ClearCaches();
		_blobStore.RefreshCoherentView();
	}

	private void OnProcessChangesQuery(ChangesQuery changesQuery, CachePopulateOperation cachePopulateOperation, ref object state, int repeatCount, out bool complete)
	{
		checked
		{
			using (ComponentTracer.Create(ComponentId.BxStore, Log.Level.VerboseEx, "OnProcessChangesQuery", "d:\\dbs\\el\\zlt\\dev\\cobalt\\CobaltCore\\Legacy\\BxStore.cs", 232))
			{
				if (changesQuery.IndexChangesOnly)
				{
					if (_storeBlobCache.TryGetBlob(changesQuery.IndexIdQuery, out Index index))
					{
						List<IndexEntry> list = new List<IndexEntry>();
						int num = 0;
						foreach (IndexEntry entry in index.Entries)
						{
							if (entry.Bsn > changesQuery.BsnQuery)
							{
								list.Add(entry);
								_metrics.TheBxStoreMetrics.ChangeQueriedIndexEntries++;
								num++;
							}
						}
						MetricCollector.NumericAdd("BxStore.ChangeQueriedIndexEntries", num);
						if (Log.IsEnabled(ComponentId.BxStore, Log.Level.VerboseEx))
						{
							using (new LogScope(ComponentId.BxStore, Log.Level.VerboseEx, "QueryChanges (index only)"))
							{
								using (new LogScope(ComponentId.BxStore, Log.Level.VerboseEx, "Changed index entries"))
								{
									foreach (IndexEntry item in list)
									{
										Log.WriteTag(35767954u, ComponentId.BxStore, Log.Level.VerboseEx, item.Key.ToString());
									}
								}
							}
						}
						changesQuery.QueriedIndexChanges = list;
						changesQuery.QueriedBlobCollections = new List<BlobCollection>(0);
						changesQuery.UpdatedBsn = _blobStore.Reader.CurrentStoreBsn;
						complete = true;
					}
					else
					{
						cachePopulateOperation.QueueCacheBlob(BlobIdFromIndexId(changesQuery.IndexIdQuery), 0uL, cacheNotFound: true);
						_metrics.IndexNodeBlobsRead++;
						MetricCollector.NumericIncrement("BxStore.ReadIndexBlobs");
						complete = false;
						Log.WriteTag(35767955u, ComponentId.BxStore, Log.Level.VerboseEx, "Changes query for index only. Queuing index blob query in CachePopulateOperation. IndexId={0}", changesQuery.IndexIdQuery);
					}
					return;
				}
				complete = false;
				ChangesQueryState changesQueryState = (ChangesQueryState)state;
				if (changesQueryState == null)
				{
					Log.WriteTag(35767956u, ComponentId.BxStore, Log.Level.VerboseEx, "Queuing ChangesQuery in CachePopulateOperation. BsnQuery={0}", changesQuery.BsnQuery);
					ChangesQueryState changesQueryState2 = new ChangesQueryState();
					changesQueryState2.BlobStoreChangesQuery = new BlobStore.ChangesQuery
					{
						WaterlineBsn = changesQuery.BsnQuery,
						ExcludeFilter = changesQuery.ExcludeFilter,
						BlobBytesQuota = changesQuery.BlobBytesQuota
					};
					changesQueryState = changesQueryState2;
					cachePopulateOperation.AddQuery(changesQueryState.BlobStoreChangesQuery);
					state = changesQueryState;
					return;
				}
				HashSet<BinaryId> hashSet = new HashSet<BinaryId>();
				List<BlobCollection> list2 = new List<BlobCollection>(changesQueryState.BlobStoreChangesQuery.QueriedBlobs.Count);
				BlobStore.BlobId blobId = BlobIdFromIndexId(changesQuery.IndexIdQuery);
				long num2 = 0L;
				long num3 = 0L;
				long num4 = 0L;
				long num5 = 0L;
				long num6 = 0L;
				bool flag = false;
				List<IndexEntry> list3 = new List<IndexEntry>();
				foreach (BlobStore.Blob queriedBlob in changesQueryState.BlobStoreChangesQuery.QueriedBlobs)
				{
					_metrics.ChangeQueriedTotalBytes += (ulong)queriedBlob.Data.Length;
					num2 += queriedBlob.Data.Length;
					switch (unchecked((BlobAndIndexBlobType)queriedBlob.Properties.Type))
					{
					case BlobAndIndexBlobType.Index:
					{
						if (!_storeBlobCache.TryGetBlob(queriedBlob.BlobId.BinaryId, out Index index2))
						{
							throw new CatastrophicBugException("Blob cache failure");
						}
						_metrics.ChangeQueriedIndexNodeBytes += (ulong)queriedBlob.Data.Length;
						num6 += queriedBlob.Data.Length;
						if (!(queriedBlob.BlobId == blobId) || index2 == null)
						{
							break;
						}
						foreach (IndexEntry entry2 in index2.Entries)
						{
							if (entry2.Bsn > changesQuery.BsnQuery)
							{
								list3.Add(entry2);
								_metrics.TheBxStoreMetrics.ChangeQueriedIndexEntries++;
								num4++;
							}
						}
						break;
					}
					case BlobAndIndexBlobType.Data:
						if (!hashSet.Contains(queriedBlob.BlobId.BinaryId))
						{
							if (!_storeBlobCache.TryGetBlob(queriedBlob.BlobId.BinaryId, out BlobCollection blobCollection))
							{
								throw new CatastrophicBugException("Blob cache failure");
							}
							list2.Add(blobCollection);
							hashSet.Add(blobCollection.BlobCollectionId);
							_metrics.TheBxStoreMetrics.ChangeQueriedBlobs++;
							num5++;
							_metrics.TheBxStoreMetrics.ChangeQueriedBlobBytes += blobCollection.TotalData;
							num3 += (long)blobCollection.TotalData;
							flag = true;
						}
						break;
					}
				}
				MetricCollector.NumericAdd("BxStore.ChangeQueriedTotalBytes", num2);
				MetricCollector.NumericAdd("BxStore.ChangeQueriedBlobBytes", num3);
				MetricCollector.NumericAdd("BxStore.ChangeQueriedIndexEntries", num4);
				MetricCollector.NumericAdd("BxStore.ChangeQueriedBlobs", num5);
				MetricCollector.NumericAdd("BxStore.ChangeQueriedIndexBytes", num6);
				if (Log.IsEnabled(ComponentId.BxStore, Log.Level.VerboseEx))
				{
					using (new LogScope(ComponentId.BxStore, Log.Level.VerboseEx, "QueryChanges"))
					{
						using (new LogScope(ComponentId.BxStore, Log.Level.VerboseEx, "Changed index entries"))
						{
							foreach (IndexEntry item2 in list3)
							{
								Log.WriteTag(35767957u, ComponentId.BxStore, Log.Level.VerboseEx, item2.Key.ToString());
							}
						}
						using (new LogScope(ComponentId.BxStore, Log.Level.VerboseEx, "Changed blob collections"))
						{
							foreach (BlobCollection item3 in list2)
							{
								Log.WriteTag(35767958u, ComponentId.BxStore, Log.Level.VerboseEx, item3.BlobCollectionId.ToString());
							}
						}
					}
				}
				if (changesQueryState.BlobStoreChangesQuery.AreChangesIncomplete && !flag)
				{
					changesQuery.BsnQuery = changesQueryState.BlobStoreChangesQuery.NewWaterlineBsn;
					state = null;
					return;
				}
				changesQuery.QueriedBlobCollections = list2;
				changesQuery.QueriedIndexChanges = list3;
				changesQuery.UpdatedBsn = changesQueryState.BlobStoreChangesQuery.NewWaterlineBsn;
				changesQuery.AreChangesIncomplete = changesQueryState.BlobStoreChangesQuery.AreChangesIncomplete;
				complete = true;
			}
		}
	}

	private void OnProcessIndexQuery(IndexQuery indexQuery, CachePopulateOperation cachePopulateOperation, int repeatCount, out bool complete)
	{
		checked
		{
			using (ComponentTracer.Create(ComponentId.BxStore, Log.Level.VerboseEx, "OnProcessIndexQuery", "d:\\dbs\\el\\zlt\\dev\\cobalt\\CobaltCore\\Legacy\\BxStore.cs", 460))
			{
				if (GetIndex(indexQuery.IndexId, out var index))
				{
					bool flag = false;
					if (index != null && index.TryGetEntry(indexQuery.Key, out var indexEntry))
					{
						indexQuery.Entry = indexEntry;
					}
					else
					{
						indexQuery.Entry = null;
						flag = true;
					}
					if (flag)
					{
						_metrics.TheBxStoreMetrics.ReadIndexEntriesNotFound++;
						MetricCollector.NumericIncrement("BxStore.ReadIndexEntriesNotFound");
					}
					else
					{
						_metrics.TheBxStoreMetrics.ReadIndexEntries++;
						MetricCollector.NumericIncrement("BxStore.ReadIndexEntries");
					}
					if (Log.IsEnabled(ComponentId.BxStore, Log.Level.VerboseEx))
					{
						Log.WriteTag(35767959u, ComponentId.BxStore, Log.Level.VerboseEx, (repeatCount > 1) ? "Cache filled. Reading IndexQuery for Key={0}. Value={1}" : "Satisfying IndexQuery for Key={0} from cache. Value={1}", indexQuery.Key.ToString(), (indexQuery.Entry != null) ? indexQuery.Entry.Value.ToString() : "<not found>");
					}
					complete = true;
				}
				else
				{
					cachePopulateOperation.QueueCacheBlob(BlobIdFromIndexId(indexQuery.IndexId), 0uL, cacheNotFound: true);
					_metrics.IndexNodeBlobsRead++;
					MetricCollector.NumericIncrement("BxStore.ReadIndexBlobs");
					complete = false;
					Log.WriteTag(35767960u, ComponentId.BxStore, Log.Level.VerboseEx, "Queuing index blob query in CachePopulateOperation. IndexId={0}", indexQuery.IndexId);
				}
			}
		}
	}

	private void OnProcessBlobCollectionInfoQuery(BlobCollectionInfoQuery blobCollectionInfoQuery, CachePopulateOperation cachePopulateOperation, int repeatCount, out bool complete)
	{
		checked
		{
			using (ComponentTracer.Create(ComponentId.BxStore, Log.Level.VerboseEx, "OnProcessBlobCollectionInfoQuery", "d:\\dbs\\el\\zlt\\dev\\cobalt\\CobaltCore\\Legacy\\BxStore.cs", 526))
			{
				if (GetIndex(BlobCollectionIndexId, out var index))
				{
					bool flag = false;
					if (index != null && index.TryGetEntry(blobCollectionInfoQuery.BlobCollectionId, out var indexEntry))
					{
						blobCollectionInfoQuery.BlobCollectionInfo = BlobCollectionIndexValue.Deserialize(indexEntry.Value.ValueData).BlobCollectionInfo;
					}
					else
					{
						blobCollectionInfoQuery.BlobCollectionInfo = null;
						flag = true;
					}
					if (flag)
					{
						_metrics.TheBxStoreMetrics.ReadBlobCollectionInfoEntriesNotFound++;
						MetricCollector.NumericIncrement("BxStore.ReadBlobCollectionInfoEntriesNotFound");
					}
					else
					{
						_metrics.TheBxStoreMetrics.ReadBlobCollectionInfoEntries++;
						MetricCollector.NumericIncrement("BxStore.ReadBlobCollectionInfoEntries");
					}
					if (Log.IsEnabled(ComponentId.BxStore, Log.Level.VerboseEx))
					{
						Log.WriteTag(35767961u, ComponentId.BxStore, Log.Level.VerboseEx, "BlobCollectionInfo for BlobCollectionId={0} {1}", blobCollectionInfoQuery.BlobCollectionId.ToString(), flag ? "not found" : "found");
						Log.WriteTag(35767962u, ComponentId.BxStore, Log.Level.VerboseEx, (repeatCount > 1) ? "Cache filled. Reading BlobCollectionInfoQuery for BlobCollectionId={0}" : "Satisfying BlobCollectionInfoQuery for BlobCollectionId={0} from cache", blobCollectionInfoQuery.BlobCollectionId.ToString());
					}
					complete = true;
				}
				else
				{
					Log.WriteTag(35767963u, ComponentId.BxStore, Log.Level.VerboseEx, "Queuing cache of index blob in CachePopulateOperation. IndexId={0}", BlobCollectionIndexId);
					cachePopulateOperation.QueueCacheBlob(BlobIdFromIndexId(BlobCollectionIndexId), 0uL, cacheNotFound: true);
					_metrics.IndexNodeBlobsRead++;
					MetricCollector.NumericIncrement("BxStore.ReadIndexBlobs");
					complete = false;
				}
			}
		}
	}

	private void OnProcessBlobCollectionQuery(BlobCollectionQuery blobCollectionQuery, CachePopulateOperation cachePopulateOperation, ref object state, int repeatCount, out bool complete)
	{
		//IL_021a: Unknown result type (might be due to invalid IL or missing references)
		//IL_021f: Unknown result type (might be due to invalid IL or missing references)
		checked
		{
			using (ComponentTracer.Create(ComponentId.BxStore, Log.Level.VerboseEx, "OnProcessBlobCollectionQuery", "d:\\dbs\\el\\zlt\\dev\\cobalt\\CobaltCore\\Legacy\\BxStore.cs", 594))
			{
				if (!GetIndex(BlobCollectionIndexId, out var index))
				{
					_metrics.IndexNodeBlobsRead++;
					MetricCollector.NumericIncrement("BxStore.ReadIndexBlobs");
					cachePopulateOperation.QueueCacheBlob(BlobIdFromIndexId(BlobCollectionIndexId), 0uL, cacheNotFound: true);
					complete = false;
					return;
				}
				if (index == null || !index.TryGetEntry(blobCollectionQuery.BlobCollectionId, out var indexEntry) || indexEntry.Value.IsNil)
				{
					if (Log.IsEnabled(ComponentId.BxStore, Log.Level.VerboseEx))
					{
						Log.WriteTag(35767964u, ComponentId.BxStore, Log.Level.VerboseEx, "BlobCollectionQuery for BlobCollectionId={0} blob not found", blobCollectionQuery.BlobCollectionId.ToString());
					}
					blobCollectionQuery.QueriedBlobCollection = null;
					complete = true;
					return;
				}
				BlobCollectionIndexValue blobCollectionIndexValue = BlobCollectionIndexValue.Deserialize(indexEntry.Value.ValueData);
				if (_storeBlobCache.TryGetBlob(blobCollectionQuery.BlobCollectionId, out BlobCollection blobCollection) && blobCollection == null)
				{
					Log.WriteTag(35767965u, ComponentId.BxStore, Log.Level.Critical, "OnProcessBlobCollectionQuery found blob, but then couldn't find it in the collection index");
					throw new ErrorExceptionTag(35767966u, ErrorValue.InternalImplementationFailure5, "OnProcessBlobCollectionQuery found blob, but then couldn't find it in the collection index");
				}
				if (blobCollection != null && blobCollection.IsCollectionIncomplete)
				{
					int num = ((IEnumerable<ulong>)(object)blobCollectionIndexValue.StorageTokens).Count();
					if (blobCollection.Blobs.Count > num)
					{
						throw new ErrorExceptionTag(35767967u, ErrorValue.StoreCorruptStart, "Inconsistent # blobs in blob collection");
					}
					if (blobCollection.Blobs.Count == num)
					{
						blobCollection.IsCollectionIncomplete = false;
					}
				}
				HashSet<BlobStore.BlobId> hashSet = (HashSet<BlobStore.BlobId>)state;
				if (hashSet == null)
				{
					hashSet = (HashSet<BlobStore.BlobId>)(state = new HashSet<BlobStore.BlobId>());
				}
				bool isIncomplete = false;
				bool flag = false;
				ulong num2 = ((blobCollectionQuery.BlobQuota == 0) ? ulong.MaxValue : blobCollectionQuery.BlobQuota);
				ImmutableList<Blob> val;
				if (blobCollection != null && !blobCollection.IsCollectionIncomplete && blobCollectionQuery.OnlyWithBsnAbove == 0 && blobCollectionQuery.BsnsOfBlobsToExclude == null && (blobCollection.Blobs.Count == 1 || blobCollectionQuery.BlobQuota == 0))
				{
					val = blobCollection.Blobs;
				}
				else
				{
					val = ImmutableList<Blob>.Empty;
					uint num3 = 0u;
					ulong num4 = blobCollectionIndexValue.BsnBlobsStart;
					Enumerator<ulong> enumerator = blobCollectionIndexValue.StorageTokens.GetEnumerator();
					while (enumerator.MoveNext())
					{
						ulong current = enumerator.Current;
						if (num4 == 0 || (num4 > blobCollectionQuery.OnlyWithBsnAbove && (blobCollectionQuery.BsnsOfBlobsToExclude == null || !blobCollectionQuery.BsnsOfBlobsToExclude.Contains(num4))))
						{
							Blob blob = blobCollection?.GetBlob(num3);
							if (blob == null)
							{
								if (num2 == 0 && (!blobCollectionQuery.AlwaysReturnAtLeastOneBlob || val.Count > 0))
								{
									isIncomplete = true;
									break;
								}
								BlobStore.BlobId blobId = new BlobStore.BlobId(blobCollectionQuery.BlobCollectionId, num3);
								if (hashSet.Contains(blobId))
								{
									throw new ErrorExceptionTag(35767968u, ErrorValue.BxStoreCorruptBlobCollectionBlobMissing);
								}
								hashSet.Add(blobId);
								cachePopulateOperation.QueueCacheBlob(blobId, current, cacheNotFound: false);
								flag = true;
								if (blobCollectionQuery.BlobQuota != 0 && blobCollectionQuery.BlobQuota != ulong.MaxValue)
								{
									break;
								}
							}
							else if (blob.Bsn > blobCollectionQuery.OnlyWithBsnAbove && (blobCollectionQuery.BsnsOfBlobsToExclude == null || !blobCollectionQuery.BsnsOfBlobsToExclude.Contains(blob.Bsn)))
							{
								if (num2 < (ulong)blob.Data.Length && (!blobCollectionQuery.AlwaysReturnAtLeastOneBlob || val.Count > 0))
								{
									isIncomplete = true;
									break;
								}
								val = val.Add(blob);
								num2 = Utils.SubtractMinZero(num2, (ulong)blob.Data.Length);
							}
						}
						if (num4 != 0)
						{
							num4++;
						}
						num3++;
					}
				}
				if (flag)
				{
					complete = false;
					return;
				}
				if (Log.IsEnabled(ComponentId.BxStore, Log.Level.VerboseEx))
				{
					Log.WriteTag(35767969u, ComponentId.BxStore, Log.Level.VerboseEx, (repeatCount > 1) ? "Cache filled. Reading BlobCollectionQuery for BlobCollectionId={0}" : "Satisfying BlobCollectionQuery for BlobCollectionId={0} from cache", blobCollectionQuery.BlobCollectionId.ToString(), (blobCollection == null) ? " (blob not found)" : "");
				}
				if (val.Count > 0)
				{
					blobCollectionQuery.QueriedBlobCollection = new BlobCollection(blobCollection.BlobCollectionId, val, blobCollection.ChangeFrequency, val.Count != blobCollection.Blobs.Count);
					_metrics.TheBxStoreMetrics.ReadBlobs++;
					MetricCollector.NumericIncrement("BxStore.ReadBlobs");
					_metrics.TheBxStoreMetrics.ReadBlobBytes += blobCollection.TotalData;
					MetricCollector.NumericAdd("BxStore.ReadBlobsBytes", blobCollection.TotalData);
				}
				else
				{
					_metrics.TheBxStoreMetrics.ReadBlobsNotFound++;
					MetricCollector.NumericIncrement("BxStore.ReadBlobsNotFound");
					blobCollectionQuery.QueriedBlobCollection = null;
				}
				blobCollectionQuery.IsIncomplete = isIncomplete;
				complete = true;
			}
		}
	}

	private void OnProcessMultiSessionModificationsQuery(MultiSessionModificationsQuery multiSessionModificationsQuery, CachePopulateOperation cachePopulateOperation, int repeatCount, out bool complete)
	{
		checked
		{
			using (ComponentTracer.Create(ComponentId.BxStore, Log.Level.VerboseEx, "OnProcessMultiSessionModificationsQuery", "d:\\dbs\\el\\zlt\\dev\\cobalt\\CobaltCore\\Legacy\\BxStore.cs", 803))
			{
				Index index = null;
				Index index3;
				bool index2 = GetIndex(BlobCollectionIndexId, out index3);
				bool flag = multiSessionModificationsQuery.IndexId.IsNil || GetIndex(multiSessionModificationsQuery.IndexId, out index);
				if (index2 && flag)
				{
					multiSessionModificationsQuery.BlobCollectionIds = ((index3 != null) ? (from entry in index3.AddedMultiSessionEntries
						where !entry.Value.IsNil
						select entry.Key).ToArray() : new BinaryId[0]);
					multiSessionModificationsQuery.Keys = ((index != null) ? index.ChangedMultiSessionEntries.Select((IndexEntry entry) => entry.Key).ToArray() : new BinaryId[0]);
					Log.WriteCollection(ComponentId.BxStore, Log.Level.VerboseEx, "MultiSession BlobCollectionIds", multiSessionModificationsQuery.BlobCollectionIds);
					Log.WriteCollection(ComponentId.BxStore, Log.Level.VerboseEx, "MultiSession Index Keys", multiSessionModificationsQuery.Keys);
					complete = true;
					return;
				}
				if (!index2)
				{
					cachePopulateOperation.QueueCacheBlob(BlobIdFromIndexId(BlobCollectionIndexId), 0uL, cacheNotFound: true);
					_metrics.IndexNodeBlobsRead++;
					MetricCollector.NumericIncrement("BxStore.ReadIndexBlobs");
				}
				if (!flag)
				{
					cachePopulateOperation.QueueCacheBlob(BlobIdFromIndexId(multiSessionModificationsQuery.IndexId), 0uL, cacheNotFound: true);
					_metrics.IndexNodeBlobsRead++;
					MetricCollector.NumericIncrement("BxStore.ReadIndexBlobs");
				}
				Log.WriteTag(35767970u, ComponentId.BxStore, Log.Level.VerboseEx, "Queuing index queries in CachePopulateOperation");
				complete = false;
			}
		}
	}

	private bool GetIndex(BinaryId indexId, out Index index)
	{
		return _storeBlobCache.TryGetBlob(indexId, out index);
	}

	private void ClearCaches()
	{
		_storeBlobCache = new BlobCache();
		_cacheTransactionContext = TransactionContext.Normal;
		_cachedIdCompressionInfo = null;
	}

	private void EnsureCacheForTransactionContext(TransactionContext transactionContext)
	{
		if (_cacheTransactionContext != transactionContext)
		{
			ClearCaches();
		}
	}

	private void DeserializeAndCacheBlob(BlobCache.Builder blobCachebuilder, BlobStore.Blob storeBlob, TransactionContext transactionContext)
	{
		using (new PushGlobalGuidTable(_cachedIdCompressionInfo.GuidTable))
		{
			switch ((BlobAndIndexBlobType)storeBlob.Properties.Type)
			{
			case BlobAndIndexBlobType.Index:
				if (!blobCachebuilder.ContainsBlobId(storeBlob.BlobId.BinaryId))
				{
					blobCachebuilder.Add(storeBlob.BlobId.BinaryId, Index.LoadFromBlob(storeBlob, transactionContext), okToReplace: false);
				}
				break;
			case BlobAndIndexBlobType.Data:
			{
				blobCachebuilder.TryGetBlob(storeBlob.BlobId.BinaryId, out BlobCollection blobCollection);
				if (blobCollection == null)
				{
					blobCachebuilder.Add(storeBlob.BlobId.BinaryId, new BlobCollection(storeBlob.BlobId.BinaryId, new Blob(storeBlob.BlobId.Integer, storeBlob.Bsn, storeBlob.Data), storeBlob.Properties.ChangeFrequency, isCollectionIncomplete: true), okToReplace: true);
				}
				else if (!blobCollection.ContainsBlob(storeBlob.BlobId.Integer))
				{
					blobCachebuilder.Add(storeBlob.BlobId.BinaryId, blobCollection.AddBlob(new Blob(storeBlob.BlobId.Integer, storeBlob.Bsn, storeBlob.Data, new BlobProperties(storeBlob.Properties.Tag))), okToReplace: true);
				}
				break;
			}
			}
		}
	}

	internal static BlobStore.BlobId BlobIdFromIndexId(BinaryId indexId)
	{
		return new BlobStore.BlobId(indexId, 0u);
	}
}
