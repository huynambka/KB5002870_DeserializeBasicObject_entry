using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.Linq;
using Cobalt.AllMetrics;
using Cobalt.Base;
using Cobalt.Base.Collections;
using Cobalt.Base.IO;
using Cobalt.PerformanceTracing;

namespace Cobalt.BlobStorage;

public class BlobAggregator : BlobStore
{
	private sealed class UpdateImpl : Update
	{
		private BlobAggregator _aggregator;

		private HostBlobStoreUpdateManager _hostBlobStoreUpdateManager;

		private bool _haveFinalizedUpdate;

		private IdCompressionInfo _idCompressionInfo;

		private bool _idCompressionInfoUpdated;

		private UpdatedBlobsList _updatedBlobsList = new UpdatedBlobsList();

		private HashSet<BlobIdAndStorageToken> _pendingDeletes = new HashSet<BlobIdAndStorageToken>();

		private HashSet<BlobIdAndStorageToken> _commitPendingMultiSessionUpdateBlobs = new HashSet<BlobIdAndStorageToken>();

		private readonly BlobAggregatorMetrics _metrics = new BlobAggregatorMetrics();

		private readonly TransactionContext _transactionContext;

		private readonly ulong _writeCorrelationId;

		private readonly ArrayGuid _cellSchemaId;

		public override ulong StartBsn => _hostBlobStoreUpdateManager.HostBlobStoreUpdate.IdAllocator.StartingStoreBsn;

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

		public override BlackBoxWriter BlackBoxWriter => _hostBlobStoreUpdateManager.BlackBoxWriter;

		private HostBlobStore HostBlobStore => _aggregator._hostBlobStore;

		public UpdateImpl(BlobAggregator aggregator, StoreUpdateOptions options)
			: base(aggregator, options)
		{
			using (ComponentTracer.Create(ComponentId.BlobAggregator, Log.Level.Verbose, ".ctor", "d:\\dbs\\el\\zlt\\dev\\cobalt\\CobaltCore\\Legacy\\BlobAggregator.cs", 611))
			{
				options = options ?? new StoreUpdateOptions();
				_aggregator = aggregator;
				if (options.TransactionContext != TransactionContext.Normal && !HostBlobStore.MultiSessionUpdatesSupported)
				{
					throw new ErrorExceptionTag(35129348u, ErrorValue.MultiSessionNotSupported);
				}
				_hostBlobStoreUpdateManager = new HostBlobStoreUpdateManager(_aggregator, HostBlobStore, options);
				_idCompressionInfo = _aggregator.GetIdCompressionInfo(options.TransactionContext);
				_transactionContext = options.TransactionContext;
				_cellSchemaId = options.CellSchemaId;
				_writeCorrelationId = _aggregator.GetCurrentStoreBsn(_transactionContext);
			}
		}

		public override Blob PutBlob(BlobId blobId, Atom data, BlobProperties properties = null, ulong storageTokenIfExisting = 0uL, ulong bsnToAssign = 0uL)
		{
			properties = properties ?? BlobProperties.Default;
			if (data == null || data.Length == 0)
			{
				throw new ArgumentException("Cannot update a blob with a or empty null data stream");
			}
			if (_updatedBlobsList.HasBlobBeenUpdated(blobId))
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
			if (!properties.StoreInRoot && _transactionContext == TransactionContext.MultiSession && storageTokenIfExisting != 0)
			{
				throw new ArgumentException("Cannot update blob in a multi-session transaction");
			}
			if (bsnToAssign == 0)
			{
				bsnToAssign = AllocateBsn();
			}
			BlobAggregatorBlob blobAggregatorBlob = new BlobAggregatorBlob(storageToken: (ulong)((!properties.StoreInRoot) ? (-1) : ((_transactionContext == TransactionContext.MultiSession) ? 2 : 1)), blobId: blobId, bsn: bsnToAssign, data: data, properties: properties, writeCorrelationId: _writeCorrelationId, fromMultiSessionUpdate: _transactionContext != TransactionContext.Normal);
			if (_haveFinalizedUpdate)
			{
				if (!blobAggregatorBlob.Properties.StoreInRoot)
				{
					throw new InvalidOperationException("None root blobs cannot be updated after finalization");
				}
				_hostBlobStoreUpdateManager.AddRootBlob(blobAggregatorBlob);
				_updatedBlobsList.Add(blobAggregatorBlob);
			}
			else
			{
				if (storageTokenIfExisting != 0)
				{
					DeleteBlobs(new BlobIdAndStorageToken[1]
					{
						new BlobIdAndStorageToken(blobId, storageTokenIfExisting)
					});
				}
				_updatedBlobsList.Add(blobAggregatorBlob);
			}
			checked
			{
				_metrics.TheBlobStoreMetrics.WrittenBlobs++;
				_metrics.TheBlobStoreMetrics.WrittenBlobBytes += (ulong)blobAggregatorBlob.Data.Length;
				Log.WriteTag(35129349u, ComponentId.BlobAggregator, Log.Level.VerboseEx, "BlobAggregator.PutBlob: BlobId={0}, Assigned StorageToken={1}", blobAggregatorBlob.BlobId, blobAggregatorBlob.StorageToken);
				return blobAggregatorBlob;
			}
		}

		public override void DeleteBlobs(IEnumerable<BlobIdAndStorageToken> blobs)
		{
			if (_haveFinalizedUpdate)
			{
				throw new InvalidOperationException("Cannot be called after FinalizeBlobGrouping");
			}
			checked
			{
				foreach (BlobIdAndStorageToken blob in blobs)
				{
					if (_updatedBlobsList.HasBlobBeenUpdated(blob.Item1))
					{
						throw new ArgumentException("Cannot delete a blob that has been updated as part of this transaction");
					}
					_pendingDeletes.Add(new BlobIdAndStorageToken(blob.Item1, blob.Item2));
					Log.WriteTag(35129350u, ComponentId.BlobAggregator, Log.Level.VerboseEx, "BlobAggregator.DeleteBlob: BlobId={0}, StorageToken={1}", blob.Item1, blob.Item2);
					_metrics.TheBlobStoreMetrics.DeletedBlobs++;
				}
			}
		}

		public override void CommitMultiSessionUpdateBlob(IEnumerable<BlobIdAndStorageToken> blobs)
		{
			if (_haveFinalizedUpdate)
			{
				throw new InvalidOperationException("Cannot be called after FinalizeBlobGrouping");
			}
			if (_transactionContext != TransactionContext.FinalMultiSession)
			{
				throw new InvalidOperationException("Multi session update blobs can be commited only during final multi session transaction.");
			}
			foreach (BlobIdAndStorageToken tuple in blobs)
			{
				if (_updatedBlobsList.HasBlobBeenUpdated(tuple.Item1))
				{
					throw new ArgumentException("Cannot update a blob that has been added as part of this transaction.");
				}
				if (_pendingDeletes.Any((BlobIdAndStorageToken x) => x.Item1 == tuple.Item1))
				{
					throw new ArgumentException("Cannot update a blob that has been deleted as part of this transaction.");
				}
				Log.WriteTag(35129351u, ComponentId.BlobAggregator, Log.Level.VerboseEx, "BlobAggregator.CommitMultiSessionUpdateBlob: BlobId={0}, StorageToken={1}", tuple.Item1, tuple.Item2);
				_commitPendingMultiSessionUpdateBlobs.Add(new BlobIdAndStorageToken(tuple.Item1, tuple.Item2));
			}
		}

		public override void DeleteAllExistingState()
		{
			if (_transactionContext == TransactionContext.MultiSession)
			{
				throw new InvalidOperationException("Cannot delete in a multi-session transaction");
			}
			_hostBlobStoreUpdateManager.DeleteAllExistingState();
			Log.WriteTag(35129352u, ComponentId.BlobAggregator, Log.Level.VerboseEx, "BlobAggregator.DeleteAllExistingState");
		}

		public override ulong AllocateBsn()
		{
			return _hostBlobStoreUpdateManager.HostBlobStoreUpdate.IdAllocator.AllocateBsn();
		}

		public override void UpdateSupplementalStoreObject(SupplementalStoreObject supplementalStoreObject)
		{
			throw new NotSupportedException();
		}

		public override FinalizeUpdateResults FinalizeBlobGrouping(BlobGrouping blobGrouping, IEnumerable<BlobTag> blobOrdering = null, IDictionary<ulong, IList<BlobId>> hostBlobMap = null)
		{
			checked
			{
				using (ComponentTracer.Create(ComponentId.BlobAggregator, Log.Level.Verbose, "FinalizeBlobGrouping", "d:\\dbs\\el\\zlt\\dev\\cobalt\\CobaltCore\\Legacy\\BlobAggregator.cs", 800))
				{
					if (_haveFinalizedUpdate)
					{
						throw new InvalidOperationException("This update has already been finalized.");
					}
					_haveFinalizedUpdate = true;
					if (blobGrouping == null)
					{
						throw new ArgumentNullException("blobGrouping");
					}
					if (_transactionContext != TransactionContext.FinalMultiSession && _commitPendingMultiSessionUpdateBlobs.Any())
					{
						throw new InvalidOperationException("Only multi-session update supports changing blobs commit state.");
					}
					if (_transactionContext == TransactionContext.FinalMultiSession)
					{
						_hostBlobStoreUpdateManager.CommitMultiSessionUpdateBlobs(_commitPendingMultiSessionUpdateBlobs, _updatedBlobsList, hostBlobMap, _metrics.TheBlobStoreMetrics);
					}
					using (ComponentTracer.CreateWithDescriptionFormat(ComponentId.BlobAggregator, Log.Level.VerboseEx, "Fetching host blobs to update"))
					{
						IEnumerable<ulong> enumerable = _pendingDeletes.Select((BlobIdAndStorageToken x) => x.Item2).Distinct();
						Log.WriteCollection(ComponentId.BlobAggregator, Log.Level.VerboseEx, "HostBlobIds", enumerable);
						_aggregator._hostBlobsCache.Add(_aggregator._hostBlobStore, enumerable, base.TransactionContext);
					}
					foreach (BlobIdAndStorageToken pendingDelete in _pendingDeletes)
					{
						if (_hostBlobStoreUpdateManager.DeleteBlob(pendingDelete.BlobId, pendingDelete.StorageToken))
						{
							_metrics.TheBlobStoreMetrics.DeletedBlobs++;
						}
					}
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
					_hostBlobStoreUpdateManager.PackChanges(_updatedBlobsList, blobOrdering, isNewFile);
					_hostBlobStoreUpdateManager.FinalizeUpdate();
					return new FinalizeUpdateResults(_hostBlobStoreUpdateManager.GetResultantStorageTokens());
				}
			}
		}

		public override FinalizeUpdateResults FinalizeBlobGrouping(params BlobGrouping[] blobGroupings)
		{
			return FinalizeBlobGrouping(BlobGrouping.NonRootGrouping);
		}

		protected override void OnCommit(out ulong bsnStart, out ulong bsnFinish)
		{
			checked
			{
				using (ComponentTracer.Create(ComponentId.BlobAggregator, Log.Level.Verbose, "OnCommit", "d:\\dbs\\el\\zlt\\dev\\cobalt\\CobaltCore\\Legacy\\BlobAggregator.cs", 875))
				{
					if (!_haveFinalizedUpdate)
					{
						throw new InvalidOperationException("You can't commit before having finalized the update.");
					}
					_hostBlobStoreUpdateManager.UpdateIdCompressionInfo(_idCompressionInfo);
					if (_idCompressionInfoUpdated)
					{
						Log.WriteTag(35129353u, ComponentId.BlobAggregator, Log.Level.VerboseEx, "Wrote new id compression info");
					}
					Tuple<IEnumerable<HostBlob>, IEnumerable<ulong>> tuple = _hostBlobStoreUpdateManager.Commit(out bsnStart, out bsnFinish);
					foreach (HostBlob item in tuple.Item1)
					{
						_aggregator._hostBlobsCache.Add(item.HostBlobId, item);
					}
					foreach (ulong item2 in tuple.Item2)
					{
						_aggregator._hostBlobsCache.Remove(item2);
					}
					if (base.TransactionContext != TransactionContext.MultiSession)
					{
						_aggregator._hostBlobsCache.RemoveMultiSessionBlobs();
					}
					_metrics.TheBlobStoreMetrics.Updates++;
					_aggregator._metrics.AddFrom(_metrics);
					Zombie();
				}
			}
		}

		public override void Abort()
		{
			_hostBlobStoreUpdateManager.HostBlobStoreUpdate.Abort();
			Zombie();
		}

		private void Zombie()
		{
			_aggregator = null;
			_hostBlobStoreUpdateManager = null;
			_updatedBlobsList = null;
			_pendingDeletes = null;
			_commitPendingMultiSessionUpdateBlobs = null;
		}
	}

	public class HostBlobStoreUpdateManager
	{
		private readonly BlobAggregator _aggregator;

		private readonly TransactionContext _transactionContext;

		private readonly HostBlobStore.Update _hostBlobStoreUpdate;

		private bool _havePackedChanges;

		private bool _haveCommittedUpdate;

		private bool _haveFinalizedUpdate;

		private readonly Dictionary<BlobId, BlobAggregatorBlob> _existingBlobsToReWrite = new Dictionary<BlobId, BlobAggregatorBlob>();

		private readonly Dictionary<ulong, HostBlob.Builder> _newHostBlobBuilders = new Dictionary<ulong, HostBlob.Builder>();

		private IEnumerable<HostBlob> _builtNewHostBlobs;

		private readonly HashSet<ulong> _hostBlobsChangingCommitType = new HashSet<ulong>();

		private readonly HashSet<ulong> _pendingHostBlobDeletes = new HashSet<ulong>();

		private readonly ArrayGuid _cellSchemaId;

		private readonly Stopwatch _updateStopwatch;

		private bool _wasSingleBlobModeWrite;

		private bool _allExistingStateDeleted;

		private BlackBox.Builder _blackBoxBuilder;

		public HostBlobStore.Update HostBlobStoreUpdate => _hostBlobStoreUpdate;

		public BlackBoxWriter BlackBoxWriter => _blackBoxBuilder;

		private HostBlob PreviousRootBlob { get; set; }

		private HostBlob.Builder NewRootBuilder { get; set; }

		public HostBlobStoreUpdateManager(BlobAggregator aggregator, HostBlobStore hostBlobStore, StoreUpdateOptions options)
		{
			_aggregator = aggregator;
			_transactionContext = options.TransactionContext;
			_cellSchemaId = options.CellSchemaId;
			_updateStopwatch = new Stopwatch();
			_updateStopwatch.Start();
			_blackBoxBuilder = new BlackBox.Builder(_aggregator.GetBlackBox(options.TransactionContext));
			_hostBlobStoreUpdate = hostBlobStore.CreateUpdate(options);
			if (_transactionContext != TransactionContext.MultiSession)
			{
				PreviousRootBlob = _aggregator.GetHostBlob(_aggregator._hostBlobStore, 1uL, _transactionContext);
				Log.WriteTag(35129354u, ComponentId.BlobAggregator, Log.Level.VerboseEx, "Fetching normal root for update");
			}
			else
			{
				bool flag = false;
				PreviousRootBlob = _aggregator.GetHostBlob(_aggregator._hostBlobStore, 2uL, _transactionContext);
				if (PreviousRootBlob == null || PreviousRootBlob.WasInferredFromEmpty)
				{
					PreviousRootBlob = _aggregator.GetHostBlob(_aggregator._hostBlobStore, 1uL, _transactionContext);
					flag = true;
				}
				if (flag)
				{
					Log.WriteTag(35129355u, ComponentId.BlobAggregator, Log.Level.VerboseEx, "Fetching normal root for update (no multi-session root exists)");
				}
				else
				{
					Log.WriteTag(35129356u, ComponentId.BlobAggregator, Log.Level.VerboseEx, "Fetching multi-session root for update");
				}
			}
			using (ComponentTracer.CreateWithDescriptionFormat(ComponentId.BlobAggregator, Log.Level.VerboseEx, "Queuing root blobs for re-write"))
			{
				if (PreviousRootBlob != null && !PreviousRootBlob.WasInferredFromEmpty)
				{
					foreach (BlobAggregatorBlob blob in PreviousRootBlob.Blobs)
					{
						_existingBlobsToReWrite.Add(blob.BlobId, blob);
						Log.WriteTag(35129357u, ComponentId.BlobAggregator, Log.Level.VerboseEx, "BlobId={0}", blob.BlobId);
					}
				}
			}
			NewRootBuilder = new HostBlob.Builder((ulong)((_transactionContext == TransactionContext.MultiSession) ? 2 : 1), _transactionContext, _hostBlobStoreUpdate.GetTargetBlobSize(BlobChangeFrequency.Frequent), _hostBlobStoreUpdate.IsExceedingHostBlobTargetSizeFatal, BlobTag.Nil, areTagAndFrequencySet: false, null, null, 0, aggregator.GetCurrentStoreBsn(_transactionContext));
			_newHostBlobBuilders.Add(NewRootBuilder.HostBlobId, NewRootBuilder);
		}

		public bool DeleteBlob(BlobId blobId, ulong hostBlobId)
		{
			if (_havePackedChanges)
			{
				throw new InvalidOperationException("Not valid after changes have been packed");
			}
			if (!_pendingHostBlobDeletes.Contains(hostBlobId) && !IsRootHostBlob(hostBlobId))
			{
				HostBlob hostBlob = _aggregator.GetHostBlob(_aggregator._hostBlobStore, hostBlobId, _transactionContext);
				if (!hostBlob.WasInferredFromEmpty)
				{
					if (hostBlob.CommitType != BlobCommitType.MultiSessionUpdateBlob || _transactionContext == TransactionContext.MultiSession)
					{
						using (new LogScope(ComponentId.BlobAggregator, Log.Level.VerboseEx, "Deleting HostBlobId={0} and queuing it's blobs for re-write", hostBlobId))
						{
							foreach (BlobAggregatorBlob blob in hostBlob.Blobs)
							{
								if (_existingBlobsToReWrite.ContainsKey(blob.BlobId))
								{
									throw new CatastrophicBugException();
								}
								_existingBlobsToReWrite.Add(blob.BlobId, blob);
								Log.WriteTag(35129358u, ComponentId.BlobAggregator, Log.Level.VerboseEx, "BlobId={0}", blob.BlobId);
							}
							_pendingHostBlobDeletes.Add(hostBlobId);
						}
					}
				}
				else if (hostBlob.Blobs.Any())
				{
					throw new CatastrophicBugException();
				}
			}
			bool result = _existingBlobsToReWrite.ContainsKey(blobId);
			_existingBlobsToReWrite.Remove(blobId);
			return result;
		}

		public void CommitMultiSessionUpdateBlobs(ISet<BlobIdAndStorageToken> commitPendingMultiSessionUpdateBlobs, UpdatedBlobsList updatedBlobList, IDictionary<ulong, IList<BlobId>> hostBlobMap, BlobStoreMetrics metrics)
		{
			if (_havePackedChanges)
			{
				throw new InvalidOperationException("Not valid after changes have been packed");
			}
			if (commitPendingMultiSessionUpdateBlobs.Any((BlobIdAndStorageToken tuple) => tuple.Item2 == 1))
			{
				throw new CatastrophicBugException("Cannot commit a blob that is not part of a multi-session update");
			}
			HashSet<ulong> hashSet = new HashSet<ulong>();
			HashSet<BlobId> blobsToCommit = new HashSet<BlobId>(commitPendingMultiSessionUpdateBlobs.Select((BlobIdAndStorageToken t) => t.BlobId));
			IEnumerable<ulong> enumerable = commitPendingMultiSessionUpdateBlobs.Select((BlobIdAndStorageToken t) => t.StorageToken).Distinct();
			foreach (ulong item in enumerable)
			{
				if (!hostBlobMap.TryGetValue(item, out var value))
				{
					throw new CatastrophicBugException();
				}
				if (item != 2 && value.All(blobsToCommit.Contains))
				{
					hashSet.Add(item);
				}
				else
				{
					HostBlob hostBlob = _aggregator.GetHostBlob(_aggregator._hostBlobStore, item, _transactionContext);
					updatedBlobList.AddRange(hostBlob.Blobs.Where((BlobAggregatorBlob blob) => blobsToCommit.Contains(blob.BlobId)));
				}
				foreach (BlobId item2 in value)
				{
					blobsToCommit.Remove(item2);
				}
			}
			if (blobsToCommit.Any())
			{
				throw new CatastrophicBugException("Could not find blob to commit");
			}
			if (hashSet.Contains(1uL) || hashSet.Contains(2uL))
			{
				throw new CatastrophicBugException();
			}
			foreach (ulong item3 in hashSet)
			{
				_hostBlobsChangingCommitType.Add(item3);
			}
			checked
			{
				metrics.CommittedMultiSessionUpdateBlobs += hashSet.Count;
			}
		}

		public void AddRootBlob(BlobAggregatorBlob blob)
		{
			if (!blob.Properties.StoreInRoot)
			{
				throw new ArgumentException("Blob must be StoreInRoot");
			}
			NewRootBuilder.UpdateBlob(blob);
		}

		public void UpdateIdCompressionInfo(IdCompressionInfo info)
		{
			NewRootBuilder.IdCompressionInfo = info;
		}

		public void DeleteAllExistingState()
		{
			HostBlobStoreUpdate.DeleteAllExistingState();
			_allExistingStateDeleted = true;
		}

		public IDictionary<BlobId, ulong> GetResultantStorageTokens()
		{
			if (!_havePackedChanges)
			{
				throw new InvalidOperationException("PackChanges must have been called");
			}
			return _newHostBlobBuilders.Values.SelectMany((HostBlob.Builder builder) => builder.Blobs).ToDictionary((BlobAggregatorBlob blob) => blob.BlobId, (BlobAggregatorBlob blob) => blob.StorageToken);
		}

		public IDictionary<BlobId, ulong> PackChanges(UpdatedBlobsList updatedBlobsList, IEnumerable<BlobTag> blobOrdering, bool isNewFile)
		{
			if (_havePackedChanges)
			{
				throw new InvalidOperationException("Can only pack changes once!");
			}
			_havePackedChanges = true;
			using (ComponentTracer.Create(ComponentId.BlobAggregator, Log.Level.VerboseEx, "PackChanges", "d:\\dbs\\el\\zlt\\dev\\cobalt\\CobaltCore\\Legacy\\BlobAggregator.cs", 1249))
			{
				IEnumerable<BlobAggregatorBlob> sorted = updatedBlobsList.GetSorted();
				IOrderedEnumerable<BlobAggregatorBlob> orderedEnumerable = from x in _existingBlobsToReWrite.Values
					where !updatedBlobsList.HasBlobBeenUpdated(x.BlobId)
					orderby x.Data.Length descending
					select x;
				using (new LogScope(ComponentId.BlobAggregator, Log.Level.VerboseEx, "Existing blobs to be re-written"))
				{
					foreach (BlobAggregatorBlob item in orderedEnumerable)
					{
						Log.WriteTag(35129359u, ComponentId.BlobAggregator, Log.Level.VerboseEx, "BlobId={0}", item.BlobId);
					}
				}
				using (new LogScope(ComponentId.BlobAggregator, Log.Level.VerboseEx, "New blobs to be added"))
				{
					foreach (BlobAggregatorBlob item2 in sorted)
					{
						Log.WriteTag(35129360u, ComponentId.BlobAggregator, Log.Level.VerboseEx, "BlobId={0}", item2.BlobId);
					}
				}
				if (!_aggregator._configuredAsMrtStoreHackForO15 && _hostBlobStoreUpdate.TransactionContext != TransactionContext.MultiSession)
				{
					IEnumerable<BlobAggregatorBlob> enumerable = orderedEnumerable.Concat(sorted.Concat(updatedBlobsList.NonAggregatableBlobs));
					if (enumerable.TotalEstimatedBlobsSize() <= _hostBlobStoreUpdate.GetTargetBlobSize(BlobChangeFrequency.Frequent, isNewFile))
					{
						foreach (BlobAggregatorBlob item3 in enumerable)
						{
							NewRootBuilder.UpdateBlob(item3);
						}
						_wasSingleBlobModeWrite = true;
						return _newHostBlobBuilders.Values.SelectMany((HostBlob.Builder builder2) => builder2.Blobs).ToDictionary((BlobAggregatorBlob blob) => blob.BlobId, (BlobAggregatorBlob blob) => blob.StorageToken);
					}
				}
				blobOrdering = GetBlobOrdering(orderedEnumerable, sorted, blobOrdering);
				List<BlobAggregatorBlob> list = new List<BlobAggregatorBlob>(updatedBlobsList.NonAggregatableBlobs.Concat(orderedEnumerable.Where((BlobAggregatorBlob blob) => blob.Properties.NonAggregatable)));
				list.Sort((BlobAggregatorBlob a, BlobAggregatorBlob b) => a.Bsn.CompareTo(b.Bsn));
				foreach (BlobAggregatorBlob item4 in list)
				{
					HostBlob.Builder builder = new HostBlob.Builder(_hostBlobStoreUpdate.IdAllocator.AllocateHostBlobId(), _transactionContext, _hostBlobStoreUpdate.GetTargetBlobSize(item4.Properties.ChangeFrequency, isNewFile), _hostBlobStoreUpdate.IsExceedingHostBlobTargetSizeFatal, BlobTag.Nil, areTagAndFrequencySet: false, null, null, 0, _aggregator.GetCurrentStoreBsn(_transactionContext));
					builder.UpdateBlob(item4);
					_newHostBlobBuilders[builder.HostBlobId] = builder;
				}
				foreach (BlobTag item5 in blobOrdering)
				{
					foreach (BlobChangeFrequency value in Enum.GetValues(typeof(BlobChangeFrequency)))
					{
						BlobTag tagCopy = item5;
						BlobChangeFrequency freqCopy = value;
						Optimize(orderedEnumerable.Where((BlobAggregatorBlob x) => x.Properties.Tag == tagCopy && x.Properties.ChangeFrequency == freqCopy && !x.Properties.NonAggregatable), sorted.Where((BlobAggregatorBlob x) => x.Properties.Tag == tagCopy && x.Properties.ChangeFrequency == freqCopy), _hostBlobStoreUpdate.GetTargetBlobSize(value, isNewFile), () => _hostBlobStoreUpdate.IdAllocator.AllocateHostBlobId(), item5);
					}
				}
			}
			return _newHostBlobBuilders.Values.SelectMany((HostBlob.Builder builder2) => builder2.Blobs).ToDictionary((BlobAggregatorBlob blob) => blob.BlobId, (BlobAggregatorBlob blob) => blob.StorageToken);
		}

		public void FinalizeUpdate()
		{
			using (new LogScope(ComponentId.BlobAggregator, Log.Level.VerboseEx, "Finalizing the host blob store update."))
			{
				if (!_havePackedChanges)
				{
					throw new InvalidOperationException("PackChanges must be called first.");
				}
				if (_haveFinalizedUpdate)
				{
					throw new InvalidOperationException("FinalizeBlobGrouping cannot be called multiple times.");
				}
				if (_builtNewHostBlobs != null)
				{
					throw new CatastrophicBugException("How can there already be built host blobs before finalizing the update?");
				}
				_haveFinalizedUpdate = true;
				_builtNewHostBlobs = BuildNonRootHostBlobs();
			}
		}

		public Tuple<IEnumerable<HostBlob>, IEnumerable<ulong>> Commit(out ulong bsnStart, out ulong bsnFinish)
		{
			using (ComponentTracer.Create(ComponentId.BlobAggregator, Log.Level.VerboseEx, "Commit", "d:\\dbs\\el\\zlt\\dev\\cobalt\\CobaltCore\\Legacy\\BlobAggregator.cs", 1366))
			{
				if (!_havePackedChanges)
				{
					throw new InvalidOperationException("PackChanges must be called first.");
				}
				if (!_haveFinalizedUpdate)
				{
					throw new InvalidOperationException("FinalizeBlobGrouping must be called first.");
				}
				if (_haveCommittedUpdate)
				{
					throw new InvalidOperationException("Commit cannot be called multiple times.");
				}
				_haveCommittedUpdate = true;
				StoreMap storeMap = _aggregator.GetStoreMap((_transactionContext != TransactionContext.FinalMultiSession) ? _transactionContext : TransactionContext.Normal);
				if (!object.ReferenceEquals(storeMap, StoreMap.Empty) || _aggregator.GetRoot(_transactionContext).IsNew)
				{
					StoreMap.Builder builder = new StoreMap.Builder(_allExistingStateDeleted ? StoreMap.Empty : storeMap);
					foreach (HostBlob builtNewHostBlob in _builtNewHostBlobs)
					{
						builder.AddBlobAdded(builtNewHostBlob.HostBlobId);
					}
					foreach (ulong pendingHostBlobDelete in _pendingHostBlobDeletes)
					{
						builder.AddBlobDeleted(pendingHostBlobDelete);
					}
					foreach (ulong item in _hostBlobsChangingCommitType)
					{
						builder.AddBlobAdded(item);
					}
					NewRootBuilder.StoreMap = builder.Finish();
				}
				IEnumerable<HostBlob> second = BuildRootHostBlobs();
				_builtNewHostBlobs = _builtNewHostBlobs.Concat(second);
				AddHostBlobDeletes(_pendingHostBlobDeletes);
				CommitMultiSessionUpdateBlobs(_hostBlobsChangingCommitType);
				using (ComponentTracer.CreateWithDescriptionFormat(ComponentId.BlobAggregator, Log.Level.Verbose, "Commit HostBlobStore update"))
				{
					_hostBlobStoreUpdate.Commit(out bsnStart, out bsnFinish);
				}
				return new Tuple<IEnumerable<HostBlob>, IEnumerable<ulong>>(_builtNewHostBlobs, _pendingHostBlobDeletes);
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

		private void Optimize(IEnumerable<BlobAggregatorBlob> existingBlobs, IEnumerable<BlobAggregatorBlob> newBlobs, ulong targetBlobSize, Func<ulong> hostBlobIdAlloc, BlobTag tag)
		{
			ulong num = existingBlobs.TotalEstimatedBlobsSize();
			ulong num2 = newBlobs.TotalEstimatedBlobsSize();
			checked
			{
				if (num + num2 == 0)
				{
					return;
				}
				if (num + num2 <= targetBlobSize || (tag == BlobTag.General && _cellSchemaId == CellStorageUsageConstants.GenericFdaSchemaId))
				{
					PackBestFit(from x in existingBlobs.Concat(newBlobs)
						orderby x.Data.Length descending
						select x, targetBlobSize, hostBlobIdAlloc);
					return;
				}
				if (num != 0)
				{
					PackBestFit(existingBlobs, targetBlobSize, hostBlobIdAlloc);
				}
				if (num2 != 0)
				{
					PackBestFit(newBlobs, targetBlobSize, hostBlobIdAlloc);
				}
			}
		}

		private void PackBestFit(IEnumerable<BlobAggregatorBlob> blobs, ulong targetBlobSize, Func<ulong> hostBlobIdAlloc)
		{
			List<SortedDictionary<ulong, SingleValueOptimizedList<HostBlob.Builder>>> list = new List<SortedDictionary<ulong, SingleValueOptimizedList<HostBlob.Builder>>>();
			uint? num = null;
			SortedDictionary<ulong, SingleValueOptimizedList<HostBlob.Builder>> sortedDictionary = null;
			checked
			{
				foreach (BlobAggregatorBlob blob in blobs)
				{
					if (blob.Properties.StoreInRoot)
					{
						NewRootBuilder.UpdateBlob(blob);
						continue;
					}
					uint localityId = blob.Properties.LocalityId;
					if (localityId != num)
					{
						sortedDictionary = new SortedDictionary<ulong, SingleValueOptimizedList<HostBlob.Builder>>();
						list.Add(sortedDictionary);
					}
					if (sortedDictionary.Count == 0 || (ulong)blob.Data.Length > targetBlobSize || sortedDictionary.First().Value.First().CurrentSize + (ulong)blob.Data.Length + 40 > targetBlobSize)
					{
						HostBlob.Builder builder = new HostBlob.Builder(hostBlobIdAlloc(), _transactionContext, targetBlobSize, _hostBlobStoreUpdate.IsExceedingHostBlobTargetSizeFatal, BlobTag.Nil, areTagAndFrequencySet: false, null, null, 0, _aggregator.GetCurrentStoreBsn(_transactionContext));
						builder.UpdateBlob(blob);
						ulong currentSize = builder.CurrentSize;
						if (sortedDictionary.ContainsKey(currentSize))
						{
							sortedDictionary[currentSize].Add(builder);
						}
						else
						{
							sortedDictionary[currentSize] = new SingleValueOptimizedList<HostBlob.Builder> { builder };
						}
					}
					else
					{
						SingleValueOptimizedList<HostBlob.Builder> value = sortedDictionary.Last((KeyValuePair<ulong, SingleValueOptimizedList<HostBlob.Builder>> x) => x.Key + (ulong)blob.Data.Length + 40 <= targetBlobSize).Value;
						HostBlob.Builder builder2 = value.First();
						value.RemoveAt(0);
						if (value.Count == 0)
						{
							sortedDictionary.Remove(builder2.CurrentSize);
						}
						builder2.UpdateBlob(blob);
						ulong currentSize2 = builder2.CurrentSize;
						if (sortedDictionary.ContainsKey(currentSize2))
						{
							sortedDictionary[currentSize2].Add(builder2);
						}
						else
						{
							sortedDictionary[currentSize2] = new SingleValueOptimizedList<HostBlob.Builder> { builder2 };
						}
					}
					num = localityId;
				}
				if (list.Count == 0)
				{
					return;
				}
				List<HostBlob.Builder> list2 = new List<HostBlob.Builder>();
				list2.AddRange(list.SelectMany((SortedDictionary<ulong, SingleValueOptimizedList<HostBlob.Builder>> x) => x.SelectMany((KeyValuePair<ulong, SingleValueOptimizedList<HostBlob.Builder>> y) => y.Value)));
				list2.Sort((HostBlob.Builder b1, HostBlob.Builder b2) => b1.CurrentSize.CompareTo(b2.CurrentSize));
				int num2 = 0;
				int num3 = list2.Count - 1;
				while (num2 != num3)
				{
					if (list2[num2].CurrentSize + list2[num3].CurrentSize <= targetBlobSize)
					{
						foreach (BlobAggregatorBlob blob2 in list2[num2].Blobs)
						{
							list2[num3].UpdateBlob(blob2);
						}
						list2[num2] = null;
						num2++;
					}
					else
					{
						num3--;
					}
				}
				for (int num4 = num2; num4 < list2.Count; num4++)
				{
					_newHostBlobBuilders.Add(list2[num4].HostBlobId, list2[num4]);
				}
			}
		}

		private IEnumerable<HostBlob> BuildNonRootHostBlobs()
		{
			IEnumerable<HostBlob.Builder> hostBlobBuilders = _newHostBlobBuilders.Values.Where((HostBlob.Builder x) => !IsRootHostBlob(x.HostBlobId));
			return BuildHostBlobs(hostBlobBuilders);
		}

		private IEnumerable<HostBlob> BuildRootHostBlobs()
		{
			BlackBoxBlobAggregatorCommitRecord blackBoxBlobAggregatorCommitRecord = new BlackBoxBlobAggregatorCommitRecord();
			blackBoxBlobAggregatorCommitRecord.AggregatorUpdateDuration = _updateStopwatch.Elapsed;
			blackBoxBlobAggregatorCommitRecord.BsnStart = HostBlobStoreUpdate.IdAllocator.StartingStoreBsn;
			blackBoxBlobAggregatorCommitRecord.TransactionContext = HostBlobStoreUpdate.TransactionContext;
			checked
			{
				blackBoxBlobAggregatorCommitRecord.CountOfBlobsWritten = (ulong)_newHostBlobBuilders.Count;
				blackBoxBlobAggregatorCommitRecord.CountOfBlobsCommitted = (ulong)_hostBlobsChangingCommitType.Count;
				blackBoxBlobAggregatorCommitRecord.CountOfBlobsDeleted = (ulong)_pendingHostBlobDeletes.Count;
				blackBoxBlobAggregatorCommitRecord.BlobsWritten = new List<ulong>(_newHostBlobBuilders.Select((KeyValuePair<ulong, HostBlob.Builder> x) => x.Key));
				blackBoxBlobAggregatorCommitRecord.BlobsCommitted = new List<ulong>(_hostBlobsChangingCommitType);
				blackBoxBlobAggregatorCommitRecord.BlobsDeleted = new List<ulong>(_pendingHostBlobDeletes);
				blackBoxBlobAggregatorCommitRecord.SingleBlobMode = _wasSingleBlobModeWrite;
				blackBoxBlobAggregatorCommitRecord.DeleteAllExistingState = _allExistingStateDeleted;
				blackBoxBlobAggregatorCommitRecord.TargetBlobSize = HostBlobStoreUpdate.GetTargetBlobSize(BlobChangeFrequency.Unknown);
				blackBoxBlobAggregatorCommitRecord.BuildNumber = BuildNumber.GetAssemblyBuildNumber(GetType().Assembly);
				BlackBoxBlobAggregatorCommitRecord record = blackBoxBlobAggregatorCommitRecord;
				BlackBoxWriter.AddRecord(record);
				NewRootBuilder.BlackBox = (_aggregator.Config.DisableBlackBox ? _aggregator.GetBlackBox(_transactionContext) : _blackBoxBuilder.Finish());
				_blackBoxBuilder = null;
				IEnumerable<HostBlob.Builder> hostBlobBuilders = _newHostBlobBuilders.Values.Where((HostBlob.Builder x) => IsRootHostBlob(x.HostBlobId));
				return BuildHostBlobs(hostBlobBuilders);
			}
		}

		private IEnumerable<HostBlob> BuildHostBlobs(IEnumerable<HostBlob.Builder> hostBlobBuilders)
		{
			if (!_havePackedChanges)
			{
				throw new InvalidOperationException("PackChanges must be called first");
			}
			List<HostBlob> list = new List<HostBlob>();
			GuidTable guidTable = ((_aggregator.IdCompressionInfo != null) ? _aggregator.IdCompressionInfo.GuidTable : null);
			foreach (HostBlob.Builder item in hostBlobBuilders.OrderBy((HostBlob.Builder x) => x.HostBlobId))
			{
				int numBlobsBefore;
				int numBlobsNow;
				HostBlob hostBlob = item.FinishBuild(_hostBlobStoreUpdate, guidTable, out numBlobsBefore, out numBlobsNow);
				list.Add(hostBlob);
				if (Log.IsEnabled(ComponentId.BlobAggregator, Log.Level.VerboseEx))
				{
					Log.WriteTag(35129361u, ComponentId.BlobAggregator, Log.Level.VerboseEx, "Adding write of HostBlobId={0}. Size={1}, Previous blobs={2}, New blobs={3}, Blobs={4}", item.HostBlobId.ToString(CultureInfo.InvariantCulture), hostBlob.Size.ToString(CultureInfo.InvariantCulture), numBlobsBefore.ToString(CultureInfo.InvariantCulture), numBlobsNow.ToString(CultureInfo.InvariantCulture), string.Join(", ", item.Blobs.Select((BlobAggregatorBlob x) => x.BlobId.ToString())));
				}
			}
			return list;
		}

		private void AddHostBlobDeletes(IEnumerable<ulong> hostBlobsToDelete)
		{
			Log.WriteCollection(ComponentId.BlobAggregator, Log.Level.VerboseEx, "DeleteBlob", hostBlobsToDelete);
			foreach (ulong item in hostBlobsToDelete)
			{
				_hostBlobStoreUpdate.DeleteBlob(item);
			}
		}

		private void CommitMultiSessionUpdateBlobs(IEnumerable<ulong> hostBlobsChangingCommitType)
		{
			Log.WriteCollection(ComponentId.BlobAggregator, Log.Level.VerboseEx, "CommitMultiSessionUpdateBlob", hostBlobsChangingCommitType);
			foreach (ulong item in hostBlobsChangingCommitType)
			{
				_hostBlobStoreUpdate.CommitMultiSessionUpdateBlob(item);
			}
		}
	}

	public class UpdatedBlobsList
	{
		private readonly HashSet<BlobId> _updatedBlobIds;

		private readonly List<BlobAggregatorBlob> _blobsForRootHostBlob;

		private readonly List<BlobAggregatorBlob> _aggregatableBlobs;

		private readonly Dictionary<Tuple<BlobId, BlobTag, BlobChangeFrequency>, BlobAggregatorBlob> _nonAggregatableBlobs;

		public IEnumerable<BlobAggregatorBlob> UpdatedBlobsForRootHostBlob => _blobsForRootHostBlob;

		public IEnumerable<BlobAggregatorBlob> NonAggregatableBlobs => _nonAggregatableBlobs.Values;

		public UpdatedBlobsList()
		{
			_updatedBlobIds = new HashSet<BlobId>();
			_blobsForRootHostBlob = new List<BlobAggregatorBlob>();
			_aggregatableBlobs = new List<BlobAggregatorBlob>();
			_nonAggregatableBlobs = new Dictionary<Tuple<BlobId, BlobTag, BlobChangeFrequency>, BlobAggregatorBlob>();
		}

		public void Add(BlobAggregatorBlob blob)
		{
			if (HasBlobBeenUpdated(blob.BlobId))
			{
				throw new InvalidOperationException();
			}
			if (blob.Properties.NonAggregatable)
			{
				_nonAggregatableBlobs.Add(new Tuple<BlobId, BlobTag, BlobChangeFrequency>(blob.BlobId, blob.Properties.Tag, blob.Properties.ChangeFrequency), blob);
			}
			else if (blob.Properties.StoreInRoot)
			{
				_blobsForRootHostBlob.Add(blob);
			}
			else
			{
				_aggregatableBlobs.Add(blob);
			}
			_updatedBlobIds.Add(blob.BlobId);
		}

		public void AddRange(IEnumerable<BlobAggregatorBlob> blobs)
		{
			foreach (BlobAggregatorBlob blob in blobs)
			{
				Add(blob);
			}
		}

		public bool HasBlobBeenUpdated(BlobId blobId)
		{
			return _updatedBlobIds.Contains(blobId);
		}

		public IEnumerable<BlobAggregatorBlob> GetSorted()
		{
			return UpdatedBlobsForRootHostBlob.Concat(from blob in _aggregatableBlobs
				orderby blob.Properties.LocalityId, blob.Data.Length descending
				select blob);
		}

		public void Clear()
		{
			_updatedBlobIds.Clear();
			_blobsForRootHostBlob.Clear();
			_aggregatableBlobs.Clear();
			_nonAggregatableBlobs.Clear();
		}
	}

	public class HostBlobsCache
	{
		private HostBlob _rootHostBlob;

		private HostBlob _rootMultiSessionHostBlob;

		private readonly Dictionary<ulong, HostBlob> _hostBlobs = new Dictionary<ulong, HostBlob>();

		public IdCompressionInfo IdCompressionInfo
		{
			get
			{
				IdCompressionInfo idCompressionInfo = ((_rootHostBlob != null) ? (_rootHostBlob.IdCompressionInfo ?? new IdCompressionInfo()) : null);
				if (_rootMultiSessionHostBlob == null)
				{
					return idCompressionInfo;
				}
				return _rootMultiSessionHostBlob.IdCompressionInfo ?? idCompressionInfo ?? new IdCompressionInfo();
			}
		}

		public BlackBox BlackBox
		{
			get
			{
				BlackBox blackBox = ((_rootHostBlob != null) ? (_rootHostBlob.BlackBox ?? BlackBox.Empty) : null);
				if (_rootMultiSessionHostBlob == null)
				{
					return blackBox;
				}
				return _rootMultiSessionHostBlob.BlackBox ?? blackBox ?? BlackBox.Empty;
			}
		}

		public bool Contains(ulong hostBlobId)
		{
			return _hostBlobs.ContainsKey(hostBlobId);
		}

		public bool TryGet(ulong hostBlobId, out HostBlob hostBlob)
		{
			return _hostBlobs.TryGetValue(hostBlobId, out hostBlob);
		}

		public HostBlob GetRoot(TransactionContext transactionContext = TransactionContext.Normal)
		{
			if (transactionContext == TransactionContext.Normal)
			{
				return _rootHostBlob;
			}
			return _rootMultiSessionHostBlob;
		}

		public void Add(ulong hostBlobId, HostBlob hostBlob)
		{
			if (hostBlobId == 1)
			{
				_rootHostBlob = hostBlob;
			}
			if (hostBlobId == 2 && !HostServices.Current.BlobAggregatorMultiSessionRootAllocatedForUserBlobs)
			{
				_rootMultiSessionHostBlob = hostBlob;
			}
			_hostBlobs[hostBlobId] = hostBlob;
		}

		public void Add(HostBlobStore hostBlobStore, IEnumerable<ulong> blobids, TransactionContext transactionContext)
		{
			HostBlobStore.BlobQuery blobQuery = null;
			if (_rootHostBlob == null && (transactionContext == TransactionContext.Normal || (transactionContext == TransactionContext.MultiSession && _rootMultiSessionHostBlob == null) || blobids.Contains(1uL)))
			{
				HostBlobStore.BlobQuery blobQuery2 = new HostBlobStore.BlobQuery();
				blobQuery2.HostBlobId = 1uL;
				blobQuery = blobQuery2;
			}
			HostBlobStore.BlobQuery blobQuery3 = null;
			if (_rootMultiSessionHostBlob == null && transactionContext != TransactionContext.Normal)
			{
				HostBlobStore.BlobQuery blobQuery4 = new HostBlobStore.BlobQuery();
				blobQuery4.HostBlobId = 2uL;
				blobQuery4.IncludeMultiSessionUpdateHostBlobs = true;
				blobQuery3 = blobQuery4;
			}
			List<HostBlobStore.BlobQuery> list = new List<HostBlobStore.BlobQuery>(from x in blobids.Where((ulong x) => x != 1 && (x != 2 || HostServices.Current.BlobAggregatorMultiSessionRootAllocatedForUserBlobs) && !_hostBlobs.ContainsKey(x)).Distinct()
				select new HostBlobStore.BlobQuery
				{
					HostBlobId = x,
					IncludeMultiSessionUpdateHostBlobs = (transactionContext != TransactionContext.Normal)
				});
			if (!list.Any() && blobQuery == null && blobQuery3 == null)
			{
				return;
			}
			if (blobQuery != null && blobQuery3 != null)
			{
				hostBlobStore.ExecuteQuery(list.Concat(new HostBlobStore.BlobQuery[2] { blobQuery, blobQuery3 }));
			}
			else if (blobQuery != null)
			{
				hostBlobStore.ExecuteQuery(list.Concat(new HostBlobStore.BlobQuery[1] { blobQuery }));
			}
			else if (blobQuery3 != null)
			{
				hostBlobStore.ExecuteQuery(list.Concat(new HostBlobStore.BlobQuery[1] { blobQuery3 }));
			}
			else
			{
				hostBlobStore.ExecuteQuery(list);
			}
			if (blobQuery != null)
			{
				if (blobQuery.QueriedBlob == null)
				{
					if (transactionContext == TransactionContext.Normal)
					{
						_rootHostBlob = HostBlob.FromNew(blobQuery.HostBlobId, BlobCommitType.CommittedBlob);
					}
				}
				else
				{
					_rootHostBlob = HostBlob.FromExisting(blobQuery.QueriedBlob, null);
				}
				if (_rootHostBlob != null)
				{
					_hostBlobs.Add(1uL, _rootHostBlob);
				}
			}
			if (blobQuery3 != null)
			{
				if (transactionContext == TransactionContext.Normal)
				{
					throw new ErrorExceptionTag(35129362u, ErrorValue.InternalImplementationFailure37, "Querying for multi-seesion root during normal transaction is not expected.");
				}
				if (transactionContext == TransactionContext.FinalMultiSession && blobQuery3.QueriedBlob == null)
				{
					throw new ErrorExceptionTag(35129363u, ErrorValue.MrtSessionAbortedRetry, "Final multi-session transaction cannot find multi-seesion root.");
				}
				if (blobQuery3.QueriedBlob != null)
				{
					_rootMultiSessionHostBlob = HostBlob.FromExisting(blobQuery3.QueriedBlob, null);
				}
				else if (_rootHostBlob != null)
				{
					_rootMultiSessionHostBlob = HostBlob.FromNew(blobQuery3.HostBlobId, _rootHostBlob.IdCompressionInfo.GuidTable, BlobCommitType.MultiSessionUpdateBlob);
				}
				else
				{
					_rootMultiSessionHostBlob = HostBlob.FromNew(blobQuery3.HostBlobId, BlobCommitType.MultiSessionUpdateBlob);
				}
				_hostBlobs.Add(2uL, _rootMultiSessionHostBlob);
			}
			foreach (HostBlobStore.BlobQuery item in list)
			{
				HostBlob hostBlob = ((item.QueriedBlob == null) ? HostBlob.FromNew(item.HostBlobId, BlobCommitType.CommittedBlob) : HostBlob.FromExisting(item.QueriedBlob, IdCompressionInfo.GuidTable));
				_hostBlobs.Add(hostBlob.HostBlobId, hostBlob);
			}
		}

		public bool Remove(ulong hostBlobId)
		{
			switch (hostBlobId)
			{
			case 1uL:
			{
				bool result2 = _rootHostBlob != null;
				_rootHostBlob = null;
				_hostBlobs.Remove(hostBlobId);
				return result2;
			}
			case 2uL:
				if (!HostServices.Current.BlobAggregatorMultiSessionRootAllocatedForUserBlobs)
				{
					bool result = _rootMultiSessionHostBlob != null;
					_rootMultiSessionHostBlob = null;
					_hostBlobs.Remove(hostBlobId);
					return result;
				}
				break;
			}
			return _hostBlobs.Remove(hostBlobId);
		}

		public void RemoveMultiSessionBlobs()
		{
			ulong[] array = (from x in _hostBlobs
				where x.Value.CommitType == BlobCommitType.MultiSessionUpdateBlob
				select x.Key).ToArray();
			foreach (ulong hostBlobId in array)
			{
				Remove(hostBlobId);
			}
		}
	}

	public const ulong RootHostBlobId = 1uL;

	public const ulong RootMultiSessionHostBlobId = 2uL;

	public const ulong MinHostBlobIdReservedExternally = 51uL;

	public const ulong MaxHostBlobIdReservedExternally = 99uL;

	private bool _configuredAsMrtStoreHackForO15;

	private readonly HostBlobStore _hostBlobStore;

	private HostBlobsCache _hostBlobsCache;

	private readonly BlobAggregatorMetrics _metrics = new BlobAggregatorMetrics();

	public BlobAggregatorConfig Config { get; private set; }

	public override ArrayGuid UniqueId => _hostBlobStore.UniqueId;

	public override BlobCache Cache
	{
		get
		{
			throw new NotImplementedException();
		}
	}

	public override AggregatorVersionInfo? VersionInfo => new AggregatorVersionInfo(AggregatorPackingVersion.Original, AggregatorPackingVersion.Original);

	public override BlobStoreMetrics Metrics => _metrics.TheBlobStoreMetrics;

	public override HostBlobStore UnderlyingHostBlobStore => _hostBlobStore;

	public BlobAggregatorMetrics TheBlobAggregatorMetrics => _metrics;

	public override IdCompressionInfo IdCompressionInfo => _hostBlobsCache.IdCompressionInfo;

	public BlackBox BlackBox => _hostBlobsCache.BlackBox;

	public static BlobStore Create(HostBlobStore hostBlobStore, BlobAggregatorConfig config = null)
	{
		return new BlobAggregator(hostBlobStore, config);
	}

	public BlobAggregator(HostBlobStore hostBlobStore, BlobAggregatorConfig config = null, HostBlobStore.Blob preSeededRootBlob = null)
	{
		_hostBlobStore = hostBlobStore;
		_hostBlobsCache = new HostBlobsCache();
		_metrics.BackingStore = _hostBlobStore.GetMetrics();
		Config = config ?? BlobAggregatorConfig.Default;
		if (preSeededRootBlob != null)
		{
			_hostBlobsCache.Add(preSeededRootBlob.HostBlobId, HostBlob.FromExisting(preSeededRootBlob, null));
		}
	}

	public void ConfigureAsMrtStoreHackForO15()
	{
		_configuredAsMrtStoreHackForO15 = true;
	}

	protected override void ExecuteQuery(IEnumerable<StoreQuery> queries, TransactionContext transactionContext = TransactionContext.Normal)
	{
		checked
		{
			using (ComponentTracer.Create(ComponentId.BlobAggregator, new VerbosityMessage(Log.Level.VerboseEx, "BlobAggregator.ExecuteQuery: Executing {0} queries.", queries.Count().ToString(CultureInfo.InvariantCulture)), "ExecuteQuery", "d:\\dbs\\el\\zlt\\dev\\cobalt\\CobaltCore\\Legacy\\BlobAggregator.cs", 73))
			{
				_metrics.TheBlobStoreMetrics.Queries++;
				if (queries.Any((StoreQuery query) => !(query is BlobQuery) && !(query is ChangesQuery) && !(query is SupplementalStorageObjectQuery) && !(query is IdCompressionInfoQuery) && !(query is BlackBoxQuery) && !(query is ExpectedAccessQuery) && !(query is ApproxStoreSizeQuery)))
				{
					throw new ArgumentException("Unknown query type to ExecuteQuery.");
				}
				ExpectedStoreAccess expectedStoreAccess = null;
				foreach (ExpectedAccessQuery item in queries.OfType<ExpectedAccessQuery>())
				{
					if (expectedStoreAccess == null)
					{
						HostBlobStore.ExpectedAccessQuery expectedAccessQuery = new HostBlobStore.ExpectedAccessQuery();
						_hostBlobStore.ExecuteQuery(expectedAccessQuery);
						expectedStoreAccess = expectedAccessQuery.ExpectedAccess;
					}
					item.ExpectedStoreAccess = expectedStoreAccess;
				}
				foreach (ApproxStoreSizeQuery item2 in queries.OfType<ApproxStoreSizeQuery>())
				{
					HostBlobStore.ApproxStoreSizeQuery approxStoreSizeQuery = new HostBlobStore.ApproxStoreSizeQuery();
					_hostBlobStore.ExecuteQuery(approxStoreSizeQuery);
					item2.ApproxSize = approxStoreSizeQuery.ApproxSize;
				}
				ChangesQuery changesQuery = null;
				HostBlobStore.ChangesQuery hostChangesQuery = null;
				try
				{
					changesQuery = queries.OfType<ChangesQuery>().SingleOrDefault();
				}
				catch (InvalidOperationException)
				{
					throw new ArgumentException("ExecuteQuery only supports a single ChangesQuery");
				}
				if (changesQuery != null)
				{
					HostBlobStore.ChangesQuery changesQuery2 = new HostBlobStore.ChangesQuery();
					changesQuery2.WaterlineBsn = changesQuery.WaterlineBsn;
					changesQuery2.ExcludeFilter = changesQuery.ExcludeFilter;
					changesQuery2.BlobBytesQuota = changesQuery.BlobBytesQuota;
					changesQuery2.IncludeMultiSessionUpdateHostBlobs = transactionContext != TransactionContext.Normal;
					hostChangesQuery = changesQuery2;
				}
				Dictionary<ulong, HostBlobStore.BlobQuery> dictionary = new Dictionary<ulong, HostBlobStore.BlobQuery>();
				HostBlob hostBlob = GetRoot(TransactionContext.Normal);
				HostBlob root = GetRoot(TransactionContext.MultiSession);
				HostBlobStore.BlobQuery blobQuery = null;
				if (hostBlob == null && (transactionContext == TransactionContext.Normal || (transactionContext == TransactionContext.MultiSession && root == null)))
				{
					HostBlobStore.BlobQuery blobQuery2 = new HostBlobStore.BlobQuery();
					blobQuery2.HostBlobId = 1uL;
					blobQuery = blobQuery2;
					dictionary.Add(1uL, blobQuery);
				}
				HostBlobStore.BlobQuery blobQuery3 = null;
				if (root == null && transactionContext != TransactionContext.Normal)
				{
					HostBlobStore.BlobQuery blobQuery4 = new HostBlobStore.BlobQuery();
					blobQuery4.HostBlobId = 2uL;
					blobQuery4.IncludeMultiSessionUpdateHostBlobs = true;
					blobQuery3 = blobQuery4;
					dictionary.Add(2uL, blobQuery3);
				}
				IEnumerable<BlobQuery> enumerable = queries.OfType<BlobQuery>();
				PopulateHostBlobQueriesMap(enumerable, dictionary, transactionContext);
				ExecuteBlobAndChangesQueries(dictionary, hostChangesQuery);
				if (blobQuery != null)
				{
					HostBlob hostBlob2 = null;
					if (blobQuery.QueriedBlob == null)
					{
						if (transactionContext == TransactionContext.Normal)
						{
							hostBlob2 = HostBlob.FromNew(blobQuery.HostBlobId, BlobCommitType.CommittedBlob);
						}
					}
					else
					{
						hostBlob2 = HostBlob.FromExisting(blobQuery.QueriedBlob, null);
					}
					if (hostBlob2 != null)
					{
						_hostBlobsCache.Add(1uL, hostBlob2);
						hostBlob = hostBlob2;
					}
				}
				if (blobQuery3 != null)
				{
					switch (transactionContext)
					{
					case TransactionContext.Normal:
						throw new ErrorExceptionTag(35129313u, ErrorValue.InternalImplementationFailure37, "Quering for multi-seesion root during normal transaction is not expected.");
					case TransactionContext.FinalMultiSession:
						if (blobQuery3.QueriedBlob == null)
						{
							throw new ErrorExceptionTag(35129314u, ErrorValue.MrtSessionAbortedRetry, "Final multi-session transaction cannot find multi-seesion root.");
						}
						break;
					}
					HostBlob hostBlob3 = null;
					hostBlob3 = ((blobQuery3.QueriedBlob != null) ? HostBlob.FromExisting(blobQuery3.QueriedBlob, null) : ((hostBlob == null) ? HostBlob.FromNew(blobQuery3.HostBlobId, BlobCommitType.MultiSessionUpdateBlob) : HostBlob.FromNew(blobQuery3.HostBlobId, (hostBlob.IdCompressionInfo != null) ? hostBlob.IdCompressionInfo.GuidTable : null, BlobCommitType.MultiSessionUpdateBlob)));
					_hostBlobsCache.Add(2uL, hostBlob3);
				}
				if (GetRoot(transactionContext) == null || IdCompressionInfo == null)
				{
					throw new InvalidOperationException("Root host blob and compression id are required to continue.");
				}
				AddQueriedHostBlobsToCache(dictionary);
				if (changesQuery != null)
				{
					SetChangesQueryResultsRespectingQuota(changesQuery, hostChangesQuery, transactionContext);
				}
				SetBlobQueryQueriesResults(enumerable, transactionContext);
				foreach (IdCompressionInfoQuery item3 in queries.OfType<IdCompressionInfoQuery>())
				{
					item3.IdCompressionInfo = IdCompressionInfo;
				}
				foreach (BlackBoxQuery item4 in queries.OfType<BlackBoxQuery>())
				{
					item4.BlackBox = BlackBox;
				}
			}
		}
	}

	private HostBlob GetRoot(TransactionContext transactionContext)
	{
		return _hostBlobsCache.GetRoot(transactionContext);
	}

	private void SetBlobQueryQueriesResults(IEnumerable<BlobQuery> queries, TransactionContext transactionContext)
	{
		checked
		{
			foreach (BlobQuery query in queries)
			{
				if (query.StorageToken == 0)
				{
					throw new CatastrophicBugException("0 StorageToken should have already been mapped");
				}
				if (!_hostBlobsCache.TryGet(query.StorageToken, out var hostBlob))
				{
					throw new CatastrophicBugException("Host blob cache must have been fufilled");
				}
				query.QueriedBlob = hostBlob.GetBlob(query.BlobId, logBlobRead: true);
				Blob queriedBlob = query.QueriedBlob;
				if (queriedBlob == null && query.StorageToken == 2 && transactionContext == TransactionContext.MultiSession && _hostBlobsCache.TryGet(1uL, out hostBlob))
				{
					query.QueriedBlob = hostBlob.GetBlob(query.BlobId, logBlobRead: true);
				}
				if (queriedBlob != null)
				{
					_metrics.TheBlobStoreMetrics.ReadBlobsFound++;
					_metrics.TheBlobStoreMetrics.ReadBlobBytes += (ulong)queriedBlob.Data.Length;
				}
			}
		}
	}

	private void SetChangesQueryResultsRespectingQuota(ChangesQuery changesQuery, HostBlobStore.ChangesQuery hostChangesQuery, TransactionContext transactionContext)
	{
		List<Blob> list = new List<Blob>();
		bool flag = false;
		bool flag2 = false;
		ulong num = (ulong)(((long?)changesQuery.BlobBytesQuota) ?? (-1L));
		ulong val = changesQuery.WaterlineBsn;
		List<HostBlobStore.Blob> list2 = new List<HostBlobStore.Blob>(hostChangesQuery.QueriedBlobs.Where((HostBlobStore.Blob b) => b.HostBlobId < 51 || b.HostBlobId > 99));
		HashSet<BlobId> hashSet = new HashSet<BlobId>();
		checked
		{
			if (hostChangesQuery.IncludeMultiSessionUpdateHostBlobs)
			{
				if (num != ulong.MaxValue)
				{
					throw new NotSupportedException("Processing quoted multi-session query request is not supported.");
				}
				list2.Sort((HostBlobStore.Blob a, HostBlobStore.Blob b) => -a.Bsn.CompareTo(b.Bsn));
			}
			else
			{
				list2.Sort((HostBlobStore.Blob a, HostBlobStore.Blob b) => a.Bsn.CompareTo(b.Bsn));
			}
			foreach (HostBlobStore.Blob item in list2)
			{
				if (item.Bsn > hostChangesQuery.NewWaterlineBsn)
				{
					string message = string.Format(CultureInfo.InvariantCulture, "InternalImplementationFailure queried blob BSN {0} > updated waterline {1}", new object[2] { item.Bsn, hostChangesQuery.NewWaterlineBsn });
					Log.WriteTag(35129315u, ComponentId.BlobAggregator, Log.Level.Critical, message);
					throw new ErrorExceptionTag(35129344u, ErrorValue.InternalImplementationFailure1, message);
				}
				if (!_hostBlobsCache.TryGet(item.HostBlobId, out var hostBlob))
				{
					hostBlob = HostBlob.FromExisting(item, IdCompressionInfo.GuidTable);
					_hostBlobsCache.Add(item.HostBlobId, hostBlob);
				}
				IList<BlobAggregatorBlob> blobs = hostBlob.Blobs;
				ulong num2 = blobs.Aggregate(0uL, (ulong acc, BlobAggregatorBlob blob) => acc + (ulong)blob.Data.Length);
				if (num2 > num)
				{
					num = 0uL;
					if (flag2)
					{
						flag = true;
						break;
					}
				}
				else
				{
					num -= num2;
				}
				Dictionary<BlobId, ulong> dictionary = new Dictionary<BlobId, ulong>();
				foreach (BlobAggregatorBlob blob in hostBlob.Blobs)
				{
					if (!hostChangesQuery.IncludeMultiSessionUpdateHostBlobs || !hashSet.Contains(blob.BlobId))
					{
						hostBlob.LogMetricsForReadBlob(blob);
						hashSet.Add(blob.BlobId);
						list.Add(blob);
						dictionary.Add(blob.BlobId, blob.Bsn);
						_metrics.TheBlobStoreMetrics.ChangeQueriedBlobs++;
						_metrics.TheBlobStoreMetrics.ChangeQueriedBlobBytes += (ulong)blob.Data.Length;
					}
				}
				val = Math.Max(val, item.Bsn);
				flag2 = true;
				Log.WriteTag(35129345u, ComponentId.BlobAggregator, Log.Level.VerboseEx, "Changed HostBlobId={0} with {1} blobs: {2}", item.HostBlobId.ToString(CultureInfo.InvariantCulture), dictionary.Count().ToString(CultureInfo.InvariantCulture), string.Join(", ", dictionary.Keys.Select((BlobId blobId) => blobId.ToString())));
			}
			if (!hostChangesQuery.AreChangesIncomplete && !flag && hostChangesQuery.QueriedBlobs.All((HostBlobStore.Blob x) => x.HostBlobId != 1 && (x.HostBlobId != 2 || HostServices.Current.BlobAggregatorMultiSessionRootAllocatedForUserBlobs)))
			{
				HostBlob root = GetRoot(hostChangesQuery.IncludeMultiSessionUpdateHostBlobs ? TransactionContext.FinalMultiSession : transactionContext);
				IEnumerable<BlobAggregatorBlob> enumerable = root.Blobs.Where((BlobAggregatorBlob x) => !changesQuery.ExcludeFilter.ShouldExcludeBlobWithTag(x.Properties.Tag));
				list.AddRange(enumerable);
				foreach (BlobAggregatorBlob item2 in enumerable)
				{
					root.LogMetricsForReadBlob(item2);
				}
				if (enumerable.Any())
				{
					val = Math.Max(val, enumerable.Max((BlobAggregatorBlob x) => x.Bsn));
				}
			}
			changesQuery.QueriedBlobs = list;
			changesQuery.NewWaterlineBsn = Math.Max(val, flag ? 0 : hostChangesQuery.NewWaterlineBsn);
			changesQuery.AreChangesIncomplete = hostChangesQuery.AreChangesIncomplete || flag;
		}
	}

	private void AddQueriedHostBlobsToCache(Dictionary<ulong, HostBlobStore.BlobQuery> hostBlobQueries)
	{
		foreach (KeyValuePair<ulong, HostBlobStore.BlobQuery> hostBlobQuery in hostBlobQueries)
		{
			if (hostBlobQuery.Value.HostBlobId == 1 || (hostBlobQuery.Value.HostBlobId == 2 && !HostServices.Current.BlobAggregatorMultiSessionRootAllocatedForUserBlobs))
			{
				continue;
			}
			HostBlob hostBlob;
			if (hostBlobQuery.Value.QueriedBlob != null)
			{
				if (hostBlobQuery.Value.HostBlobId != hostBlobQuery.Value.QueriedBlob.HostBlobId)
				{
					Log.WriteTag(35129346u, ComponentId.BlobAggregator, Log.Level.Critical, "InternalImplementationFailure host blob ids inconsistent");
					throw new ErrorExceptionTag(35129347u, ErrorValue.InternalImplementationFailure2, "InternalImplementationFailure host blob ids inconsistent");
				}
				hostBlob = HostBlob.FromExisting(hostBlobQuery.Value.QueriedBlob, IdCompressionInfo.GuidTable);
			}
			else
			{
				hostBlob = HostBlob.FromNew(hostBlobQuery.Value.HostBlobId, BlobCommitType.CommittedBlob);
			}
			_hostBlobsCache.Add(hostBlob.HostBlobId, hostBlob);
		}
	}

	private void ExecuteBlobAndChangesQueries(Dictionary<ulong, HostBlobStore.BlobQuery> hostBlobQueries, HostBlobStore.ChangesQuery hostChangesQuery)
	{
		IEnumerable<StoreQuery> enumerable = null;
		if (hostChangesQuery != null && hostBlobQueries.Count > 0)
		{
			enumerable = hostBlobQueries.Values.Concat(new StoreQuery[1] { hostChangesQuery });
		}
		else if (hostBlobQueries.Count > 0)
		{
			enumerable = hostBlobQueries.Values;
		}
		else if (hostChangesQuery != null)
		{
			enumerable = new StoreQuery[1] { hostChangesQuery };
		}
		if (enumerable != null)
		{
			using (ComponentTracer.Create(ComponentId.BlobAggregator, Log.Level.VerboseEx, "ExecuteBlobAndChangesQueries", "d:\\dbs\\el\\zlt\\dev\\cobalt\\CobaltCore\\Legacy\\BlobAggregator.cs", 480))
			{
				_hostBlobStore.ExecuteQuery(enumerable);
			}
		}
	}

	private void PopulateHostBlobQueriesMap(IEnumerable<BlobQuery> blobQueries, Dictionary<ulong, HostBlobStore.BlobQuery> hostBlobQueries, TransactionContext transactionContext)
	{
		foreach (BlobQuery blobQuery2 in blobQueries)
		{
			if (blobQuery2.BlobId.IsNil)
			{
				throw new ArgumentException("BlobQuery.BlobId cannot be nil");
			}
			if (blobQuery2.QueriedBlob != null)
			{
				throw new ArgumentException("BlobQuery.QueriedBlob must be null");
			}
			if (blobQuery2.StorageToken == 0)
			{
				if (transactionContext == TransactionContext.Normal)
				{
					blobQuery2.StorageToken = 1uL;
				}
				else
				{
					blobQuery2.StorageToken = 2uL;
				}
			}
			if (!_hostBlobsCache.Contains(blobQuery2.StorageToken) && blobQuery2.StorageToken != 0 && blobQuery2.StorageToken != 1 && (blobQuery2.StorageToken != 2 || HostServices.Current.BlobAggregatorMultiSessionRootAllocatedForUserBlobs) && !hostBlobQueries.TryGetValue(blobQuery2.StorageToken, out var value))
			{
				HostBlobStore.BlobQuery blobQuery = new HostBlobStore.BlobQuery();
				blobQuery.HostBlobId = blobQuery2.StorageToken;
				blobQuery.IncludeMultiSessionUpdateHostBlobs = transactionContext != TransactionContext.Normal;
				value = blobQuery;
				hostBlobQueries.Add(value.HostBlobId, value);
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
		_hostBlobsCache = new HostBlobsCache();
	}

	public override void SetBlobGroupings(BlobGroupings blobGroupings)
	{
	}

	public override bool IsBlobCached(ulong storageToken)
	{
		return _hostBlobsCache.Contains(storageToken);
	}

	private HostBlob GetHostBlob(HostBlobStore hostBlobStore, ulong hostBlobId, TransactionContext transactionContext)
	{
		_hostBlobsCache.Add(hostBlobStore, new ulong[1] { hostBlobId }, transactionContext);
		if (_hostBlobsCache.TryGet(hostBlobId, out var hostBlob))
		{
			return hostBlob;
		}
		return null;
	}

	private IdCompressionInfo GetIdCompressionInfo(TransactionContext transactionContext)
	{
		if (transactionContext == TransactionContext.Normal)
		{
			GetHostBlob(_hostBlobStore, 1uL, transactionContext);
		}
		else
		{
			GetHostBlob(_hostBlobStore, 2uL, transactionContext);
		}
		return IdCompressionInfo;
	}

	private BlackBox GetBlackBox(TransactionContext transactionContext)
	{
		if (transactionContext == TransactionContext.Normal)
		{
			GetHostBlob(_hostBlobStore, 1uL, transactionContext);
		}
		else
		{
			GetHostBlob(_hostBlobStore, 2uL, transactionContext);
		}
		return BlackBox;
	}

	private StoreMap GetStoreMap(TransactionContext transactionContext)
	{
		if (transactionContext == TransactionContext.Normal)
		{
			return GetHostBlob(_hostBlobStore, 1uL, transactionContext).StoreMap ?? StoreMap.Empty;
		}
		return GetHostBlob(_hostBlobStore, 2uL, transactionContext).StoreMap ?? StoreMap.Empty;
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
}
