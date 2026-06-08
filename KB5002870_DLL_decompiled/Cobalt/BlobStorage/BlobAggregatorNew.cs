using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Diagnostics;
using System.Globalization;
using System.Linq;
using Cobalt.AllMetrics;
using Cobalt.Base;
using Cobalt.Base.Collections;
using Cobalt.Base.IO;
using Cobalt.PerformanceTracing;
using Cobalt.Reflection;

namespace Cobalt.BlobStorage;

public class BlobAggregatorNew : BlobStore
{
	public abstract class HostBlobStoreQueryOperation
	{
		public abstract IEnumerable<HostBlobStoreCache.CacheFillRequest> EnumerateDrivenDoWork(HostBlobStoreCache cache);
	}

	public class BlobQueryOperation : HostBlobStoreQueryOperation
	{
		private readonly BlobQuery _query;

		public BlobQueryOperation(BlobQuery query, TransactionContext transactionContext)
		{
			if (query.BlobId.IsNil)
			{
				throw new ArgumentException("BlobQuery.BlobId cannot be nil");
			}
			if (query.QueriedBlob != null)
			{
				throw new ArgumentException("BlobQuery.QueriedBlob must be null");
			}
			if (query.StorageToken == 0)
			{
				if (transactionContext == TransactionContext.Normal)
				{
					query.StorageToken = 1uL;
				}
				else
				{
					query.StorageToken = 2uL;
				}
			}
			_query = query;
		}

		public override IEnumerable<HostBlobStoreCache.CacheFillRequest> EnumerateDrivenDoWork(HostBlobStoreCache cache)
		{
			AggregatorHostBlob hostBlob = cache.TryGetBlob(_query.StorageToken);
			if (hostBlob == null)
			{
				HostBlobStoreCache.CacheFillRequest cacheFillRequest = cache.CreateCacheFillRequest();
				cacheFillRequest.RequestBlob(_query.StorageToken);
				yield return cacheFillRequest;
				hostBlob = cache.TryGetBlob(_query.StorageToken);
				if (hostBlob == null)
				{
					throw new ShipAssertFailedException();
				}
			}
			AggregatorBlob blob = default(AggregatorBlob);
			if (hostBlob.BlobDictionary.TryGetValue(_query.BlobId, ref blob))
			{
				_query.QueriedBlob = blob;
			}
			else
			{
				_query.QueriedBlob = null;
			}
		}
	}

	public class GetBlobsByStorageTokenOperation : HostBlobStoreQueryOperation
	{
		private readonly GetBlobsByStorageToken _query;

		public GetBlobsByStorageTokenOperation(GetBlobsByStorageToken query, TransactionContext transactionContext)
		{
			if (query.StorageToken == 0)
			{
				if (transactionContext == TransactionContext.Normal)
				{
					query.StorageToken = 1uL;
				}
				else
				{
					query.StorageToken = 2uL;
				}
			}
			_query = query;
		}

		public override IEnumerable<HostBlobStoreCache.CacheFillRequest> EnumerateDrivenDoWork(HostBlobStoreCache cache)
		{
			AggregatorHostBlob hostBlob = cache.TryGetBlob(_query.StorageToken);
			if (hostBlob == null)
			{
				HostBlobStoreCache.CacheFillRequest cacheFillRequest = cache.CreateCacheFillRequest();
				cacheFillRequest.RequestBlob(_query.StorageToken);
				yield return cacheFillRequest;
				hostBlob = cache.TryGetBlob(_query.StorageToken);
				if (hostBlob == null)
				{
					throw new ShipAssertFailedException();
				}
			}
			if (_query.OfBlobType.HasValue)
			{
				_query.QueriedBlobs = hostBlob.Blobs.Where((AggregatorBlob x) => x.Properties.Type == _query.OfBlobType).Cast<Blob>().ToArray();
			}
			else
			{
				_query.QueriedBlobs = hostBlob.Blobs.Cast<Blob>().ToArray();
			}
		}
	}

	public class ChangesQueryOperation : HostBlobStoreQueryOperation
	{
		private readonly ChangesQuery _query;

		private readonly TransactionContext _transactionContext;

		private readonly BlobAggregatorMetrics _metrics;

		public ChangesQueryOperation(ChangesQuery query, TransactionContext transactionContext, BlobAggregatorMetrics metrics)
		{
			_query = query;
			_transactionContext = transactionContext;
			_metrics = metrics;
		}

		public override IEnumerable<HostBlobStoreCache.CacheFillRequest> EnumerateDrivenDoWork(HostBlobStoreCache cache)
		{
			List<Blob> queriedBlobs = new List<Blob>();
			ulong quotaRemaining = (ulong)(((long?)_query.BlobBytesQuota) ?? (-1L));
			bool areChangesIncomplete = false;
			ulong updatedWaterline = _query.WaterlineBsn;
			bool hostHasMoreChanges = true;
			checked
			{
				while (hostHasMoreChanges && (quotaRemaining != 0 || !queriedBlobs.Any()))
				{
					HostBlobStore.ChangesQuery hostChangesQuery = new HostBlobStore.ChangesQuery
					{
						WaterlineBsn = updatedWaterline,
						ExcludeFilter = _query.ExcludeFilter,
						BlobBytesQuota = quotaRemaining,
						IncludeMultiSessionUpdateHostBlobs = (_transactionContext != TransactionContext.Normal)
					};
					HostBlobStoreCache.CacheFillRequest cacheFillRequest = cache.CreateCacheFillRequest();
					cacheFillRequest.AddQuery(hostChangesQuery);
					cacheFillRequest.RequestBlob(1uL);
					if (_transactionContext != TransactionContext.Normal)
					{
						cacheFillRequest.RequestBlob(2uL);
					}
					yield return cacheFillRequest;
					hostHasMoreChanges = hostChangesQuery.AreChangesIncomplete;
					areChangesIncomplete = hostHasMoreChanges;
					IEnumerable<HostBlobStore.Blob> filterExternalQueriedBlobs = hostChangesQuery.QueriedBlobs.Where((HostBlobStore.Blob b) => b.HostBlobId < 51 || b.HostBlobId > 99);
					List<AggregatorHostBlob> changeQueriedHostBlobs = filterExternalQueriedBlobs.Select((HostBlobStore.Blob x) => cache.GetBlobExpect(x.HostBlobId)).ToList();
					changeQueriedHostBlobs.AddRange(((IEnumerable<AggregatorHostBlob>)cache.GetRootHostBlob(_transactionContext).Embedded).Where((AggregatorHostBlob x) => x.Bsn <= hostChangesQuery.NewWaterlineBsn));
					changeQueriedHostBlobs.Sort((AggregatorHostBlob x, AggregatorHostBlob y) => x.Bsn.CompareTo(y.Bsn));
					foreach (AggregatorHostBlob item in changeQueriedHostBlobs)
					{
						if (item.Bsn > hostChangesQuery.NewWaterlineBsn)
						{
							string message = string.Format(CultureInfo.InvariantCulture, "InternalImplementationFailure queried blob BSN {0} > updated waterline {1}", new object[2] { item.Bsn, hostChangesQuery.NewWaterlineBsn });
							Log.WriteTag(36975634u, ComponentId.BlobAggregator, Log.Level.Critical, message);
							throw new ErrorExceptionTag(36975635u, ErrorValue.InternalImplementationFailure1, message);
						}
						ulong num = item.Blobs.Aggregate(0uL, (ulong acc, AggregatorBlob blob) => acc + (ulong)blob.Data.Length);
						if (num > quotaRemaining)
						{
							quotaRemaining = 0uL;
							if (queriedBlobs.Any())
							{
								areChangesIncomplete = true;
								break;
							}
						}
						else
						{
							quotaRemaining -= num;
						}
						foreach (AggregatorBlob blob in item.Blobs)
						{
							queriedBlobs.Add(blob);
							_metrics.TheBlobStoreMetrics.ChangeQueriedBlobs++;
							_metrics.TheBlobStoreMetrics.ChangeQueriedBlobBytes += (ulong)blob.Data.Length;
						}
						updatedWaterline = Math.Max(updatedWaterline, item.Bsn);
					}
				}
				_query.QueriedBlobs = queriedBlobs;
				_query.NewWaterlineBsn = updatedWaterline;
				_query.AreChangesIncomplete = areChangesIncomplete;
			}
		}
	}

	public class SupplementalStorageObjectQueryOperation : HostBlobStoreQueryOperation
	{
		private readonly TransactionContext _transactionContext;

		private readonly SupplementalStorageObjectQuery _query;

		public SupplementalStorageObjectQueryOperation(TransactionContext transactionContext, SupplementalStorageObjectQuery query)
		{
			_transactionContext = transactionContext;
			_query = query;
		}

		public override IEnumerable<HostBlobStoreCache.CacheFillRequest> EnumerateDrivenDoWork(HostBlobStoreCache cache)
		{
			AggregatorRootHostBlob root = cache.TryGetRootHostBlob(_transactionContext);
			if (root == null)
			{
				HostBlobStoreCache.CacheFillRequest cacheFillRequest = cache.CreateCacheFillRequest();
				cacheFillRequest.RequestRootBlob(_transactionContext);
				yield return cacheFillRequest;
				root = cache.TryGetRootHostBlob(_transactionContext);
				if (root == null)
				{
					throw new ShipAssertFailedException();
				}
			}
			_query.Object = ((IEnumerable<SupplementalStoreObject>)root.SupplementalStoreObjects).FirstOrDefault((SupplementalStoreObject x) => x.GetType() == _query.ObjectType);
		}
	}

	public class IdCompressionInfoQueryOperation : HostBlobStoreQueryOperation
	{
		private readonly TransactionContext _transactionContext;

		private readonly IdCompressionInfoQuery _query;

		public IdCompressionInfoQueryOperation(TransactionContext transactionContext, IdCompressionInfoQuery query)
		{
			_transactionContext = transactionContext;
			_query = query;
		}

		public override IEnumerable<HostBlobStoreCache.CacheFillRequest> EnumerateDrivenDoWork(HostBlobStoreCache cache)
		{
			AggregatorRootHostBlob root = cache.TryGetRootHostBlob(_transactionContext);
			if (root == null)
			{
				HostBlobStoreCache.CacheFillRequest cacheFillRequest = cache.CreateCacheFillRequest();
				cacheFillRequest.RequestRootBlob(_transactionContext);
				yield return cacheFillRequest;
				root = cache.TryGetRootHostBlob(_transactionContext);
				if (root == null)
				{
					throw new ShipAssertFailedException();
				}
			}
			_query.IdCompressionInfo = root.IdCompressionInfo;
		}
	}

	public class BlackBoxQueryOperation : HostBlobStoreQueryOperation
	{
		private readonly TransactionContext _transactionContext;

		private readonly BlackBoxQuery _query;

		public BlackBoxQueryOperation(TransactionContext transactionContext, BlackBoxQuery query)
		{
			_transactionContext = transactionContext;
			_query = query;
		}

		public override IEnumerable<HostBlobStoreCache.CacheFillRequest> EnumerateDrivenDoWork(HostBlobStoreCache cache)
		{
			AggregatorRootHostBlob root = cache.TryGetRootHostBlob(_transactionContext);
			if (root == null)
			{
				HostBlobStoreCache.CacheFillRequest cacheFillRequest = cache.CreateCacheFillRequest();
				cacheFillRequest.RequestRootBlob(_transactionContext);
				yield return cacheFillRequest;
				root = cache.TryGetRootHostBlob(_transactionContext);
				if (root == null)
				{
					throw new ShipAssertFailedException();
				}
			}
			_query.BlackBox = root.BlackBox;
		}
	}

	public class ExpectedAccessQueryOperation : HostBlobStoreQueryOperation
	{
		private readonly ExpectedAccessQuery _query;

		public ExpectedAccessQueryOperation(ExpectedAccessQuery query)
		{
			_query = query;
		}

		public override IEnumerable<HostBlobStoreCache.CacheFillRequest> EnumerateDrivenDoWork(HostBlobStoreCache cache)
		{
			HostBlobStore.ExpectedAccessQuery query = new HostBlobStore.ExpectedAccessQuery();
			HostBlobStoreCache.CacheFillRequest cacheFillRequest = cache.CreateCacheFillRequest();
			cacheFillRequest.AddQuery(query);
			yield return cacheFillRequest;
			_query.ExpectedStoreAccess = query.ExpectedAccess;
		}
	}

	public class ApproxStoreSizeQueryOperation : HostBlobStoreQueryOperation
	{
		private readonly ApproxStoreSizeQuery _query;

		public ApproxStoreSizeQueryOperation(ApproxStoreSizeQuery query)
		{
			_query = query;
		}

		public override IEnumerable<HostBlobStoreCache.CacheFillRequest> EnumerateDrivenDoWork(HostBlobStoreCache cache)
		{
			HostBlobStore.ApproxStoreSizeQuery query = new HostBlobStore.ApproxStoreSizeQuery();
			HostBlobStoreCache.CacheFillRequest cacheFillRequest = cache.CreateCacheFillRequest();
			cacheFillRequest.AddQuery(query);
			yield return cacheFillRequest;
			_query.ApproxSize = query.ApproxSize;
		}
	}

	private sealed class UpdateImpl : Update
	{
		private BlobAggregatorNew _aggregator;

		private HostBlobStore.Update _hostBlobStoreUpdate;

		private Dictionary<BlobGrouping, BlobGroupingPacker> _packers;

		private BlobGroupingPacker _rootPacker;

		private HashSet<ulong> _pendingHostBlobDeletes = new HashSet<ulong>();

		private HashSet<ulong> _hostBlobsChangingCommitType = new HashSet<ulong>();

		private bool _deleteAllExistingState;

		private IdCompressionInfo _idCompressionInfo;

		private bool _idCompressionInfoUpdated;

		private Dictionary<Type, SupplementalStoreObject> _supplementalStoreObjects = new Dictionary<Type, SupplementalStoreObject>();

		private BlobList<AggregatorBlob> _updatedBlobsList = new BlobList<AggregatorBlob>();

		private HashSet<BlobIdAndStorageToken> _pendingDeletes = new HashSet<BlobIdAndStorageToken>();

		private HashSet<BlobIdAndStorageToken> _commitPendingMultiSessionUpdateBlobs = new HashSet<BlobIdAndStorageToken>();

		private readonly BlobAggregatorMetrics _metrics = new BlobAggregatorMetrics();

		private readonly Stopwatch _updateStopwatch;

		private BlackBox.Builder _blackBoxBuilder;

		public override ulong StartBsn => _hostBlobStoreUpdate.IdAllocator.StartingStoreBsn;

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

		public override BlackBoxWriter BlackBoxWriter => _blackBoxBuilder;

		private HostBlobStore HostBlobStore => _aggregator._hostBlobStore;

		private ulong RootHostBlobIdForThisUpdate
		{
			get
			{
				if (base.TransactionContext != TransactionContext.MultiSession)
				{
					return 1uL;
				}
				return 2uL;
			}
		}

		private ulong WriteCorrelationId => _aggregator.GetCurrentStoreBsn(base.TransactionContext);

		public UpdateImpl(BlobAggregatorNew aggregator, StoreUpdateOptions options)
			: base(aggregator, options)
		{
			using (ComponentTracer.Create(ComponentId.BlobAggregator, Log.Level.Verbose, ".ctor", "d:\\dbs\\el\\zlt\\dev\\cobalt\\CobaltCore\\BlobStorage\\BlobAggregatorNew.cs", 724))
			{
				_aggregator = aggregator;
				if (base.TransactionContext != TransactionContext.Normal && !HostBlobStore.MultiSessionUpdatesSupported)
				{
					throw new ErrorExceptionTag(23861120u, ErrorValue.MultiSessionNotSupported);
				}
				_updateStopwatch = Stopwatch.StartNew();
				_blackBoxBuilder = new BlackBox.Builder(_aggregator.GetBlackBox(base.TransactionContext));
				_packers = _aggregator._blobGroupings.ToDictionary((BlobGrouping x) => x, (BlobGrouping x) => new BlobGroupingPacker(x));
				_rootPacker = _packers.Values.Single((BlobGroupingPacker x) => x.BlobGrouping.IsRootBlobGrouping);
				_hostBlobStoreUpdate = HostBlobStore.CreateUpdate(base.Options);
				_idCompressionInfo = _aggregator.GetIdCompressionInfo(base.TransactionContext);
			}
		}

		public override Blob PutBlob(BlobId blobId, Atom data, BlobProperties properties = null, ulong storageTokenIfExisting = 0uL, ulong bsnToAssign = 0uL)
		{
			properties = properties ?? BlobProperties.Default;
			if (data == null || data.Length == 0)
			{
				throw new ArgumentException("Cannot update a blob with a or empty null data stream");
			}
			if (_updatedBlobsList.Contains(blobId))
			{
				throw new InvalidOperationException("Cannot update a blob that has already been updated as part of this transaction");
			}
			if (_pendingDeletes.Any((BlobIdAndStorageToken x) => x.BlobId == blobId))
			{
				throw new ArgumentException("Cannot update a blob that has been deleted as part of this transaction");
			}
			if (_commitPendingMultiSessionUpdateBlobs.Any((BlobIdAndStorageToken x) => x.BlobId == blobId))
			{
				throw new ArgumentException("Cannot update blob that has commit type changed as part of this transaction.");
			}
			if (!properties.StoreInRoot && base.TransactionContext == TransactionContext.MultiSession && storageTokenIfExisting != 0)
			{
				throw new ArgumentException("Cannot update blob in a multi-session transaction");
			}
			if (bsnToAssign == 0)
			{
				bsnToAssign = AllocateBsn();
			}
			AggregatorBlob aggregatorBlob = new AggregatorBlob(storageToken: (!properties.StoreInRoot) ? ulong.MaxValue : RootHostBlobIdForThisUpdate, blobId: blobId, bsn: bsnToAssign, data: data, properties: properties, writeCorrelationId: WriteCorrelationId, fromMultiSessionUpdate: base.TransactionContext != TransactionContext.Normal);
			BlobGrouping key = _aggregator._blobGroupings.Get(aggregatorBlob);
			BlobGroupingPacker blobGroupingPacker = _packers[key];
			blobGroupingPacker.AddNewBlob(aggregatorBlob);
			if (storageTokenIfExisting != 0)
			{
				DeleteBlobs(new BlobIdAndStorageToken[1]
				{
					new BlobIdAndStorageToken(blobId, storageTokenIfExisting)
				});
			}
			_updatedBlobsList.Add(aggregatorBlob);
			if (storageTokenIfExisting != 0)
			{
				MetricCollector.NumericIncrement("BlobAggregator.ContainedBlobsUpdated");
				MetricCollector.NumericAdd("BlobAggregator.ContainedBlobsBytesUpdated", aggregatorBlob.EstimatedSize);
			}
			else
			{
				MetricCollector.NumericIncrement("BlobAggregator.ContainedBlobsAdded");
				MetricCollector.NumericAdd("BlobAggregator.ContainedBlobsBytesAdded", aggregatorBlob.EstimatedSize);
			}
			checked
			{
				_metrics.TheBlobStoreMetrics.WrittenBlobs++;
				_metrics.TheBlobStoreMetrics.WrittenBlobBytes += (ulong)aggregatorBlob.Data.Length;
				Log.WriteTag(23863561u, ComponentId.BlobAggregator, Log.Level.VerboseEx, "Update.UpdateBlob: BlobId={0}", aggregatorBlob.BlobId);
				return aggregatorBlob;
			}
		}

		public override void DeleteBlobs(IEnumerable<BlobIdAndStorageToken> blobs)
		{
			checked
			{
				foreach (BlobIdAndStorageToken blob in blobs)
				{
					if (_updatedBlobsList.Contains(blob.BlobId))
					{
						throw new ArgumentException("Cannot delete a blob that has been updated as part of this transaction");
					}
					_pendingDeletes.Add(blob.EnsureStorageTokenCorrectForRoot(RootHostBlobIdForThisUpdate));
					Log.WriteTag(23863562u, ComponentId.BlobAggregator, Log.Level.VerboseEx, "Update.DeleteBlob: {0}", blob);
					_metrics.TheBlobStoreMetrics.DeletedBlobs++;
				}
			}
		}

		public override void CommitMultiSessionUpdateBlob(IEnumerable<BlobIdAndStorageToken> blobs)
		{
			if (base.TransactionContext != TransactionContext.FinalMultiSession)
			{
				throw new InvalidOperationException("Multi session update blobs can be commited only during final multi session transaction.");
			}
			foreach (BlobIdAndStorageToken blobIdAndStorageToken in blobs)
			{
				if (_updatedBlobsList.Contains(blobIdAndStorageToken.BlobId))
				{
					throw new ArgumentException("Cannot update a blob that has been added as part of this transaction.");
				}
				if (_pendingDeletes.Any((BlobIdAndStorageToken x) => x.BlobId == blobIdAndStorageToken.BlobId))
				{
					throw new ArgumentException("Cannot update a blob that has been deleted as part of this transaction.");
				}
				Log.WriteTag(23863563u, ComponentId.BlobAggregator, Log.Level.VerboseEx, "Update.CommitMultiSessionUpdateBlob: {0}", blobIdAndStorageToken);
				_commitPendingMultiSessionUpdateBlobs.Add(blobIdAndStorageToken);
			}
		}

		public override void DeleteAllExistingState()
		{
			if (base.TransactionContext == TransactionContext.MultiSession)
			{
				throw new InvalidOperationException("Cannot delete in a multi-session transaction");
			}
			Log.WriteTag(23863564u, ComponentId.BlobAggregator, Log.Level.VerboseEx, "Update.DeleteAllExistingState");
			_deleteAllExistingState = true;
		}

		public override ulong AllocateBsn()
		{
			return _hostBlobStoreUpdate.IdAllocator.AllocateBsn();
		}

		public override void UpdateSupplementalStoreObject(SupplementalStoreObject supplementalStoreObject)
		{
			_supplementalStoreObjects[supplementalStoreObject.GetType()] = supplementalStoreObject;
		}

		public override FinalizeUpdateResults FinalizeBlobGrouping(BlobGrouping blobGrouping, IEnumerable<BlobTag> blobOrdering = null, IDictionary<ulong, IList<BlobId>> hostBlobMap = null)
		{
			//IL_0154: Unknown result type (might be due to invalid IL or missing references)
			//IL_0159: Unknown result type (might be due to invalid IL or missing references)
			checked
			{
				using (ComponentTracer.Create(ComponentId.BlobAggregator, Log.Level.Verbose, "FinalizeBlobGrouping", "d:\\dbs\\el\\zlt\\dev\\cobalt\\CobaltCore\\BlobStorage\\BlobAggregatorNew.cs", 921))
				{
					if (blobGrouping == null)
					{
						throw new ArgumentNullException("blobGrouping");
					}
					if (!_packers.TryGetValue(blobGrouping, out var value))
					{
						throw new ArgumentOutOfRangeException();
					}
					if (value.HasPacked)
					{
						throw new InvalidOperationException("BlobGrouping has already been finalized");
					}
					if (value == _rootPacker && _packers.Any((KeyValuePair<BlobGrouping, BlobGroupingPacker> x) => !x.Value.HasPacked && x.Value != _rootPacker))
					{
						throw new InvalidOperationException("The root BlobGrouping must be finalized last");
					}
					if (base.TransactionContext != TransactionContext.FinalMultiSession && _commitPendingMultiSessionUpdateBlobs.Any())
					{
						throw new InvalidOperationException("Only multi-session update supports changing blobs commit state.");
					}
					_ = base.TransactionContext;
					_ = 2;
					bool isNewFile = false;
					if (HostBlobStore.SupportedQueries.HasFlag(HostBlobStore.SupportedQueriesFlags.BackingFileExistsQuery))
					{
						HostBlobStore.BackingFileExistsQuery backingFileExistsQuery = new HostBlobStore.BackingFileExistsQuery();
						HostBlobStore.ExecuteQuery(backingFileExistsQuery);
						if (!backingFileExistsQuery.Exists)
						{
							isNewFile = true;
						}
					}
					AggregatorRootHostBlob rootHostBlob = _aggregator._hostBlobStoreCache.GetRootHostBlob(base.TransactionContext);
					if (!_deleteAllExistingState)
					{
						IDictionary<ulong, ISet<BlobId>> storageTokenToDeleteBlobs = BlobIdAndStorageToken.GetStorageTokenToDeleteBlobs(_pendingDeletes);
						if (!storageTokenToDeleteBlobs.ContainsKey(RootHostBlobIdForThisUpdate))
						{
							storageTokenToDeleteBlobs.Add(RootHostBlobIdForThisUpdate, new HashSet<BlobId>());
						}
						Enumerator<AggregatorHostBlob> enumerator = rootHostBlob.Embedded.GetEnumerator();
						try
						{
							while (enumerator.MoveNext())
							{
								AggregatorHostBlob current = enumerator.Current;
								if (!storageTokenToDeleteBlobs.ContainsKey(current.HostBlobId))
								{
									storageTokenToDeleteBlobs.Add(current.HostBlobId, new HashSet<BlobId>());
								}
							}
						}
						finally
						{
							((IDisposable)enumerator/*cast due to .constrained prefix*/).Dispose();
						}
						if (storageTokenToDeleteBlobs.Keys.Any())
						{
							using (ComponentTracer.CreateWithDescriptionFormat(ComponentId.BlobAggregator, Log.Level.VerboseEx, "Caching host blobs containing deletes"))
							{
								Log.WriteCollection(ComponentId.BlobAggregator, Log.Level.VerboseEx, "HostBlobIds", storageTokenToDeleteBlobs.Keys);
								_aggregator._hostBlobStoreCache.EnsureBlobsCached(storageTokenToDeleteBlobs.Keys, base.TransactionContext);
							}
						}
						foreach (KeyValuePair<ulong, ISet<BlobId>> item in storageTokenToDeleteBlobs)
						{
							ulong key = item.Key;
							ISet<BlobId> value2 = item.Value;
							AggregatorHostBlob aggregatorHostBlob = _aggregator._hostBlobStoreCache.TryGetBlob(key);
							if (aggregatorHostBlob == null)
							{
								throw new ShipAssertFailedException();
							}
							if (aggregatorHostBlob.CommitType == BlobCommitType.MultiSessionUpdateBlob && base.TransactionContext != TransactionContext.MultiSession)
							{
								continue;
							}
							if (aggregatorHostBlob.WasInferredFromNotExist)
							{
								if (((IEnumerable<KeyValuePair<BlobId, AggregatorBlob>>)aggregatorHostBlob.BlobDictionary).Any())
								{
									throw new ShipAssertFailedException();
								}
								continue;
							}
							foreach (AggregatorBlob blob in aggregatorHostBlob.Blobs)
							{
								if (blobGrouping.Contains(blob))
								{
									if (value2.Contains(blob.BlobId))
									{
										MetricCollector.NumericIncrement("BlobAggregator.ContainedBlobsDeleted");
										MetricCollector.NumericAdd("BlobAggregator.ContainedBlobsBytesDeleted", blob.EstimatedSize);
										_aggregator._metrics.TheBlobStoreMetrics.DeletedBlobs++;
									}
									else if (!_updatedBlobsList.Contains(blob.BlobId))
									{
										value.AddExistingBlob(blob);
										MetricCollector.NumericIncrement("BlobAggregator.ContainedBlobsRewritten");
										MetricCollector.NumericAdd("BlobAggregator.ContainedBlobsBytesRewritten", blob.EstimatedSize);
									}
								}
							}
							if (!IsRootHostBlob(key) && !aggregatorHostBlob.WasInferredFromNotExist)
							{
								_pendingHostBlobDeletes.Add(key);
							}
						}
					}
					value.PackBlobs(() => _hostBlobStoreUpdate.IdAllocator.AllocateHostBlobId(), base.TransactionContext, new BlobGroupingPacker.PackingSettings(_aggregator.Config, _hostBlobStoreUpdate.GetTargetBlobSize(BlobChangeFrequency.Frequent, isNewFile), WriteCorrelationId, rootHostBlob.VersionInfo.InitialPackingVersion, _hostBlobStoreUpdate.IsExceedingHostBlobTargetSizeFatal), blobOrdering);
					return new FinalizeUpdateResults(value.GetResultantStorageTokens());
				}
			}
		}

		protected override void OnCommit(out ulong bsnStart, out ulong bsnFinish)
		{
			//IL_054b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0550: Unknown result type (might be due to invalid IL or missing references)
			checked
			{
				using (ComponentTracer.Create(ComponentId.BlobAggregator, Log.Level.Verbose, "OnCommit", "d:\\dbs\\el\\zlt\\dev\\cobalt\\CobaltCore\\BlobStorage\\BlobAggregatorNew.cs", 1077))
				{
					using (new PushGlobalGuidTable(IdCompressionInfo))
					{
						BlobGrouping[] array = (from x in _packers
							where !x.Value.HasPacked && x.Value != _rootPacker
							select x.Value.BlobGrouping).ToArray();
						foreach (BlobGrouping blobGrouping in array)
						{
							FinalizeBlobGrouping(blobGrouping);
						}
						if (!_rootPacker.HasPacked)
						{
							FinalizeBlobGrouping(_rootPacker.BlobGrouping);
						}
						if (_packers.Any((KeyValuePair<BlobGrouping, BlobGroupingPacker> x) => !x.Value.HasPacked))
						{
							throw new InvalidOperationException("All BlobGroupings must have been finalized");
						}
						AggregatorRootHostBlob.RootBuilder rootBuilder = (AggregatorRootHostBlob.RootBuilder)_rootPacker.GetBuilder(RootHostBlobIdForThisUpdate);
						rootBuilder.IdCompressionInfo = _idCompressionInfo;
						if (_idCompressionInfoUpdated)
						{
							Log.WriteTag(23861124u, ComponentId.BlobAggregator, Log.Level.VerboseEx, "Wrote new id compression info");
						}
						List<AggregatorHostBlob> list = new List<AggregatorHostBlob>();
						foreach (AggregatorHostBlob.Builder item in _packers.Values.SelectMany((BlobGroupingPacker x) => from y in x.GetBuilders()
							where !IsRootHostBlob(y.HostBlobId)
							select y))
						{
							list.Add(item.FinishBuild(_hostBlobStoreUpdate.IdAllocator.AllocateBsn()));
						}
						bool singleBlobMode = false;
						ulong num2 = ((!_aggregator.Config.PackBasedOnDataSizesOnly) ? list.Aggregate(0uL, (ulong acc, AggregatorHostBlob x) => acc + x.TotalEstimatedStoredBlobSize) : list.Aggregate(0uL, (ulong acc, AggregatorHostBlob x) => acc + x.TotalBlobSize));
						if (rootBuilder.CurrentSize + num2 < rootBuilder.TargetSize)
						{
							rootBuilder.Embedded.AddRange((IEnumerable<AggregatorHostBlob>)list);
							list.Clear();
							singleBlobMode = true;
						}
						foreach (AggregatorHostBlob item2 in list)
						{
							item2.SerializeToUpdate(_hostBlobStoreUpdate);
						}
						StoreMap storeMap = _aggregator.GetStoreMap((base.TransactionContext != TransactionContext.FinalMultiSession) ? base.TransactionContext : TransactionContext.Normal);
						if (!object.ReferenceEquals(storeMap, StoreMap.Empty) || _aggregator.GetRoot(base.TransactionContext).WasInferredFromNotExist)
						{
							StoreMap.Builder builder = new StoreMap.Builder(_deleteAllExistingState ? StoreMap.Empty : storeMap);
							foreach (AggregatorHostBlob item3 in list)
							{
								builder.AddBlobAdded(item3.HostBlobId);
							}
							foreach (ulong pendingHostBlobDelete in _pendingHostBlobDeletes)
							{
								builder.AddBlobDeleted(pendingHostBlobDelete);
							}
							foreach (ulong item4 in _hostBlobsChangingCommitType)
							{
								builder.AddBlobAdded(item4);
							}
							rootBuilder.StoreMap = builder.Finish();
						}
						BlackBoxBlobAggregatorCommitRecord blackBoxBlobAggregatorCommitRecord = new BlackBoxBlobAggregatorCommitRecord();
						blackBoxBlobAggregatorCommitRecord.AggregatorUpdateDuration = _updateStopwatch.Elapsed;
						blackBoxBlobAggregatorCommitRecord.BsnStart = _hostBlobStoreUpdate.IdAllocator.StartingStoreBsn;
						blackBoxBlobAggregatorCommitRecord.TransactionContext = _hostBlobStoreUpdate.TransactionContext;
						blackBoxBlobAggregatorCommitRecord.CountOfBlobsWritten = (ulong)list.Count + 1;
						blackBoxBlobAggregatorCommitRecord.CountOfBlobsCommitted = (ulong)_hostBlobsChangingCommitType.Count;
						blackBoxBlobAggregatorCommitRecord.CountOfBlobsDeleted = (ulong)_pendingHostBlobDeletes.Count;
						blackBoxBlobAggregatorCommitRecord.BlobsWritten = new List<ulong>(list.Select((AggregatorHostBlob x) => x.HostBlobId).Concat(rootBuilder.HostBlobId.AsEnumerable()));
						blackBoxBlobAggregatorCommitRecord.BlobsCommitted = new List<ulong>(_hostBlobsChangingCommitType);
						blackBoxBlobAggregatorCommitRecord.BlobsDeleted = new List<ulong>(_pendingHostBlobDeletes);
						blackBoxBlobAggregatorCommitRecord.SingleBlobMode = singleBlobMode;
						blackBoxBlobAggregatorCommitRecord.DeleteAllExistingState = _deleteAllExistingState;
						blackBoxBlobAggregatorCommitRecord.TargetBlobSize = _hostBlobStoreUpdate.GetTargetBlobSize(BlobChangeFrequency.Unknown);
						blackBoxBlobAggregatorCommitRecord.BuildNumber = BuildNumber.GetAssemblyBuildNumber(GetType().Assembly);
						BlackBoxBlobAggregatorCommitRecord record = blackBoxBlobAggregatorCommitRecord;
						BlackBoxWriter.AddRecord(record);
						rootBuilder.BlackBox = (_aggregator.Config.DisableBlackBox ? _aggregator.GetBlackBox(base.TransactionContext) : _blackBoxBuilder.Finish());
						_blackBoxBuilder = null;
						foreach (SupplementalStoreObject value in _supplementalStoreObjects.Values)
						{
							if (value != null)
							{
								rootBuilder.SupplementalStoreObjects[value.GetType()] = value;
							}
						}
						Enumerator<SupplementalStoreObject> enumerator7 = _aggregator.GetRoot(base.TransactionContext).SupplementalStoreObjects.GetEnumerator();
						try
						{
							while (enumerator7.MoveNext())
							{
								SupplementalStoreObject current7 = enumerator7.Current;
								if (current7 != null && !_supplementalStoreObjects.ContainsKey(current7.GetType()))
								{
									rootBuilder.SupplementalStoreObjects[current7.GetType()] = current7;
								}
							}
						}
						finally
						{
							((IDisposable)enumerator7/*cast due to .constrained prefix*/).Dispose();
						}
						AggregatorHostBlob aggregatorHostBlob = rootBuilder.FinishBuild(_hostBlobStoreUpdate.IdAllocator.AllocateBsn());
						list.Add(aggregatorHostBlob);
						aggregatorHostBlob.SerializeToUpdate(_hostBlobStoreUpdate);
						rootBuilder = null;
						if (_deleteAllExistingState)
						{
							_hostBlobStoreUpdate.DeleteAllExistingState();
						}
						else
						{
							Log.WriteCollection(ComponentId.BlobAggregator, Log.Level.VerboseEx, "DeleteBlob", _pendingHostBlobDeletes);
							foreach (ulong pendingHostBlobDelete2 in _pendingHostBlobDeletes)
							{
								if (!IsRootHostBlob(pendingHostBlobDelete2))
								{
									_hostBlobStoreUpdate.DeleteBlob(pendingHostBlobDelete2);
								}
							}
						}
						Log.WriteCollection(ComponentId.BlobAggregator, Log.Level.VerboseEx, "CommitMultiSessionUpdateBlob", _hostBlobsChangingCommitType);
						foreach (ulong item5 in _hostBlobsChangingCommitType)
						{
							_hostBlobStoreUpdate.CommitMultiSessionUpdateBlob(item5);
						}
						using (ComponentTracer.CreateWithDescriptionFormat(ComponentId.BlobAggregator, Log.Level.Verbose, "Commit HostBlobStore update"))
						{
							_hostBlobStoreUpdate.Commit(out bsnStart, out bsnFinish);
						}
						foreach (AggregatorHostBlob item6 in list)
						{
							_aggregator._hostBlobStoreCache.AddBlob(item6, allowUpdate: true);
						}
						foreach (ulong pendingHostBlobDelete3 in _pendingHostBlobDeletes)
						{
							_aggregator._hostBlobStoreCache.RemoveBlob(pendingHostBlobDelete3);
						}
						_metrics.TheBlobStoreMetrics.Updates++;
						_aggregator._metrics.AddFrom(_metrics);
						_aggregator._blobStoreCache = new BlobCache();
						Zombie();
					}
				}
			}
		}

		public override void Abort()
		{
			_hostBlobStoreUpdate.Abort();
			Zombie();
		}

		private void Zombie()
		{
			_aggregator = null;
			_hostBlobStoreUpdate = null;
			_packers = null;
			_rootPacker = null;
			_pendingHostBlobDeletes = null;
			_hostBlobsChangingCommitType = null;
			_updatedBlobsList = null;
			_pendingDeletes = null;
			_commitPendingMultiSessionUpdateBlobs = null;
		}
	}

	public class BlobGroupingPacker
	{
		public class PackingSettings
		{
			public ulong TargetBlobSize { get; private set; }

			public ulong WriteCorrelationId { get; private set; }

			public AggregatorPackingVersion InitialPackingVersion { get; private set; }

			public ulong FlushGenerationNumber { get; private set; }

			public bool IsExceedingHostBlobTargetSizeFatal { get; private set; }

			public bool PackBasedOnDataSizesOnly { get; private set; }

			public PackingSettings(BlobAggregatorConfig config, ulong targetBlobSize, ulong writeCorrelationId, AggregatorPackingVersion initialPackingVersion, bool isExceedingHostBlobTargetSizeFatal)
			{
				TargetBlobSize = targetBlobSize;
				WriteCorrelationId = writeCorrelationId;
				InitialPackingVersion = initialPackingVersion;
				FlushGenerationNumber = config.FlushGenerationNumber;
				IsExceedingHostBlobTargetSizeFatal = isExceedingHostBlobTargetSizeFatal;
				PackBasedOnDataSizesOnly = config.PackBasedOnDataSizesOnly;
			}
		}

		private class SortedSmallToLargeBuilderList
		{
			private class HostBlobBuilderSizeComparer : IComparer<AggregatorHostBlob.Builder>
			{
				public static readonly IComparer<AggregatorHostBlob.Builder> Singleton = new HostBlobBuilderSizeComparer();

				public int Compare(AggregatorHostBlob.Builder x, AggregatorHostBlob.Builder y)
				{
					if (x.CurrentSize < y.CurrentSize)
					{
						return -1;
					}
					if (x.CurrentSize > y.CurrentSize)
					{
						return 1;
					}
					return 0;
				}
			}

			private readonly PackingSettings _packingSettings;

			private AggregatorHostBlob.Builder _rootBuilder;

			private readonly List<AggregatorHostBlob.Builder> _availableBuilders;

			private readonly List<AggregatorHostBlob.Builder> _fulllBuilders;

			public IEnumerable<AggregatorHostBlob.Builder> Builders
			{
				get
				{
					if (_rootBuilder != null)
					{
						return _rootBuilder.AsEnumerable().Concat(_fulllBuilders).Concat(_availableBuilders);
					}
					return _fulllBuilders.Concat(_availableBuilders);
				}
			}

			public SortedSmallToLargeBuilderList(PackingSettings packingSettings)
			{
				_packingSettings = packingSettings;
				_availableBuilders = new List<AggregatorHostBlob.Builder>();
				_fulllBuilders = new List<AggregatorHostBlob.Builder>();
			}

			public AggregatorHostBlob.Builder FindBuilder(AggregatorBlob blob)
			{
				if (blob.Properties.StoreInRoot)
				{
					return _rootBuilder;
				}
				checked
				{
					ulong blobSize = (_packingSettings.PackBasedOnDataSizesOnly ? ((ulong)blob.Data.Length) : ((ulong)blob.Data.Length + 40));
					if (blobSize > _packingSettings.TargetBlobSize)
					{
						return null;
					}
					if (_availableBuilders.Count == 0)
					{
						return null;
					}
					return _availableBuilders.LastOrDefault((AggregatorHostBlob.Builder x) => x.CurrentSize + blobSize <= _packingSettings.TargetBlobSize);
				}
			}

			public void MoveCurrentBuildersToFull()
			{
				_fulllBuilders.AddRange(_availableBuilders);
				_availableBuilders.Clear();
			}

			public void InsertOrUpdateBuilder(AggregatorHostBlob.Builder builder)
			{
				if (IsRootHostBlob(builder.HostBlobId))
				{
					_rootBuilder = builder;
					return;
				}
				_availableBuilders.Remove(builder);
				if (builder.CurrentSize >= _packingSettings.TargetBlobSize)
				{
					_fulllBuilders.Add(builder);
					return;
				}
				int num = _availableBuilders.BinarySearch(builder, HostBlobBuilderSizeComparer.Singleton);
				if (num < 0)
				{
					_availableBuilders.Insert(~num, builder);
				}
				else
				{
					_availableBuilders.Insert(num, builder);
				}
			}

			[Conditional("DEBUG")]
			private void AssertInvariants()
			{
				if (_availableBuilders.Count >= 10)
				{
					return;
				}
				foreach (AggregatorHostBlob.Builder availableBuilder in _availableBuilders)
				{
					_ = availableBuilder.CurrentSize;
				}
			}
		}

		private readonly BlobList<AggregatorBlob> _newBlobs;

		private readonly BlobList<AggregatorBlob> _existingBlobs;

		private List<AggregatorHostBlob.Builder> _builders;

		public BlobGrouping BlobGrouping { get; private set; }

		public bool HasPacked { get; private set; }

		public BlobGroupingPacker(BlobGrouping blobGrouping)
		{
			BlobGrouping = blobGrouping;
			_newBlobs = new BlobList<AggregatorBlob>();
			_existingBlobs = new BlobList<AggregatorBlob>();
		}

		public void AddNewBlob(AggregatorBlob blob)
		{
			if (!BlobGrouping.Contains(blob))
			{
				throw new ArgumentOutOfRangeException("blob", "Blob must be in this packer's BlobGrouping");
			}
			if (HasPacked)
			{
				throw new InvalidOperationException("Packer has already packed");
			}
			_newBlobs.Add(blob);
		}

		public void AddExistingBlob(AggregatorBlob blob)
		{
			if (!BlobGrouping.Contains(blob))
			{
				throw new ArgumentOutOfRangeException("blob", "Blob must be in this packer's BlobGrouping");
			}
			if (HasPacked)
			{
				throw new InvalidOperationException("Packer has already packed");
			}
			_existingBlobs.Add(blob);
		}

		public AggregatorHostBlob.Builder GetBuilder(ulong id)
		{
			if (!HasPacked)
			{
				throw new InvalidOperationException();
			}
			AggregatorHostBlob.Builder builder = GetBuilders().FirstOrDefault((AggregatorHostBlob.Builder x) => x.HostBlobId == id);
			if (builder == null)
			{
				throw new ArgumentOutOfRangeException();
			}
			return builder;
		}

		public IEnumerable<AggregatorHostBlob.Builder> GetBuilders()
		{
			if (!HasPacked)
			{
				throw new InvalidOperationException();
			}
			return _builders;
		}

		public IDictionary<BlobId, ulong> GetResultantStorageTokens()
		{
			if (!HasPacked)
			{
				throw new InvalidOperationException();
			}
			return _builders.SelectMany((AggregatorHostBlob.Builder x) => x.Blobs).ToDictionary((AggregatorBlob y) => y.BlobId, (AggregatorBlob y) => y.StorageToken);
		}

		public void PackBlobs(Func<ulong> hostBlobIdAlloc, TransactionContext transactionContext, PackingSettings packingSettings, IEnumerable<BlobTag> blobOrdering)
		{
			//IL_01a6: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ab: Unknown result type (might be due to invalid IL or missing references)
			using (ComponentTracer.Create(ComponentId.BlobAggregator, Log.Level.VerboseEx, "PackBlobs", "d:\\dbs\\el\\zlt\\dev\\cobalt\\CobaltCore\\BlobStorage\\BlobAggregatorNew.cs", 1469))
			{
				if (HasPacked)
				{
					throw new InvalidOperationException("Packer has already packed");
				}
				IEnumerable<AggregatorBlob> sorted = _newBlobs.GetSorted();
				IEnumerable<AggregatorBlob> sorted2 = _existingBlobs.GetSorted();
				Log.WriteTag(23861125u, ComponentId.BlobAggregator, Log.Level.Verbose, "Packing '{0}' blob grouping", BlobGrouping);
				Log.WriteCollection(ComponentId.BlobAggregator, Log.Level.VerboseEx, "New/updated blobs to be added", sorted, (AggregatorBlob x) => x.ToString(includeStorageToken: false), ignoreEmpty: true);
				Log.WriteCollection(ComponentId.BlobAggregator, Log.Level.VerboseEx, "Existing blobs to be re-written", sorted2, null, ignoreEmpty: true);
				List<AggregatorHostBlob.Builder> list = new List<AggregatorHostBlob.Builder>();
				List<AggregatorBlob> list2 = new List<AggregatorBlob>(_newBlobs.NonAggregatableBlobs.Concat(sorted2.Where((AggregatorBlob blob) => blob.Properties.NonAggregatable)));
				list2.Sort((AggregatorBlob a, AggregatorBlob b) => a.Bsn.CompareTo(b.Bsn));
				foreach (AggregatorBlob item2 in list2)
				{
					if (!BlobGrouping.Contains(item2))
					{
						throw new ShipAssertFailedException("BlobGrouping failure");
					}
					AggregatorHostBlob.Builder builder = new AggregatorHostBlob.Builder(hostBlobIdAlloc(), transactionContext, packingSettings);
					builder.WriteCorrelationId = packingSettings.WriteCorrelationId;
					AggregatorHostBlob.Builder builder2 = builder;
					builder2.UpdateBlob(item2);
					list.Add(builder2);
				}
				foreach (BlobTag item3 in GetBlobOrdering(sorted2, sorted, blobOrdering))
				{
					Enumerator<BlobChangeFrequency> enumerator3 = EnumValues<BlobChangeFrequency>.Values.GetEnumerator();
					while (enumerator3.MoveNext())
					{
						BlobChangeFrequency current3 = enumerator3.Current;
						BlobTag tagCopy = item3;
						BlobChangeFrequency changeFrequencyCopy = current3;
						IEnumerable<AggregatorBlob> existingBlobs = sorted2.Where((AggregatorBlob x) => x.Properties.Tag == tagCopy && x.Properties.ChangeFrequency == changeFrequencyCopy && !x.Properties.NonAggregatable);
						IEnumerable<AggregatorBlob> newBlobs = sorted.Where((AggregatorBlob x) => x.Properties.Tag == tagCopy && x.Properties.ChangeFrequency == changeFrequencyCopy && !x.Properties.NonAggregatable);
						IList<AggregatorHostBlob.Builder> list3 = PackBlobs(existingBlobs, newBlobs, hostBlobIdAlloc, transactionContext, packingSettings);
						if (list3 != null)
						{
							list.AddRange(list3);
						}
					}
				}
				if (BlobGrouping.IsRootBlobGrouping && !list.Any((AggregatorHostBlob.Builder x) => IsRootHostBlob(x.HostBlobId)))
				{
					AggregatorRootHostBlob.RootBuilder item = new AggregatorRootHostBlob.RootBuilder((ulong)((transactionContext == TransactionContext.MultiSession) ? 2 : 1), transactionContext, packingSettings);
					list.Add(item);
				}
				if (Log.IsEnabled(ComponentId.BlobAggregator, Log.Level.VerboseEx))
				{
					foreach (AggregatorHostBlob.Builder item4 in list)
					{
						Log.WriteCollection(ComponentId.BlobAggregator, Log.Level.VerboseEx, $"Packing for HostBlobId={item4.HostBlobId}", item4.Blobs);
					}
				}
				_builders = new List<AggregatorHostBlob.Builder>();
				_builders.AddRange(list);
				HasPacked = true;
			}
		}

		private static IList<AggregatorHostBlob.Builder> PackBlobs(IEnumerable<AggregatorBlob> existingBlobs, IEnumerable<AggregatorBlob> newBlobs, Func<ulong> hostBlobIdAlloc, TransactionContext transactionContext, PackingSettings packingSettings)
		{
			ulong num = (packingSettings.PackBasedOnDataSizesOnly ? existingBlobs.TotalBlobsSize() : existingBlobs.TotalEstimatedBlobsSize());
			ulong num2 = (packingSettings.PackBasedOnDataSizesOnly ? newBlobs.TotalBlobsSize() : newBlobs.TotalEstimatedBlobsSize());
			Dictionary<uint, SortedSmallToLargeBuilderList> dictionary = new Dictionary<uint, SortedSmallToLargeBuilderList>();
			checked
			{
				if (num + num2 <= packingSettings.TargetBlobSize)
				{
					IOrderedEnumerable<AggregatorBlob> blobs = from x in existingBlobs.Concat(newBlobs)
						orderby x.Data.Length descending
						select x;
					PackBlobs(dictionary, blobs, hostBlobIdAlloc, transactionContext, packingSettings);
				}
				else
				{
					if (existingBlobs.Any())
					{
						PackBlobs(dictionary, existingBlobs, hostBlobIdAlloc, transactionContext, packingSettings);
					}
					foreach (SortedSmallToLargeBuilderList value in dictionary.Values)
					{
						value.MoveCurrentBuildersToFull();
					}
					if (newBlobs.Any())
					{
						PackBlobs(dictionary, newBlobs, hostBlobIdAlloc, transactionContext, packingSettings);
					}
				}
				List<AggregatorHostBlob.Builder> list = new List<AggregatorHostBlob.Builder>();
				if (dictionary.Count > 0)
				{
					List<AggregatorHostBlob.Builder> list2 = new List<AggregatorHostBlob.Builder>(dictionary.Values.SelectMany((SortedSmallToLargeBuilderList x) => x.Builders));
					list2.Sort((AggregatorHostBlob.Builder b1, AggregatorHostBlob.Builder b2) => b1.CurrentSize.CompareTo(b2.CurrentSize));
					int num3 = 0;
					int num4 = list2.Count - 1;
					while (num3 != num4)
					{
						if (list2[num3].CurrentSize + list2[num4].CurrentSize <= packingSettings.TargetBlobSize)
						{
							foreach (AggregatorBlob blob in list2[num3].Blobs)
							{
								list2[num4].UpdateBlob(blob);
							}
							list2[num3] = null;
							num3++;
						}
						else
						{
							num4--;
						}
					}
					for (int num5 = num3; num5 < list2.Count; num5++)
					{
						list.Add(list2[num5]);
					}
				}
				return list;
			}
		}

		private static void PackBlobs(Dictionary<uint, SortedSmallToLargeBuilderList> builders, IEnumerable<AggregatorBlob> blobs, Func<ulong> hostBlobIdAlloc, TransactionContext transactionContext, PackingSettings packingSettings)
		{
			int num = 0;
			foreach (AggregatorBlob blob in blobs)
			{
				num = checked(num + 1);
				SortedSmallToLargeBuilderList addIfNot = ((IDictionary<uint, SortedSmallToLargeBuilderList>)builders).GetAddIfNot(blob.Properties.LocalityId, (Func<SortedSmallToLargeBuilderList>)(() => new SortedSmallToLargeBuilderList(packingSettings)));
				AggregatorHostBlob.Builder builder = addIfNot.FindBuilder(blob);
				if (builder == null)
				{
					builder = ((!blob.Properties.StoreInRoot) ? new AggregatorHostBlob.Builder(hostBlobIdAlloc(), transactionContext, packingSettings) : new AggregatorRootHostBlob.RootBuilder((ulong)((transactionContext == TransactionContext.MultiSession) ? 2 : 1), transactionContext, packingSettings));
				}
				builder.UpdateBlob(blob);
				addIfNot.InsertOrUpdateBuilder(builder);
			}
		}

		private static IEnumerable<BlobTag> GetBlobOrdering(IEnumerable<Blob> existingBlobs, IEnumerable<Blob> newBlobs, IEnumerable<BlobTag> blobOrdering)
		{
			IEnumerable<BlobTag> second = existingBlobs.Select((Blob blob) => blob.Properties.Tag);
			IEnumerable<BlobTag> first = newBlobs.Select((Blob blob) => blob.Properties.Tag);
			List<BlobTag> list = first.Union(second).ToList();
			if (blobOrdering == null)
			{
				blobOrdering = list;
			}
			else
			{
				if (list.Any((BlobTag tag) => !blobOrdering.Contains(tag)))
				{
					throw new InvalidOperationException("Tag ordering must include all tags in the update.");
				}
				blobOrdering = blobOrdering.Where(list.Contains);
			}
			return blobOrdering;
		}
	}

	public class HostBlobStoreWrapper : HostBlobStore
	{
		private readonly HostBlobStore _baseStore;

		private readonly ulong _flushGenerationNumber;

		private bool _checkedFlushGenerationNumber;

		private bool _overrideWithEmpty;

		private bool _passThroughToBase;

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
				if (_passThroughToBase)
				{
					return _baseStore.SupportedQueries;
				}
				return SupportedQueriesFlags.BlobQuery | SupportedQueriesFlags.ChangesQuery | SupportedQueriesFlags.BackingFileExistsQuery;
			}
		}

		public override HostBlobStoreIds HostBlobStoreIds => _baseStore.HostBlobStoreIds;

		public override bool MultiSessionUpdatesSupported => _baseStore.MultiSessionUpdatesSupported;

		public HostBlobStoreWrapper(HostBlobStore baseStore, ulong flushGenerationNumber)
		{
			_baseStore = baseStore;
			_flushGenerationNumber = flushGenerationNumber;
		}

		public void SetObservedFlushGenerationNumber(ulong observedFlushGenerationNumber)
		{
			if (_flushGenerationNumber > observedFlushGenerationNumber)
			{
				_overrideWithEmpty = true;
			}
			else
			{
				_passThroughToBase = true;
			}
			_checkedFlushGenerationNumber = true;
		}

		public override void ExecuteQuery(IEnumerable<StoreQuery> queries)
		{
			if (_passThroughToBase)
			{
				_baseStore.ExecuteQuery(queries);
				_metrics.AddFrom(_baseStore.GetMetrics());
				return;
			}
			if (_overrideWithEmpty)
			{
				CompleteWithEmpty(queries);
				return;
			}
			_baseStore.ExecuteQuery(queries);
			if (_checkedFlushGenerationNumber)
			{
				return;
			}
			BlobQuery blobQuery = queries.OfType<BlobQuery>().FirstOrDefault((BlobQuery x) => x.HostBlobId == 1);
			if (blobQuery != null)
			{
				ulong num = ((blobQuery.QueriedBlob != null) ? AggregatorRootHostBlob.GetFlushGenerationNumber(blobQuery.QueriedBlob) : 0);
				if (_flushGenerationNumber > num)
				{
					CompleteWithEmpty(queries);
					_overrideWithEmpty = true;
				}
				else
				{
					_passThroughToBase = true;
				}
				_checkedFlushGenerationNumber = true;
			}
		}

		private void CompleteWithEmpty(IEnumerable<StoreQuery> queries)
		{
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
					throw new ArgumentException("Unknown query type to ExecuteQuery.");
				}
			}
		}

		public override Update CreateUpdate(StoreUpdateOptions options = null, IHostBlobStoreIdAllocator idAllocator = null)
		{
			Update update = _baseStore.CreateUpdate(options, idAllocator);
			update.BeforeCommitEvent += OnBeforeCommitted;
			update.AfterCommitEvent += OnUpdateCommitted;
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

		private void OnBeforeCommitted(object sender, EventArgs e)
		{
			if (!_checkedFlushGenerationNumber)
			{
				throw new InvalidOperationException("An update can only be created once the root blob has been read");
			}
			if (_overrideWithEmpty)
			{
				((Update)sender).DeleteAllExistingState();
			}
		}

		private void OnUpdateCommitted(object sender, EventArgs e)
		{
			_passThroughToBase = true;
			_metrics.AddFrom(_baseStore.GetMetrics());
		}
	}

	public const ulong RootHostBlobId = 1uL;

	public const ulong RootMultiSessionHostBlobId = 2uL;

	public const ulong MinHostBlobIdReservedExternally = 51uL;

	public const ulong MaxHostBlobIdReservedExternally = 99uL;

	private readonly HostBlobStore _hostBlobStore;

	private BlobGroupings _blobGroupings;

	private bool _customGroupingsSet;

	private HostBlobStoreCache _hostBlobStoreCache;

	private BlobCache _blobStoreCache;

	private readonly BlobAggregatorMetrics _metrics = new BlobAggregatorMetrics();

	public BlobAggregatorConfig Config { get; private set; }

	public override ArrayGuid UniqueId => _hostBlobStore.UniqueId;

	public override BlobCache Cache => _blobStoreCache;

	public override IdCompressionInfo IdCompressionInfo
	{
		get
		{
			throw new NotSupportedException();
		}
	}

	public override AggregatorVersionInfo? VersionInfo => _hostBlobStoreCache.TryGetRootHostBlob(TransactionContext.Normal)?.VersionInfo;

	public override BlobStoreMetrics Metrics => _metrics.TheBlobStoreMetrics;

	public override HostBlobStore UnderlyingHostBlobStore => _hostBlobStore;

	public BlobAggregatorMetrics TheBlobAggregatorMetrics => _metrics;

	static BlobAggregatorNew()
	{
		TypeFactory<CobaltBaseTypeFactory>.Register();
		TypeFactory<CobaltCoreTypeFactory>.Register();
	}

	public BlobAggregatorNew(HostBlobStore hostBlobStore, BlobAggregatorConfig config = null, HostBlobStore.Blob preSeededRootBlob = null, ulong? flushGenerationNumber = null)
	{
		config = config ?? BlobAggregatorConfig.Default;
		if (flushGenerationNumber.HasValue)
		{
			config = new BlobAggregatorConfig(config, false, false, false, flushGenerationNumber);
		}
		HostBlobStoreWrapper hostBlobStoreWrapper = null;
		hostBlobStoreWrapper = (HostBlobStoreWrapper)(_hostBlobStore = new HostBlobStoreWrapper(hostBlobStore, config.FlushGenerationNumber));
		_hostBlobStoreCache = new HostBlobStoreCache(_hostBlobStore);
		_blobStoreCache = new BlobCache();
		_metrics.BackingStore = _hostBlobStore.GetMetrics();
		Config = config ?? BlobAggregatorConfig.Default;
		_blobGroupings = new BlobGroupings(BlobGrouping.RootGrouping, BlobGrouping.NonRootGrouping);
		if (preSeededRootBlob != null)
		{
			if (preSeededRootBlob.HostBlobId != 1)
			{
				throw new ArgumentException("You can only seed the root blob");
			}
			ulong flushGenerationNumber2 = AggregatorRootHostBlob.GetFlushGenerationNumber(preSeededRootBlob);
			if (!flushGenerationNumber.HasValue || flushGenerationNumber.Value <= flushGenerationNumber2)
			{
				_hostBlobStoreCache.AddBlob(AggregatorRootHostBlob.LoadExistingRoot(preSeededRootBlob), allowUpdate: false);
			}
			hostBlobStoreWrapper?.SetObservedFlushGenerationNumber(flushGenerationNumber2);
		}
	}

	public void ConfigureAsMrtStoreHackForO15()
	{
		Config = new BlobAggregatorConfig(neverCombineGroupings: true, packBasedOnDataSizesOnly: false, Config.DisableBlackBox, 0uL);
	}

	protected override void ExecuteQuery(IEnumerable<StoreQuery> queries, TransactionContext transactionContext = TransactionContext.Normal)
	{
		string message = null;
		if (Log.IsEnabled(ComponentId.BlobAggregator, Log.Level.VerboseEx))
		{
			int num = queries.Count();
			message = string.Format("ExecuteQuery: {0}{1}", string.Join(", ", queries.Select((StoreQuery x) => x.GetType().Name).Take(8)), (num > 8) ? "(truncated)" : "");
		}
		checked
		{
			using (ComponentTracer.Create(ComponentId.BlobAggregator, new VerbosityMessage(Log.Level.VerboseEx, message), "ExecuteQuery", "d:\\dbs\\el\\zlt\\dev\\cobalt\\CobaltCore\\BlobStorage\\BlobAggregatorNew.cs", 119))
			{
				List<HostBlobStoreQueryOperation> list = new List<HostBlobStoreQueryOperation>();
				foreach (StoreQuery item in queries.WhereNotNull())
				{
					_metrics.TheBlobStoreMetrics.Queries++;
					if (item is BlobQuery)
					{
						list.Add(new BlobQueryOperation((BlobQuery)item, transactionContext));
						continue;
					}
					if (item is GetBlobsByStorageToken)
					{
						list.Add(new GetBlobsByStorageTokenOperation((GetBlobsByStorageToken)item, transactionContext));
						continue;
					}
					if (item is ChangesQuery)
					{
						list.Add(new ChangesQueryOperation((ChangesQuery)item, transactionContext, _metrics));
						continue;
					}
					if (item is SupplementalStorageObjectQuery)
					{
						list.Add(new SupplementalStorageObjectQueryOperation(transactionContext, (SupplementalStorageObjectQuery)item));
						continue;
					}
					if (item is IdCompressionInfoQuery)
					{
						list.Add(new IdCompressionInfoQueryOperation(transactionContext, (IdCompressionInfoQuery)item));
						continue;
					}
					if (item is BlackBoxQuery)
					{
						list.Add(new BlackBoxQueryOperation(transactionContext, (BlackBoxQuery)item));
						continue;
					}
					if (item is ExpectedAccessQuery)
					{
						list.Add(new ExpectedAccessQueryOperation((ExpectedAccessQuery)item));
						continue;
					}
					if (item is ApproxStoreSizeQuery)
					{
						list.Add(new ApproxStoreSizeQueryOperation((ApproxStoreSizeQuery)item));
						continue;
					}
					throw new ArgumentException("Unknown query");
				}
				ExecuteQueries(list);
				_blobStoreCache.CacheQueryResults(queries);
			}
		}
	}

	public override Update CreateUpdate(StoreUpdateOptions options = null)
	{
		return new UpdateImpl(this, options);
	}

	protected override ulong GetCurrentStoreBsn(TransactionContext transactionContext)
	{
		return _hostBlobStore.GetCurrentStoreBsn(transactionContext);
	}

	public override StoreReader GetSnapshot()
	{
		return new ReaderImpl(this);
	}

	public override void RefreshCoherentView()
	{
		_hostBlobStoreCache = new HostBlobStoreCache(_hostBlobStore);
		_blobStoreCache = new BlobCache();
	}

	public override bool IsBlobCached(ulong storageToken)
	{
		return _hostBlobStoreCache.ContainsBlob(storageToken);
	}

	public override void SetBlobGroupings(BlobGroupings blobGroupings)
	{
		if (_customGroupingsSet)
		{
			throw new InvalidOperationException();
		}
		_blobGroupings = blobGroupings;
		_customGroupingsSet = true;
	}

	public void ExecuteQueries(IEnumerable<HostBlobStoreQueryOperation> operations)
	{
		List<Tuple<HostBlobStoreQueryOperation, IEnumerator<HostBlobStoreCache.CacheFillRequest>>> list = new List<Tuple<HostBlobStoreQueryOperation, IEnumerator<HostBlobStoreCache.CacheFillRequest>>>();
		foreach (HostBlobStoreQueryOperation operation in operations)
		{
			IEnumerator<HostBlobStoreCache.CacheFillRequest> enumerator2 = operation.EnumerateDrivenDoWork(_hostBlobStoreCache).GetEnumerator();
			list.Add(new Tuple<HostBlobStoreQueryOperation, IEnumerator<HostBlobStoreCache.CacheFillRequest>>(operation, enumerator2));
		}
		while (true)
		{
			HashSet<HostBlobStoreQueryOperation> finishedOperations = new HashSet<HostBlobStoreQueryOperation>(ReferenceEqualityComparer.Instance);
			List<HostBlobStoreCache.CacheFillRequest> list2 = new List<HostBlobStoreCache.CacheFillRequest>();
			foreach (Tuple<HostBlobStoreQueryOperation, IEnumerator<HostBlobStoreCache.CacheFillRequest>> item3 in list)
			{
				HostBlobStoreQueryOperation item = item3.Item1;
				IEnumerator<HostBlobStoreCache.CacheFillRequest> item2 = item3.Item2;
				if (!item2.MoveNext())
				{
					finishedOperations.Add(item);
					continue;
				}
				HostBlobStoreCache.CacheFillRequest current3 = item2.Current;
				if (!current3.HasRequests)
				{
					throw new ShipAssertFailedException("Operation claimed it needed more blobs, but did not request any");
				}
				list2.Add(current3);
			}
			list.Remove((Tuple<HostBlobStoreQueryOperation, IEnumerator<HostBlobStoreCache.CacheFillRequest>> x) => finishedOperations.Contains(x.Item1));
			if (list.Count == 0)
			{
				break;
			}
			_hostBlobStoreCache.Fill(TransactionContext.Normal, list2);
		}
	}

	private AggregatorRootHostBlob GetRoot(TransactionContext transactionContext)
	{
		return _hostBlobStoreCache.GetRootHostBlob(transactionContext);
	}

	private IdCompressionInfo GetIdCompressionInfo(TransactionContext transactionContext)
	{
		return GetRoot(transactionContext).IdCompressionInfo;
	}

	private BlackBox GetBlackBox(TransactionContext transactionContext)
	{
		return GetRoot(transactionContext).BlackBox;
	}

	private StoreMap GetStoreMap(TransactionContext transactionContext)
	{
		return GetRoot(transactionContext).StoreMap ?? StoreMap.Empty;
	}

	internal static bool IsRootHostBlob(ulong hostBlobId)
	{
		return hostBlobId switch
		{
			2uL => !HostServices.Current.BlobAggregatorMultiSessionRootAllocatedForUserBlobs, 
			1uL => true, 
			_ => false, 
		};
	}

	internal static ulong GetRootHostBlobId(TransactionContext transactionContext)
	{
		if (transactionContext != TransactionContext.Normal)
		{
			if (HostServices.Current.BlobAggregatorMultiSessionRootAllocatedForUserBlobs)
			{
				throw new InvalidOperationException("BlobAggregatorMultiSessionRootAllocatedForUserBlobs is incompatible with multi-session transaction context");
			}
			return 2uL;
		}
		return 1uL;
	}

	internal static ulong GetRootHostBlobId(BlobCommitType blobCommitType)
	{
		switch (blobCommitType)
		{
		case BlobCommitType.CommittedBlob:
			return 1uL;
		case BlobCommitType.MultiSessionUpdateBlob:
			if (HostServices.Current.BlobAggregatorMultiSessionRootAllocatedForUserBlobs)
			{
				throw new InvalidOperationException("BlobAggregatorMultiSessionRootAllocatedForUserBlobs is incompatible with multi-session transaction context");
			}
			return 2uL;
		default:
			throw new MissingCodeException();
		}
	}
}
