using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using Cobalt.Base;
using Cobalt.Base.Collections;
using Cobalt.Base.Graphing;
using Cobalt.Base.IO;
using Cobalt.BlobStorage;
using Cobalt.PerformanceTracing;
using Cobalt.Serialization;

namespace Cobalt.DataElementStorage.GenericStore;

public class DataElementGraphStoreGeneric : DataElementGraphStore
{
	private class Update : DataElementGraphStoreUpdate
	{
		private bool _hasBeenComitted;

		private readonly DataElementGraphStoreGeneric _store;

		private readonly DataElementGraphUpdateOptions _options;

		private readonly CoreInfo.UpdateBuilder _storeInfoUpdateBuilder;

		private readonly BxStore.Update _storeUpdate;

		private readonly BatchReserveBsnAllocator _batchReserveBsnAllocator;

		private readonly ExtendedGuid.Allocator _extendedGuidAllocator;

		private Dictionary<BinaryId, IndexNodeIndex> _writeIndexes;

		private readonly DataElementCollection _multiSessionOrphanDataElements = new DataElementCollection();

		public override ExtendedGuid.Allocator GuidAllocator => _extendedGuidAllocator;

		public override BlackBoxWriter BlackBoxWriter
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		public Update(DataElementGraphStoreGeneric store, DataElementGraphUpdateOptions options)
			: base(store)
		{
			_store = store;
			_options = options;
			_extendedGuidAllocator = new ExtendedGuid.Allocator(synchronize: false);
			_storeUpdate = _store._bxStore.CreateUpdate();
			_batchReserveBsnAllocator = new BatchReserveBsnAllocator(_storeUpdate, 24);
			_storeUpdate.UpdatingAgent = this;
			_writeIndexes = new Dictionary<BinaryId, IndexNodeIndex>();
			_storeInfoUpdateBuilder = new CoreInfo.UpdateBuilder(_store._coreInfo, _storeUpdate);
			try
			{
				_storeInfoUpdateBuilder.IdCompressionInfo.AllocateExtendedGuidRange(uint.MaxValue, 0u, 10, allowWrite: true, opportunisticallyReserve: true, out var allocatedRange, out var _, primary: false);
				_extendedGuidAllocator = new ExtendedGuid.Allocator(allocatedRange);
			}
			catch (ErrorException ex)
			{
				if (ex.Error.ErrorValue != ErrorValue.UnableToAllocateId)
				{
					throw;
				}
				_extendedGuidAllocator = new ExtendedGuid.Allocator(synchronize: false);
			}
			if (_storeInfoUpdateBuilder.GetUpdatedSerialNumberInfo() == null)
			{
				_storeInfoUpdateBuilder.SetSerialNumberInfo(new SerialNumberInfo
				{
					SerialNumberGuid = _store.SerialNumberGuid
				});
				_storeInfoUpdateBuilder.IdCompressionInfo.AddGuidToGuidTable(_storeInfoUpdateBuilder.GetUpdatedSerialNumberInfo().SerialNumberGuid);
			}
		}

		public override ISortedDictionary<BinaryId, DataElementGraphNodeId> GetWriteableIndexForNode(DataElementGraphNodeId id, bool useSharedIndex)
		{
			BinaryId indexIdForIndexNode = GetIndexIdForIndexNode(id);
			if (!_writeIndexes.TryGetValue(indexIdForIndexNode, out var value))
			{
				value = new IndexNodeIndex(_storeUpdate.GetIndex(indexIdForIndexNode));
				_writeIndexes.Add(indexIdForIndexNode, value);
			}
			return value;
		}

		protected override void OnCommit(DataElementGraphNew graph, object commitArgs, RootUpdate rootUpdate, IEnumerable<NodeCommitInfo> nodeCommitInfos)
		{
			using (ComponentTracer.Create(ComponentId.GenericDataElementGraphStore, Log.Level.Verbose, "OnCommit", "d:\\dbs\\el\\zlt\\dev\\cobalt\\CobaltCore\\DataElementStorage\\DataElementGraphStoreGeneric.cs", 344))
			{
				using (new PushGlobalGuidTable(_store.CoreInfo.IdCompressionInfo.GuidTable))
				{
					if (_hasBeenComitted)
					{
						throw new InvalidOperationException("Commit has already been called");
					}
					_hasBeenComitted = true;
					using (new PersistedGraph<DataElementGraphNodeId, DataElementGraphNode, DataElementGraphNew, DataElementGraphNode, SingleRootId, DataElementGraphUpdate>.PushLoadScope(graph, revertScope: false, shouldLog: false))
					{
						foreach (NodeCommitInfo nodeCommitInfo in nodeCommitInfos)
						{
							DataElementGraphNode node = nodeCommitInfo.Node;
							int previousRefCount = nodeCommitInfo.PreviousRefCount;
							DataElementNode dataElementNode = node as DataElementNode;
							IndexNode indexNode = node as IndexNode;
							if (dataElementNode != null)
							{
								if (_multiSessionOrphanDataElements.Contains(dataElementNode.Id.AsDataElementId))
								{
									throw new InvalidOperationException("Conflicting add of multi-session orphan and data element node");
								}
								bool flag = false;
								if (previousRefCount == 0 && !flag)
								{
									Builder<BxStore.Blob> val = ImmutableList.CreateBuilder<BxStore.Blob>();
									SerialNumber serialNumber = new SerialNumber(_store.SerialNumberGuid, _storeUpdate.AllocateBsn());
									node.SerialNumber = serialNumber;
									if (dataElementNode.UsesDataElementBlobData)
									{
										IEnumerable<DataElementBlobData> source = dataElementNode.SaveDataElementBlobData();
										val.AddRange(source.Select((DataElementBlobData x) => new BxStore.Blob(x.Id, _storeUpdate.AllocateBsn(), x.Data)));
									}
									_storeUpdate.PutBlobCollection(dataElementNode.Id.Value, val.ToImmutable(), BlobChangeFrequency.Frequent, SerializeNodeMetadata(dataElementNode));
									if (Log.IsEnabled(ComponentId.GenericDataElementGraphStore, Log.Level.VerboseEx))
									{
										Log.WriteTag(34412317u, ComponentId.GenericDataElementGraphStore, Log.Level.VerboseEx, "Adding new DE={0}, RefCount={1}", node, node.RefCount);
									}
								}
								else if (dataElementNode.RefCount == 0 && !flag)
								{
									_storeUpdate.DeleteBlobCollection(new BinaryId[1] { dataElementNode.Id.Value });
									if (Log.IsEnabled(ComponentId.GenericDataElementGraphStore, Log.Level.VerboseEx))
									{
										Log.WriteTag(34412318u, ComponentId.GenericDataElementGraphStore, Log.Level.VerboseEx, "Deleting orphan DE Type={0}, Id={1}", dataElementNode.GetType().Name, dataElementNode.Id.ToString());
									}
								}
								else
								{
									_storeUpdate.UpdateBlobCollectionInfo(dataElementNode.Id.Value, SerializeNodeMetadata(dataElementNode));
									if (Log.IsEnabled(ComponentId.GenericDataElementGraphStore, Log.Level.VerboseEx))
									{
										Log.WriteTag(34412319u, ComponentId.GenericDataElementGraphStore, Log.Level.VerboseEx, "Updating DE info for DE={0} (ref count changed), RefCount={1}", node, node.RefCount);
									}
								}
								continue;
							}
							if (indexNode != null)
							{
								SerialNumber serialNumber2 = new SerialNumber(_store.SerialNumberGuid, _storeUpdate.AllocateBsn());
								node.SerialNumber = serialNumber2;
								if (node.RefCount > 0)
								{
									_storeUpdate.PutBlobCollection(node.Id.Value, ImmutableList<BxStore.Blob>.Empty, BlobChangeFrequency.Frequent, SerializeNodeMetadata(node));
									if (Log.IsEnabled(ComponentId.GenericDataElementGraphStore, Log.Level.VerboseEx))
									{
										Log.WriteTag(34412320u, ComponentId.GenericDataElementGraphStore, Log.Level.VerboseEx, "Updating index ndode DE={0}, RefCount={1}", node, node.RefCount);
									}
									continue;
								}
								_storeUpdate.DeleteBlobCollection(new BinaryId[1] { node.Id.Value });
								_storeUpdate.DeleteIndex(GetIndexIdForIndexNode(node.Id));
								if (Log.IsEnabled(ComponentId.GenericDataElementGraphStore, Log.Level.VerboseEx))
								{
									Log.WriteTag(34412321u, ComponentId.GenericDataElementGraphStore, Log.Level.VerboseEx, "Deleting orphan DE Type={0}, Id={1}", node.GetType().Name, node.Id.ToString());
								}
								continue;
							}
							throw new MissingCodeException();
						}
					}
					if (rootUpdate.RootUpdated)
					{
						_storeInfoUpdateBuilder.SetUpdatedRootEdgeInfo(new RootEdgeInfo
						{
							TargetNodeId = rootUpdate.UpdatedRootId,
							SerialNumberBsn = _batchReserveBsnAllocator.AllocateBsn()
						});
						graph.RootSerialNumber = new SerialNumber(_store.SerialNumberGuid, _storeInfoUpdateBuilder.GetUpdatedRootEdgeInfo().SerialNumberBsn);
					}
					if (_extendedGuidAllocator != null)
					{
						_storeInfoUpdateBuilder.IdCompressionInfo.CommitOpportunisticExtendedGuidRange(new ExtendedGuidRange(_extendedGuidAllocator.PreAllocatedGuid, _extendedGuidAllocator.PreAllocatedIntegerRangeUsed), primary: false);
						_extendedGuidAllocator.ForceNewGuid();
					}
					_storeInfoUpdateBuilder.AddToUpdate(_storeUpdate);
					Log.WriteTag(34412352u, ComponentId.GenericDataElementGraphStore, Log.Level.Verbose, "Committing BxStore update");
					_storeUpdate.Commit(out var _, out var _, new BlobTag[4]
					{
						BlobTag.LeafOrOdbData,
						BlobTag.HashedData | BlobTag.LeafOrOdbData,
						BlobTag.HashedData,
						BlobTag.General
					});
					_store.UpdateCommittedIndexes(_storeInfoUpdateBuilder.ToStoreInfo(), _writeIndexes);
				}
			}
		}

		private Atom SerializeNodeMetadata(DataElementGraphNode node)
		{
			checked
			{
				if (node is IndexNode)
				{
					NewIndexNodeMetadata newIndexNodeMetadata = new NewIndexNodeMetadata();
					newIndexNodeMetadata.NodeType = node.NodeType;
					newIndexNodeMetadata.RefCount = (ulong)node.RefCount;
					newIndexNodeMetadata.IntegerOfStoreAssignedSerialNumber = node.SerialNumber.Sequential;
					return CobaltSerializable.Serialize(newIndexNodeMetadata);
				}
				NewNodeMetadata newNodeMetadata = ((DataElementNode)node).NewSaveNodeMetadata();
				newNodeMetadata.NodeType = node.NodeType;
				newNodeMetadata.RefCount = (ulong)node.RefCount;
				newNodeMetadata.IntegerOfStoreAssignedSerialNumber = node.SerialNumber.Sequential;
				return CobaltSerializable.Serialize(newNodeMetadata);
			}
		}
	}

	public class NodeDataLoader : IDataElementNodeLoader
	{
		private readonly BxStore _bxStore;

		public NodeDataLoader(BxStore bxStore)
		{
			_bxStore = bxStore;
		}

		public IList<DataElementBlobData> GetBlobData(DataElementGraphNodeId nodeId)
		{
			BxStore.BlobCollectionQuery blobCollectionQuery = new BxStore.BlobCollectionQuery();
			blobCollectionQuery.BlobCollectionId = nodeId.Value;
			BxStore.BlobCollectionQuery blobCollectionQuery2 = blobCollectionQuery;
			_bxStore.Reader.ExecuteQuery(blobCollectionQuery2);
			return ((IEnumerable<BxStore.Blob>)blobCollectionQuery2.QueriedBlobCollection.Blobs).Select((BxStore.Blob x) => new DataElementBlobData(x.BlobId, x.Data)).ToList();
		}
	}

	public const ulong CurrentMajorVersion = 1uL;

	public const ulong CurrentMinorVersion = 0uL;

	private static readonly ArrayGuid IndexIdPrefix;

	private readonly BxStore _bxStore;

	private readonly ArrayGuid _storeUniqueId;

	private CoreInfo _coreInfo;

	private readonly NodeDataLoader _nodeDataLoader;

	private readonly Dictionary<BinaryId, IndexNodeIndex> _indexes;

	private int? _expectedBxStoreRuntimeChangeCount;

	public CoreInfo CoreInfo
	{
		get
		{
			if (_coreInfo == null)
			{
				_coreInfo = new CoreInfo(_bxStore, TransactionContext);
			}
			return _coreInfo;
		}
	}

	public TransactionContext TransactionContext { get; private set; }

	private ArrayGuid SerialNumberGuid => _storeUniqueId;

	public DataElementGraphStoreGeneric(BxStore bxStore, TransactionContext transactionContext = TransactionContext.Normal, ArrayGuid? storeUniqueIdOverride = null)
		: this(transactionContext)
	{
		_storeUniqueId = storeUniqueIdOverride ?? bxStore.UniqueId;
		if (_storeUniqueId == ArrayGuid.Empty)
		{
			throw new NotSupportedException("Store must have a valid UniqueId");
		}
		_bxStore = bxStore;
		_expectedBxStoreRuntimeChangeCount = _bxStore.RuntimeChangeCount;
		_nodeDataLoader = new NodeDataLoader(_bxStore);
	}

	public DataElementGraphStoreGeneric(HostBlobStore hostBlobStore, TransactionContext transactionContext = TransactionContext.Normal, ArrayGuid? storeUniqueIdOverride = null, ulong flushGenerationNumber = 0uL)
		: this(new BxStoreOnBlobStoreNew(hostBlobStore, new BlobAggregatorConfig(neverCombineGroupings: false, packBasedOnDataSizesOnly: false, disableBlackBox: false, flushGenerationNumber)), transactionContext, storeUniqueIdOverride)
	{
	}

	public DataElementGraphStoreGeneric(HostBlobStore hostBlobStore)
		: this(hostBlobStore, TransactionContext.Normal, null, 0uL)
	{
	}

	private DataElementGraphStoreGeneric(TransactionContext transactionContext)
	{
		if (transactionContext == TransactionContext.FinalMultiSession)
		{
			throw new ArgumentOutOfRangeException("transactionContext");
		}
		_indexes = new Dictionary<BinaryId, IndexNodeIndex>();
		TransactionContext = transactionContext;
	}

	public static bool IsCompatibleStore(BxStore store)
	{
		using (ComponentTracer.Create(ComponentId.GenericDataElementGraphStore, Log.Level.Verbose, "IsCompatibleStore", "d:\\dbs\\el\\zlt\\dev\\cobalt\\CobaltCore\\DataElementStorage\\DataElementGraphStoreGeneric.cs", 82))
		{
			BxStore.BlobCollectionQuery blobCollectionQuery = new BxStore.BlobCollectionQuery();
			blobCollectionQuery.BlobCollectionId = CoreInfo.VersionInfoBlobId;
			BxStore.BlobCollectionQuery blobCollectionQuery2 = blobCollectionQuery;
			store.Reader.ExecuteQuery(blobCollectionQuery2);
			VersionInfo versionInfo = blobCollectionQuery2.QueriedBlobCollectionAsObject<VersionInfo>();
			if (versionInfo == null)
			{
				return false;
			}
			if (versionInfo.StoreMajorVersion != 1)
			{
				return false;
			}
			return true;
		}
	}

	public override DataElementGraphStoreUpdate CreateUpdateTransaction(DataElementGraphUpdateOptions options = null)
	{
		using (ComponentTracer.Create(ComponentId.GenericDataElementGraphStore, Log.Level.Verbose, "CreateUpdateTransaction", "d:\\dbs\\el\\zlt\\dev\\cobalt\\CobaltCore\\DataElementStorage\\DataElementGraphStoreGeneric.cs", 108))
		{
			using (new PushGlobalGuidTable(CoreInfo.IdCompressionInfo.GuidTable))
			{
				return new Update(this, options);
			}
		}
	}

	public override DataElementGraphNodeId GetRoot()
	{
		using (ComponentTracer.Create(ComponentId.GenericDataElementGraphStore, Log.Level.VerboseEx, "GetRoot", "d:\\dbs\\el\\zlt\\dev\\cobalt\\CobaltCore\\DataElementStorage\\DataElementGraphStoreGeneric.cs", 117))
		{
			using (new PushGlobalGuidTable(CoreInfo.IdCompressionInfo.GuidTable))
			{
				if (CoreInfo.RootEdgeInfo == null)
				{
					Log.WriteTag(34412313u, ComponentId.GenericDataElementGraphStore, Log.Level.VerboseEx, "No root");
					return DataElementGraphNodeId.Nil;
				}
				Log.WriteTag(34412314u, ComponentId.GenericDataElementGraphStore, Log.Level.VerboseEx, "Root is {0}", CoreInfo.RootEdgeInfo.TargetNodeId);
				return CoreInfo.RootEdgeInfo.TargetNodeId;
			}
		}
	}

	public override void RevertLoad(IndexNode node)
	{
		using (ComponentTracer.Create(ComponentId.GenericDataElementGraphStore, new VerbosityMessage(Log.Level.VerboseEx, "RevertLoad:{0}", node.Id), "RevertLoad", "d:\\dbs\\el\\zlt\\dev\\cobalt\\CobaltCore\\DataElementStorage\\DataElementGraphStoreGeneric.cs", 133))
		{
			using (new PushGlobalGuidTable(CoreInfo.IdCompressionInfo.GuidTable))
			{
				node.Revert(GetCommittedReadIndex(node.Id));
			}
		}
	}

	public override bool ExistsAndConnected(DataElementGraphNodeId id)
	{
		using (ComponentTracer.Create(ComponentId.GenericDataElementGraphStore, new VerbosityMessage(Log.Level.VerboseEx, "ExistsAndConnected:{0}", id), "ExistsAndConnected", "d:\\dbs\\el\\zlt\\dev\\cobalt\\CobaltCore\\DataElementStorage\\DataElementGraphStoreGeneric.cs", 142))
		{
			using (new PushGlobalGuidTable(CoreInfo.IdCompressionInfo.GuidTable))
			{
				NewNodeMetadata nodeMetadata = GetNodeMetadata(id);
				return nodeMetadata != null && nodeMetadata.RefCount != 0;
			}
		}
	}

	private NewNodeMetadata GetNodeMetadata(DataElementGraphNodeId id)
	{
		using (ComponentTracer.Create(ComponentId.GenericDataElementGraphStore, new VerbosityMessage(Log.Level.VerboseEx, "GetNodeMetadata:{0}", id), "GetNodeMetadata", "d:\\dbs\\el\\zlt\\dev\\cobalt\\CobaltCore\\DataElementStorage\\DataElementGraphStoreGeneric.cs", 153))
		{
			using (new PushGlobalGuidTable(CoreInfo.IdCompressionInfo.GuidTable))
			{
				BxStore.BlobCollectionInfoQuery blobCollectionInfoQuery = new BxStore.BlobCollectionInfoQuery();
				blobCollectionInfoQuery.BlobCollectionId = id.Value;
				BxStore.BlobCollectionInfoQuery blobCollectionInfoQuery2 = blobCollectionInfoQuery;
				ExecuteBxStoreQueries(blobCollectionInfoQuery2);
				if (blobCollectionInfoQuery2.BlobCollectionInfo == null)
				{
					Log.WriteTag(34412315u, ComponentId.GenericDataElementGraphStore, Log.Level.VerboseEx, "Node not found");
					return null;
				}
				NewNodeMetadata newNodeMetadata = CobaltSerializable.Deserialize<NewNodeMetadata>(blobCollectionInfoQuery2.BlobCollectionInfo);
				if (newNodeMetadata.RefCount == 0)
				{
					return null;
				}
				return newNodeMetadata;
			}
		}
	}

	protected override DataElementGraphNode OnLoadNode(DataElementGraphNodeId id)
	{
		using (ComponentTracer.Create(ComponentId.GenericDataElementGraphStore, new VerbosityMessage(Log.Level.VerboseEx, "OnLoadNode:{0}", id), "OnLoadNode", "d:\\dbs\\el\\zlt\\dev\\cobalt\\CobaltCore\\DataElementStorage\\DataElementGraphStoreGeneric.cs", 179))
		{
			using (new PushGlobalGuidTable(CoreInfo.IdCompressionInfo.GuidTable))
			{
				NewNodeMetadata nodeMetadata = GetNodeMetadata(id);
				if (nodeMetadata == null)
				{
					Log.WriteTag(34412316u, ComponentId.GenericDataElementGraphStore, Log.Level.VerboseEx, "Node not found");
					return null;
				}
				if (nodeMetadata is NewIndexNodeMetadata newIndexNodeMetadata)
				{
					if (newIndexNodeMetadata.StoreEdgesInMetadata)
					{
						throw new NotSupportedException();
					}
					ISortedDictionary<BinaryId, DataElementGraphNodeId> committedReadIndex = GetCommittedReadIndex(id);
					return IndexNode.Load(id, newIndexNodeMetadata, committedReadIndex);
				}
				return DataElementNode.Load(id, nodeMetadata, SerialNumberGuid, _nodeDataLoader);
			}
		}
	}

	public override Knowledge GetStoreKnowledge()
	{
		using (ComponentTracer.Create(ComponentId.GenericDataElementGraphStore, Log.Level.VerboseEx, "GetStoreKnowledge", "d:\\dbs\\el\\zlt\\dev\\cobalt\\CobaltCore\\DataElementStorage\\DataElementGraphStoreGeneric.cs", 215))
		{
			using (new PushGlobalGuidTable(CoreInfo.IdCompressionInfo.GuidTable))
			{
				return Knowledge.Empty;
			}
		}
	}

	public override long GetApproxStoreSize()
	{
		ApproxStoreSizeQuery approxStoreSizeQuery = new ApproxStoreSizeQuery();
		ExecuteBxStoreQueries(approxStoreSizeQuery);
		return approxStoreSizeQuery.ApproxSize;
	}

	public ISortedDictionary<BinaryId, DataElementGraphNodeId> GetCommittedReadIndex(DataElementGraphNodeId nodeId)
	{
		BinaryId indexIdForIndexNode = GetIndexIdForIndexNode(nodeId);
		if (_indexes.TryGetValue(indexIdForIndexNode, out var value))
		{
			return value;
		}
		value = new IndexNodeIndex(_bxStore.Reader.GetIndex(indexIdForIndexNode));
		_indexes.Add(indexIdForIndexNode, value);
		return value;
	}

	public void UpdateCommittedIndexes(CoreInfo updatedCoreInfo, Dictionary<BinaryId, IndexNodeIndex> writeIndexes)
	{
		_coreInfo = updatedCoreInfo;
		foreach (KeyValuePair<BinaryId, IndexNodeIndex> writeIndex in writeIndexes)
		{
			BinaryId key = writeIndex.Key;
			IndexNodeIndex value = writeIndex.Value;
			IReadOnlyBxIndex index = _bxStore.Reader.GetIndex(key);
			value.SetCommitted(index);
			_indexes[key] = value;
		}
	}

	public static BinaryId GetIndexIdForIndexNode(DataElementGraphNodeId id)
	{
		byte[] array = id.Value.ToByteArray();
		byte[] array2 = new byte[checked(IndexIdPrefix.ByteArray.Length + array.Length)];
		IndexIdPrefix.ByteArray.CopyTo(array2, 0);
		array.CopyTo(array2, IndexIdPrefix.ByteArray.Length);
		return new BinaryId(array2);
	}

	private void ExecuteBxStoreQueries(params StoreQuery[] queries)
	{
		ExecuteBxStoreQueries((IEnumerable<StoreQuery>)queries);
	}

	private void ExecuteBxStoreQueries(IEnumerable<StoreQuery> queries)
	{
		if (_expectedBxStoreRuntimeChangeCount.HasValue && _bxStore.RuntimeChangeCount != _expectedBxStoreRuntimeChangeCount)
		{
			throw new InvalidOperationException("The runtime state of the connected store was unexpectedly changed externally");
		}
		if (_coreInfo != null)
		{
			_bxStore.Reader.ExecuteQuery(queries, TransactionContext);
		}
		else
		{
			_coreInfo = new CoreInfo(_bxStore, TransactionContext, queries);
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

	static DataElementGraphStoreGeneric()
	{
		IndexIdPrefix = new ArrayGuid("{1A593C24-75B4-40BF-974E-0AA55CFEFFE6}");
		TypeFactory<CobaltBaseTypeFactory>.Register();
		TypeFactory<CobaltCoreTypeFactory>.Register();
	}
}
