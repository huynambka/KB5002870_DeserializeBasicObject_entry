using System.Collections.Generic;
using System.Linq;
using Cobalt.Base;
using Cobalt.Base.Collections;
using Cobalt.PerformanceTracing;

namespace Cobalt.StreamStorage;

public class StreamIndexNode : MultiChildIndexNode
{
	public IEnumerable<BinaryId> StorageObjectIds => EdgeAndChildIds.Select((KeyValuePair<BinaryId, DataElementGraphNodeId> kv) => kv.Key);

	public int CountOfObjects => CountOfChildren;

	public override DataElementGraphNodeType NodeType => new DataElementGraphNodeType(IdSpace.Core, 33u);

	public override string FriendlyName => "Stream Index";

	public override string DiagnosticNodeString => "Stream Index";

	public static void Register()
	{
		IndexNode.Register(new DataElementGraphNodeType(IdSpace.Core, 33u), (DataElementGraphNodeId id, IndexNodeMetadata nodeMetadata, ISortedDictionary<BinaryId, DataElementGraphNodeId> indexNodeEdges) => new StreamIndexNode(id, nodeMetadata, indexNodeEdges), (DataElementGraphUpdate graph, DataElementGraphNodeId id) => new StreamIndexNode(graph, id));
	}

	public StreamIndexNode(DataElementGraphUpdate update, DataElementGraphNodeId id)
		: base(update, id)
	{
	}

	public StreamIndexNode(DataElementGraphNodeId id, IndexNodeMetadata nodeMetadata, ISortedDictionary<BinaryId, DataElementGraphNodeId> edges)
		: base(id, nodeMetadata, edges)
	{
	}

	public StreamIndexNode(DataElementGraphNodeId id, ISortedDictionary<BinaryId, DataElementGraphNodeId> edges, int refCount)
		: base(id, edges, refCount)
	{
	}

	public StreamIndexNode(DataElementGraphNodeId id, IndexNodeEdges edges, int refCount)
		: base(id, edges, refCount)
	{
	}

	public IStorageObject GetStorageObject(BinaryId id)
	{
		using (ComponentTracer.Create(ComponentId.StreamGraph, Log.Level.Verbose, "GetStorageObject", "d:\\dbs\\el\\zlt\\dev\\cobalt\\CobaltCore\\StreamStorage\\StreamGraph.cs", 580))
		{
			DataElementGraphNode child = GetChild(id);
			return (IStorageObject)child;
		}
	}

	public TStorageObjectNode GetStorageObjectNode<TStorageObjectNode>(BinaryId id, bool createIfNotExist = false) where TStorageObjectNode : DataElementGraphNode, IStorageObject
	{
		using (ComponentTracer.Create(ComponentId.StreamGraph, Log.Level.Verbose, "GetStorageObjectNode", "d:\\dbs\\el\\zlt\\dev\\cobalt\\CobaltCore\\StreamStorage\\StreamGraph.cs", 597))
		{
			DataElementGraphNode child = GetChild(id);
			if (child is TStorageObjectNode)
			{
				return (TStorageObjectNode)child;
			}
			if (!createIfNotExist)
			{
				return null;
			}
			TStorageObjectNode val2 = CreateStorageObjectNode<TStorageObjectNode>(GetUpdateThrowIfNull());
			SetChild(id, val2);
			return val2;
		}
	}

	public static TStorageObjectNode CreateStorageObjectNode<TStorageObjectNode>(DataElementGraphUpdate update) where TStorageObjectNode : DataElementGraphNode
	{
		if (typeof(TStorageObjectNode) == typeof(StreamNode))
		{
			return (TStorageObjectNode)(DataElementGraphNode)new StreamNode(update);
		}
		if (typeof(TStorageObjectNode) == typeof(DictionaryStorageObjectNode))
		{
			return (TStorageObjectNode)(DataElementGraphNode)new DictionaryStorageObjectNode(update);
		}
		if (typeof(TStorageObjectNode) == typeof(ExpiryDictionaryStorageObjectNode))
		{
			return (TStorageObjectNode)(DataElementGraphNode)new ExpiryDictionaryStorageObjectNode(update);
		}
		throw new MissingCodeException();
	}

	public override string ToString()
	{
		return $"{CountOfObjects} streams";
	}
}
