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

namespace Cobalt.BlobStorage;

public class BxStoreCommitBuffer : BxStore, ICommitBuffer
{
	public class ReaderImpl : BxStoreReader
	{
		private readonly BxStoreCommitBuffer _store;

		public ReaderImpl(BxStoreCommitBuffer store)
		{
			_store = store;
		}

		public override void ExecuteQuery(IEnumerable<StoreQuery> queries, TransactionContext transactionContext = TransactionContext.Normal)
		{
			checked
			{
				using (ComponentTracer.Create(ComponentId.CommitBuffer, Log.Level.VerboseEx, "ExecuteQuery", "d:\\dbs\\el\\zlt\\dev\\cobalt\\CobaltCore\\BlobStorage\\BxStoreCommitBuffer.cs", 222))
				{
					if (_store._exposeBaseMultiSessionState)
					{
						transactionContext = TransactionContext.FinalMultiSession;
					}
					Dictionary<StoreQuery, StoreQuery> dictionary = new Dictionary<StoreQuery, StoreQuery>();
					foreach (StoreQuery query in queries)
					{
						if (query == null)
						{
							continue;
						}
						if (query is ChangesQuery)
						{
							ChangesQuery changesQuery = (ChangesQuery)query;
							ChangesQuery changesQuery2 = new ChangesQuery();
							changesQuery2.BsnQuery = changesQuery.BsnQuery;
							changesQuery2.IndexIdQuery = changesQuery.IndexIdQuery;
							changesQuery2.BlobBytesQuota = changesQuery.BlobBytesQuota;
							changesQuery2.IndexChangesOnly = changesQuery.IndexChangesOnly;
							changesQuery2.ExcludeFilter = changesQuery.ExcludeFilter;
							ChangesQuery value = changesQuery2;
							dictionary.Add(query, value);
						}
						else if (query is IndexQuery)
						{
							IndexQuery indexQuery = (IndexQuery)query;
							if (_store._storeData.IndexLookup(indexQuery.IndexId, indexQuery.Key, out var indexEntry))
							{
								if (indexEntry.Value.IsNil)
								{
									indexQuery.Entry = null;
								}
								else
								{
									indexQuery.Entry = indexEntry;
								}
							}
							else
							{
								dictionary.Add(query, indexQuery);
							}
						}
						else if (query is IdCompressionInfoQuery)
						{
							IdCompressionInfoQuery idCompressionInfoQuery = (IdCompressionInfoQuery)query;
							if (_store._storeData.IdCompressionInfoUpdate != null)
							{
								idCompressionInfoQuery.IdCompressionInfo = _store._storeData.IdCompressionInfoUpdate;
							}
							else
							{
								dictionary.Add(query, idCompressionInfoQuery);
							}
						}
						else if (query is BlackBoxQuery)
						{
							BlackBoxQuery value2 = (BlackBoxQuery)query;
							dictionary.Add(query, value2);
						}
						else if (query is SupplementalStorageObjectQuery)
						{
							SupplementalStorageObjectQuery supplementalStorageObjectQuery = (SupplementalStorageObjectQuery)query;
							if (_store._storeData.SupplementStoreObjects.TryGetValue(supplementalStorageObjectQuery.ObjectType, out var value3))
							{
								supplementalStorageObjectQuery.Object = value3;
							}
							else
							{
								dictionary.Add(query, supplementalStorageObjectQuery);
							}
						}
						else if (query is BlobCollectionInfoQuery)
						{
							BlobCollectionInfoQuery blobCollectionInfoQuery = (BlobCollectionInfoQuery)query;
							if (_store._storeData.BlobCollectionInfoLookup(blobCollectionInfoQuery.BlobCollectionId, out var blobCollectionInfo))
							{
								blobCollectionInfoQuery.BlobCollectionInfo = blobCollectionInfo;
							}
							else
							{
								dictionary.Add(query, blobCollectionInfoQuery);
							}
						}
						else if (query is BlobCollectionQuery)
						{
							BlobCollectionQuery blobCollectionQuery = (BlobCollectionQuery)query;
							if (_store._storeData.BlobCollectionLookup(blobCollectionQuery.BlobCollectionId, out var blobCollection))
							{
								blobCollectionQuery.QueriedBlobCollection = blobCollection;
							}
							else
							{
								dictionary.Add(query, blobCollectionQuery);
							}
						}
						else if (query is ExpectedAccessQuery)
						{
							dictionary.Add(query, query);
						}
						else if (query is ApproxStoreSizeQuery)
						{
							dictionary.Add(query, query);
						}
						else
						{
							if (!(query is MultiSessionModificationsQuery))
							{
								throw new ArgumentException("Unsupported query");
							}
							MultiSessionModificationsQuery multiSessionModificationsQuery = (MultiSessionModificationsQuery)query;
							MultiSessionModificationsQuery multiSessionModificationsQuery2 = new MultiSessionModificationsQuery();
							multiSessionModificationsQuery2.IndexId = multiSessionModificationsQuery.IndexId;
							MultiSessionModificationsQuery value4 = multiSessionModificationsQuery2;
							dictionary.Add(query, value4);
						}
					}
					Log.WriteTag(23659720u, ComponentId.BxStore, Log.Level.VerboseEx, "Executing query against base store");
					_store._baseStore.Reader.ExecuteQuery(dictionary.Values, transactionContext);
					foreach (KeyValuePair<StoreQuery, StoreQuery> item in dictionary)
					{
						StoreQuery key = item.Key;
						StoreQuery value5 = item.Value;
						if (key is ChangesQuery)
						{
							ChangesQuery changesQuery3 = (ChangesQuery)key;
							ChangesQuery changesQuery4 = (ChangesQuery)value5;
							if (_store._baseUpdate == null)
							{
								changesQuery3.QueriedBlobCollections = changesQuery4.QueriedBlobCollections;
								changesQuery3.QueriedIndexChanges = changesQuery4.QueriedIndexChanges;
								changesQuery3.UpdatedBsn = changesQuery4.UpdatedBsn;
								changesQuery3.AreChangesIncomplete = changesQuery4.AreChangesIncomplete;
								break;
							}
							if (changesQuery4.UpdatedBsn > _store._baseStore.Reader.GetCurrentStoreBsn(transactionContext))
							{
								string message = string.Format(CultureInfo.InvariantCulture, "InternalImplementationFailure UpdatedBsn ({0}) <= CurrentStoreBSN ({1})", new object[2] { changesQuery4.UpdatedBsn, base.CurrentStoreBsn });
								Log.WriteTag(23659721u, ComponentId.CommitBuffer, Log.Level.Critical, message);
								throw new ErrorExceptionTag(23659722u, ErrorValue.InternalImplementationFailure11, message);
							}
							if (GetCurrentStoreBsn(transactionContext) < changesQuery4.UpdatedBsn)
							{
								string message2 = string.Format(CultureInfo.InvariantCulture, "InternalImplementationFailure buffer (BSN {0}) out of date w.r.t base (BSN {1})", new object[2]
								{
									GetCurrentStoreBsn(transactionContext),
									changesQuery4.UpdatedBsn
								});
								Log.WriteTag(23659723u, ComponentId.CommitBuffer, Log.Level.Critical, message2);
								throw new ErrorExceptionTag(23659724u, ErrorValue.InternalImplementationFailure12, message2);
							}
							List<IndexEntry> list = new List<IndexEntry>();
							foreach (IndexEntry indexUpdate in _store._storeData.GetIndexUpdates(changesQuery3.IndexIdQuery))
							{
								if (indexUpdate.Bsn > changesQuery3.BsnQuery)
								{
									list.Add(indexUpdate);
									_store._metrics.TheBxStoreMetrics.ChangeQueriedIndexEntries++;
								}
							}
							Dictionary<BinaryId, KeyValuePair<IndexValue, ulong>> updatedIndex = _store._storeData.GetUpdatedIndex(changesQuery3.IndexIdQuery);
							foreach (IndexEntry queriedIndexChange in changesQuery4.QueriedIndexChanges)
							{
								if (updatedIndex == null || !updatedIndex.ContainsKey(queriedIndexChange.Key))
								{
									list.Add(queriedIndexChange);
								}
							}
							List<BlobCollection> list2 = new List<BlobCollection>(_store._storeData.PutBlobCollections.Select((KeyValuePair<BlobCollection, Atom> x) => x.Key).Concat(changesQuery4.QueriedBlobCollections.Where((BlobCollection x) => !_store._storeData.DoesOverridesBlobCollection(x.BlobCollectionId))));
							_store._metrics.TheBxStoreMetrics.ReadBlobs++;
							_store._metrics.TheBxStoreMetrics.ReadBlobBytes = list2.Aggregate(0uL, (ulong acc, BlobCollection blob) => acc + blob.TotalData);
							list.Sort((IndexEntry entry1, IndexEntry entry2) => (entry1.Bsn >= entry2.Bsn) ? ((entry1.Bsn > entry2.Bsn) ? 1 : 0) : (-1));
							changesQuery3.QueriedBlobCollections = list2;
							changesQuery3.QueriedIndexChanges = list;
							IEnumerable<ulong> source = from b in list2.SelectMany((BlobCollection b) => (IEnumerable<Blob>)b.Blobs)
								select b.Bsn;
							changesQuery3.UpdatedBsn = (source.Any() ? Math.Max(source.Max(), GetCurrentStoreBsn(transactionContext)) : GetCurrentStoreBsn(transactionContext));
							changesQuery3.AreChangesIncomplete = changesQuery4.AreChangesIncomplete;
						}
						else
						{
							if (key is IndexQuery || key is BlobCollectionInfoQuery || key is IdCompressionInfoQuery || key is BlackBoxQuery || key is SupplementalStorageObjectQuery || key is BlobCollectionQuery)
							{
								continue;
							}
							if (key is ExpectedAccessQuery)
							{
								ExpectedAccessQuery expectedAccessQuery = (ExpectedAccessQuery)key;
								ExpectedAccessQuery expectedAccessQuery2 = (ExpectedAccessQuery)value5;
								expectedAccessQuery.ExpectedStoreAccess = expectedAccessQuery2.ExpectedStoreAccess;
								continue;
							}
							if (key is ApproxStoreSizeQuery)
							{
								ApproxStoreSizeQuery approxStoreSizeQuery = (ApproxStoreSizeQuery)key;
								ApproxStoreSizeQuery approxStoreSizeQuery2 = (ApproxStoreSizeQuery)value5;
								approxStoreSizeQuery.ApproxSize = approxStoreSizeQuery2.ApproxSize;
								continue;
							}
							if (!(key is MultiSessionModificationsQuery))
							{
								throw new ArgumentException("Unsupported query");
							}
							MultiSessionModificationsQuery multiSessionModificationsQuery3 = (MultiSessionModificationsQuery)key;
							MultiSessionModificationsQuery multiSessionModificationsQuery4 = (MultiSessionModificationsQuery)value5;
							multiSessionModificationsQuery3.BlobCollectionIds = multiSessionModificationsQuery4.BlobCollectionIds;
							multiSessionModificationsQuery3.Keys = multiSessionModificationsQuery4.Keys;
						}
					}
					BxStoreMetrics bxStoreMetrics = _store._baseStore.Metrics.CloneMetrics();
					bxStoreMetrics.Subtract(_store._previousBaseStoreMetrics);
					_store._metrics.TheBxStoreMetrics.AddFrom(bxStoreMetrics);
					_store._previousBaseStoreMetrics = _store._baseStore.Metrics.CloneMetrics();
				}
			}
		}

		public override ulong GetCurrentStoreBsn(TransactionContext transactionContext)
		{
			switch (transactionContext)
			{
			case TransactionContext.Normal:
				return _store._storeBsn;
			case TransactionContext.MultiSession:
			case TransactionContext.FinalMultiSession:
				return _store._multiSessionBsn;
			default:
				throw new ArgumentOutOfRangeException();
			}
		}

		public override IReadOnlyBxIndex GetIndex(BinaryId indexId)
		{
			if (_store._storeData.GetIndexUpdates(indexId).Any())
			{
				throw new NotSupportedException();
			}
			return _store._baseStore.Reader.GetIndex(indexId);
		}
	}

	private class UpdateImpl : Update
	{
		private class WriteableIndex : IWriteableBxIndex, IReadOnlyBxIndex, ISortedDictionary<BinaryId, IndexValueAndBsn>, IDictionary<BinaryId, IndexValueAndBsn>, ICollection<KeyValuePair<BinaryId, IndexValueAndBsn>>, IEnumerable<KeyValuePair<BinaryId, IndexValueAndBsn>>, IEnumerable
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
				HashSet<BinaryId> returned = new HashSet<BinaryId>();
				foreach (IndexEntry indexEntry in _update._storeData.GetIndexUpdates(_indexId))
				{
					returned.Add(indexEntry.Key);
					yield return new KeyValuePair<BinaryId, IndexValueAndBsn>(indexEntry.Key, new IndexValueAndBsn(indexEntry.Value, indexEntry.Bsn));
				}
				foreach (KeyValuePair<BinaryId, IndexValueAndBsn> kv in _update._store.Reader.GetIndex(_indexId))
				{
					KeyValuePair<BinaryId, IndexValueAndBsn> keyValuePair = kv;
					if (!returned.Contains(keyValuePair.Key))
					{
						yield return kv;
					}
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

		private BxStoreCommitBuffer _store;

		private StoreData _storeData;

		private readonly StoreUpdateOptions _storeUpdateOptions;

		private readonly ulong _bsnStart;

		private ulong _maxAllocatedBsnInThisUpdate;

		private IdCompressionInfo _idCompressionInfo;

		private bool _idCompressionInfoUpdated;

		private readonly CommitBufferMetrics _metrics = new CommitBufferMetrics();

		public override ulong StartBsn => _store._baseUpdate.StartBsn;

		public override TransactionContext TransactionContext => _storeUpdateOptions.TransactionContext;

		public override IdCompressionInfo IdCompressionInfo
		{
			get
			{
				return _idCompressionInfo;
			}
			set
			{
				_idCompressionInfo = value;
				_idCompressionInfoUpdated = true;
			}
		}

		public override BlackBoxWriter BlackBoxWriter => _store._baseUpdate.BlackBoxWriter;

		public UpdateImpl(BxStoreCommitBuffer store, StoreUpdateOptions options)
			: base(store)
		{
			_store = store;
			_storeData = new StoreData();
			_storeUpdateOptions = options ?? StoreUpdateOptions.Default;
			if (_store._storeData.IdCompressionInfoUpdate != null)
			{
				_idCompressionInfo = _store._storeData.IdCompressionInfoUpdate;
			}
			else
			{
				_idCompressionInfo = _store._baseUpdate.IdCompressionInfo;
			}
			switch (_storeUpdateOptions.TransactionContext)
			{
			case TransactionContext.MultiSession:
			case TransactionContext.FinalMultiSession:
				_bsnStart = store._multiSessionBsn;
				break;
			case TransactionContext.Normal:
				_bsnStart = store._storeBsn;
				break;
			default:
				throw new InvalidOperationException();
			}
			_maxAllocatedBsnInThisUpdate = _bsnStart;
		}

		public override IWriteableBxIndex GetIndex(BinaryId indexId)
		{
			return new WriteableIndex(this, indexId);
		}

		public override void DeleteIndex(BinaryId indexId)
		{
			throw new NotImplementedException();
		}

		public override void PutBlobCollection(BinaryId blobCollectionId, ImmutableList<Blob> blobs, BlobChangeFrequency changeFrequency, Atom blobCollectionInfo, bool updateExistingCollection = false)
		{
			if (updateExistingCollection)
			{
				throw new NotSupportedException();
			}
			_storeData.PutBlobCollection(blobCollectionId, blobs, changeFrequency, blobCollectionInfo, updateExistingCollection);
		}

		public override void UpdateBlobCollectionInfo(BinaryId blobCollectionId, Atom blobCollectionInfo)
		{
			_storeData.UpdateBlobCollectionInfo(blobCollectionId, blobCollectionInfo);
		}

		public override void DeleteBlobCollection(IEnumerable<BinaryId> blobs)
		{
			_storeData.DeleteBlobCollection(blobs);
		}

		public override void DeleteAllExistingState()
		{
			_store._baseUpdate.DeleteAllExistingState();
		}

		public override IndexEntry UpdateIndex(BinaryId indexId, BinaryId key, IndexValue value, ulong bsnToAssign = 0uL)
		{
			if (bsnToAssign == 0)
			{
				bsnToAssign = AllocateBsn();
			}
			return _storeData.UpdateIndex(indexId, key, value, bsnToAssign);
		}

		public override void CommitMultiSessionUpdateBlob(BinaryId blobCollectionId)
		{
			_storeData.CommitMultiSessionUpdateBlob(blobCollectionId);
		}

		public override void CommitMultiSessionIndexUpdate(BinaryId indexId, BinaryId key)
		{
			_storeData.CommitMultiSessionIndexUpdate(indexId, key);
		}

		public override ulong AllocateBsn()
		{
			ulong num = _store._baseUpdate.AllocateBsn();
			if (num <= _maxAllocatedBsnInThisUpdate)
			{
				string message = string.Format(CultureInfo.InvariantCulture, "AllocateBsn: InternalImplementationFailure baseUpdate issued BSN ({0}) below maxBsnUpdate (BSN {1})", new object[2] { num, _maxAllocatedBsnInThisUpdate });
				Log.WriteTag(23659725u, ComponentId.CommitBuffer, Log.Level.Critical, message);
				throw new ErrorExceptionTag(23659726u, ErrorValue.InternalImplementationFailure13, message);
			}
			_maxAllocatedBsnInThisUpdate = num;
			return num;
		}

		protected override void OnCommit(out ulong bsnStart, out ulong bsnFinish, IEnumerable<BlobTag> blobOrdering = null)
		{
			checked
			{
				using (ComponentTracer.Create(ComponentId.CommitBuffer, Log.Level.Verbose, "OnCommit", "d:\\dbs\\el\\zlt\\dev\\cobalt\\CobaltCore\\BlobStorage\\BxStoreCommitBuffer.cs", 677))
				{
					_storeData.WriteToLog();
					if (_idCompressionInfoUpdated)
					{
						_storeData.SetIdCompressionInfo(_idCompressionInfo);
					}
					_storeData.SetBlobTagOrdering(blobOrdering);
					_storeData.CommitTo(_store._storeData);
					if (_storeUpdateOptions.TransactionContext == TransactionContext.FinalMultiSession)
					{
						_store._exposeBaseMultiSessionState = true;
					}
					switch (_storeUpdateOptions.TransactionContext)
					{
					case TransactionContext.MultiSession:
						_store._multiSessionBsn = _maxAllocatedBsnInThisUpdate;
						break;
					case TransactionContext.Normal:
					case TransactionContext.FinalMultiSession:
						_store._storeBsn = _maxAllocatedBsnInThisUpdate;
						_store._multiSessionBsn = _maxAllocatedBsnInThisUpdate;
						break;
					default:
						throw new InvalidOperationException();
					}
					if (_maxAllocatedBsnInThisUpdate < _store._storeBsn || _maxAllocatedBsnInThisUpdate < _store._multiSessionBsn)
					{
						string message = string.Format(CultureInfo.InvariantCulture, "Commit: InternalImplementationFailure previous state BSN ({0}) > new state BSN ({1})", new object[2] { _store._storeBsn, _maxAllocatedBsnInThisUpdate });
						Log.WriteTag(23659727u, ComponentId.CommitBuffer, Log.Level.Critical, message);
						throw new ErrorExceptionTag(23659728u, ErrorValue.InternalImplementationFailure14, message);
					}
					_metrics.TheBxStoreMetrics.Updates++;
					_store._metrics.AddFrom(_metrics);
					_store.RaiseUpdateEvent(base.UpdatingAgent);
					bsnStart = _bsnStart;
					bsnFinish = _maxAllocatedBsnInThisUpdate;
					Zombie();
				}
			}
		}

		public override void UpdateSupplementalStoreObject(SupplementalStoreObject supplementalStoreObject)
		{
			_storeData.UpdateSupplementalStoreObject(supplementalStoreObject);
		}

		public override void Abort()
		{
			Zombie();
		}

		private void Zombie()
		{
			_store = null;
			_storeData = null;
		}
	}

	private class StoreData
	{
		private readonly Dictionary<BinaryId, BlobCollection> _puts;

		private readonly Dictionary<BinaryId, Atom> _infoUpdates;

		private readonly Dictionary<BinaryId, Dictionary<BinaryId, KeyValuePair<IndexValue, ulong>>> _indexUpdates;

		private readonly HashSet<BinaryId> _deletes;

		private IdCompressionInfo _idCompressionInfoUpdate;

		private readonly List<BlobTag> _blobTagOrdering;

		private readonly CommitBufferMetrics _metrics;

		private readonly HashSet<BinaryId> _commits;

		private readonly Dictionary<BinaryId, HashSet<BinaryId>> _indexCommits;

		private readonly Dictionary<Type, SupplementalStoreObject> _supplementalStoreObjects;

		public IEnumerable<KeyValuePair<BlobCollection, Atom>> PutBlobCollections
		{
			get
			{
				foreach (BlobCollection blobCollection in _puts.Values)
				{
					if (!_infoUpdates.TryGetValue(blobCollection.BlobCollectionId, out var blobCollectionInfo))
					{
						Log.WriteTag(23659729u, ComponentId.CommitBuffer, Log.Level.Critical, "InternalImplementationFailure blob collection cache and blob collection info cache are inconsistent");
						throw new ErrorExceptionTag(23659730u, ErrorValue.InternalImplementationFailure15, "InternalImplementationFailure blob collection cache and blob collection info cache are inconsistent");
					}
					yield return new KeyValuePair<BlobCollection, Atom>(blobCollection, blobCollectionInfo);
				}
			}
		}

		public IEnumerable<KeyValuePair<BinaryId, Atom>> PutBlobCollectionInfos => _infoUpdates.Where((KeyValuePair<BinaryId, Atom> pair) => !_puts.ContainsKey(pair.Key));

		public IEnumerable<BinaryId> Deletes => _deletes;

		public IEnumerable<BinaryId> Commits => _commits;

		public IEnumerable<KeyValuePair<BinaryId, HashSet<BinaryId>>> IndexEntryCommits => _indexCommits;

		public IDictionary<Type, SupplementalStoreObject> SupplementStoreObjects => _supplementalStoreObjects;

		public IdCompressionInfo IdCompressionInfoUpdate => _idCompressionInfoUpdate;

		public IEnumerable<KeyValuePair<BinaryId, Dictionary<BinaryId, KeyValuePair<IndexValue, ulong>>>> UpdatedIndexes => _indexUpdates;

		public IEnumerable<BlobTag> BlobTagOrdering => _blobTagOrdering;

		public StoreData()
		{
			_puts = new Dictionary<BinaryId, BlobCollection>();
			_infoUpdates = new Dictionary<BinaryId, Atom>();
			_indexUpdates = new Dictionary<BinaryId, Dictionary<BinaryId, KeyValuePair<IndexValue, ulong>>>();
			_deletes = new HashSet<BinaryId>();
			_commits = new HashSet<BinaryId>();
			_indexCommits = new Dictionary<BinaryId, HashSet<BinaryId>>();
			_supplementalStoreObjects = new Dictionary<Type, SupplementalStoreObject>();
			_blobTagOrdering = new List<BlobTag>();
			_metrics = new CommitBufferMetrics();
		}

		public void PutBlobCollection(BinaryId blobCollectionId, ImmutableList<Blob> blobs, BlobChangeFrequency changeFrequency, Atom blobCollectionInfo, bool updateExistingCollection = false)
		{
			BlobCollection value = new BlobCollection(blobCollectionId, blobs, changeFrequency, isCollectionIncomplete: false);
			_puts[blobCollectionId] = value;
			_infoUpdates[blobCollectionId] = blobCollectionInfo;
			checked
			{
				_metrics.TheBxStoreMetrics.WrittenBlobs++;
				_metrics.TheBxStoreMetrics.WrittenBlobBytes += ((IEnumerable<Blob>)blobs).Aggregate(0uL, (ulong acc, Blob blob) => acc + (ulong)blob.Data.Length);
			}
		}

		public void UpdateBlobCollectionInfo(BinaryId blobCollectionId, Atom blobCollectionInfo)
		{
			_infoUpdates[blobCollectionId] = blobCollectionInfo;
			checked
			{
				_metrics.TheBxStoreMetrics.WrittenBlobCollectionInfoEntries++;
			}
		}

		public void DeleteBlobCollection(IEnumerable<BinaryId> blobs)
		{
			foreach (BinaryId blob in blobs)
			{
				_deletes.Add(blob);
			}
			checked
			{
				_metrics.TheBxStoreMetrics.DeletedBlobs++;
			}
		}

		public void CommitMultiSessionUpdateBlob(BinaryId blobCollectionId)
		{
			_commits.Add(blobCollectionId);
			checked
			{
				_metrics.TheBxStoreMetrics.CommitedMultiSessionBlobs++;
			}
		}

		public void CommitMultiSessionIndexUpdate(BinaryId indexId, BinaryId key)
		{
			_indexCommits.GetAddIfNot(indexId).Add(key);
			checked
			{
				_metrics.TheBxStoreMetrics.CommitedMultiSessionIndexEntries++;
			}
		}

		public void UpdateSupplementalStoreObject(SupplementalStoreObject obj)
		{
			_supplementalStoreObjects[obj.GetType()] = obj;
		}

		public IndexEntry UpdateIndex(BinaryId indexId, BinaryId key, IndexValue value, ulong bsnToAssign)
		{
			checked
			{
				_metrics.TheBxStoreMetrics.WrittenIndexEntries++;
				Dictionary<BinaryId, KeyValuePair<IndexValue, ulong>> addIfNot = _indexUpdates.GetAddIfNot(indexId);
				addIfNot[key] = new KeyValuePair<IndexValue, ulong>(value, bsnToAssign);
				return new IndexEntry(key, value, bsnToAssign);
			}
		}

		public void SetBlobTagOrdering(IEnumerable<BlobTag> blobTagOrdering)
		{
			if (blobTagOrdering == null)
			{
				return;
			}
			if (_blobTagOrdering.Count > 0)
			{
				if (!_blobTagOrdering.SequenceEqual(blobTagOrdering))
				{
					throw new NotSupportedException("BxStoreCommitBuffer only supports a single blob tag ordering");
				}
			}
			else
			{
				_blobTagOrdering.AddRange(blobTagOrdering);
			}
		}

		public void CommitTo(StoreData storeData)
		{
			foreach (KeyValuePair<BinaryId, BlobCollection> put in _puts)
			{
				storeData._puts[put.Key] = put.Value;
				storeData._deletes.Remove(put.Key);
			}
			foreach (KeyValuePair<BinaryId, Atom> infoUpdate in _infoUpdates)
			{
				storeData._infoUpdates[infoUpdate.Key] = infoUpdate.Value;
			}
			foreach (KeyValuePair<BinaryId, Dictionary<BinaryId, KeyValuePair<IndexValue, ulong>>> indexUpdate in _indexUpdates)
			{
				BinaryId key = indexUpdate.Key;
				Dictionary<BinaryId, KeyValuePair<IndexValue, ulong>> value = indexUpdate.Value;
				foreach (KeyValuePair<BinaryId, KeyValuePair<IndexValue, ulong>> item in value)
				{
					storeData._indexUpdates.GetAddIfNot(key)[item.Key] = item.Value;
				}
			}
			foreach (BinaryId delete in _deletes)
			{
				storeData._puts.Remove(delete);
				storeData._infoUpdates.Remove(delete);
				storeData._deletes.Add(delete);
			}
			foreach (BinaryId commit in _commits)
			{
				storeData._commits.Add(commit);
			}
			foreach (KeyValuePair<BinaryId, HashSet<BinaryId>> indexCommit in _indexCommits)
			{
				HashSet<BinaryId> addIfNot = storeData._indexCommits.GetAddIfNot(indexCommit.Key);
				foreach (BinaryId item2 in indexCommit.Value)
				{
					addIfNot.Add(item2);
				}
			}
			foreach (KeyValuePair<Type, SupplementalStoreObject> supplementalStoreObject in _supplementalStoreObjects)
			{
				if (supplementalStoreObject.Value != null)
				{
					storeData._supplementalStoreObjects[supplementalStoreObject.Key] = supplementalStoreObject.Value;
				}
				else
				{
					storeData._supplementalStoreObjects.Remove(supplementalStoreObject.Key);
				}
			}
			if (_idCompressionInfoUpdate != null)
			{
				storeData._idCompressionInfoUpdate = _idCompressionInfoUpdate;
			}
			storeData.SetBlobTagOrdering(_blobTagOrdering);
		}

		public bool DoesOverridesBlobCollection(BinaryId blobCollectionId)
		{
			if (!_puts.ContainsKey(blobCollectionId))
			{
				return _deletes.Contains(blobCollectionId);
			}
			return true;
		}

		public bool BlobCollectionLookup(BinaryId blobCollectionId, out BlobCollection blobCollection)
		{
			if (_puts.TryGetValue(blobCollectionId, out blobCollection))
			{
				return true;
			}
			return _deletes.Contains(blobCollectionId);
		}

		public bool BlobCollectionInfoLookup(BinaryId blobCollectionId, out Atom blobCollectionInfo)
		{
			return _infoUpdates.TryGetValue(blobCollectionId, out blobCollectionInfo);
		}

		public bool IndexLookup(BinaryId indexId, BinaryId key, out IndexEntry indexEntry)
		{
			indexEntry = null;
			if (!_indexUpdates.TryGetValue(indexId, out var value))
			{
				return false;
			}
			if (!value.TryGetValue(key, out var value2))
			{
				return false;
			}
			indexEntry = new IndexEntry(key, value2.Key, value2.Value);
			return true;
		}

		public void SetIdCompressionInfo(IdCompressionInfo idCompressionInfo)
		{
			_idCompressionInfoUpdate = idCompressionInfo;
		}

		public Dictionary<BinaryId, KeyValuePair<IndexValue, ulong>> GetUpdatedIndex(BinaryId indexId)
		{
			if (!_indexUpdates.TryGetValue(indexId, out var value))
			{
				return null;
			}
			return value;
		}

		public IEnumerable<IndexEntry> GetIndexUpdates(BinaryId indexId)
		{
			if (!_indexUpdates.TryGetValue(indexId, out var value))
			{
				return Enumerable.Empty<IndexEntry>();
			}
			return from pair in value
				where !pair.Value.Key.IsNil
				select new IndexEntry(pair.Key, pair.Value.Key, pair.Value.Value);
		}

		public void WriteToLog()
		{
			if (!Log.IsEnabled(ComponentId.CommitBuffer, Log.Level.VerboseEx))
			{
				return;
			}
			using (new LogScope(ComponentId.CommitBuffer, Log.Level.Verbose, "Ids of updated/new blob collections"))
			{
				foreach (BinaryId item in PutBlobCollections.Select((KeyValuePair<BlobCollection, Atom> kv) => kv.Key.BlobCollectionId))
				{
					Log.WriteTag(23659731u, ComponentId.CommitBuffer, Log.Level.VerboseEx, item.ToString());
				}
			}
			using (new LogScope(ComponentId.CommitBuffer, Log.Level.Verbose, "Ids of deleted blob collections"))
			{
				foreach (BinaryId delete in _deletes)
				{
					Log.WriteTag(23659732u, ComponentId.CommitBuffer, Log.Level.VerboseEx, delete.ToString());
				}
			}
			using (new LogScope(ComponentId.CommitBuffer, Log.Level.Verbose, "Ids of updated blob collection infos"))
			{
				foreach (BinaryId item2 in PutBlobCollectionInfos.Select((KeyValuePair<BinaryId, Atom> kv) => kv.Key))
				{
					Log.WriteTag(23659733u, ComponentId.CommitBuffer, Log.Level.VerboseEx, item2.ToString());
				}
			}
			using (new LogScope(ComponentId.CommitBuffer, Log.Level.Verbose, "Ids of multi-session commits"))
			{
				foreach (BinaryId commit in Commits)
				{
					Log.WriteTag(23659734u, ComponentId.CommitBuffer, Log.Level.VerboseEx, commit.ToString());
				}
			}
			foreach (KeyValuePair<BinaryId, Dictionary<BinaryId, KeyValuePair<IndexValue, ulong>>> updatedIndex in UpdatedIndexes)
			{
				using (new LogScope(ComponentId.CommitBuffer, Log.Level.Verbose, "Index updates. IndexId={0}", updatedIndex.Key))
				{
					foreach (KeyValuePair<BinaryId, KeyValuePair<IndexValue, ulong>> item3 in updatedIndex.Value)
					{
						Log.WriteTag(23659735u, ComponentId.CommitBuffer, Log.Level.VerboseEx, "Key={0}", item3.Key);
					}
				}
			}
		}

		internal bool HasAnythingToCommit()
		{
			if (_puts.Any() || _infoUpdates.Any() || _indexUpdates.Any() || _deletes.Any() || _commits.Any() || _indexCommits.Any() || _idCompressionInfoUpdate != null || _supplementalStoreObjects.Any())
			{
				return true;
			}
			return false;
		}
	}

	private StoreData _storeData;

	private bool _exposeBaseMultiSessionState;

	private ulong _baseBsn;

	private ulong _baseMultiSessionBsn;

	private ulong _storeBsn;

	private ulong _multiSessionBsn;

	private readonly ReaderImpl _reader;

	private readonly BxStore _baseStore;

	private BxStoreMetrics _previousBaseStoreMetrics;

	private Update _baseUpdate;

	private readonly CommitBufferMetrics _metrics = new CommitBufferMetrics();

	public bool HasBufferedChanges => _baseUpdate != null;

	public override ArrayGuid UniqueId => _baseStore.UniqueId;

	public override BxStoreReader Reader => _reader;

	public override BxStoreMetrics Metrics => _metrics.TheBxStoreMetrics;

	public override BlobStore UnderlyingBlobStoreForTestsOnly => _baseStore.UnderlyingBlobStoreForTestsOnly;

	public override BxStoreVersionInfo? StoreVersionInfo => _baseStore.StoreVersionInfo;

	public override HostBlobStore UnderlyingHostBlobStore => _baseStore.UnderlyingHostBlobStore;

	public BxStoreCommitBuffer(BxStore baseStore, DisposalEscrow disposal)
	{
		_reader = new ReaderImpl(this);
		_baseStore = baseStore;
		_storeData = new StoreData();
		_metrics.MainStore = _baseStore.Metrics;
		GetBaseBsns();
	}

	public void Commit()
	{
		using (ComponentTracer.CreateWithDescriptionFormat(ComponentId.CommitBuffer, Log.Level.Verbose, "BxStoreCommitBuffer.Commit: Committing buffer store"))
		{
			if (_baseUpdate == null || !_storeData.HasAnythingToCommit())
			{
				if (_baseUpdate != null)
				{
					_baseUpdate.Abort();
				}
				Log.WriteTag(23659719u, ComponentId.CommitBuffer, Log.Level.Verbose, "Nothing to commit");
				return;
			}
			_storeData.WriteToLog();
			foreach (KeyValuePair<BlobCollection, Atom> putBlobCollection in _storeData.PutBlobCollections)
			{
				BlobCollection key = putBlobCollection.Key;
				Atom value = putBlobCollection.Value;
				_baseUpdate.PutBlobCollection(key.BlobCollectionId, key.Blobs, key.ChangeFrequency, value);
			}
			foreach (KeyValuePair<BinaryId, Atom> putBlobCollectionInfo in _storeData.PutBlobCollectionInfos)
			{
				_baseUpdate.UpdateBlobCollectionInfo(putBlobCollectionInfo.Key, putBlobCollectionInfo.Value);
			}
			_baseUpdate.DeleteBlobCollection(_storeData.Deletes);
			foreach (BinaryId commit in _storeData.Commits)
			{
				_baseUpdate.CommitMultiSessionUpdateBlob(commit);
			}
			foreach (KeyValuePair<BinaryId, HashSet<BinaryId>> indexEntryCommit in _storeData.IndexEntryCommits)
			{
				foreach (BinaryId item in indexEntryCommit.Value)
				{
					_baseUpdate.CommitMultiSessionIndexUpdate(indexEntryCommit.Key, item);
				}
			}
			foreach (KeyValuePair<BinaryId, Dictionary<BinaryId, KeyValuePair<IndexValue, ulong>>> updatedIndex in _storeData.UpdatedIndexes)
			{
				Dictionary<BinaryId, KeyValuePair<IndexValue, ulong>> value2 = updatedIndex.Value;
				foreach (KeyValuePair<BinaryId, KeyValuePair<IndexValue, ulong>> item2 in value2)
				{
					_baseUpdate.UpdateIndex(updatedIndex.Key, item2.Key, item2.Value.Key, item2.Value.Value);
				}
			}
			if (_storeData.IdCompressionInfoUpdate != null)
			{
				_baseUpdate.IdCompressionInfo = _storeData.IdCompressionInfoUpdate;
			}
			using (new LogScope(ComponentId.CommitBuffer, Log.Level.Verbose, "Committing changes to base"))
			{
				_baseUpdate.Commit(out var _, out var _, _storeData.BlobTagOrdering);
			}
			_baseUpdate = null;
			_storeData = new StoreData();
			GetBaseBsns();
		}
	}

	public void Clear()
	{
		throw new NotImplementedException();
	}

	public override Update CreateUpdate(StoreUpdateOptions options = null)
	{
		options = options ?? StoreUpdateOptions.Default;
		if (_baseUpdate == null)
		{
			_baseUpdate = _baseStore.CreateUpdate(options);
		}
		else
		{
			switch (_baseUpdate.TransactionContext)
			{
			case TransactionContext.Normal:
				if (options.TransactionContext != TransactionContext.Normal)
				{
					throw new InvalidOperationException();
				}
				break;
			case TransactionContext.MultiSession:
				if (options.TransactionContext != TransactionContext.MultiSession)
				{
					throw new InvalidOperationException();
				}
				break;
			case TransactionContext.FinalMultiSession:
				if (options.TransactionContext != TransactionContext.Normal)
				{
					throw new InvalidOperationException();
				}
				break;
			default:
				throw new InvalidOperationException();
			}
		}
		return new UpdateImpl(this, options);
	}

	public override BxStoreReader GetSnapshot()
	{
		return Reader;
	}

	public override void RefreshCoherentView()
	{
		throw new NotSupportedException();
	}

	private void GetBaseBsns()
	{
		_baseBsn = _baseStore.Reader.GetCurrentStoreBsn(TransactionContext.Normal);
		_baseMultiSessionBsn = (_baseStore.MultiSessionUpdatesSupported ? _baseStore.Reader.GetCurrentStoreBsn(TransactionContext.MultiSession) : _baseBsn);
		_storeBsn = _baseBsn;
		_multiSessionBsn = _baseMultiSessionBsn;
		if (_baseBsn > _baseMultiSessionBsn)
		{
			throw new InvalidOperationException("Base BSNs are invalid");
		}
	}
}
