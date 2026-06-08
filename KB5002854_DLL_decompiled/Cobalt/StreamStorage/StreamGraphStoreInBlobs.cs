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
using Cobalt.SerializationElements.DataElementGraphOnStoreElements.IndexSerialization;

namespace Cobalt.StreamStorage;

public class StreamGraphStoreInBlobs : DataElementGraphStore
{
	private class UpdateImpl : DataElementGraphStoreUpdate
	{
		private readonly StreamGraphStoreInBlobs _store;

		private readonly DataElementGraphUpdateOptions _options;

		private StreamStorageMasterInfo _masterInfo;

		private BxStore.Update _pendingUpdate;

		private IdCompressionInfoRw _idCompressionInfoRw;

		private BatchReserveBsnAllocator _batchReserveBsnAllocator;

		private readonly ExtendedGuid.Allocator _extendedGuidAllocator;

		private readonly DataElementCollection _multiSessionOrphanDataElements = new DataElementCollection();

		public override ExtendedGuid.Allocator GuidAllocator => _extendedGuidAllocator;

		public override BlackBoxWriter BlackBoxWriter => _pendingUpdate.BlackBoxWriter;

		public UpdateImpl(StreamGraphStoreInBlobs store, DataElementGraphUpdateOptions options)
			: base(store)
		{
			_store = store;
			_options = options;
			_extendedGuidAllocator = new ExtendedGuid.Allocator(synchronize: false);
			_pendingUpdate = _store._bxStore.CreateUpdate();
			_idCompressionInfoRw = new IdCompressionInfoRw(_pendingUpdate.IdCompressionInfo);
			try
			{
				_idCompressionInfoRw.AllocateExtendedGuidRange(uint.MaxValue, 0u, 10, allowWrite: true, opportunisticallyReserve: true, out var allocatedRange, out var _, primary: false);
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
			_batchReserveBsnAllocator = new BatchReserveBsnAllocator(_pendingUpdate, 24);
			_pendingUpdate.UpdatingAgent = this;
			if (_store.TheMasterInfo != null)
			{
				_masterInfo = new StreamStorageMasterInfo(_store.TheMasterInfo);
				return;
			}
			_masterInfo = new StreamStorageMasterInfo
			{
				DataElementSerialNumberGuid = _store.DataElementSerialNumberGuid,
				IndexSerialNumberGuid = _store.IndexSerialNumberGuid
			};
			if (_store.DataElementSerialNumberGuid == _store.IndexSerialNumberGuid)
			{
				_idCompressionInfoRw.AddGuidToGuidTable(_masterInfo.DataElementSerialNumberGuid);
			}
			else
			{
				_idCompressionInfoRw.AddGuidToGuidTable(_masterInfo.DataElementSerialNumberGuid, _masterInfo.IndexSerialNumberGuid);
			}
		}

		public override ISortedDictionary<BinaryId, DataElementGraphNodeId> GetWriteableIndexForNode(DataElementGraphNodeId id, bool useSharedIndex)
		{
			using (ComponentTracer.Create(ComponentId.StreamGraphStore, new VerbosityMessage(Log.Level.VerboseEx, "Loading node {0}", id), "GetWriteableIndexForNode", "d:\\dbs\\el\\zlt\\dev\\cobalt\\CobaltCore\\StreamStorage\\StreamGraphStore.cs", 453))
			{
				using (new PushGlobalGuidTable(_store.TheIdCompressionInfo.GuidTable))
				{
					NodeMetadata nodeMetadata = _store.GetNodeMetadata(id);
					if (nodeMetadata == null)
					{
						Log.WriteTag(36966926u, ComponentId.StreamGraphStore, Log.Level.VerboseEx, "Node not found");
						return new SortedDictionaryInList<BinaryId, DataElementGraphNodeId>();
					}
					StreamIndexMetadata streamIndexMetadata = nodeMetadata as StreamIndexMetadata;
					StreamNodeMetadata streamNodeMetadata = nodeMetadata as StreamNodeMetadata;
					DictionaryObjectMetadata dictionaryObjectMetadata = nodeMetadata as DictionaryObjectMetadata;
					if (streamIndexMetadata != null)
					{
						BxStore.BlobCollectionQuery blobCollectionQuery = new BxStore.BlobCollectionQuery();
						blobCollectionQuery.BlobCollectionId = id.Value;
						BxStore.BlobCollectionQuery blobCollectionQuery2 = blobCollectionQuery;
						_store.ExecuteBxStoreQueries(blobCollectionQuery2);
						StreamIndexNodeStorage streamIndexNodeStorage = CobaltSerializable.Deserialize<StreamIndexNodeStorage>(blobCollectionQuery2.QueriedBlobCollection.Data);
						new IndexNodeEdges(id, streamIndexNodeStorage.Streams.Select((KeyValuePair<DataElementId, ExtendedGuid> kv) => new IndexNodeEdge(id, new DataElementGraphNodeId(kv.Key), new BinaryId(kv.Value), SerialNumber.New())));
						return new SortedDictionaryInList<BinaryId, DataElementGraphNodeId>(streamIndexNodeStorage.Streams.Select((KeyValuePair<DataElementId, ExtendedGuid> kv) => new KeyValuePair<BinaryId, DataElementGraphNodeId>(new BinaryId(kv.Value), new DataElementGraphNodeId(kv.Key))));
					}
					if (streamNodeMetadata != null)
					{
						return new SortedDictionaryInList<BinaryId, DataElementGraphNodeId>(StreamNode.StreamTopologyKey, new DataElementGraphNodeId(streamNodeMetadata.StreamTopologyChildId));
					}
					if (dictionaryObjectMetadata != null)
					{
						BxStore.BlobCollectionQuery blobCollectionQuery3 = new BxStore.BlobCollectionQuery();
						blobCollectionQuery3.BlobCollectionId = id.Value;
						BxStore.BlobCollectionQuery blobCollectionQuery4 = blobCollectionQuery3;
						_store.ExecuteBxStoreQueries(blobCollectionQuery4);
						GenericIndexNodeStorage genericIndexNodeStorage = CobaltSerializable.Deserialize<GenericIndexNodeStorage>(blobCollectionQuery4.QueriedBlobCollection.Data);
						return new SortedDictionaryInList<BinaryId, DataElementGraphNodeId>(genericIndexNodeStorage.Streams.Select((KeyValuePair<DataElementId, BinaryId> kv) => new KeyValuePair<BinaryId, DataElementGraphNodeId>(kv.Value, new DataElementGraphNodeId(kv.Key))));
					}
					if (nodeMetadata is IndexNodeMetadata)
					{
						BxStore.BlobCollectionQuery blobCollectionQuery5 = new BxStore.BlobCollectionQuery();
						blobCollectionQuery5.BlobCollectionId = id.Value;
						BxStore.BlobCollectionQuery blobCollectionQuery6 = blobCollectionQuery5;
						_store.ExecuteBxStoreQueries(blobCollectionQuery6);
						GenericIndexNodeStorage genericIndexNodeStorage2 = CobaltSerializable.Deserialize<GenericIndexNodeStorage>(blobCollectionQuery6.QueriedBlobCollection.Data);
						return new SortedDictionaryInList<BinaryId, DataElementGraphNodeId>(genericIndexNodeStorage2.Streams.Select((KeyValuePair<DataElementId, BinaryId> kv) => new KeyValuePair<BinaryId, DataElementGraphNodeId>(kv.Value, new DataElementGraphNodeId(kv.Key))));
					}
				}
			}
			throw new ShipAssertFailedException();
		}

		protected override void OnCommit(DataElementGraphNew graph, object commitArgs, RootUpdate rootUpdate, IEnumerable<NodeCommitInfo> nodeCommitInfos)
		{
			using (ComponentTracer.Create(ComponentId.StreamGraphStore, new VerbosityMessage(Log.Level.VerboseEx, "StreamGraphStore.Commit"), "OnCommit", "d:\\dbs\\el\\zlt\\dev\\cobalt\\CobaltCore\\StreamStorage\\StreamGraphStore.cs", 536))
			{
				Dictionary<DataElementGraphNodeId, int> dictionary = new Dictionary<DataElementGraphNodeId, int>();
				using (new PersistedGraph<DataElementGraphNodeId, DataElementGraphNode, DataElementGraphNew, DataElementGraphNode, SingleRootId, DataElementGraphUpdate>.PushLoadScope(graph, revertScope: false, shouldLog: false))
				{
					foreach (NodeCommitInfo nodeCommitInfo in nodeCommitInfos)
					{
						DataElementGraphNode node = nodeCommitInfo.Node;
						int previousRefCount = nodeCommitInfo.PreviousRefCount;
						if (node is DataElementNode)
						{
							DataElementNode dataElementNode = (DataElementNode)node;
							dictionary.Add(dataElementNode.Id, dataElementNode.RefCount);
							if (_multiSessionOrphanDataElements.Contains(dataElementNode.Id.AsDataElementId))
							{
								throw new InvalidOperationException("Conflicting add of multi-session orphan and data element node");
							}
							bool flag = false;
							if (previousRefCount == 0 && !flag)
							{
								Builder<BxStore.Blob> val = ImmutableList.CreateBuilder<BxStore.Blob>();
								SerialNumber serialNumber = (node.SerialNumber = new SerialNumber(_store.DataElementSerialNumberGuid, _pendingUpdate.AllocateBsn()));
								if (dataElementNode is DataStreamBlobNode { StreamId: var streamId } dataStreamBlobNode)
								{
									uint localityId = (streamId.HasValue ? ((uint)dataStreamBlobNode.StreamId.GetHashCode()) : 0u);
									val.Add(new BxStore.Blob(0u, serialNumber.Sequential, dataStreamBlobNode.GetData(), new BxStore.BlobProperties(BlobTag.LeafOrOdbData, localityId)));
								}
								_pendingUpdate.PutBlobCollection(dataElementNode.Id.Value, val.ToImmutable(), BlobChangeFrequency.Frequent, SerializeNodeMetadata(dataElementNode));
								if (Log.IsEnabled(ComponentId.StreamGraphStore, Log.Level.VerboseEx))
								{
									Log.WriteTag(23660513u, ComponentId.StreamGraphStore, Log.Level.VerboseEx, "Adding new DE={0}, RefCount={1}", node, node.RefCount);
								}
							}
							else if (dataElementNode.RefCount == 0 && !flag)
							{
								_pendingUpdate.DeleteBlobCollection(new BinaryId[1] { dataElementNode.Id.Value });
								if (Log.IsEnabled(ComponentId.StreamGraphStore, Log.Level.VerboseEx))
								{
									Log.WriteTag(23660514u, ComponentId.StreamGraphStore, Log.Level.VerboseEx, "Deleting orphan DE Type={0}, Id={1}", dataElementNode.GetType().Name, dataElementNode.Id.ToString());
								}
							}
							else
							{
								_pendingUpdate.UpdateBlobCollectionInfo(dataElementNode.Id.Value, SerializeNodeMetadata(dataElementNode));
								if (Log.IsEnabled(ComponentId.StreamGraphStore, Log.Level.VerboseEx))
								{
									Log.WriteTag(23660515u, ComponentId.StreamGraphStore, Log.Level.VerboseEx, "Updating DE info for DE={0} (ref count changed), RefCount={1}", node, node.RefCount);
								}
							}
							continue;
						}
						if (node is IndexNode)
						{
							IndexNode indexNode = node as IndexNode;
							Atom data;
							if (node is StreamIndexNode)
							{
								StreamIndexNodeStorage streamIndexNodeStorage = new StreamIndexNodeStorage();
								streamIndexNodeStorage.Streams = indexNode.EdgeAndChildIds.ToDictionary((KeyValuePair<BinaryId, DataElementGraphNodeId> kv) => kv.Value.AsDataElementId, (KeyValuePair<BinaryId, DataElementGraphNodeId> kv) => kv.Key.AsExtendedGuid);
								data = CobaltSerializable.Serialize(streamIndexNodeStorage);
							}
							else
							{
								GenericIndexNodeStorage genericIndexNodeStorage = new GenericIndexNodeStorage();
								genericIndexNodeStorage.Streams = indexNode.EdgeAndChildIds.ToDictionary((KeyValuePair<BinaryId, DataElementGraphNodeId> kv) => kv.Value.AsDataElementId, (KeyValuePair<BinaryId, DataElementGraphNodeId> kv) => kv.Key);
								data = CobaltSerializable.Serialize(genericIndexNodeStorage);
							}
							BxStore.Blob blob = new BxStore.Blob(0u, (node.SerialNumber = new SerialNumber(_store.DataElementSerialNumberGuid, _pendingUpdate.AllocateBsn())).Sequential, data, new BxStore.BlobProperties(BlobTag.LeafOrOdbData));
							if (node.RefCount > 0)
							{
								_pendingUpdate.PutBlobCollection(node.Id.Value, ImmutableList.Create<BxStore.Blob>(blob), BlobChangeFrequency.Frequent, SerializeNodeMetadata(node));
								if (Log.IsEnabled(ComponentId.StreamGraphStore, Log.Level.VerboseEx))
								{
									Log.WriteTag(25813193u, ComponentId.StreamGraphStore, Log.Level.VerboseEx, "Adding new DE={0}, RefCount={1}", node, node.RefCount);
								}
								continue;
							}
							_pendingUpdate.DeleteBlobCollection(new BinaryId[1] { node.Id.Value });
							if (Log.IsEnabled(ComponentId.StreamGraphStore, Log.Level.VerboseEx))
							{
								Log.WriteTag(25813194u, ComponentId.StreamGraphStore, Log.Level.VerboseEx, "Deleting orphan DE Type={0}, Id={1}", node.GetType().Name, node.Id.ToString());
							}
							continue;
						}
						throw new MissingCodeException();
					}
				}
				BxStore.IndexQuery indexQuery = new BxStore.IndexQuery();
				indexQuery.IndexId = DataElementGraphOnStore.StorageIndexId;
				indexQuery.Key = DataElementGraphNodeId.Root.Value;
				BxStore.IndexQuery indexQuery2 = indexQuery;
				_store.ExecuteBxStoreQueries(indexQuery2);
				bool flag2 = indexQuery2.Entry != null;
				BxStore.IndexValue value = ((indexQuery2.Entry != null) ? indexQuery2.Entry.Value : default(BxStore.IndexValue));
				if (rootUpdate.RootUpdated)
				{
					BxStore bxStore = _store._bxStore;
					if (bxStore is BxStoreSelector)
					{
						bxStore = ((BxStoreSelector)bxStore).SelectedStore;
					}
					if (!flag2 && bxStore is BxStoreOnBlobStoreNew)
					{
						StreamGraphRootSupplementalStoreObject streamGraphRootSupplementalStoreObject = new StreamGraphRootSupplementalStoreObject();
						streamGraphRootSupplementalStoreObject.TargetNodeId = rootUpdate.UpdatedRootId;
						streamGraphRootSupplementalStoreObject.SerialNumberBsn = _batchReserveBsnAllocator.AllocateBsn();
						StreamGraphRootSupplementalStoreObject streamGraphRootSupplementalStoreObject2 = streamGraphRootSupplementalStoreObject;
						_pendingUpdate.UpdateSupplementalStoreObject(streamGraphRootSupplementalStoreObject2);
						graph.RootSerialNumber = new SerialNumber(_store.IndexSerialNumberGuid, streamGraphRootSupplementalStoreObject2.SerialNumberBsn);
					}
					else
					{
						BxStore.IndexEntry indexEntry = _pendingUpdate.UpdateIndex(DataElementGraphOnStore.StorageIndexId, new DataElementGraphNodeId(IndexNodeId.Root).Value, new BxStore.IndexValue(DataElementGraphOnStore.IndexSerialization.SerializeToValue(1, IndexNodeType.Root, rootUpdate.UpdatedRootId)), _batchReserveBsnAllocator.AllocateBsn());
						graph.RootSerialNumber = new SerialNumber(_store.IndexSerialNumberGuid, indexEntry.Bsn);
					}
				}
				else if (flag2)
				{
					_pendingUpdate.UpdateIndex(DataElementGraphOnStore.StorageIndexId, DataElementGraphNodeId.Root.Value, value, 0uL);
				}
				_pendingUpdate.PutBlobCollection(MasterBlobId, BlobChangeFrequency.Frequent, null, false, new BxStore.Blob(0u, _pendingUpdate.AllocateBsn(), _masterInfo.Serialize(), new BxStore.BlobProperties(BlobTag.General, 0u, uint.MaxValue, nonAggregatable: false, isMutable: true)));
				Log.WriteTag(23660546u, ComponentId.StreamGraphStore, Log.Level.Verbose, "Updating master info");
				StreamStorageConfigElement streamStorageConfigElement = new StreamStorageConfigElement();
				streamStorageConfigElement.Version = 2uL;
				StreamStorageConfigElement obj = streamStorageConfigElement;
				_pendingUpdate.UpdateIndex(VersionIndexId, VersionKey, new BxStore.IndexValue(CobaltSerializable.Serialize(obj)), 0uL);
				if (_extendedGuidAllocator != null)
				{
					_idCompressionInfoRw.CommitOpportunisticExtendedGuidRange(new ExtendedGuidRange(_extendedGuidAllocator.PreAllocatedGuid, _extendedGuidAllocator.PreAllocatedIntegerRangeUsed), primary: false);
					_extendedGuidAllocator.ForceNewGuid();
				}
				if (_idCompressionInfoRw.IsDirty)
				{
					_pendingUpdate.IdCompressionInfo = new IdCompressionInfo(_idCompressionInfoRw);
					Log.WriteTag(23668868u, ComponentId.StreamGraphStore, Log.Level.Verbose, "ID compression info was updated");
				}
				_idCompressionInfoRw = null;
				Log.WriteTag(23660547u, ComponentId.StreamGraphStore, Log.Level.Verbose, "Committing BxStore update");
				_pendingUpdate.Commit(out var _, out var _, new BlobTag[4]
				{
					BlobTag.LeafOrOdbData,
					BlobTag.HashedData | BlobTag.LeafOrOdbData,
					BlobTag.HashedData,
					BlobTag.General
				});
			}
		}

		private Atom SerializeNodeMetadata(DataElementGraphNode node)
		{
			StreamIndexNode streamIndexNode = node as StreamIndexNode;
			StreamNode streamNode = node as StreamNode;
			CompositeStreamBlobNode compositeStreamBlobNode = node as CompositeStreamBlobNode;
			DataStreamBlobNode dataStreamBlobNode = node as DataStreamBlobNode;
			DictionaryStorageObjectNode dictionaryStorageObjectNode = node as DictionaryStorageObjectNode;
			checked
			{
				if (streamIndexNode != null)
				{
					StreamIndexMetadata streamIndexMetadata = new StreamIndexMetadata();
					streamIndexMetadata.NodeType = node.NodeType;
					streamIndexMetadata.RefCount = (ulong)node.RefCount;
					streamIndexMetadata.IntegerOfStoreAssignedSerialNumber = node.SerialNumber.Sequential;
					return CobaltSerializable.Serialize(streamIndexMetadata);
				}
				if (streamNode != null)
				{
					StreamNodeMetadata streamNodeMetadata = new StreamNodeMetadata();
					streamNodeMetadata.NodeType = node.NodeType;
					streamNodeMetadata.RefCount = (ulong)streamNode.RefCount;
					streamNodeMetadata.IntegerOfStoreAssignedSerialNumber = streamNode.SerialNumber.Sequential;
					streamNodeMetadata.StreamTopologyChildId = streamNode.StreamTopologyId.AsDataElementId;
					return CobaltSerializable.Serialize(streamNodeMetadata);
				}
				if (compositeStreamBlobNode != null)
				{
					CompositeBlobNodeMetadata compositeBlobNodeMetadata = new CompositeBlobNodeMetadata();
					compositeBlobNodeMetadata.NodeType = node.NodeType;
					compositeBlobNodeMetadata.RefCount = (ulong)compositeStreamBlobNode.RefCount;
					compositeBlobNodeMetadata.IntegerOfStoreAssignedSerialNumber = compositeStreamBlobNode.SerialNumber.Sequential;
					compositeBlobNodeMetadata.Length = compositeStreamBlobNode.Length;
					compositeBlobNodeMetadata.XorHash = compositeStreamBlobNode.XorHash;
					compositeBlobNodeMetadata.DataElementRefs = ImmutableList.CreateRange<DataElementId>(from x in compositeStreamBlobNode.ChildIds
						where x.IsDataElementId
						select x.AsDataElementId);
					compositeBlobNodeMetadata.IndexNodeRefs = ImmutableList<byte[]>.Empty;
					return CobaltSerializable.Serialize(compositeBlobNodeMetadata);
				}
				if (dataStreamBlobNode != null)
				{
					DataBlobNodeMetadata dataBlobNodeMetadata = new DataBlobNodeMetadata();
					dataBlobNodeMetadata.NodeType = node.NodeType;
					dataBlobNodeMetadata.RefCount = (ulong)dataStreamBlobNode.RefCount;
					dataBlobNodeMetadata.IntegerOfStoreAssignedSerialNumber = dataStreamBlobNode.SerialNumber.Sequential;
					dataBlobNodeMetadata.Length = dataStreamBlobNode.Length;
					dataBlobNodeMetadata.XorHash = dataStreamBlobNode.XorHash;
					return CobaltSerializable.Serialize(dataBlobNodeMetadata);
				}
				if (dictionaryStorageObjectNode != null)
				{
					DictionaryObjectMetadata dictionaryObjectMetadata = new DictionaryObjectMetadata();
					dictionaryObjectMetadata.NodeType = node.NodeType;
					dictionaryObjectMetadata.RefCount = (ulong)node.RefCount;
					dictionaryObjectMetadata.IntegerOfStoreAssignedSerialNumber = node.SerialNumber.Sequential;
					return CobaltSerializable.Serialize(dictionaryObjectMetadata);
				}
				if (node is IndexNode indexNode)
				{
					IndexNodeMetadata indexNodeMetadata = new IndexNodeMetadata();
					indexNodeMetadata.NodeType = node.NodeType;
					indexNodeMetadata.RefCount = (ulong)node.RefCount;
					indexNodeMetadata.IntegerOfStoreAssignedSerialNumber = node.SerialNumber.Sequential;
					indexNodeMetadata.Type = indexNode.Type;
					return CobaltSerializable.Serialize(indexNodeMetadata);
				}
				NodeMetadata nodeMetadata = ((DataElementNode)node).SaveNodeMetadata();
				nodeMetadata.NodeType = node.NodeType;
				nodeMetadata.RefCount = (ulong)node.RefCount;
				return CobaltSerializable.Serialize(nodeMetadata);
			}
		}
	}

	private sealed class DelayLoadDataStreamBlobNode : DataStreamBlobNode
	{
		private readonly BxStore _bxStore;

		private readonly ulong _length;

		private Atom _data;

		public override ulong Length => _length;

		public DelayLoadDataStreamBlobNode(DataElementGraphNodeId id, SerialNumber serialNumber, int refCount, ulong length, byte[] xorHash, BxStore bxStore)
			: base(id, serialNumber, refCount, xorHash)
		{
			_bxStore = bxStore;
			_length = length;
			base.IsUnderConstruction = false;
		}

		public override Atom GetData()
		{
			EnsureLoaded();
			return _data;
		}

		public override void SetData(Atom data)
		{
			throw new InvalidOperationException("Cannot modify DelayLoadDataStreamBlobNode");
		}

		internal StoreQuery GetLoadQuery()
		{
			if (_data != null)
			{
				return null;
			}
			BxStore.BlobCollectionQuery blobCollectionQuery = new BxStore.BlobCollectionQuery();
			blobCollectionQuery.BlobCollectionId = Id.Value;
			return blobCollectionQuery;
		}

		internal void EnsureLoaded(StoreQuery loadQuery)
		{
			if (_data == null)
			{
				if (!(loadQuery is BxStore.BlobCollectionQuery blobCollectionQuery) || blobCollectionQuery.BlobCollectionId != Id.Value)
				{
					throw new ArgumentException();
				}
				if (blobCollectionQuery.QueriedBlobCollection == null || !((IEnumerable<BxStore.Blob>)blobCollectionQuery.QueriedBlobCollection.Blobs).Any())
				{
					throw new ErrorExceptionTag(23668869u, ErrorValue.InternalImplementationFailure1);
				}
				_data = Atom.CreateFromAtoms(((ICollection<BxStore.Blob>)blobCollectionQuery.QueriedBlobCollection.Blobs).SelectCollection((BxStore.Blob x) => x.Data));
			}
		}

		private void EnsureLoaded()
		{
			if (_data != null)
			{
				return;
			}
			using (ComponentTracer.Create(ComponentId.StreamGraphStore, "EnsureLoaded", "d:\\dbs\\el\\zlt\\dev\\cobalt\\CobaltCore\\StreamStorage\\StreamGraphStore.cs", 1103))
			{
				StoreQuery loadQuery = GetLoadQuery();
				_bxStore.Reader.ExecuteQuery(loadQuery);
				EnsureLoaded(loadQuery);
			}
		}
	}

	public struct IndexLoadResult : IEquatable<IndexLoadResult>
	{
		public DataElementGraphNodeId Id { get; private set; }

		public IndexNodeType Type { get; private set; }

		public IndexNodeEdges Edges { get; private set; }

		public int RefCount { get; private set; }

		public IndexLoadResult(DataElementGraphNodeId id, IndexNodeType type, IndexNodeEdges edges, int refCount)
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
		}

		public bool Equals(IndexLoadResult other)
		{
			if (Id.Equals(other.Id) && Type == other.Type && Edges.SequenceEqual(other.Edges))
			{
				return RefCount == other.RefCount;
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
			return Hashing.CombineHashes(Id.GetHashCode(), Hashing.Hash((uint)Type), Hashing.CombineHashes(Edges.Select((KeyValuePair<BinaryId, IndexNodeEdge> x) => x.GetHashCode())), Hashing.Hash(RefCount));
		}
	}

	private const int InitialVersion = 1;

	private const int IntroduceStreamNode = 2;

	internal const int CurrentVersion = 2;

	internal static readonly BinaryId VersionIndexId;

	internal static readonly BinaryId VersionKey;

	private readonly BxStore _bxStore;

	private readonly ArrayGuid _storeUniqueId;

	private bool _retrievedMasterInfo;

	private StreamStorageMasterInfo _masterInfo;

	private IdCompressionInfo _idCompressionInfo;

	private int? _expectedBxStoreRuntimeChangeCount;

	private readonly Dictionary<DataElementGraphNodeId, IndexLoadResult> _cachedIndexLoadResults;

	public StreamStorageMasterInfo TheMasterInfo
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

	public TransactionContext TransactionContext { get; private set; }

	public ulong CurrentStoreBsn => _bxStore.Reader.CurrentStoreBsn;

	private ArrayGuid IndexSerialNumberGuid => _storeUniqueId;

	private ArrayGuid DataElementSerialNumberGuid => _storeUniqueId;

	internal static BinaryId MasterBlobId => DataElementGraphOnStore.MasterBlobId;

	public StreamGraphStoreInBlobs(BxStore bxStore, TransactionContext transactionContext = TransactionContext.Normal, ArrayGuid? storeUniqueIdOverride = null)
		: this(transactionContext)
	{
		_storeUniqueId = storeUniqueIdOverride ?? bxStore.UniqueId;
		if (_storeUniqueId == ArrayGuid.Empty)
		{
			throw new NotSupportedException("Store must have a valid UniqueId");
		}
		_bxStore = bxStore;
		_expectedBxStoreRuntimeChangeCount = _bxStore.RuntimeChangeCount;
	}

	public StreamGraphStoreInBlobs(HostBlobStore hostBlobStore, TransactionContext transactionContext = TransactionContext.Normal, ArrayGuid? storeUniqueIdOverride = null, ulong flushGenerationNumber = 0uL)
		: this(new BxStoreOnBlobStoreNew(hostBlobStore, new BlobAggregatorConfig(neverCombineGroupings: false, packBasedOnDataSizesOnly: false, disableBlackBox: false, flushGenerationNumber)), transactionContext, storeUniqueIdOverride)
	{
	}

	public StreamGraphStoreInBlobs(HostBlobStore hostBlobStore)
		: this(hostBlobStore, TransactionContext.Normal, null, 0uL)
	{
	}

	private StreamGraphStoreInBlobs(TransactionContext transactionContext)
	{
		if (transactionContext == TransactionContext.FinalMultiSession)
		{
			throw new ArgumentOutOfRangeException("transactionContext");
		}
		TransactionContext = transactionContext;
		_cachedIndexLoadResults = new Dictionary<DataElementGraphNodeId, IndexLoadResult>();
	}

	static StreamGraphStoreInBlobs()
	{
		VersionIndexId = new BinaryId(new ExtendedGuid("{{CE966C71-8174-4D73-98DD-BB9B2C60FCE5},1}"));
		VersionKey = new BinaryId(new ExtendedGuid("{{CE966C71-8174-4D73-98DD-BB9B2C60FCE5},2}"));
		TypeFactory<CobaltBaseTypeFactory>.Register();
		TypeFactory<CobaltCoreTypeFactory>.Register();
	}

	public override DataElementGraphStoreUpdate CreateUpdateTransaction(DataElementGraphUpdateOptions options = null)
	{
		using (ComponentTracer.Create(ComponentId.StreamGraphStore, Log.Level.Verbose, "CreateUpdateTransaction", "d:\\dbs\\el\\zlt\\dev\\cobalt\\CobaltCore\\StreamStorage\\StreamGraphStore.cs", 91))
		{
			return new UpdateImpl(this, options);
		}
	}

	public override DataElementGraphNodeId GetRoot()
	{
		using (ComponentTracer.Create(ComponentId.StreamGraphStore, Log.Level.Verbose, "GetRoot", "d:\\dbs\\el\\zlt\\dev\\cobalt\\CobaltCore\\StreamStorage\\StreamGraphStore.cs", 99))
		{
			using (new PushGlobalGuidTable(TheIdCompressionInfo.GuidTable))
			{
				BxStore.IndexQuery indexQuery = new BxStore.IndexQuery();
				indexQuery.IndexId = DataElementGraphOnStore.StorageIndexId;
				indexQuery.Key = DataElementGraphNodeId.Root.Value;
				BxStore.IndexQuery indexQuery2 = indexQuery;
				ExecuteBxStoreQueries(indexQuery2);
				if (indexQuery2.Entry != null)
				{
					DeserializeValue(indexQuery2.Entry, IndexSerialNumberGuid, out var indexEntry, out var _);
					Log.WriteTag(23668867u, ComponentId.StreamGraphStore, Log.Level.Verbose, "Root: {0}", indexEntry);
					return indexEntry.Edge.TargetNodeId;
				}
				SupplementalStorageObjectQuery supplementalStorageObjectQuery = new SupplementalStorageObjectQuery();
				supplementalStorageObjectQuery.ObjectType = typeof(StreamGraphRootSupplementalStoreObject);
				SupplementalStorageObjectQuery supplementalStorageObjectQuery2 = supplementalStorageObjectQuery;
				ExecuteBxStoreQueries(supplementalStorageObjectQuery2);
				if (!(supplementalStorageObjectQuery2.Object is StreamGraphRootSupplementalStoreObject { TargetNodeId: var targetNodeId }))
				{
					Log.WriteTag(23660509u, ComponentId.StreamGraphStore, Log.Level.Verbose, "No root");
					return DataElementGraphNodeId.Nil;
				}
				return targetNodeId;
			}
		}
	}

	public override void RevertLoad(IndexNode node)
	{
		using (new LogScope(ComponentId.DataElementGraphBlobStore, Log.Level.VerboseEx, "Reverting node {0}", node.Id))
		{
			using (new PushGlobalGuidTable(TheIdCompressionInfo.GuidTable))
			{
				NodeMetadata nodeMetadata = GetNodeMetadata(node.Id);
				if (nodeMetadata != null)
				{
					if (!(nodeMetadata is StreamIndexMetadata))
					{
						throw new ShipAssertFailedException("Node is not an index node");
					}
					BxStore.BlobCollectionQuery blobCollectionQuery = new BxStore.BlobCollectionQuery();
					blobCollectionQuery.BlobCollectionId = node.Id.Value;
					BxStore.BlobCollectionQuery blobCollectionQuery2 = blobCollectionQuery;
					ExecuteBxStoreQueries(blobCollectionQuery2);
					StreamIndexNodeStorage streamIndexNodeStorage = CobaltSerializable.Deserialize<StreamIndexNodeStorage>(blobCollectionQuery2.QueriedBlobCollection.Data);
					IndexNodeEdges indexNodeEdges = new IndexNodeEdges(node.Id, streamIndexNodeStorage.Streams.Select((KeyValuePair<DataElementId, ExtendedGuid> kv) => new IndexNodeEdge(node.Id, new DataElementGraphNodeId(kv.Key), new BinaryId(kv.Value), SerialNumber.New())));
					node.Revert(indexNodeEdges.GetSortedDictionary());
				}
			}
		}
	}

	public override bool ExistsAndConnected(DataElementGraphNodeId id)
	{
		using (ComponentTracer.Create(ComponentId.StreamGraphStore, new VerbosityMessage(Log.Level.VerboseEx, "Checking exists DE={0}", id), "ExistsAndConnected", "d:\\dbs\\el\\zlt\\dev\\cobalt\\CobaltCore\\StreamStorage\\StreamGraphStore.cs", 163))
		{
			using (new PushGlobalGuidTable(TheIdCompressionInfo.GuidTable))
			{
				NodeMetadata nodeMetadata = GetNodeMetadata(id);
				return nodeMetadata != null && nodeMetadata.RefCount != 0;
			}
		}
	}

	private NodeMetadata GetNodeMetadata(DataElementGraphNodeId id)
	{
		BxStore.BlobCollectionInfoQuery blobCollectionInfoQuery = new BxStore.BlobCollectionInfoQuery();
		blobCollectionInfoQuery.BlobCollectionId = id.Value;
		BxStore.BlobCollectionInfoQuery blobCollectionInfoQuery2 = blobCollectionInfoQuery;
		ExecuteBxStoreQueries(blobCollectionInfoQuery2);
		if (blobCollectionInfoQuery2.BlobCollectionInfo == null)
		{
			Log.WriteTag(23660511u, ComponentId.StreamGraphStore, Log.Level.VerboseEx, "DataElement not found");
			return null;
		}
		NodeMetadata nodeMetadata = CobaltSerializable.Deserialize<NodeMetadata>(blobCollectionInfoQuery2.BlobCollectionInfo);
		if (nodeMetadata.RefCount == 0)
		{
			return null;
		}
		return nodeMetadata;
	}

	protected override DataElementGraphNode OnLoadNode(DataElementGraphNodeId id)
	{
		checked
		{
			using (ComponentTracer.Create(ComponentId.StreamGraphStore, new VerbosityMessage(Log.Level.VerboseEx, "Loading node {0}", id), "OnLoadNode", "d:\\dbs\\el\\zlt\\dev\\cobalt\\CobaltCore\\StreamStorage\\StreamGraphStore.cs", 194))
			{
				using (new PushGlobalGuidTable(TheIdCompressionInfo.GuidTable))
				{
					NodeMetadata nodeMetadata = GetNodeMetadata(id);
					if (nodeMetadata == null)
					{
						Log.WriteTag(25813192u, ComponentId.StreamGraphStore, Log.Level.VerboseEx, "Node not found");
						return null;
					}
					SerialNumber serialNumber = new SerialNumber(DataElementSerialNumberGuid, nodeMetadata.IntegerOfStoreAssignedSerialNumber);
					StreamIndexMetadata streamIndexMetadata = nodeMetadata as StreamIndexMetadata;
					StreamNodeMetadata streamNodeMetadata = nodeMetadata as StreamNodeMetadata;
					CompositeBlobNodeMetadata compositeBlobNodeMetadata = nodeMetadata as CompositeBlobNodeMetadata;
					DataBlobNodeMetadata dataBlobNodeMetadata = nodeMetadata as DataBlobNodeMetadata;
					DictionaryObjectMetadata dictionaryObjectMetadata = nodeMetadata as DictionaryObjectMetadata;
					if (streamIndexMetadata != null)
					{
						BxStore.BlobCollectionQuery blobCollectionQuery = new BxStore.BlobCollectionQuery();
						blobCollectionQuery.BlobCollectionId = id.Value;
						BxStore.BlobCollectionQuery blobCollectionQuery2 = blobCollectionQuery;
						ExecuteBxStoreQueries(blobCollectionQuery2);
						StreamIndexNodeStorage streamIndexNodeStorage = CobaltSerializable.Deserialize<StreamIndexNodeStorage>(blobCollectionQuery2.QueriedBlobCollection.Data);
						IndexNodeEdges edges = new IndexNodeEdges(id, streamIndexNodeStorage.Streams.Select((KeyValuePair<DataElementId, ExtendedGuid> kv) => new IndexNodeEdge(id, new DataElementGraphNodeId(kv.Key), new BinaryId(kv.Value), SerialNumber.New())));
						return new StreamIndexNode(id, edges, (int)nodeMetadata.RefCount);
					}
					if (streamNodeMetadata != null)
					{
						IndexNodeEdges edges2 = new IndexNodeEdges(new IndexNodeEdge(id, new DataElementGraphNodeId(streamNodeMetadata.StreamTopologyChildId), StreamNode.StreamTopologyKey, SerialNumber.New()));
						return new StreamNode(id, edges2, (int)nodeMetadata.RefCount);
					}
					if (compositeBlobNodeMetadata != null)
					{
						return new CompositeStreamBlobNode(id, serialNumber, ((IEnumerable<DataElementId>)compositeBlobNodeMetadata.DataElementRefs).Select((DataElementId x) => new DataElementGraphNodeId(x)), compositeBlobNodeMetadata.Length, compositeBlobNodeMetadata.XorHash, (int)nodeMetadata.RefCount);
					}
					if (dataBlobNodeMetadata != null)
					{
						return new DelayLoadDataStreamBlobNode(id, serialNumber, (int)dataBlobNodeMetadata.RefCount, dataBlobNodeMetadata.Length, dataBlobNodeMetadata.XorHash, _bxStore);
					}
					if (dictionaryObjectMetadata != null)
					{
						BxStore.BlobCollectionQuery blobCollectionQuery3 = new BxStore.BlobCollectionQuery();
						blobCollectionQuery3.BlobCollectionId = id.Value;
						BxStore.BlobCollectionQuery blobCollectionQuery4 = blobCollectionQuery3;
						ExecuteBxStoreQueries(blobCollectionQuery4);
						GenericIndexNodeStorage genericIndexNodeStorage = CobaltSerializable.Deserialize<GenericIndexNodeStorage>(blobCollectionQuery4.QueriedBlobCollection.Data);
						IndexNodeEdges edges3 = new IndexNodeEdges(id, genericIndexNodeStorage.Streams.Select((KeyValuePair<DataElementId, BinaryId> kv) => new IndexNodeEdge(id, new DataElementGraphNodeId(kv.Key), kv.Value, SerialNumber.New())));
						return new DictionaryStorageObjectNode(id, edges3, (int)nodeMetadata.RefCount);
					}
					if (nodeMetadata is IndexNodeMetadata nodeMetadata2)
					{
						BxStore.BlobCollectionQuery blobCollectionQuery5 = new BxStore.BlobCollectionQuery();
						blobCollectionQuery5.BlobCollectionId = id.Value;
						BxStore.BlobCollectionQuery blobCollectionQuery6 = blobCollectionQuery5;
						ExecuteBxStoreQueries(blobCollectionQuery6);
						GenericIndexNodeStorage genericIndexNodeStorage2 = CobaltSerializable.Deserialize<GenericIndexNodeStorage>(blobCollectionQuery6.QueriedBlobCollection.Data);
						SortedDictionaryInList<BinaryId, DataElementGraphNodeId> edges4 = new SortedDictionaryInList<BinaryId, DataElementGraphNodeId>(genericIndexNodeStorage2.Streams.Select((KeyValuePair<DataElementId, BinaryId> kv) => new KeyValuePair<BinaryId, DataElementGraphNodeId>(kv.Value, new DataElementGraphNodeId(kv.Key))));
						return IndexNode.Load(id, nodeMetadata2, edges4);
					}
					return DataElementNode.Load(id, nodeMetadata, DataElementSerialNumberGuid, null);
				}
			}
		}
	}

	public override Knowledge GetStoreKnowledge()
	{
		using (ComponentTracer.Create(ComponentId.StreamGraphStore, Log.Level.Verbose, "GetStoreKnowledge", "d:\\dbs\\el\\zlt\\dev\\cobalt\\CobaltCore\\StreamStorage\\StreamGraphStore.cs", 302))
		{
			using (new PushGlobalGuidTable(TheIdCompressionInfo.GuidTable))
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

	private void EnsureCoreInfo()
	{
		if (_retrievedMasterInfo)
		{
			return;
		}
		using (ComponentTracer.Create(ComponentId.StreamGraphStore, new VerbosityMessage(Log.Level.Verbose, "Requesting master blob"), "EnsureCoreInfo", "d:\\dbs\\el\\zlt\\dev\\cobalt\\CobaltCore\\StreamStorage\\StreamGraphStore.cs", 354))
		{
			ExecuteBxStoreQueries();
		}
	}

	public void BulkLoad(IEnumerable<DataStreamBlobNode> dataStreamBlobNodes)
	{
		using (ComponentTracer.Create(ComponentId.StreamGraphStore, Log.Level.Verbose, "BulkLoad", "d:\\dbs\\el\\zlt\\dev\\cobalt\\CobaltCore\\StreamStorage\\StreamGraphStore.cs", 934))
		{
			DelayLoadDataStreamBlobNode[] source = dataStreamBlobNodes.OfType<DelayLoadDataStreamBlobNode>().ToArray();
			Dictionary<DelayLoadDataStreamBlobNode, StoreQuery> dictionary = source.ToDictionary((DelayLoadDataStreamBlobNode x) => x, (DelayLoadDataStreamBlobNode x) => x.GetLoadQuery());
			ExecuteBxStoreQueries(dictionary.Values.WhereNotNull());
			foreach (KeyValuePair<DelayLoadDataStreamBlobNode, StoreQuery> item in dictionary)
			{
				if (item.Value != null)
				{
					item.Key.EnsureLoaded(item.Value);
				}
			}
		}
	}

	private void ExecuteBxStoreQueries(params StoreQuery[] queries)
	{
		ExecuteBxStoreQueries((IEnumerable<StoreQuery>)queries);
	}

	private void ExecuteBxStoreQueries(IEnumerable<StoreQuery> queries)
	{
		BxStore.BlobCollectionQuery blobCollectionQuery = null;
		IdCompressionInfoQuery idCompressionInfoQuery = null;
		if (!_retrievedMasterInfo)
		{
			BxStore.BlobCollectionQuery blobCollectionQuery2 = new BxStore.BlobCollectionQuery();
			blobCollectionQuery2.BlobCollectionId = MasterBlobId;
			blobCollectionQuery = blobCollectionQuery2;
			idCompressionInfoQuery = new IdCompressionInfoQuery();
		}
		_bxStore.Reader.ExecuteQuery(queries.Concat(new StoreQuery[2] { blobCollectionQuery, idCompressionInfoQuery }), TransactionContext);
		if (!_retrievedMasterInfo)
		{
			if (blobCollectionQuery.QueriedBlobCollection != null)
			{
				_masterInfo = StreamStorageMasterInfo.Deserialize(blobCollectionQuery.QueriedBlobCollection.Data);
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

	public static void DeserializeValue(BxStore.IndexEntry bxStoreIndexEntry, ArrayGuid indexSerialNumberGuid, out IndexEntry indexEntry, out int refCount)
	{
		using (ComponentTracer.Create(ComponentId.StreamGraphStore, "DeserializeValue", "d:\\dbs\\el\\zlt\\dev\\cobalt\\CobaltCore\\StreamStorage\\StreamGraphStore.cs", 1129))
		{
			if (bxStoreIndexEntry.Value.ValueData != null)
			{
				IndexEntryElement indexEntryElement = IndexEntryElement.Read(bxStoreIndexEntry.Value.ValueData, 0uL);
				IndexNodeId indexNodeId = IndexNodeId.Create(bxStoreIndexEntry.Key);
				indexEntry = new IndexEntry(new DataElementGraphNodeId(indexNodeId), BinaryId.Nil, new DataElementGraphNodeId(indexEntryElement.Child), (indexEntryElement.Type != IndexNodeType.Nil) ? indexEntryElement.Type : indexNodeId.IndexNodeType, new SerialNumber(indexSerialNumberGuid, bxStoreIndexEntry.Bsn));
				refCount = checked((int)indexEntryElement.RefCount);
			}
			else
			{
				IndexNodeId indexNodeId2 = IndexNodeId.Create(bxStoreIndexEntry.Key);
				indexEntry = new IndexEntry(new DataElementGraphNodeId(indexNodeId2), BinaryId.Nil, DataElementGraphNodeId.Nil, indexNodeId2.IndexNodeType, new SerialNumber(indexSerialNumberGuid, bxStoreIndexEntry.Bsn));
				refCount = 0;
			}
		}
	}
}
