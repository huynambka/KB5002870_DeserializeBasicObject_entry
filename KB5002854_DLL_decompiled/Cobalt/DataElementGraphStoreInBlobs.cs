using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Globalization;
using System.Linq;
using Cobalt.Base;
using Cobalt.Base.Collections;
using Cobalt.Base.Graphing;
using Cobalt.Base.IO;
using Cobalt.BlobStorage;
using Cobalt.CellStorage;
using Cobalt.FragmentStorage;

namespace Cobalt;

public class DataElementGraphStoreInBlobs : DataElementGraphStore
{
	public class UpdateOptions : DataElementGraphUpdateOptions
	{
		public ExtendedCoherencyMode ExtendedCoherencyMode { get; private set; }

		public UserAgent UserAgent { get; private set; }

		public bool CommitMultiSessionTransaction { get; private set; }

		public StoreUpdateOptions StoreUpdateOptions { get; private set; }

		public UpdateOptions(ExtendedCoherencyMode extendedCoherencyMode = ExtendedCoherencyMode.None, UserAgent userAgent = null, bool commitMultiSessionTransaction = false, StoreUpdateOptions storeUpdateOptions = null)
		{
			ExtendedCoherencyMode = extendedCoherencyMode;
			UserAgent = userAgent;
			CommitMultiSessionTransaction = commitMultiSessionTransaction;
			StoreUpdateOptions = storeUpdateOptions;
		}

		public UpdateOptions(DataElementGraphUpdateOptions dataElementGraphUpdateOptions)
			: base(dataElementGraphUpdateOptions)
		{
		}
	}

	public class CommitOptions
	{
		public SerialNumberKnowledge.Builder SerialNumberKnowledgeBuilder { get; set; }

		public ulong ClientCurrentWaterline { get; set; }

		public Knowledge ClientCurrentKnowledge { get; set; }

		public ulong UpdatedWaterline { get; set; }

		public IImmutableList<ContentProperty> ContentProperties { get; set; }
	}

	public class OurObjectGroupNode : ObjectGroupNode
	{
		private readonly DataElementGraphStoreInBlobs _store;

		private readonly DataElementGraph.DataElementInfo _dataElementInfo;

		private bool _loaded;

		public override ulong SerializedSize => checked(base.SerializedSize + _dataElementInfo.SerializedSize);

		public OurObjectGroupNode(DataElementGraphStoreInBlobs store, DataElementGraphNodeId id, DataElementGraph.DataElementInfo dataElementInfo)
			: base(id, dataElementInfo.SerialNumber, dataElementInfo.RefCount)
		{
			_store = store;
			_dataElementInfo = dataElementInfo;
		}

		protected override void LoadObjectStates()
		{
			EnsureLoaded();
			base.LoadObjectStates();
		}

		protected override void LoadOriginalRevisionSerialNumber()
		{
			EnsureLoaded();
			base.LoadOriginalRevisionSerialNumber();
		}

		private void EnsureLoaded()
		{
			if (!_loaded)
			{
				ObjectGroup objectGroup = (ObjectGroup)_store.LoadAndCacheDataElement(Id, nullIfNotFound: false, BlobTagExcludeFilter.None);
				SetLoadedObjectStates((IEnumerable<ObjectStateInObjectGroup>)objectGroup.ObjectStates);
				SetLoadedOriginalRevisionSerialNumber(objectGroup.OriginalRevisionSerialNumber);
				_loaded = true;
			}
		}
	}

	public class UpdateImpl : DataElementGraphStoreUpdate
	{
		private readonly DataElementCollection _multiSessionOrphanDataElements = new DataElementCollection();

		private readonly DataElementGraphStoreInBlobs _store;

		private readonly UpdateOptions _updateOptions;

		private BxStore.Update _pendingUpdate;

		private BatchReserveBsnAllocator _batchReserveBsnAllocator;

		private ExtendedGuid.Allocator _extendedGuidAllocator;

		private DataElementGraphOnStore.MasterInfo _masterInfo;

		private DataElementGraphOnStore.ExtendedCoherencyInfo _updatedExtendedCoherencyInfo;

		public override ExtendedGuid.Allocator GuidAllocator => _extendedGuidAllocator;

		public override BlackBoxWriter BlackBoxWriter => _pendingUpdate.BlackBoxWriter;

		public IdCompressionInfoRw IdCompressionInfo { get; private set; }

		public CollabVectorClock CollabVectorClock { get; private set; }

		public bool IsExtendedCoherencyUpdate => _updateOptions.ExtendedCoherencyMode != ExtendedCoherencyMode.None;

		private CellStorageConfig Config => _store._config;

		private TransactionContext CurrentTransactionContext => _pendingUpdate.TransactionContext;

		public UpdateImpl(DataElementGraphUpdateOptions dataElementGraphUpdateOptions, DataElementGraphStoreInBlobs store)
			: base(store)
		{
			_store = store;
			_updateOptions = dataElementGraphUpdateOptions as UpdateOptions;
			_updateOptions = _updateOptions ?? new UpdateOptions(dataElementGraphUpdateOptions);
			if (_updateOptions.CommitMultiSessionTransaction && _store.CurrentTransactionContext != TransactionContext.MultiSession)
			{
				throw new InvalidOperationException("Cannot specify CommitMultiSessionTransaction for a store that is not in the multi-session context");
			}
			StoreUpdateOptions options = new StoreUpdateOptions(_updateOptions.CommitMultiSessionTransaction ? TransactionContext.FinalMultiSession : _store.CurrentTransactionContext);
			_pendingUpdate = _store._bxStore.CreateUpdate(options);
			_batchReserveBsnAllocator = new BatchReserveBsnAllocator(_pendingUpdate, 24);
			_pendingUpdate.UpdatingAgent = this;
			IdCompressionInfo = new IdCompressionInfoRw(_store.TheIdCompressionInfo);
			CollabVectorClock = _store.TheCollabVectorClock;
			if (_store.TheMasterInfo != null)
			{
				_masterInfo = new DataElementGraphOnStore.MasterInfo(_store.TheMasterInfo);
			}
			else
			{
				ArrayGuid dataElementKnowledgeGuid = ((!Config.UseWaterlineGuidForSerialNumberKnowledge || Config.WaterlineGuid == ArrayGuid.Empty || Config.WaterlineGuid.NotGuid() == ArrayGuid.Empty) ? ArrayGuid.NewGuid() : Config.WaterlineGuid);
				_masterInfo = new DataElementGraphOnStore.MasterInfo
				{
					DataElementKnowledgeGuid = dataElementKnowledgeGuid,
					IndexKnowledgeGuid = dataElementKnowledgeGuid.NotGuid()
				};
				_masterInfo.Lineage.SetMaxGenerations(Config.MaxGenerationsInLineage);
				IdCompressionInfo.AddGuidToGuidTable(_masterInfo.DataElementKnowledgeGuid, _masterInfo.IndexKnowledgeGuid);
			}
			_updatedExtendedCoherencyInfo = new DataElementGraphOnStore.ExtendedCoherencyInfo(_store.TheExtendedCoherencyInfo);
			try
			{
				AllocateExtendedGuidRange(uint.MaxValue, opportunisticallyReserve: true, out var allocatedRange, out var _, primary: false);
				_extendedGuidAllocator = new ExtendedGuid.Allocator(allocatedRange);
			}
			catch (ErrorException ex)
			{
				if (ex.Error.ErrorValue != ErrorValue.UnableToAllocateId)
				{
					throw;
				}
				_extendedGuidAllocator = null;
			}
		}

		public void Commit()
		{
			Commit(null, null, RootUpdate.NoUpdate, Enumerable.Empty<NodeCommitInfo>());
		}

		public void AddMultiSessionOrphanDataElement(DataElement dataElement)
		{
			if (CurrentTransactionContext != TransactionContext.MultiSession)
			{
				throw new InvalidOperationException("Only valid during a multi-session transactions");
			}
			if (dataElement.IsEphemeral)
			{
				throw new InvalidOperationException("Multi-session orphan cannot be an ephmeral data element");
			}
			_multiSessionOrphanDataElements.Add(dataElement);
		}

		public override ISortedDictionary<BinaryId, DataElementGraphNodeId> GetWriteableIndexForNode(DataElementGraphNodeId id, bool useSharedIndex)
		{
			IndexLoadResult? indexLoadResult = _store.LoadIndexEntry(id);
			if (!indexLoadResult.HasValue)
			{
				return new SortedDictionaryInList<BinaryId, DataElementGraphNodeId>();
			}
			return indexLoadResult.Value.Edges.GetSortedDictionary();
		}

		protected override void OnCommit(DataElementGraphNew graph, object commitArgs, RootUpdate rootUpdate, IEnumerable<NodeCommitInfo> nodeCommitInfos)
		{
			checked
			{
				using (new LogScope(ComponentId.DataElementGraphBlobStore, Log.Level.VerboseEx, "DataElementGraphStoreInBlobs.Commit"))
				{
					CommitOptions commitOptions = ((CommitOptions)commitArgs) ?? new CommitOptions();
					if (CurrentTransactionContext != TransactionContext.MultiSession)
					{
						for (int num = _store.TheExtendedCoherencyInfo.OrphanedDataElementIds.Count - 1; num >= 0; num--)
						{
							DataElementId dataElementId = _store.TheExtendedCoherencyInfo.OrphanedDataElementIds[num];
							DataElementGraphNode node = graph.GetNode(new DataElementGraphNodeId(dataElementId));
							if (node != null)
							{
								if (!IsExtendedCoherencyUpdate && node.RefCount <= 0)
								{
									_pendingUpdate.DeleteBlobCollection(new BinaryId[1] { dataElementId.Value });
									if (Log.IsEnabled(ComponentId.DataElementGraphBlobStore, Log.Level.VerboseEx))
									{
										Log.WriteTag(23660131u, ComponentId.DataElementGraphBlobStore, Log.Level.VerboseEx, "Deleting extended coherency orphan DE={0}", dataElementId.ToString());
									}
								}
								if (IsExtendedCoherencyUpdate && node.RefCount > 0)
								{
									_updatedExtendedCoherencyInfo.OrphanedDataElementIds.RemoveAt(num);
									if (Log.IsEnabled(ComponentId.DataElementGraph, Log.Level.VerboseEx))
									{
										Log.WriteTag(24950223u, ComponentId.DataElementGraph, Log.Level.VerboseEx, "Removing DE={0} from Extended Coherency Info. The Data Element has been reattached.", dataElementId.ToString());
									}
								}
							}
						}
						if (!IsExtendedCoherencyUpdate)
						{
							_pendingUpdate.DeleteBlobCollection(new BinaryId[1] { DataElementGraphOnStore.ExtendedCoherencyBlobId });
							_updatedExtendedCoherencyInfo = new DataElementGraphOnStore.ExtendedCoherencyInfo();
							Log.WriteTag(23660160u, ComponentId.DataElementGraphBlobStore, Log.Level.VerboseEx, "Deleting extended coherency info (if any)");
						}
					}
					if (CurrentTransactionContext == TransactionContext.MultiSession)
					{
						List<DataElement> list = new List<DataElement>();
						foreach (IGrouping<DataElementId, DataElementFragmentBase> item in from x in _multiSessionOrphanDataElements.OfType<DataElementFragmentBase>()
							group x by x.FragmentOf)
						{
							DataElement dataElement = DataElementFragmentStorage.Add(_pendingUpdate, item.ToList());
							if (dataElement != null)
							{
								list.Add(dataElement);
							}
						}
						foreach (DataElement item2 in _multiSessionOrphanDataElements.Where((DataElement x) => !(x is DataElementFragmentBase)).Concat(list))
						{
							DataElement dataElement2 = item2;
							if (item2 is DataElementFragmentBase dataElementFragmentBase)
							{
								dataElement2 = DataElementFragmentStorage.Add(_pendingUpdate, dataElementFragmentBase);
							}
							if (dataElement2 != null)
							{
								SerializeDataElementToBlobs(graph, dataElement2, out var blobs, out var _);
								_pendingUpdate.PutBlobCollection(dataElement2.Id.Value, blobs, BlobChangeFrequency.Frequent, DataElementGraphOnStore.DataElementCacheSerialization.SerializeToDecValue(dataElement2, _masterInfo.DataElementKnowledgeGuid, 0));
								if (Log.IsEnabled(ComponentId.DataElementGraphBlobStore, Log.Level.VerboseEx))
								{
									Log.WriteTag(23660161u, ComponentId.DataElementGraphBlobStore, Log.Level.VerboseEx, "Adding unconnected MRT orphan DE={0} ({1})", dataElement2.Id, dataElement2.GetType().Name);
								}
							}
						}
					}
					else if (_multiSessionOrphanDataElements.Any())
					{
						throw new ErrorExceptionTag(23660162u, ErrorValue.InternalImplementationFailure1);
					}
					Dictionary<DataElementGraphNodeId, int> dictionary = new Dictionary<DataElementGraphNodeId, int>();
					Dictionary<DataElementGraphNodeId, int> dictionary2 = new Dictionary<DataElementGraphNodeId, int>();
					using (new PersistedGraph<DataElementGraphNodeId, DataElementGraphNode, DataElementGraphNew, DataElementGraphNode, SingleRootId, DataElementGraphUpdate>.PushLoadScope(graph, revertScope: false, shouldLog: false))
					{
						foreach (NodeCommitInfo nodeCommitInfo in nodeCommitInfos)
						{
							DataElementGraphNode node2 = nodeCommitInfo.Node;
							int previousRefCount = nodeCommitInfo.PreviousRefCount;
							if (node2 is DataElementNode)
							{
								DataElementNode dataElementNode = (DataElementNode)node2;
								dictionary.Add(dataElementNode.Id, dataElementNode.RefCount);
								if (_multiSessionOrphanDataElements.Contains(dataElementNode.Id.AsDataElementId))
								{
									throw new InvalidOperationException("Conflicting add of multi-session orphan and data element node");
								}
								bool flag = false;
								if (_store._multiSessionDataElements.TryGetValue(dataElementNode, out var value))
								{
									flag = value == dataElementNode.GetContentAndEdgeHash();
								}
								if (previousRefCount == 0 && !flag)
								{
									SerializeDataElementNodeToBlobs(graph, dataElementNode, out var blobs2, out var assignedSerialNumber2);
									node2.SerialNumber = assignedSerialNumber2;
									_pendingUpdate.PutBlobCollection(dataElementNode.Id.Value, blobs2, BlobChangeFrequency.Frequent, DataElementGraphOnStore.DataElementCacheSerialization.SerializeToDecValue(dataElementNode, _masterInfo.DataElementKnowledgeGuid));
									if (Log.IsEnabled(ComponentId.DataElementGraphBlobStore, Log.Level.VerboseEx))
									{
										Log.WriteTag(23660163u, ComponentId.DataElementGraphBlobStore, Log.Level.VerboseEx, "Adding new DE={0}, RefCount={1}", node2, node2.RefCount);
									}
								}
								else if (dataElementNode.RefCount == 0 && !flag)
								{
									if (IsExtendedCoherencyUpdate)
									{
										_updatedExtendedCoherencyInfo.OrphanedDataElementIds.Add(dataElementNode.Id.AsDataElementId);
										if (Log.IsEnabled(ComponentId.DataElementGraphBlobStore, Log.Level.VerboseEx))
										{
											Log.WriteTag(23660164u, ComponentId.DataElementGraphBlobStore, Log.Level.VerboseEx, "Adding DE to extended coherency info as orphan, DE={0}", dataElementNode.Id.ToString());
										}
										_pendingUpdate.UpdateBlobCollectionInfo(dataElementNode.Id.Value, DataElementGraphOnStore.DataElementCacheSerialization.SerializeToDecValue(dataElementNode, _masterInfo.DataElementKnowledgeGuid));
									}
									else
									{
										_pendingUpdate.DeleteBlobCollection(new BinaryId[1] { dataElementNode.Id.Value });
										if (Log.IsEnabled(ComponentId.DataElementGraphBlobStore, Log.Level.VerboseEx))
										{
											Log.WriteTag(23660165u, ComponentId.DataElementGraphBlobStore, Log.Level.VerboseEx, "Deleting orphan DE={0}", dataElementNode.Id.ToString());
										}
									}
								}
								else
								{
									_pendingUpdate.UpdateBlobCollectionInfo(dataElementNode.Id.Value, DataElementGraphOnStore.DataElementCacheSerialization.SerializeToDecValue(dataElementNode, _masterInfo.DataElementKnowledgeGuid));
									if (Log.IsEnabled(ComponentId.DataElementGraphBlobStore, Log.Level.VerboseEx))
									{
										Log.WriteTag(23660166u, ComponentId.DataElementGraphBlobStore, Log.Level.VerboseEx, "Updating DE info for DE={0} (ref count changed), RefCount={1}", node2, node2.RefCount);
									}
								}
								continue;
							}
							if (node2 is IndexNode)
							{
								IndexNode indexNode = (IndexNode)node2;
								dictionary2.Add(indexNode.Id, indexNode.RefCount);
								_store._cachedIndexLoadResults.Remove(indexNode.Id);
								if (node2 is CellNodeX cellNodeX && IsExtendedCoherencyUpdate && !cellNodeX.PreviousCellRevisionIdNotPersisted.IsNil)
								{
									_updatedExtendedCoherencyInfo.CoherentRevisions.Add(new Tuple<CellId, RevisionId>(cellNodeX.CellId, cellNodeX.PreviousCellRevisionIdNotPersisted));
								}
								if (node2.RefCount == 0)
								{
									_pendingUpdate.UpdateIndex(DataElementGraphOnStore.StorageIndexId, indexNode.Id.Value, BxStore.IndexValue.Nil, 0uL);
									if (Log.IsEnabled(ComponentId.DataElementGraphBlobStore, Log.Level.VerboseEx))
									{
										Log.WriteTag(23660167u, ComponentId.DataElementGraphBlobStore, Log.Level.VerboseEx, "Deleting index entry, id={0}", indexNode.Id.ToString());
									}
									continue;
								}
								BxStore.IndexEntry indexEntry = _pendingUpdate.UpdateIndex(DataElementGraphOnStore.StorageIndexId, indexNode.Id.Value, new BxStore.IndexValue(DataElementGraphOnStore.IndexSerialization.SerializeToValue(indexNode)), _batchReserveBsnAllocator.AllocateBsn());
								if (Log.IsEnabled(ComponentId.DataElementGraphBlobStore, Log.Level.VerboseEx))
								{
									Log.WriteTag(23660168u, ComponentId.DataElementGraphBlobStore, Log.Level.VerboseEx, "Updating index entry, id={0}, value={1}, refs={2}", indexNode.Id.ToString(), node2.ToString(), node2.RefCount);
								}
								indexNode.SerialNumber = new SerialNumber(_masterInfo.IndexKnowledgeGuid, indexEntry.Bsn);
								continue;
							}
							throw new MissingCodeException();
						}
					}
					if (rootUpdate.RootUpdated)
					{
						BxStore.IndexEntry indexEntry2 = _pendingUpdate.UpdateIndex(DataElementGraphOnStore.StorageIndexId, new DataElementGraphNodeId(IndexNodeId.Root).Value, new BxStore.IndexValue(DataElementGraphOnStore.IndexSerialization.SerializeToValue(1, IndexNodeType.Root, rootUpdate.UpdatedRootId)), _batchReserveBsnAllocator.AllocateBsn());
						graph.RootSerialNumber = new SerialNumber(_masterInfo.IndexKnowledgeGuid, indexEntry2.Bsn);
						_store._cachedIndexLoadResults.Remove(DataElementGraphNodeId.Root);
						if (rootUpdate.UpdatedRoot is StorageManifestNode storageManifestNode)
						{
							_masterInfo.CachedCellSchemaId = storageManifestNode.SchemaId;
						}
					}
					if (_pendingUpdate.TransactionContext == TransactionContext.FinalMultiSession)
					{
						BxStore.ChangesQuery changesQuery = new BxStore.ChangesQuery();
						changesQuery.IndexIdQuery = BxStoreOnBlobStore.BlobCollectionIndexId;
						changesQuery.IndexChangesOnly = true;
						BxStore.ChangesQuery changesQuery2 = changesQuery;
						BxStore.MultiSessionModificationsQuery multiSessionModificationsQuery = new BxStore.MultiSessionModificationsQuery();
						multiSessionModificationsQuery.IndexId = DataElementGraphOnStore.StorageIndexId;
						BxStore.MultiSessionModificationsQuery multiSessionModificationsQuery2 = multiSessionModificationsQuery;
						_store.ExecuteBxStoreQueries(changesQuery2, multiSessionModificationsQuery2);
						BinaryId[] blobCollectionIds = multiSessionModificationsQuery2.BlobCollectionIds;
						foreach (BinaryId binaryId in blobCollectionIds)
						{
							if (DataElementGraphOnStore.IsKnownMutableBlob(binaryId))
							{
								continue;
							}
							DataElementGraphNodeId dataElementGraphNodeId = new DataElementGraphNodeId(binaryId);
							if (!dictionary.TryGetValue(dataElementGraphNodeId, out var value2))
							{
								BxStore.BlobCollectionInfoQuery blobCollectionInfoQuery = new BxStore.BlobCollectionInfoQuery();
								blobCollectionInfoQuery.BlobCollectionId = dataElementGraphNodeId.Value;
								BxStore.BlobCollectionInfoQuery blobCollectionInfoQuery2 = blobCollectionInfoQuery;
								if (blobCollectionInfoQuery2.BlobCollectionInfo == null || blobCollectionInfoQuery2.BlobCollectionInfo.Length == 0)
								{
									continue;
								}
								_store.ExecuteBxStoreQueries(blobCollectionInfoQuery2);
								_ = blobCollectionInfoQuery2.BlobCollectionInfo;
								DataElementGraph.DataElementInfo dataElementInfo = DataElementGraphOnStore.DataElementCacheSerialization.ReadDecValue(blobCollectionInfoQuery2.BlobCollectionInfo, _masterInfo.DataElementKnowledgeGuid);
								value2 = dataElementInfo.RefCount;
							}
							if (value2 > 0)
							{
								_pendingUpdate.CommitMultiSessionUpdateBlob(binaryId);
								Log.WriteTag(23660169u, ComponentId.DataElementGraphBlobStore, Log.Level.VerboseEx, "Committing previously written multi-session DE={0}", dataElementGraphNodeId);
							}
							else
							{
								Log.WriteTag(23660170u, ComponentId.DataElementGraphBlobStore, Log.Level.VerboseEx, "Previously written multi-session DE={0} is no longer referenced ", dataElementGraphNodeId);
							}
						}
						blobCollectionIds = multiSessionModificationsQuery2.Keys;
						foreach (BinaryId binaryId2 in blobCollectionIds)
						{
							DataElementGraphNodeId dataElementGraphNodeId2 = new DataElementGraphNodeId(binaryId2);
							if (!dictionary2.TryGetValue(dataElementGraphNodeId2, out var value3))
							{
								value3 = _store.LoadIndexEntry(dataElementGraphNodeId2).Value.RefCount;
							}
							if (value3 > 0)
							{
								_pendingUpdate.CommitMultiSessionIndexUpdate(DataElementGraphOnStore.StorageIndexId, binaryId2);
								Log.WriteTag(23660171u, ComponentId.DataElementGraphBlobStore, Log.Level.VerboseEx, "Committing previously written multi-session Index Key={0}", dataElementGraphNodeId2);
							}
							else
							{
								Log.WriteTag(23660172u, ComponentId.DataElementGraphBlobStore, Log.Level.VerboseEx, "Previously written multi-session DE={0} is no longer referenced ", dataElementGraphNodeId2);
							}
						}
					}
					_masterInfo.Lineage.CreateNewGenerationId();
					BuildNumber buildNumber = HostServices.Current.GetBuildNumber();
					if (_masterInfo.MaxSerialNumberBsn == 0)
					{
						_masterInfo.CreationTime = DateTime.UtcNow;
						_masterInfo.CreationBuildNumber = buildNumber;
					}
					ulong maxSerialNumberBsn = _masterInfo.MaxSerialNumberBsn;
					_masterInfo.MaxSerialNumberBsn = _pendingUpdate.AllocateBsn();
					_batchReserveBsnAllocator = null;
					if (_masterInfo.IsDirty)
					{
						_masterInfo.LastModifiedTime = DateTime.UtcNow;
						_masterInfo.LastModifiedBuildNumber = buildNumber;
						_masterInfo.LastModifiedUserAgent = _updateOptions.UserAgent;
						_masterInfo.ChangeCount++;
						if (_masterInfo.BuildNumberRangeMin.IsNil || buildNumber < _masterInfo.BuildNumberRangeMin)
						{
							_masterInfo.BuildNumberRangeMin = buildNumber;
						}
						if (_masterInfo.BuildNumberRangeMax.IsNil || buildNumber > _masterInfo.BuildNumberRangeMax)
						{
							_masterInfo.BuildNumberRangeMax = buildNumber;
						}
						_pendingUpdate.PutBlobCollection(DataElementGraphOnStore.MasterBlobId, BlobChangeFrequency.Frequent, null, false, new BxStore.Blob(0u, _pendingUpdate.AllocateBsn(), _masterInfo.Serialize(), new BxStore.BlobProperties(BlobTag.General, 0u, uint.MaxValue, nonAggregatable: false, isMutable: true)));
						Log.WriteTag(23660173u, ComponentId.DataElementGraphBlobStore, Log.Level.Verbose, "Updating master info");
					}
					if (CollabVectorClock.IsDirty)
					{
						_pendingUpdate.PutBlobCollection(DataElementGraphOnStore.CollabVectorClockBlobId, BlobChangeFrequency.Frequent, null, false, new BxStore.Blob(0u, _pendingUpdate.AllocateBsn(), CollabVectorClock.Serialize(), new BxStore.BlobProperties(BlobTag.General, 0u, uint.MaxValue, nonAggregatable: false, isMutable: true)));
						Log.WriteTag(23660174u, ComponentId.DataElementGraphBlobStore, Log.Level.Verbose, "Updating CollabVectorClock");
					}
					if (_extendedGuidAllocator != null)
					{
						IdCompressionInfo.CommitOpportunisticExtendedGuidRange(new ExtendedGuidRange(_extendedGuidAllocator.PreAllocatedGuid, _extendedGuidAllocator.PreAllocatedIntegerRangeUsed), primary: false);
						_extendedGuidAllocator.ForceNewGuid();
						_extendedGuidAllocator = null;
					}
					IdCompressionInfo idCompressionInfo = new IdCompressionInfo(IdCompressionInfo);
					_pendingUpdate.IdCompressionInfo = idCompressionInfo;
					if (IdCompressionInfo.IsDirty)
					{
						Log.WriteTag(23660175u, ComponentId.DataElementGraphBlobStore, Log.Level.Verbose, "ID compression info was updated");
					}
					IdCompressionInfo = null;
					if (IsExtendedCoherencyUpdate)
					{
						if (!_updatedExtendedCoherencyInfo.CreationBsn.HasValue)
						{
							_updatedExtendedCoherencyInfo.CreationBsn = maxSerialNumberBsn;
						}
						_pendingUpdate.PutBlobCollection(DataElementGraphOnStore.ExtendedCoherencyBlobId, BlobChangeFrequency.Frequent, null, false, new BxStore.Blob(0u, _pendingUpdate.AllocateBsn(), _updatedExtendedCoherencyInfo.Serialize(), new BxStore.BlobProperties(BlobTag.General, 0u, uint.MaxValue, nonAggregatable: false, isMutable: true)));
						Log.WriteTag(23660176u, ComponentId.DataElementGraphBlobStore, Log.Level.Verbose, "Updating/adding extended coherency");
					}
					ContentProperties.UpdateProperties((IReadOnlyList<ContentProperty>)commitOptions.ContentProperties, DateTimeNow.GetUtc(), _pendingUpdate.GetIndex(DataElementGraphOnStore.ContentPropertiesIndexId), IsExtendedCoherencyUpdate);
					Log.WriteTag(23660177u, ComponentId.DataElementGraphBlobStore, Log.Level.Verbose, "Committing BxStore update");
					_pendingUpdate.Commit(out var bsnStart, out var bsnFinish, new BlobTag[4]
					{
						BlobTag.LeafOrOdbData,
						BlobTag.HashedData | BlobTag.LeafOrOdbData,
						BlobTag.HashedData,
						BlobTag.General
					});
					_store._expectedBxStoreRuntimeChangeCount = _store._bxStore.RuntimeChangeCount;
					_store._masterInfo = _masterInfo;
					_store._idCompressionInfo = idCompressionInfo;
					_store._extendedCoherencyInfo = _updatedExtendedCoherencyInfo;
					if (_store._transactionContext == TransactionContext.FinalMultiSession)
					{
						_store._transactionContext = TransactionContext.Normal;
					}
					if (_store._transactionContext != TransactionContext.MultiSession)
					{
						if (commitOptions.ClientCurrentWaterline >= bsnStart)
						{
							Log.WriteTag(23660178u, ComponentId.DataElementGraphBlobStore, Log.Level.Verbose, "Client waterline ({0}) above or equal to initial store waterline ({1}). Returning updated client waterline ({2})", commitOptions.ClientCurrentWaterline, bsnStart, bsnFinish);
							bsnStart = 0uL;
							commitOptions.UpdatedWaterline = bsnFinish;
						}
						else
						{
							SerialNumberKnowledge.Builder builder = new SerialNumberKnowledge.Builder();
							builder.AddSerialNumberRange(new SerialNumberRange(_masterInfo.DataElementKnowledgeGuid, new RangeSet(Range.CreateFromFirstLast(0, maxSerialNumberBsn))));
							builder.AddSerialNumberRange(new SerialNumberRange(_masterInfo.IndexKnowledgeGuid, new RangeSet(Range.CreateFromFirstLast(0, maxSerialNumberBsn))));
							ContainedKnowledge containedKnowledgeInput = builder.FinishBuild();
							SerialNumberKnowledge serialNumberKnowledge = ((commitOptions.ClientCurrentKnowledge != null) ? commitOptions.ClientCurrentKnowledge.GetContainedKnowledge<SerialNumberKnowledge>() : null);
							if (serialNumberKnowledge != null && serialNumberKnowledge.KnowsTheSameOrMore(containedKnowledgeInput))
							{
								Log.WriteTag(23660179u, ComponentId.DataElementGraphBlobStore, Log.Level.Verbose, "Client waterline ({0}) below current store waterline ({1}) but we were able to give back optimized knowledge anyway based on the serial number knowledge.", commitOptions.ClientCurrentWaterline, bsnStart);
								bsnStart = 0uL;
								commitOptions.UpdatedWaterline = bsnFinish;
							}
							else
							{
								Log.WriteTag(23660180u, ComponentId.DataElementGraphBlobStore, Log.Level.Verbose, "Client waterline ({0}) below current store waterline ({1}). Unabled to update client waterline", commitOptions.ClientCurrentWaterline, bsnStart);
								commitOptions.UpdatedWaterline = commitOptions.ClientCurrentWaterline;
							}
						}
						if (!Config.O15SharePointHackMainStoreChangeNotPersisted && commitOptions.SerialNumberKnowledgeBuilder != null)
						{
							commitOptions.SerialNumberKnowledgeBuilder.AddSerialNumberRange(new SerialNumberRange(_masterInfo.DataElementKnowledgeGuid, RangeSet.CreateFromFirstLast(bsnStart, _masterInfo.MaxSerialNumberBsn)));
							commitOptions.SerialNumberKnowledgeBuilder.AddSerialNumberRange(new SerialNumberRange(_masterInfo.IndexKnowledgeGuid, RangeSet.CreateFromFirstLast(bsnStart, _masterInfo.MaxSerialNumberBsn)));
						}
					}
					else
					{
						commitOptions.UpdatedWaterline = _store.CurrentStoreBsn;
					}
				}
			}
		}

		private void SerializeDataElementNodeToBlobs(DataElementGraphNew graph, DataElementNode node, out ImmutableList<BxStore.Blob> blobs, out SerialNumber assignedSerialNumber)
		{
			SerializeDataElementToBlobs(graph, node.GetDataElement(), out blobs, out assignedSerialNumber);
		}

		private void SerializeDataElementToBlobs(DataElementGraphNew graph, DataElement dataElement, out ImmutableList<BxStore.Blob> blobs, out SerialNumber assignedSerialNumber)
		{
			checked
			{
				using (new PushGlobalGuidTable(IdCompressionInfo.GuidTable))
				{
					if (Config.AllocateHashes != null)
					{
						ArrayGuid cellSchemaId = ((graph is CellDataElementGraph) ? ((CellDataElementGraph)graph).CellSchemaId : ArrayGuid.Empty);
						Atom hashableData = dataElement.GetHashableData();
						if (hashableData != null)
						{
							dataElement.Hashes.Merge(Config.AllocateHashes(hashableData, cellSchemaId));
						}
					}
					bool dataElementHasHashes = dataElement.Hashes.Count > 0;
					Func<ObjectStateInObjectGroup, BlobTag> objectGroupStateSelector;
					Func<ObjectDataBlobState, BlobTag> objectDataBlobStateSelector;
					if (graph != null && graph.TheSchemaType == DataElementGraphNew.SchemaType.GenericFda)
					{
						objectGroupStateSelector = delegate(ObjectStateInObjectGroup objectState)
						{
							if (objectState.IsLeaf && dataElementHasHashes)
							{
								return BlobTag.HashedData | BlobTag.LeafOrOdbData;
							}
							if (objectState.IsLeaf)
							{
								return BlobTag.LeafOrOdbData;
							}
							return (!dataElementHasHashes) ? BlobTag.General : BlobTag.HashedData;
						};
						objectDataBlobStateSelector = null;
					}
					else
					{
						objectGroupStateSelector = (ObjectStateInObjectGroup objectState) => BlobTag.General;
						objectDataBlobStateSelector = (ObjectDataBlobState objectDataBlobState) => (!dataElementHasHashes) ? BlobTag.LeafOrOdbData : (BlobTag.HashedData | BlobTag.LeafOrOdbData);
					}
					ICollection<Tuple<BlobTag, ICollection<Tuple<DataElement, FragmentReason>>>> collection = DataElementFragmentation.FragmentDataElement(dataElement, Config.StoreFragmentSize, objectGroupStateSelector, objectDataBlobStateSelector);
					List<Tuple<DataElement, BlobTag, FragmentReason, ulong>> list = new List<Tuple<DataElement, BlobTag, FragmentReason, ulong>>(collection.Count);
					DataElement dataElement2 = null;
					bool flag = false;
					foreach (Tuple<BlobTag, ICollection<Tuple<DataElement, FragmentReason>>> item13 in collection)
					{
						foreach (Tuple<DataElement, FragmentReason> item14 in item13.Item2)
						{
							DataElement item = item14.Item1;
							FragmentReason item2 = item14.Item2;
							if (item2 != FragmentReason.OverQuota)
							{
								dataElement2 = item;
								flag = true;
							}
							else if (!flag)
							{
								dataElement2 = item;
							}
						}
					}
					foreach (Tuple<BlobTag, ICollection<Tuple<DataElement, FragmentReason>>> item15 in collection)
					{
						BlobTag item3 = item15.Item1;
						foreach (Tuple<DataElement, FragmentReason> item16 in item15.Item2)
						{
							DataElement item4 = item16.Item1;
							FragmentReason item5 = item16.Item2;
							if (item5 == FragmentReason.OverQuota)
							{
								list.Add(new Tuple<DataElement, BlobTag, FragmentReason, ulong>(item4, item3, item5, (item4 != dataElement2) ? _batchReserveBsnAllocator.AllocateBsn() : _pendingUpdate.AllocateBsn()));
							}
						}
					}
					foreach (Tuple<BlobTag, ICollection<Tuple<DataElement, FragmentReason>>> item17 in collection)
					{
						BlobTag item6 = item17.Item1;
						foreach (Tuple<DataElement, FragmentReason> item18 in item17.Item2)
						{
							DataElement item7 = item18.Item1;
							FragmentReason item8 = item18.Item2;
							if (item8 != FragmentReason.OverQuota)
							{
								list.Add(new Tuple<DataElement, BlobTag, FragmentReason, ulong>(item7, item6, item8, (item7 != dataElement2) ? _batchReserveBsnAllocator.AllocateBsn() : _pendingUpdate.AllocateBsn()));
							}
						}
					}
					assignedSerialNumber = (Config.AssignStoreSerialNumbers ? new SerialNumber(_masterInfo.DataElementKnowledgeGuid, list[list.Count - 1].Item4) : dataElement.SerialNumber);
					blobs = ImmutableList<BxStore.Blob>.Empty;
					foreach (Tuple<DataElement, BlobTag, FragmentReason, ulong> item19 in list)
					{
						DataElement item9 = item19.Item1;
						BlobTag item10 = item19.Item2;
						FragmentReason item11 = item19.Item3;
						ulong item12 = item19.Item4;
						DataElement dataElement3;
						if (item9 is DataElementFragment dataElementFragment)
						{
							SerialNumber serialNumber = new SerialNumber(_masterInfo.DataElementKnowledgeGuid, item12);
							dataElement3 = dataElementFragment.CloneFragment(serialNumber, assignedSerialNumber);
						}
						else
						{
							dataElement3 = (Config.AssignStoreSerialNumbers ? item9.Clone(assignedSerialNumber) : item9);
						}
						uint blobId = (uint)blobs.Count;
						blobs = blobs.Add(new BxStore.Blob(blobId, item12, dataElement3.SerializeDataElement(Config.EnableLocalIdCompression), new BxStore.BlobProperties(item10, 0u, uint.MaxValue, item11 == FragmentReason.OverQuota)));
					}
				}
			}
		}

		public void AllocateExtendedGuidRange(uint requestedIdCount, bool opportunisticallyReserve, out ExtendedGuidRange allocatedRange, out bool wroteToStore, bool primary = true)
		{
			IdCompressionInfo.AllocateExtendedGuidRange(Math.Min(requestedIdCount, Config.MaxAllocationsPerAllocRequest), Config.MinAllocationsPerAllocRequest, Config.MaxGuidAllocations, _pendingUpdate != null, opportunisticallyReserve, out allocatedRange, out wroteToStore, primary);
		}
	}

	private class MultiSessionNodeCreator : TopologyCreator.NodeCreator
	{
		private readonly DataElementGraphStoreInBlobs _store;

		private readonly DataElementGraph.DataElementInfo _dataElementInfo;

		private readonly DataElementNode _node;

		public override DataElementGraphNode Node => _node;

		public MultiSessionNodeCreator(DataElementGraphStoreInBlobs store, DataElementGraphNodeId id, DataElementGraph.DataElementInfo dataElementInfo)
		{
			_store = store;
			_dataElementInfo = dataElementInfo;
			switch (_dataElementInfo.DataElementType)
			{
			case DataElementType.StorageManifest:
			case DataElementType.CellManifest:
			case DataElementType.RevisionManifest:
			case DataElementType.ObjectDataBlob:
			case DataElementType.Test:
			{
				DataElement dataElement = _store.LoadAndCacheDataElement(id, nullIfNotFound: true, BlobTagExcludeFilter.None);
				Log.WriteTag(23660181u, ComponentId.DataElementGraphBlobStore, Log.Level.VerboseEx, "Loaded: {0}", dataElement);
				_node = CellDataElementNode.Create(dataElement, _dataElementInfo.RefCount, allowUnknownNodeTypes: false);
				break;
			}
			case DataElementType.ObjectGroup:
				_node = new OurObjectGroupNode(_store, id, _dataElementInfo);
				break;
			default:
				throw new ErrorExceptionTag(23660182u, ErrorValue.DataElementGraphUnknownNodeType);
			}
			_store._multiSessionDataElements.Add(_node, _node.GetContentAndEdgeHash());
		}

		public override void RequestChildren(TopologyCreator.ChildRequestor childRequestor)
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0010: Unknown result type (might be due to invalid IL or missing references)
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			Enumerator<DataElementId> enumerator = _dataElementInfo.DataElementRefs.GetEnumerator();
			try
			{
				while (enumerator.MoveNext())
				{
					DataElementId current = enumerator.Current;
					childRequestor.RequestChild(new DataElementGraphNodeId(current));
				}
			}
			finally
			{
				((IDisposable)enumerator/*cast due to .constrained prefix*/).Dispose();
			}
			Enumerator<IndexNodeId> enumerator2 = _dataElementInfo.IndexNodeRefs.GetEnumerator();
			try
			{
				while (enumerator2.MoveNext())
				{
					IndexNodeId current2 = enumerator2.Current;
					childRequestor.RequestChild(new DataElementGraphNodeId(current2));
				}
			}
			finally
			{
				((IDisposable)enumerator2/*cast due to .constrained prefix*/).Dispose();
			}
		}

		protected override void OnFinish(PersistedGraph<DataElementGraphNodeId, DataElementGraphNode, DataElementGraphNew, DataElementGraphNode, SingleRootId, DataElementGraphUpdate>.NodeGetter nodeGetter)
		{
			_node.ResolveDelayLoadedChildren(nodeGetter);
		}
	}

	public struct IndexLoadResult : IEquatable<IndexLoadResult>
	{
		public DataElementGraphNodeId Id { get; private set; }

		public IndexNodeType Type { get; private set; }

		public IndexNodeEdges Edges { get; private set; }

		public int RefCount { get; private set; }

		public int AuxiliaryValue { get; private set; }

		public IndexLoadResult(DataElementGraphNodeId id, IndexNodeType type, IndexNodeEdges edges, int refCount, int auxiliaryValue)
		{
			this = default(IndexLoadResult);
			if (refCount < 0)
			{
				throw new ArgumentOutOfRangeException("refCount");
			}
			Id = id;
			Type = type;
			Edges = edges;
			RefCount = refCount;
			AuxiliaryValue = auxiliaryValue;
		}

		public bool Equals(IndexLoadResult other)
		{
			if (Id.Equals(other.Id) && Type == other.Type && Edges.Equals(other.Edges) && RefCount == other.RefCount)
			{
				return AuxiliaryValue == other.AuxiliaryValue;
			}
			return false;
		}

		public override bool Equals(object obj)
		{
			if (object.ReferenceEquals(null, obj))
			{
				return false;
			}
			if (obj is IndexLoadResult)
			{
				return Equals((IndexLoadResult)obj);
			}
			return false;
		}

		public override int GetHashCode()
		{
			return Hashing.CombineHashes(Id.GetHashCode(), Hashing.Hash((uint)Type), Edges.GetHashCode(), Hashing.Hash(RefCount), Hashing.Hash(AuxiliaryValue));
		}
	}

	private readonly Dictionary<DataElementNode, int> _multiSessionDataElements = new Dictionary<DataElementNode, int>();

	private readonly Dictionary<DataElementGraphNodeId, IndexLoadResult> _cachedIndexLoadResults;

	private readonly DataElementCollection _cachedDataElements;

	private readonly BxStore _bxStore;

	private int? _expectedBxStoreRuntimeChangeCount;

	private readonly CellStorageConfig _config;

	private TransactionContext _transactionContext;

	private bool _retrievedMasterInfo;

	private DataElementGraphOnStore.MasterInfo _masterInfo;

	private IdCompressionInfo _idCompressionInfo;

	private bool _retrievedExtendedCoherency;

	private DataElementGraphOnStore.ExtendedCoherencyInfo _extendedCoherencyInfo;

	private bool _retrievedCollabVectorClock;

	private CollabVectorClock _collabVectorClock;

	private readonly IList<HashSet<DataElementGraphNodeId>> _dataElementFetchBatches;

	private static readonly IList<HashSet<DataElementGraphNodeId>> EmptyFetchBatch = new HashSet<DataElementGraphNodeId>[0];

	public BxStore BxStore => _bxStore;

	public TransactionContext CurrentTransactionContext => _transactionContext;

	public ulong CurrentStoreBsn => _bxStore.Reader.CurrentStoreBsn;

	public DataElementGraphOnStore.MasterInfo TheMasterInfo
	{
		get
		{
			EnsureCoreInfo();
			return _masterInfo;
		}
	}

	public IdCompressionInfo TheIdCompressionInfo
	{
		get
		{
			EnsureCoreInfo();
			return _idCompressionInfo;
		}
	}

	public DataElementGraphOnStore.ExtendedCoherencyInfo TheExtendedCoherencyInfo
	{
		get
		{
			EnsureCoreInfo();
			return _extendedCoherencyInfo;
		}
	}

	public CollabVectorClock TheCollabVectorClock
	{
		get
		{
			EnsureCoreInfo();
			return _collabVectorClock;
		}
	}

	public IList<Tuple<CellId, RevisionId>> CoherentRevisions
	{
		get
		{
			if (TheExtendedCoherencyInfo == null)
			{
				return new Tuple<CellId, RevisionId>[0];
			}
			return TheExtendedCoherencyInfo.CoherentRevisions;
		}
	}

	public DataElementGraph.Lineage TheLineage
	{
		get
		{
			if (TheMasterInfo == null)
			{
				return null;
			}
			return TheMasterInfo.Lineage;
		}
	}

	public DataElementGraphStoreInBlobs(BxStore bxStore, CellStorageConfig config = null, TransactionContext transactionContext = TransactionContext.Normal)
		: this(config, bxStore.UniqueId, transactionContext)
	{
		_bxStore = bxStore;
		_expectedBxStoreRuntimeChangeCount = _bxStore.RuntimeChangeCount;
	}

	public DataElementGraphStoreInBlobs(HostBlobStore hostBlobStore, CellStorageConfig config = null, TransactionContext transactionContext = TransactionContext.Normal)
		: this(config, hostBlobStore.UniqueId, transactionContext)
	{
		_bxStore = BxStoreOnBlobStore.Create(hostBlobStore);
		_expectedBxStoreRuntimeChangeCount = _bxStore.RuntimeChangeCount;
	}

	private DataElementGraphStoreInBlobs(CellStorageConfig config, ArrayGuid storeGuid, TransactionContext transactionContext)
	{
		if (transactionContext == TransactionContext.FinalMultiSession)
		{
			throw new ArgumentOutOfRangeException("transactionContext");
		}
		_config = config ?? new CellStorageConfig();
		_config.WaterlineGuid = storeGuid;
		_transactionContext = transactionContext;
		_cachedDataElements = new DataElementCollection();
		_cachedIndexLoadResults = new Dictionary<DataElementGraphNodeId, IndexLoadResult>();
		_dataElementFetchBatches = EmptyFetchBatch;
	}

	public TopologyCreator.NodeCreator GetMultiSessionDataElement(DataElementGraphNodeId id, IEnumerable<DataElementFragmentBase> missingFragments)
	{
		using (new LogScope(ComponentId.DataElementGraphBlobStore, Log.Level.VerboseEx, "Loading DE={0}", id))
		{
			using (new PushGlobalGuidTable(TheIdCompressionInfo.GuidTable))
			{
				if (!id.IsDataElementId)
				{
					return null;
				}
				BxStore.BlobCollectionInfoQuery blobCollectionInfoQuery = new BxStore.BlobCollectionInfoQuery();
				blobCollectionInfoQuery.BlobCollectionId = id.Value;
				BxStore.BlobCollectionInfoQuery blobCollectionInfoQuery2 = blobCollectionInfoQuery;
				ExecuteBxStoreQueries(blobCollectionInfoQuery2);
				if (blobCollectionInfoQuery2.BlobCollectionInfo == null)
				{
					Log.WriteTag(23660183u, ComponentId.DataElementGraphBlobStore, Log.Level.VerboseEx, "DataElement not found");
					if (!missingFragments.Any())
					{
						return null;
					}
					return DataElementFragmentStorage.Get(BxStore, CurrentTransactionContext, id.AsDataElementId, missingFragments)?.GetNodeCreator();
				}
				DataElementGraph.DataElementInfo dataElementInfo = DataElementGraphOnStore.DataElementCacheSerialization.ReadDecValue(blobCollectionInfoQuery2.BlobCollectionInfo, _masterInfo.DataElementKnowledgeGuid);
				if (dataElementInfo.RefCount != 0)
				{
					return null;
				}
				return new MultiSessionNodeCreator(this, id, dataElementInfo);
			}
		}
	}

	public override DataElementGraphStoreUpdate CreateUpdateTransaction(DataElementGraphUpdateOptions options = null)
	{
		return new UpdateImpl(options, this);
	}

	public override DataElementGraphNodeId GetRoot()
	{
		IndexLoadResult? indexLoadResult = LoadIndexEntry(DataElementGraphNodeId.Root);
		if (!indexLoadResult.HasValue || !indexLoadResult.Value.Edges.TryGetSingleEdge(BinaryId.Nil, ErrorValue.DataElementGraphInvalidRootEdge, out var edge))
		{
			return DataElementGraphNodeId.Nil;
		}
		return edge.TargetNodeId;
	}

	protected override DataElementGraphNode OnLoadNode(DataElementGraphNodeId id)
	{
		using (new LogScope(ComponentId.DataElementGraphBlobStore, Log.Level.VerboseEx, "Loading id={0}", id))
		{
			using (new PushGlobalGuidTable(TheIdCompressionInfo.GuidTable))
			{
				IndexLoadResult? indexLoadResult = LoadIndexEntry(id);
				if (indexLoadResult.HasValue)
				{
					return indexLoadResult.Value.Type switch
					{
						IndexNodeType.CellId => new CellNodeX(id, indexLoadResult.Value.Edges, indexLoadResult.Value.RefCount), 
						IndexNodeType.RevisionId => new RevisionNode(id, indexLoadResult.Value.Edges, indexLoadResult.Value.RefCount, indexLoadResult.Value.AuxiliaryValue), 
						IndexNodeType.Generic => new GenericIndexNode(id, indexLoadResult.Value.Edges, indexLoadResult.Value.RefCount), 
						_ => throw new MissingCodeException(), 
					};
				}
				if (!id.IsDataElementId)
				{
					return null;
				}
				BxStore.BlobCollectionInfoQuery blobCollectionInfoQuery = new BxStore.BlobCollectionInfoQuery();
				blobCollectionInfoQuery.BlobCollectionId = id.Value;
				BxStore.BlobCollectionInfoQuery blobCollectionInfoQuery2 = blobCollectionInfoQuery;
				ExecuteBxStoreQueries(blobCollectionInfoQuery2);
				if (blobCollectionInfoQuery2.BlobCollectionInfo == null)
				{
					Log.WriteTag(23660184u, ComponentId.DataElementGraphBlobStore, Log.Level.VerboseEx, "DataElement not found");
					return null;
				}
				DataElementGraph.DataElementInfo dataElementInfo = DataElementGraphOnStore.DataElementCacheSerialization.ReadDecValue(blobCollectionInfoQuery2.BlobCollectionInfo, _masterInfo.DataElementKnowledgeGuid);
				if (dataElementInfo.RefCount == 0)
				{
					return null;
				}
				switch (dataElementInfo.DataElementType)
				{
				case DataElementType.ObjectGroup:
					return new OurObjectGroupNode(this, id, dataElementInfo);
				default:
					throw new ErrorExceptionTag(23660185u, ErrorValue.DataElementGraphUnknownNodeType);
				case DataElementType.StorageManifest:
				case DataElementType.CellManifest:
				case DataElementType.RevisionManifest:
				case DataElementType.ObjectDataBlob:
				case DataElementType.Test:
				{
					DataElement dataElement = LoadAndCacheDataElement(id, nullIfNotFound: true, BlobTagExcludeFilter.None);
					Log.WriteTag(23660186u, ComponentId.DataElementGraphBlobStore, Log.Level.VerboseEx, "Loaded: {0}", dataElement);
					return CellDataElementNode.Create(dataElement, dataElementInfo.RefCount, allowUnknownNodeTypes: false);
				}
				}
			}
		}
	}

	public override void RevertLoad(IndexNode node)
	{
		using (new LogScope(ComponentId.DataElementGraphBlobStore, Log.Level.VerboseEx, "Reverting id={0}", node.Id))
		{
			using (new PushGlobalGuidTable(TheIdCompressionInfo.GuidTable))
			{
				IndexLoadResult? indexLoadResult = LoadIndexEntry(node.Id);
				if (indexLoadResult.HasValue)
				{
					node.Revert(indexLoadResult.Value.Edges.GetSortedDictionary());
				}
				else
				{
					node.Revert(IndexNodeEdges.GetEmpty(node.Id).GetSortedDictionary());
				}
			}
		}
	}

	public override bool ExistsAndConnected(DataElementGraphNodeId id)
	{
		using (new LogScope(ComponentId.DataElementGraphBlobStore, Log.Level.VerboseEx, "Checking exists DE={0}", id))
		{
			using (new PushGlobalGuidTable(TheIdCompressionInfo.GuidTable))
			{
				IndexLoadResult? indexLoadResult = LoadIndexEntry(id);
				if (indexLoadResult.HasValue)
				{
					return indexLoadResult.Value.RefCount > 0;
				}
				if (!id.IsDataElementId)
				{
					return false;
				}
				BxStore.BlobCollectionInfoQuery blobCollectionInfoQuery = new BxStore.BlobCollectionInfoQuery();
				blobCollectionInfoQuery.BlobCollectionId = id.Value;
				BxStore.BlobCollectionInfoQuery blobCollectionInfoQuery2 = blobCollectionInfoQuery;
				ExecuteBxStoreQueries(blobCollectionInfoQuery2);
				if (blobCollectionInfoQuery2.BlobCollectionInfo == null)
				{
					return false;
				}
				DataElementGraph.DataElementInfo dataElementInfo = DataElementGraphOnStore.DataElementCacheSerialization.ReadDecValue(blobCollectionInfoQuery2.BlobCollectionInfo, _masterInfo.DataElementKnowledgeGuid);
				return dataElementInfo.RefCount > 0;
			}
		}
	}

	public IndexLoadResult? LoadIndexEntry(DataElementGraphNodeId nodeId)
	{
		using (new LogScope(ComponentId.DataElementGraphBlobStore, Log.Level.VerboseEx, "Loading IndexNodeId={0}", nodeId))
		{
			using (new PushGlobalGuidTable(TheIdCompressionInfo.GuidTable))
			{
				if (_cachedIndexLoadResults.TryGetValue(nodeId, out var value))
				{
					return value;
				}
				BxStore.IndexQuery indexQuery = new BxStore.IndexQuery();
				indexQuery.IndexId = DataElementGraphOnStore.StorageIndexId;
				indexQuery.Key = nodeId.Value;
				BxStore.IndexQuery indexQuery2 = indexQuery;
				ExecuteBxStoreQueries(indexQuery2);
				if (indexQuery2.Entry == null)
				{
					Log.WriteTag(23660187u, ComponentId.DataElementGraphBlobStore, Log.Level.VerboseEx, "Index entry not found");
					return null;
				}
				DataElementGraphOnStore.IndexSerialization.DeserializeValue(indexQuery2.Entry, TheMasterInfo.IndexKnowledgeGuid, out var indexEntry, out var refCount, out var cellRefCount);
				Log.WriteTag(23660188u, ComponentId.DataElementGraphBlobStore, Log.Level.VerboseEx, "Loaded: {0}", indexEntry);
				return new IndexLoadResult(nodeId, indexEntry.IndexNodeType, (!indexEntry.Edge.TargetNodeId.IsNil) ? new IndexNodeEdges(indexEntry.Edge) : IndexNodeEdges.GetEmpty(nodeId), refCount, cellRefCount);
			}
		}
	}

	public override Knowledge GetStoreKnowledge()
	{
		throw new NotImplementedException();
	}

	public override long GetApproxStoreSize()
	{
		ApproxStoreSizeQuery approxStoreSizeQuery = new ApproxStoreSizeQuery();
		ExecuteBxStoreQueries(approxStoreSizeQuery);
		return approxStoreSizeQuery.ApproxSize;
	}

	public StoreAsDataElements GetStoreAsDataElements()
	{
		DataElementGraphOnStore.QueryChangesResult queryChangesResult = QueryChanges(0uL, null, ulong.MaxValue, allowFragments: false, includeDataElements: true, includeIndexChanges: true, excludeLeafData: false, excludeOdbData: false, excludeHashedData: false);
		return new StoreAsDataElements(queryChangesResult.QueriedDataElements, queryChangesResult.QueriedIndexEntries);
	}

	public DataElementGraphOnStore.QueryChangesResult QueryChanges(ulong bsnSince, SerialNumberKnowledge clientSerialNumberKnowledge, ulong dataElementBytesQuota, bool allowFragments, bool includeDataElements, bool includeIndexChanges, bool excludeLeafData, bool excludeOdbData, bool excludeHashedData, bool rawFragments = false, IList<RevisionId> clientKnownRevisionIds = null)
	{
		//IL_032e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0333: Unknown result type (might be due to invalid IL or missing references)
		//IL_049c: Unknown result type (might be due to invalid IL or missing references)
		//IL_04a1: Unknown result type (might be due to invalid IL or missing references)
		using (new LogScope(ComponentId.DataElementGraphBlobStore, Log.Level.Verbose, Log.LogFlags.LogElapsedTime, "DataElementGraph.QueryChanges"))
		{
			using PushGlobalGuidTable pushGlobalGuidTable = new PushGlobalGuidTable();
			DataElementGraphOnStore.QueryChangesResult queryChangesResult = new DataElementGraphOnStore.QueryChangesResult();
			queryChangesResult.AreChangesIncomplete = false;
			queryChangesResult.AreChangesFiltered = false;
			DataElementGraphOnStore.QueryChangesResult queryChangesResult2 = queryChangesResult;
			BlobTagExcludeFilter excludeFilter = ((!excludeHashedData) ? ((excludeLeafData || excludeOdbData) ? BlobTagExcludeFilter.ExcludeLeafOrOdbData : BlobTagExcludeFilter.None) : ((!excludeLeafData && !excludeOdbData) ? BlobTagExcludeFilter.ExcludeHashedData : BlobTagExcludeFilter.ExcludeHashedAndLeafOrOdbData));
			bool flag;
			BxStore.ChangesQuery changesQuery2;
			FragmentAssemblingDataElementCollection fragmentAssemblingDataElementCollection;
			do
			{
				flag = false;
				BxStore.ChangesQuery changesQuery = new BxStore.ChangesQuery();
				changesQuery.BsnQuery = bsnSince;
				changesQuery.IndexIdQuery = DataElementGraphOnStore.StorageIndexId;
				changesQuery.BlobBytesQuota = ((dataElementBytesQuota != 0) ? new ulong?(dataElementBytesQuota) : ((ulong?)null));
				changesQuery.IndexChangesOnly = !includeDataElements;
				changesQuery.ExcludeFilter = excludeFilter;
				changesQuery2 = changesQuery;
				if (!includeDataElements && !includeIndexChanges)
				{
					EnsureCoreInfo();
					changesQuery2.QueriedBlobCollections = (ICollection<BxStore.BlobCollection>)ImmutableList<BxStore.BlobCollection>.Empty;
					changesQuery2.QueriedIndexChanges = (ICollection<BxStore.IndexEntry>)ImmutableList<BxStore.IndexEntry>.Empty;
					changesQuery2.UpdatedBsn = _bxStore.Reader.CurrentStoreBsn;
					changesQuery2.AreChangesIncomplete = false;
					queryChangesResult2.AreChangesFiltered = true;
				}
				else
				{
					using (new LogScope(ComponentId.DataElementGraphBlobStore, Log.Level.Verbose, Log.LogFlags.LogElapsedTime, "Executing query"))
					{
						ExecuteBxStoreQueries(changesQuery2);
					}
					if (changesQuery2.UpdatedBsn < bsnSince)
					{
						string message = string.Format(CultureInfo.InvariantCulture, "Backing store failure. Query failed to advance the waterline. UpdatedBsn {0}, BsnSince {1}", new object[2] { changesQuery2.UpdatedBsn, bsnSince });
						Log.WriteTag(23660189u, ComponentId.DataElementGraphBlobStore, Log.Level.Critical, message);
						throw new ErrorExceptionTag(23660190u, ErrorValue.InternalImplementationFailure20, message);
					}
				}
				if (_masterInfo == null)
				{
					if (changesQuery2.QueriedBlobCollections.Count > 1 || (changesQuery2.QueriedIndexChanges != null && changesQuery2.QueriedIndexChanges.Count > 0))
					{
						throw new ErrorExceptionTag(23660191u, ErrorValue.DataElementGraphCorruptBlobsWithoutMasterBlob, "Master blob not found, but other blobs exist");
					}
					queryChangesResult2.ConsumedBsnUpTo = 0uL;
					queryChangesResult2.UpdatedWaterline = changesQuery2.UpdatedBsn;
					IndexEntry entry = IndexEntry.ForRoot(DataElementGraphNodeId.Nil, SerialNumber.Nil);
					StorageIndex.Builder builder = new StorageIndex.Builder(DataElementId.New(), SerialNumber.New());
					builder.AddEntry(entry);
					queryChangesResult2.QueriedIndexEntries = builder.FinishBuild();
					return queryChangesResult2;
				}
				pushGlobalGuidTable.GuidTable = TheIdCompressionInfo.GuidTable;
				fragmentAssemblingDataElementCollection = new FragmentAssemblingDataElementCollection();
				using (new LogScope(ComponentId.DataElementGraphBlobStore, Log.Level.VerboseEx, "DEG: Enumerating blob collections from BxStore query"))
				{
					HashSet<DataElementGraphNodeId> hashSet = new HashSet<DataElementGraphNodeId>(TheExtendedCoherencyInfo.OrphanedDataElementIds.Select((DataElementId x) => new DataElementGraphNodeId(x)));
					foreach (BxStore.BlobCollection queriedBlobCollection in changesQuery2.QueriedBlobCollections)
					{
						if (queriedBlobCollection == null)
						{
							continue;
						}
						using (new LogScope(ComponentId.DataElementGraphBlobStore, Log.Level.VerboseEx, "BlobCollection/DataElementGraphNodeId={0}", queriedBlobCollection.BlobCollectionId))
						{
							Enumerator<BxStore.Blob> enumerator2 = queriedBlobCollection.Blobs.GetEnumerator();
							try
							{
								while (enumerator2.MoveNext())
								{
									BxStore.Blob current2 = enumerator2.Current;
									Log.WriteTag(23660192u, ComponentId.DataElementGraphBlobStore, Log.Level.VerboseEx, "BlobId={0}, Bsn={1}, Tag={2}", current2.BlobId, current2.Bsn, current2.Properties.Tag);
									if (current2.Bsn > changesQuery2.UpdatedBsn)
									{
										string message2 = string.Format(CultureInfo.InvariantCulture, "InternalImplementationFailure blob BSN {0} exceeds updated BSN {1}", new object[2] { current2.Bsn, changesQuery2.UpdatedBsn });
										Log.WriteTag(23660193u, ComponentId.DataElementGraphBlobStore, Log.Level.Critical, message2);
										throw new ErrorExceptionTag(23660194u, ErrorValue.InternalImplementationFailure21, message2);
									}
									DataElement dataElement = DataElement.DataElementFromBlob(current2.Data, nullIfNotDataElement: true);
									Log.WriteTag(23660195u, ComponentId.DataElementGraphBlobStore, Log.Level.VerboseEx, "DataElement={0}, Bsn={1}, Tag={2}", current2.BlobId, current2.Bsn, current2.Properties.Tag);
									if (Log.IsEnabled(ComponentId.DataElementGraphBlobStore, Log.Level.VerboseEx))
									{
										if (dataElement is ObjectGroupFragment)
										{
											bool flag2 = false;
											bool flag3 = false;
											ObjectGroupFragment objectGroupFragment = (ObjectGroupFragment)dataElement;
											Enumerator<ObjectStateInObjectGroup> enumerator3 = objectGroupFragment.ObjectStates.GetEnumerator();
											try
											{
												while (enumerator3.MoveNext())
												{
													ObjectStateInObjectGroup current3 = enumerator3.Current;
													flag2 |= (current3 is ObjectStateInlinedData || current3 is ObjectStatePartialData) && current3.IsLeaf;
													flag3 |= (!(current3 is ObjectStateInlinedData) && !(current3 is ObjectStatePartialData)) || !current3.IsLeaf;
												}
											}
											finally
											{
												((IDisposable)enumerator3/*cast due to .constrained prefix*/).Dispose();
											}
											if (flag2 && flag3)
											{
												Log.WriteTag(23660224u, ComponentId.DataElementGraphBlobStore, Log.Level.Warning, "Unexpected: ObjectGroupFragment with leaf and non-leaf data");
											}
											Log.WriteTag(23660225u, ComponentId.DataElementGraphBlobStore, Log.Level.VerboseEx, "{0} ObjectGroupFragment detected", flag2 ? "Leaf" : "Non-leaf");
										}
										else if (dataElement is ObjectDataBlobFragment)
										{
											_ = (ObjectDataBlobFragment)dataElement;
										}
									}
									if (dataElement != null)
									{
										if (!_config.DisableCorruptionChecks && _masterInfo.MaxSerialNumberBsn != 0 && current2.Bsn > _masterInfo.MaxSerialNumberBsn)
										{
											string message3 = string.Format(CultureInfo.InvariantCulture, "InternalImplementationFailure BSN of blob ({0}) for data element > MaxSerialNumberBsn ({1})", new object[2] { current2.Bsn, _masterInfo.MaxSerialNumberBsn });
											Log.WriteTag(23660226u, ComponentId.DataElementGraphBlobStore, Log.Level.Critical, message3);
											throw new ErrorExceptionTag(23660227u, ErrorValue.InternalImplementationFailure22, message3);
										}
										if (hashSet.Contains(dataElement.DataElementGraphNodeId) || (dataElement is DataElementFragment && hashSet.Contains(new DataElementGraphNodeId(dataElement.IdOrFragmentOfId))))
										{
											Log.WriteTag(24383576u, ComponentId.DataElementGraph, Log.Level.Verbose, "Excluded Data Element {0} from QueryChanges results because it is an orphan (or a fragment of an orphan) in Extended Coherency Info.", dataElement);
										}
										else
										{
											fragmentAssemblingDataElementCollection.AddDataElement(dataElement);
										}
										if (dataElement is CellManifest cellManifest && clientSerialNumberKnowledge != null && clientKnownRevisionIds != null && (clientSerialNumberKnowledge.IsSerialNumberKnown(cellManifest.SerialNumber) || (cellManifest.OriginalRevisionSerialNumber != SerialNumber.Nil && clientSerialNumberKnowledge.IsSerialNumberKnown(cellManifest.OriginalRevisionSerialNumber))))
										{
											clientKnownRevisionIds.Add(cellManifest.CurrentRevisionId);
										}
									}
								}
							}
							finally
							{
								((IDisposable)enumerator2/*cast due to .constrained prefix*/).Dispose();
							}
						}
					}
				}
				if (changesQuery2.AreChangesIncomplete && fragmentAssemblingDataElementCollection.Count == 0)
				{
					flag = true;
					bsnSince = changesQuery2.UpdatedBsn;
				}
			}
			while (flag);
			Func<DataElementFragment, bool> funcIsOkayToUseExcludedStateInThisFragment = delegate(DataElementFragment fragment)
			{
				if (excludeLeafData || excludeOdbData)
				{
					return true;
				}
				return excludeHashedData && fragment.HashesOf.Count > 0;
			};
			if (allowFragments)
			{
				if (!rawFragments)
				{
					fragmentAssemblingDataElementCollection.AssembleFragments(removeFragments: false, null, funcIsOkayToUseExcludedStateInThisFragment);
				}
			}
			else
			{
				List<DataElementFragment> fragments = new List<DataElementFragment>();
				fragmentAssemblingDataElementCollection.AssembleFragments(removeFragments: true, delegate(DataElementFragment fragment)
				{
					if (clientSerialNumberKnowledge == null || !clientSerialNumberKnowledge.IsSerialNumberKnown(fragment.SerialNumberOf))
					{
						fragments.Add(fragment);
					}
				}, funcIsOkayToUseExcludedStateInThisFragment);
				IEnumerable<DataElementGraphNodeId> enumerable = fragments.Select((DataElementFragment x) => new DataElementGraphNodeId(x.FragmentOf)).Distinct();
				using (new LogScope(ComponentId.DataElementGraphBlobStore, Log.Level.Verbose, "Full DEs requested. Querying {0} remaining partial data elements", enumerable.Count()))
				{
					if (Log.IsEnabled(ComponentId.DataElementGraphBlobStore, Log.Level.VerboseEx))
					{
						foreach (DataElementGraphNodeId item in enumerable)
						{
							Log.WriteTag(23660228u, ComponentId.DataElementGraphBlobStore, Log.Level.Verbose, "Querying DE={0}", item);
						}
					}
					fragmentAssemblingDataElementCollection.AddDataElements(QueryDataElementsById(enumerable, throwIfAnyNotFound: true));
				}
			}
			if (!changesQuery2.AreChangesIncomplete)
			{
				StorageIndex.Builder builder2 = new StorageIndex.Builder(DataElementId.New(), SerialNumber.New());
				if (changesQuery2.QueriedIndexChanges != null)
				{
					foreach (BxStore.IndexEntry queriedIndexChange in changesQuery2.QueriedIndexChanges)
					{
						if (queriedIndexChange.Bsn > changesQuery2.UpdatedBsn)
						{
							string message4 = string.Format(CultureInfo.InvariantCulture, "InternalImplementationFailure index entry BSN {0} exceeds updated BSN {1}", new object[2] { queriedIndexChange.Bsn, changesQuery2.UpdatedBsn });
							Log.WriteTag(23660229u, ComponentId.DataElementGraphBlobStore, Log.Level.Critical, message4);
							throw new ErrorExceptionTag(23660230u, ErrorValue.InternalImplementationFailure23, message4);
						}
						if (queriedIndexChange.Value.ValueData != null)
						{
							IndexEntry entry2 = CacheIndexEntry(queriedIndexChange);
							builder2.AddEntry(entry2);
						}
					}
				}
				queryChangesResult2.QueriedIndexEntries = builder2.FinishBuild();
			}
			queryChangesResult2.QueriedDataElements = fragmentAssemblingDataElementCollection;
			queryChangesResult2.AreChangesIncomplete = changesQuery2.AreChangesIncomplete;
			queryChangesResult2.UpdatedWaterline = changesQuery2.UpdatedBsn;
			if (changesQuery2.AreChangesIncomplete)
			{
				queryChangesResult2.ConsumedBsnUpTo = 0uL;
			}
			else
			{
				queryChangesResult2.ConsumedBsnUpTo = ((_masterInfo.MaxSerialNumberBsn != 0) ? _masterInfo.MaxSerialNumberBsn : changesQuery2.UpdatedBsn);
			}
			CacheDataElements(queryChangesResult2.QueriedDataElements);
			if (Log.IsEnabled(ComponentId.DataElementGraphBlobStore, Log.Level.Verbose))
			{
				Log.WriteTag(23660231u, ComponentId.DataElementGraphBlobStore, Log.Level.Verbose, "Success. # DEs={0}, Complete={1}, DataSize={2}, UpdatedWaterLine={3}, ConsumedBsnUpTo={4}", queryChangesResult2.QueriedDataElements.Count, !queryChangesResult2.AreChangesIncomplete, queryChangesResult2.QueriedDataElements.TotalObjectDataSize, queryChangesResult2.UpdatedWaterline, queryChangesResult2.ConsumedBsnUpTo);
			}
			return queryChangesResult2;
		}
	}

	public IEnumerable<DataElement> QueryDataElementsById(IEnumerable<DataElementGraphNodeId> dataElementIds, bool throwIfAnyNotFound)
	{
		return LoadAndCacheDataElements(dataElementIds, throwIfAnyNotFound);
	}

	public IList<ContentProperty> GetContentProperties(IEnumerable<ContentPropertyNamespaceAndId> keys)
	{
		return ContentProperties.GetProperties(keys, DateTimeNow.GetUtc(), _bxStore.Reader.GetIndex(DataElementGraphOnStore.ContentPropertiesIndexId));
	}

	private void ExecuteBxStoreQueries(params StoreQuery[] queries)
	{
		BxStore.BlobCollectionQuery blobCollectionQuery = null;
		IdCompressionInfoQuery idCompressionInfoQuery = null;
		if (!_retrievedMasterInfo)
		{
			BxStore.BlobCollectionQuery blobCollectionQuery2 = new BxStore.BlobCollectionQuery();
			blobCollectionQuery2.BlobCollectionId = DataElementGraphOnStore.MasterBlobId;
			blobCollectionQuery = blobCollectionQuery2;
			idCompressionInfoQuery = new IdCompressionInfoQuery();
		}
		_bxStore.Reader.ExecuteQuery(queries.Concat(new StoreQuery[2] { blobCollectionQuery, idCompressionInfoQuery }), CurrentTransactionContext);
		if (!_retrievedMasterInfo)
		{
			if (blobCollectionQuery.QueriedBlobCollection != null)
			{
				_masterInfo = DataElementGraphOnStore.MasterInfo.FromBlob(blobCollectionQuery.QueriedBlobCollection);
				_masterInfo.Lineage.SetMaxGenerations(_config.MaxGenerationsInLineage);
			}
			_idCompressionInfo = idCompressionInfoQuery.IdCompressionInfo ?? new IdCompressionInfo();
			_retrievedMasterInfo = true;
		}
	}

	public bool? BackingFileExists()
	{
		if (_bxStore.UnderlyingHostBlobStore != null && _bxStore.UnderlyingHostBlobStore.SupportedQueries.HasFlag(HostBlobStore.SupportedQueriesFlags.BackingFileExistsQuery))
		{
			HostBlobStore.BackingFileExistsQuery backingFileExistsQuery = new HostBlobStore.BackingFileExistsQuery();
			_bxStore.UnderlyingHostBlobStore.ExecuteQuery(backingFileExistsQuery);
			return backingFileExistsQuery.Exists;
		}
		return null;
	}

	public void QueryWaterlines(out ulong bsnWaterline, out ulong bsnConsumedUpTo)
	{
		EnsureCoreInfo();
		ulong num = ((_masterInfo != null) ? _masterInfo.MaxSerialNumberBsn : 0);
		bsnWaterline = _bxStore.Reader.CurrentStoreBsn;
		bsnConsumedUpTo = ((num != 0) ? num : _bxStore.Reader.CurrentStoreBsn);
	}

	public DataElementCollection GetFragments(DataElementGraphNodeId id, SerialNumberKnowledge serialNumberKnowledge, ulong quota)
	{
		//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
		using (new LogScope(ComponentId.DataElementGraphBlobStore, Log.Level.Verbose, "GetFragments"))
		{
			using (new PushGlobalGuidTable(TheIdCompressionInfo.GuidTable))
			{
				RangeSet bsnsOfBlobsToExclude = null;
				SerialNumberRange serialNumberRange = serialNumberKnowledge.SerialNumberRanges.FirstOrDefault((SerialNumberRange serialNumberRange2) => serialNumberRange2.Guid == TheMasterInfo.DataElementKnowledgeGuid);
				if (serialNumberRange != null)
				{
					bsnsOfBlobsToExclude = serialNumberRange.RangeSet;
				}
				BxStore.BlobCollectionQuery blobCollectionQuery = new BxStore.BlobCollectionQuery();
				blobCollectionQuery.BlobCollectionId = id.Value;
				blobCollectionQuery.BlobQuota = quota;
				blobCollectionQuery.AlwaysReturnAtLeastOneBlob = true;
				blobCollectionQuery.BsnsOfBlobsToExclude = bsnsOfBlobsToExclude;
				BxStore.BlobCollectionQuery blobCollectionQuery2 = blobCollectionQuery;
				ExecuteBxStoreQueries(blobCollectionQuery2);
				if (blobCollectionQuery2.QueriedBlobCollection == null)
				{
					Log.WriteTag(36828323u, ComponentId.DataElementGraph, Log.Level.Error, "Data element graph node {0} not found", blobCollectionQuery2.BlobCollectionId.AsExtendedGuid);
					throw new ErrorExceptionTag(23660232u, ErrorValue.ReferencedDataElementNotFound);
				}
				DataElementCollection dataElementCollection = new DataElementCollection();
				Enumerator<BxStore.Blob> enumerator = blobCollectionQuery2.QueriedBlobCollection.Blobs.GetEnumerator();
				try
				{
					while (enumerator.MoveNext())
					{
						BxStore.Blob current = enumerator.Current;
						dataElementCollection.AddDataElement(DataElement.DataElementFromBlob(current.Data, nullIfNotDataElement: false));
					}
				}
				finally
				{
					((IDisposable)enumerator/*cast due to .constrained prefix*/).Dispose();
				}
				return dataElementCollection;
			}
		}
	}

	private DataElement LoadAndCacheDataElement(DataElementGraphNodeId dataElementId, bool nullIfNotFound, BlobTagExcludeFilter acceptableExclusions)
	{
		IList<HashSet<DataElementGraphNodeId>> dataElementFetchBatches = _dataElementFetchBatches;
		Func<HashSet<DataElementGraphNodeId>, bool> predicate = (HashSet<DataElementGraphNodeId> set) => set.Contains(dataElementId);
		HashSet<DataElementGraphNodeId> hashSet = dataElementFetchBatches.FirstOrDefault(predicate);
		ImmutableList<DataElementGraphNodeId> dataElementIds = ((hashSet != null) ? ImmutableList.CreateRange<DataElementGraphNodeId>((IEnumerable<DataElementGraphNodeId>)hashSet) : ImmutableList.Create<DataElementGraphNodeId>(dataElementId));
		IEnumerable<DataElement> source = LoadAndCacheDataElements((IEnumerable<DataElementGraphNodeId>)dataElementIds, !nullIfNotFound);
		DataElement dataElement = source.FirstOrDefault((DataElement de) => de.Id == dataElementId.AsDataElementId);
		if (dataElement == null && !nullIfNotFound)
		{
			Log.WriteTag(36828352u, ComponentId.DataElementGraph, Log.Level.Error, "Data element {0} not found", dataElementId.AsDataElementId.Value.AsExtendedGuid);
			throw new ErrorExceptionTag(23660233u, ErrorValue.ReferencedDataElementNotFound);
		}
		if (dataElement != null && dataElement.IsIncomplete)
		{
			Log.WriteTag(23660234u, ComponentId.DataElementGraphBlobStore, Log.Level.Critical, "InternalImplementationFailure GetDataElement encountered non-fragment marked as incomplete");
			throw new ErrorExceptionTag(23660235u, ErrorValue.InternalImplementationFailure26, "InternalImplementationFailure GetDataElement encountered non-fragment marked as incomplete");
		}
		return dataElement;
	}

	private IEnumerable<DataElement> LoadAndCacheDataElements(IEnumerable<DataElementGraphNodeId> dataElementIds, bool throwIfAnyNotFound)
	{
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		using (new LogScope(ComponentId.DataElementGraphBlobStore, Log.Level.Verbose, "LoadAndCacheDataElements"))
		{
			using (new PushGlobalGuidTable(TheIdCompressionInfo.GuidTable))
			{
				BxStore.BlobCollectionQuery[] array = dataElementIds.Select((DataElementGraphNodeId id) => new BxStore.BlobCollectionQuery
				{
					BlobCollectionId = id.Value
				}).ToArray();
				ExecuteBxStoreQueries(array);
				List<DataElement> list = new List<DataElement>();
				BxStore.BlobCollectionQuery[] array2 = array;
				foreach (BxStore.BlobCollectionQuery blobCollectionQuery in array2)
				{
					if (blobCollectionQuery.QueriedBlobCollection == null)
					{
						continue;
					}
					if (blobCollectionQuery.QueriedBlobCollection == null)
					{
						if (throwIfAnyNotFound)
						{
							Log.WriteTag(36828353u, ComponentId.DataElementGraph, Log.Level.Error, "Data element graph node {0} not found", blobCollectionQuery.BlobCollectionId.AsExtendedGuid);
							throw new ErrorExceptionTag(23660236u, ErrorValue.ReferencedDataElementNotFound);
						}
						continue;
					}
					FragmentAssemblingDataElementCollection fragmentAssemblingDataElementCollection = new FragmentAssemblingDataElementCollection();
					Enumerator<BxStore.Blob> enumerator = blobCollectionQuery.QueriedBlobCollection.Blobs.GetEnumerator();
					try
					{
						while (enumerator.MoveNext())
						{
							BxStore.Blob current = enumerator.Current;
							fragmentAssemblingDataElementCollection.AddDataElement(DataElement.DataElementFromBlob(current.Data, nullIfNotDataElement: false));
						}
					}
					finally
					{
						((IDisposable)enumerator/*cast due to .constrained prefix*/).Dispose();
					}
					fragmentAssemblingDataElementCollection.AssembleFragments();
					if (!fragmentAssemblingDataElementCollection.TryGetDataElement(new DataElementGraphNodeId(blobCollectionQuery.BlobCollectionId), out var dataElement))
					{
						Log.WriteTag(36828354u, ComponentId.DataElementGraph, Log.Level.Error, "Data element graph node {0} not found", blobCollectionQuery.BlobCollectionId.AsExtendedGuid);
						throw new ErrorExceptionTag(23660237u, ErrorValue.ReferencedDataElementNotFound);
					}
					list.Add(dataElement);
				}
				CacheDataElements(list);
				return list;
			}
		}
	}

	private void CacheDataElements(IEnumerable<DataElement> dataElements)
	{
		_cachedDataElements.AddDataElements(dataElements);
	}

	private IndexEntry CacheIndexEntry(BxStore.IndexEntry bxStoreIndexEntry)
	{
		DataElementGraphOnStore.IndexSerialization.DeserializeValue(bxStoreIndexEntry, TheMasterInfo.IndexKnowledgeGuid, out var indexEntry, out var refCount, out var cellRefCount);
		IndexLoadResult value = new IndexLoadResult(indexEntry.Edge.TargetNodeId, indexEntry.IndexNodeType, new IndexNodeEdges(indexEntry.Edge), refCount, cellRefCount);
		if (_cachedIndexLoadResults.TryGetValue(indexEntry.Edge.SourceNodeId, out var value2))
		{
			if (!value.Equals(value2) || value.RefCount != value2.RefCount)
			{
				throw new CatastrophicBugException();
			}
		}
		else
		{
			_cachedIndexLoadResults[indexEntry.Edge.SourceNodeId] = value;
		}
		return indexEntry;
	}

	private void EnsureCoreInfo()
	{
		if (_retrievedMasterInfo && _retrievedExtendedCoherency && _retrievedCollabVectorClock)
		{
			return;
		}
		using (new LogScope(ComponentId.DataElementGraphBlobStore, Log.Level.Verbose, "Requesting master, extended coherency, and collab vector clock blobs"))
		{
			BxStore.BlobCollectionQuery blobCollectionQuery = null;
			BxStore.BlobCollectionQuery blobCollectionQuery2 = null;
			if (!_retrievedExtendedCoherency)
			{
				BxStore.BlobCollectionQuery blobCollectionQuery3 = new BxStore.BlobCollectionQuery();
				blobCollectionQuery3.BlobCollectionId = DataElementGraphOnStore.ExtendedCoherencyBlobId;
				blobCollectionQuery = blobCollectionQuery3;
			}
			if (!_retrievedCollabVectorClock)
			{
				BxStore.BlobCollectionQuery blobCollectionQuery4 = new BxStore.BlobCollectionQuery();
				blobCollectionQuery4.BlobCollectionId = DataElementGraphOnStore.CollabVectorClockBlobId;
				blobCollectionQuery2 = blobCollectionQuery4;
			}
			ExecuteBxStoreQueries(blobCollectionQuery, blobCollectionQuery2);
			if (blobCollectionQuery2 != null)
			{
				if (blobCollectionQuery2.QueriedBlobCollection != null)
				{
					_collabVectorClock = CollabVectorClock.FromBlob(blobCollectionQuery2.QueriedBlobCollection.Data);
					_collabVectorClock.ExpiryTimeInHours = _config.CollabVectorClockExpiryTimeInHours;
					_collabVectorClock.RemoveItemsOlderThanExpiryTime();
				}
				else
				{
					_collabVectorClock = new CollabVectorClock();
				}
				_retrievedCollabVectorClock = true;
			}
			if (blobCollectionQuery != null)
			{
				if (blobCollectionQuery.QueriedBlobCollection != null)
				{
					using (new PushGlobalGuidTable(_idCompressionInfo.GuidTable))
					{
						_extendedCoherencyInfo = DataElementGraphOnStore.ExtendedCoherencyInfo.FromBlob(blobCollectionQuery.QueriedBlobCollection.Data);
					}
				}
				else
				{
					_extendedCoherencyInfo = new DataElementGraphOnStore.ExtendedCoherencyInfo();
				}
			}
			_retrievedExtendedCoherency = true;
		}
	}
}
