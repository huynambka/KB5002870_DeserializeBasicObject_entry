using System;
using System.Collections.Generic;
using System.Linq;
using Cobalt.AllMetrics;
using Cobalt.Base;
using Cobalt.Base.Collections;

namespace Cobalt.BlobStorage;

public class BxStoreEmptyOverride : BxStore
{
	public class ReaderImpl : BxStoreReader
	{
		private readonly BxStoreEmptyOverride _store;

		public ReaderImpl(BxStoreEmptyOverride store)
		{
			_store = store;
		}

		public override void ExecuteQuery(IEnumerable<StoreQuery> queries, TransactionContext transactionContext = TransactionContext.Normal)
		{
			if (!_store._returnEmpty)
			{
				_store._baseStore.Reader.ExecuteQuery(queries);
				_store._metrics.AddFrom(_store._baseStore.Metrics);
				return;
			}
			Log.WriteTag(23659736u, ComponentId.BxStoreEmptyOverride, Log.Level.Verbose, "Executing {0} queries, returning empty state", queries.Count());
			checked
			{
				_store._metrics.Queries++;
				foreach (StoreQuery item in queries.WhereNotNull())
				{
					if (item is BlackBoxQuery || item is ExpectedAccessQuery)
					{
						_store._baseStore.Reader.ExecuteQuery(item);
					}
					else if (item is ApproxStoreSizeQuery)
					{
						((ApproxStoreSizeQuery)item).ApproxSize = 0L;
					}
					else if (item is IdCompressionInfoQuery)
					{
						IdCompressionInfoQuery idCompressionInfoQuery = item as IdCompressionInfoQuery;
						idCompressionInfoQuery.IdCompressionInfo = null;
					}
					else if (item is BlobCollectionQuery)
					{
						BlobCollectionQuery blobCollectionQuery = item as BlobCollectionQuery;
						_store._metrics.ReadBlobsNotFound++;
						blobCollectionQuery.QueriedBlobCollection = null;
					}
					else if (item is ChangesQuery)
					{
						ChangesQuery changesQuery = item as ChangesQuery;
						changesQuery.QueriedBlobCollections = new List<BlobCollection>(0);
						changesQuery.QueriedIndexChanges = new List<IndexEntry>(0);
						changesQuery.UpdatedBsn = GetCurrentStoreBsn(transactionContext);
						changesQuery.AreChangesIncomplete = false;
					}
					else if (item is IndexQuery)
					{
						IndexQuery indexQuery = item as IndexQuery;
						indexQuery.Entry = null;
					}
					else if (item is BlobCollectionInfoQuery)
					{
						BlobCollectionInfoQuery blobCollectionInfoQuery = item as BlobCollectionInfoQuery;
						blobCollectionInfoQuery.BlobCollectionInfo = null;
					}
					else
					{
						if (!(item is MultiSessionModificationsQuery))
						{
							throw new ArgumentException("Unknown query type to ExecuteQuery.");
						}
						MultiSessionModificationsQuery multiSessionModificationsQuery = item as MultiSessionModificationsQuery;
						multiSessionModificationsQuery.Keys = new BinaryId[0];
					}
				}
			}
		}

		public override ulong GetCurrentStoreBsn(TransactionContext transactionContext)
		{
			return _store._baseStore.Reader.GetCurrentStoreBsn(transactionContext);
		}

		public override IReadOnlyBxIndex GetIndex(BinaryId indexId)
		{
			throw new NotImplementedException();
		}
	}

	private readonly BxStore _baseStore;

	private bool _returnEmpty;

	private ReaderImpl _reader;

	private readonly BxStoreMetrics _metrics = new BxStoreMetrics();

	public override ArrayGuid UniqueId => _baseStore.UniqueId;

	public override BxStoreReader Reader => _reader;

	public override BxStoreMetrics Metrics => _metrics;

	public override BlobStore UnderlyingBlobStoreForTestsOnly => _baseStore.UnderlyingBlobStoreForTestsOnly;

	public override BxStoreVersionInfo? StoreVersionInfo => BxStoreVersionInfo.Current;

	public BxStoreEmptyOverride(BxStore baseStore)
	{
		_baseStore = baseStore;
		_returnEmpty = true;
		_reader = new ReaderImpl(this);
	}

	public override BxStoreReader GetSnapshot()
	{
		return _reader;
	}

	public override void RefreshCoherentView()
	{
	}

	public override Update CreateUpdate(StoreUpdateOptions options = null)
	{
		Update update = _baseStore.CreateUpdate(options);
		if (_returnEmpty)
		{
			update.DeleteAllExistingState();
		}
		update.CommitEvent += OnCommitted;
		return update;
	}

	private void OnCommitted(object sender, EventArgs e)
	{
		_returnEmpty = false;
		_metrics.AddFrom(_baseStore.Metrics);
	}
}
