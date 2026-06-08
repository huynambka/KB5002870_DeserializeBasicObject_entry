using System;
using System.Linq;
using Cobalt.Base.Graphing;
using Cobalt.DataElementStorage;
using Cobalt.DataElementSync;
using Cobalt.StreamStorage;

namespace Cobalt;

public abstract class DataElementGraphNode : PersistedGraph<DataElementGraphNodeId, DataElementGraphNode, DataElementGraphNew, DataElementGraphNode, SingleRootId, DataElementGraphUpdate>.PersistedGraphNode, IDiagnosticDumpable
{
	public sealed class NewArgs
	{
		public DataElementGraphNodeId DataElementGraphNodeId { get; private set; }

		public NewArgs(DataElementGraphUpdate update)
		{
			DataElementGraphNodeId = ((update != null) ? DataElementGraphNodeId.New(update.GuidAllocator) : DataElementGraphNodeId.New());
		}

		public NewArgs(DataElementGraphNodeId dataElementId)
		{
			DataElementGraphNodeId = dataElementId;
		}

		public NewArgs()
		{
			DataElementGraphNodeId = DataElementGraphNodeId.New();
		}

		public static implicit operator NewArgs(DataElementGraphUpdate update)
		{
			return new NewArgs(update);
		}

		public static implicit operator NewArgs(DataElementGraphNodeId dataElementId)
		{
			return new NewArgs(dataElementId);
		}
	}

	private readonly DataElementGraphNodeId _id;

	private SerialNumber _serialNumber;

	public abstract DataElementGraphNodeType NodeType { get; }

	public SerialNumber SerialNumber
	{
		get
		{
			return _serialNumber;
		}
		set
		{
			MarkDirty(DirtyReason.NodeContent);
			_serialNumber = value;
		}
	}

	public virtual string FriendlyId => Id.ToString();

	public virtual string FriendlyName => GetType().Name;

	public virtual string DiagnosticNodeString => string.Empty;

	public abstract ulong SerializedSize { get; }

	public FormattedString DiagnosticDumpName => FriendlyName;

	public sealed override DataElementGraphNodeId Id => _id;

	public override ChildEdgeEqualityType ChildEdgeEqualityType => ChildEdgeEqualityType.Ordered;

	protected DataElementGraphNode(NewArgs newArgs)
	{
		_id = newArgs?.DataElementGraphNodeId ?? DataElementGraphNodeId.New();
	}

	protected DataElementGraphNode(DataElementGraphNodeId id, int refCount)
		: base(refCount)
	{
		_id = id;
	}

	protected DataElementGraphNode(DataElementGraphNodeId id, NodeMetadata nodeMetadata)
		: base(checked((int)nodeMetadata.RefCount))
	{
		_id = id;
	}

	protected DataElementGraphNode(DataElementGraphNodeId id, NewNodeMetadata nodeMetadata)
		: base(checked((int)nodeMetadata.RefCount))
	{
		_id = id;
	}

	public abstract SyncFragmentsForNode ToSyncFragments();

	public void ToDataElementCollection(out DataElementCollection dataElementCollection, out DataElementId storageIndexId, bool isRoot)
	{
		dataElementCollection = new DataElementCollection();
		StorageIndex.Builder builder = new StorageIndex.Builder();
		foreach (DataElementGraphNode item in GetDepthFirstTraverser())
		{
			if (item is DataElementNode dataElementNode)
			{
				dataElementCollection.Add(dataElementNode.GetDataElement());
				continue;
			}
			if (!(item is IndexNode indexNode))
			{
				throw new MissingCodeException();
			}
			builder.AddEntries(indexNode.IndexEntries);
		}
		if (isRoot)
		{
			builder.AddEntry(IndexEntry.ForRoot(Id, SerialNumber));
		}
		StorageIndex storageIndex = builder.FinishBuild();
		dataElementCollection.Add(storageIndex);
		storageIndexId = storageIndex.Id;
	}

	public StoreAsDataElements ToDataElementCollection(bool isRoot)
	{
		DataElementCollection dataElementCollection = new DataElementCollection();
		StorageIndex.Builder builder = new StorageIndex.Builder();
		foreach (DataElementGraphNode item in GetDepthFirstTraverser())
		{
			if (item is DataElementNode dataElementNode)
			{
				dataElementCollection.Add(dataElementNode.GetDataElement());
				continue;
			}
			if (!(item is IndexNode indexNode))
			{
				throw new MissingCodeException();
			}
			builder.AddEntries(indexNode.IndexEntries);
		}
		if (isRoot)
		{
			builder.AddEntry(IndexEntry.ForRoot(Id, SerialNumber));
		}
		StorageIndex storageIndex = builder.FinishBuild();
		dataElementCollection.Add(storageIndex);
		return new StoreAsDataElements(dataElementCollection, storageIndex);
	}

	public StoreAsDataElements ToStoreAsDataElements(bool isRoot)
	{
		ToDataElementCollection(out var dataElementCollection, out var storageIndexId, isRoot);
		return new StoreAsDataElements(dataElementCollection, storageIndexId);
	}

	public void Upload(CobaltEndpoint endpoint, bool isRoot, bool extendedCoherencyUpdate = false)
	{
		ToDataElementCollection(out var dataElementCollection, out var storageIndexId, isRoot);
		RequestBatch requestBatch = new RequestBatch();
		PutChangesRequest putChangesRequest = requestBatch.CreateRequest<PutChangesRequest>();
		requestBatch.RequestDataElementCollection.AddDataElements(dataElementCollection);
		putChangesRequest.Input = new PutChangesRequest.InputType
		{
			StorageIndexId = storageIndexId,
			ExtendedCoherencyUpdate = extendedCoherencyUpdate,
			FavorCoherencyFailureOverNotFound = true
		};
		endpoint.ExecuteRequestBatch(requestBatch);
		requestBatch.ThrowIfAnyError();
	}

	public TNode SearchForNode<TNode>(DataElementGraphNodeId id) where TNode : DataElementGraphNode
	{
		return GetDepthFirstTraverser().OfType<TNode>().FirstOrDefault((TNode x) => x.Id == id);
	}

	internal virtual void ValidateForCommit()
	{
	}

	internal virtual void ResolveDelayLoadedChildren(PersistedGraph<DataElementGraphNodeId, DataElementGraphNode, DataElementGraphNew, DataElementGraphNode, SingleRootId, DataElementGraphUpdate>.NodeGetter nodeGetter)
	{
		base.DelayLoadedChildrenX.ResolveDelayLoadedChildren(nodeGetter);
	}

	public abstract object ToDiagnosticDump();

	protected virtual void OnDiagnosticDump(DiagnosticDumpTable table)
	{
		table.AddRow("Contents", GetContents());
	}

	public override bool AreNodeContentsEqual(PersistedGraph<DataElementGraphNodeId, DataElementGraphNode, DataElementGraphNew, DataElementGraphNode, SingleRootId, DataElementGraphUpdate>.PersistedGraphNode other)
	{
		if (!(other is DataElementGraphNode other2))
		{
			return false;
		}
		return AreNodeContentsEqual(other2);
	}

	public override void RevertReload()
	{
	}

	public virtual bool AreNodeContentsEqual(DataElementGraphNode other)
	{
		throw new NotImplementedException();
	}
}
