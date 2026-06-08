using System;
using System.Collections.Generic;
using Cobalt.Base;
using Cobalt.Serialization;

namespace Cobalt.DataElementSync;

public class IndexNodeEdgeSyncFragment : IndexNodeSyncFragment
{
	public IndexNodeEdges Edges { get; protected set; }

	public override uint TypeId => IdSpaceUtils.CombineWithInteger32(IdSpace.Core, 7u);

	public IndexNodeEdgeSyncFragment(DataElementGraphNodeId nodeId, IndexNodeEdges edges)
	{
		if (edges.SourceNodeId != nodeId)
		{
			throw new ArgumentException();
		}
		base.NodeId = nodeId;
		Edges = edges;
	}

	public static IndexNodeEdgeSyncFragment Create(DataElementGraphNodeId sourceNodeId, IEnumerable<SimpleIndexNodeEdge> edges)
	{
		IndexNodeEdges.Builder builder = new IndexNodeEdges.Builder(sourceNodeId);
		foreach (SimpleIndexNodeEdge edge2 in edges)
		{
			if (builder.TryGetEdge(edge2.EdgeId, out var edge))
			{
				if (edge.TargetNodeId != edge2.TargetNodeId || edge.SerialNumber != edge2.SerialNumber)
				{
					throw new ErrorExceptionTag(36315219u, ErrorValue.InconsistentSyncFragments);
				}
			}
			else
			{
				builder.Add(edge2);
			}
		}
		return new IndexNodeEdgeSyncFragment(builder.SourceNodeId, builder.FinishBuilder());
	}

	public override bool Equals(SyncFragment other)
	{
		if (!base.Equals(other))
		{
			return false;
		}
		if (other is IndexNodeEdgeSyncFragment indexNodeEdgeSyncFragment)
		{
			return indexNodeEdgeSyncFragment.Edges.Equals(Edges);
		}
		return false;
	}

	public override int GetHashCode()
	{
		return Hashing.CombineHashes(base.GetHashCode(), Hashing.CombineHashes(Edges));
	}

	public IndexNodeEdgeSyncFragment()
	{
	}

	protected override void Serialize(PolymorphicTypeSerializationWriter polyWriter)
	{
		base.Serialize(polyWriter);
		PolymorphicTypeSerializationWriter.OurWriter writer = polyWriter.GetWriter();
		IBinarySerializationWriter binarySerializationWriter = writer;
		if (binarySerializationWriter == null)
		{
			throw new NotSupportedException();
		}
		if (Edges != null)
		{
			Edges.Serialize(writer, 2);
		}
		writer.Finish();
	}

	public IndexNodeEdgeSyncFragment(PolymorphicTypeSerializationReader polyReader)
		: base(polyReader)
	{
		SerializationReader nextReader = polyReader.GetNextReader();
		nextReader.SkipRemainingItemGroups();
		SerializationReader serializationReader;
		while ((serializationReader = nextReader.ReadNextChild()) != null)
		{
			int elementId = serializationReader.ElementId;
			if (elementId == 2)
			{
				Edges = IndexNodeEdges.Deserialize((BinarySerializationReader)serializationReader);
			}
		}
	}
}
