using System.Collections.Generic;
using System.Linq;
using System.Threading;
using Cobalt.Base;
using Cobalt.Base.Collections;
using Cobalt.Base.Graphing;
using Cobalt.DataElementStorage.GenericStore;
using Cobalt.DataElementSync;
using Cobalt.StreamStorage;

namespace Cobalt;

public abstract class IndexNode : DataElementGraphNode
{
	public delegate IndexNode LoadIndexNode(DataElementGraphNodeId id, IndexNodeMetadata nodeMetadata, ISortedDictionary<BinaryId, DataElementGraphNodeId> edges);

	public delegate IndexNode NewLoadIndexNode(DataElementGraphNodeId id, NewIndexNodeMetadata nodeMetadata, ISortedDictionary<BinaryId, DataElementGraphNodeId> edges);

	public delegate IndexNode CreateIndexNode(DataElementGraphUpdate update, DataElementGraphNodeId id);

	private static readonly ReaderWriterLockSlim Lock = new ReaderWriterLockSlim(LockRecursionPolicy.NoRecursion);

	private static readonly Dictionary<DataElementGraphNodeType, LoadIndexNode> TypeToLoadIndexNodeMethod = new Dictionary<DataElementGraphNodeType, LoadIndexNode>();

	private static readonly Dictionary<DataElementGraphNodeType, NewLoadIndexNode> NewTypeToLoadIndexNodeMethod = new Dictionary<DataElementGraphNodeType, NewLoadIndexNode>();

	private static readonly Dictionary<DataElementGraphNodeType, CreateIndexNode> TypeToCreateIndexNodeMethod = new Dictionary<DataElementGraphNodeType, CreateIndexNode>();

	public IndexNodeType Type => IndexNodeTypeConversions.FromNodeType(NodeType);

	public abstract IEnumerable<KeyValuePair<BinaryId, DataElementGraphNodeId>> EdgeAndChildIds { get; }

	public abstract IEnumerable<IndexNodeEdge> Edges { get; }

	public abstract IEnumerable<IndexEntryBase> IndexEntries { get; }

	public virtual bool StoredEdgesInSharedIndex => false;

	public override ulong SerializedSize => IndexEntries.OfType<IndexEntry>().Aggregate(0uL, (ulong acc, IndexEntry x) => checked(acc + x.StandardSerializedSize));

	public static IndexNode Load(DataElementGraphNodeId id, IndexNodeMetadata nodeMetadata, ISortedDictionary<BinaryId, DataElementGraphNodeId> edges)
	{
		DataElementGraphNodeType key = ((nodeMetadata.Type != IndexNodeType.Nil) ? IndexNodeTypeConversions.ToNodeType(nodeMetadata.Type) : nodeMetadata.NodeType);
		Lock.EnterReadLock();
		TypeToLoadIndexNodeMethod.TryGetValue(key, out var value);
		Lock.ExitReadLock();
		if (value == null)
		{
			throw new ErrorExceptionTag(33560780u, ErrorValue.DataElementGraphUnknownNodeType);
		}
		return value(id, nodeMetadata, edges);
	}

	public static IndexNode Load(DataElementGraphNodeId id, NewIndexNodeMetadata nodeMetadata, ISortedDictionary<BinaryId, DataElementGraphNodeId> edges)
	{
		Lock.EnterReadLock();
		NewTypeToLoadIndexNodeMethod.TryGetValue(nodeMetadata.NodeType, out var value);
		Lock.ExitReadLock();
		if (value == null)
		{
			throw new ErrorExceptionTag(36966924u, ErrorValue.DataElementGraphUnknownNodeType);
		}
		return value(id, nodeMetadata, edges);
	}

	public static IndexNode Create(DataElementGraphUpdate update, DataElementGraphNodeId id, IndexNodeTypeSyncFragment indexNodeTypeSyncFragment)
	{
		Lock.EnterReadLock();
		TypeToCreateIndexNodeMethod.TryGetValue(indexNodeTypeSyncFragment.NodeType, out var value);
		Lock.ExitReadLock();
		if (value == null)
		{
			throw new ErrorExceptionTag(36235212u, ErrorValue.DataElementGraphUnknownNodeType);
		}
		return value(update, id);
	}

	public abstract void FinishConstructFromSyncFragments(SyncFragmentsForIndexNode syncFragmentsForIndexNode, PersistedGraph<DataElementGraphNodeId, DataElementGraphNode, DataElementGraphNew, DataElementGraphNode, SingleRootId, DataElementGraphUpdate>.NodeGetter nodeGetter);

	public static void Register(DataElementGraphNodeType nodeType, LoadIndexNode loadIndexNode = null, CreateIndexNode createIndexNode = null, NewLoadIndexNode newLoadIndexNode = null)
	{
		Lock.EnterWriteLock();
		TypeToLoadIndexNodeMethod.Add(nodeType, loadIndexNode);
		TypeToCreateIndexNodeMethod.Add(nodeType, createIndexNode);
		NewTypeToLoadIndexNodeMethod.Add(nodeType, newLoadIndexNode);
		Lock.ExitWriteLock();
	}

	protected IndexNode(DataElementGraphNodeId id, int refCount = 0)
		: base(id, refCount)
	{
	}

	public abstract DataElementGraphNodeId GetChildId(BinaryId edgeId);

	public abstract DataElementGraphNode GetChild(BinaryId edgeId);

	public TNode GetChild<TNode>(BinaryId edgeId, ErrorValue errorValue = ErrorValue.DataElementGraphUnexpectedNode) where TNode : DataElementGraphNode
	{
		DataElementGraphNode child = GetChild(edgeId);
		if (child == null)
		{
			return null;
		}
		if (!(child is TNode result))
		{
			throw new ErrorExceptionTag(25720608u, errorValue);
		}
		return result;
	}

	public abstract void SetChild(BinaryId edgeId, DataElementGraphNode child);

	public abstract BinaryId GetChildId(DataElementGraphNode child);

	public abstract void Revert(ISortedDictionary<BinaryId, DataElementGraphNodeId> edges);

	public abstract void SyncEdge(BinaryId edgeId, DataElementGraphNode targetNode, SerialNumber serialNumber);

	public sealed override PersistedGraph<DataElementGraphNodeId, DataElementGraphNode, DataElementGraphNew, DataElementGraphNode, SingleRootId, DataElementGraphUpdate>.NodeContents GetContents()
	{
		return PersistedGraph<DataElementGraphNodeId, DataElementGraphNode, DataElementGraphNew, DataElementGraphNode, SingleRootId, DataElementGraphUpdate>.NodeContents.Empty;
	}

	public sealed override int GetContentHash()
	{
		return 0;
	}

	public override void RevertReload()
	{
		base.TheGraph.Store.RevertLoad(this);
	}

	protected override void OnDiagnosticDump(DiagnosticDumpTable table)
	{
	}

	public override SyncFragmentsForNode ToSyncFragments()
	{
		return new SyncFragmentsForIndexNode(Id, NodeType, new IndexNodeEdges(Id, Edges));
	}
}
