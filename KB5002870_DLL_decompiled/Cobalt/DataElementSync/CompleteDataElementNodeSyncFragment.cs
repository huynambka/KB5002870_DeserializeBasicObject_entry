using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using Cobalt.Base;
using Cobalt.Collections;
using Cobalt.Serialization;

namespace Cobalt.DataElementSync;

public class CompleteDataElementNodeSyncFragment : DataElementNodeSyncFragment
{
	public DataElementGraphNodeType NodeType { get; set; }

	public IImmutableList<DataElementGraphNodeId> Children { get; set; }

	public NodeCompleteSyncContents Contents { get; set; }

	public override uint TypeId => IdSpaceUtils.CombineWithInteger32(IdSpace.Core, 3u);

	public CompleteDataElementNodeSyncFragment(DataElementGraphNodeId nodeId, DataElementGraphNodeType nodeType, IEnumerable<DataElementGraphNodeId> children, NodeCompleteSyncContents contents)
		: base(nodeId)
	{
		NodeType = nodeType;
		Children = Immutable.From(children);
		Contents = contents;
	}

	public override bool Equals(SyncFragment other)
	{
		if (!base.Equals(other))
		{
			return false;
		}
		if (other is CompleteDataElementNodeSyncFragment completeDataElementNodeSyncFragment && completeDataElementNodeSyncFragment.NodeType == NodeType && ((IEnumerable<DataElementGraphNodeId>)completeDataElementNodeSyncFragment.Children).SequenceEqual((IEnumerable<DataElementGraphNodeId>)Children))
		{
			return completeDataElementNodeSyncFragment.Contents.Equals(Contents);
		}
		return false;
	}

	public override int GetHashCode()
	{
		return Hashing.CombineHashes(base.GetHashCode(), NodeType, Hashing.CombineHashes(Children), Contents);
	}

	public CompleteDataElementNodeSyncFragment()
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
		ulong num = 0uL;
		checked
		{
			num += DataElementGraphNodeType.GetBinarySerializedSize(NodeType);
			if (Children != null)
			{
				num += UInt64BinarySerializer.GetBinarySerializedSize((uint)((IReadOnlyCollection<DataElementGraphNodeId>)Children).Count);
				foreach (DataElementGraphNodeId item in (IEnumerable<DataElementGraphNodeId>)Children)
				{
					num += DataElementGraphNodeId.GetBinarySerializedSize(item);
				}
			}
			else
			{
				num += UInt64BinarySerializer.GetBinarySerializedSize(0uL);
			}
			binarySerializationWriter.WriteBeginItemGroup(0, num);
			DataElementGraphNodeType.WriteToBinary(binarySerializationWriter.BinaryWriter, NodeType);
			if (Children != null)
			{
				UInt64BinarySerializer.WriteToBinary(binarySerializationWriter.BinaryWriter, (uint)((IReadOnlyCollection<DataElementGraphNodeId>)Children).Count);
				foreach (DataElementGraphNodeId item2 in (IEnumerable<DataElementGraphNodeId>)Children)
				{
					DataElementGraphNodeId.WriteToBinary(binarySerializationWriter.BinaryWriter, item2);
				}
			}
			else
			{
				UInt64BinarySerializer.WriteToBinary(binarySerializationWriter.BinaryWriter, 0uL);
			}
			if (Contents != null)
			{
				Contents.Serialize(writer, 2, 0);
			}
			writer.Finish();
		}
	}

	public CompleteDataElementNodeSyncFragment(PolymorphicTypeSerializationReader polyReader)
		: base(polyReader)
	{
		SerializationReader nextReader = polyReader.GetNextReader();
		BinaryItemGroupReader binaryItemGroupReader;
		while ((binaryItemGroupReader = (BinaryItemGroupReader)nextReader.ReadNextItemGroup()) != null)
		{
			int itemGroupId = binaryItemGroupReader.ItemGroupId;
			if (itemGroupId == 0 && binaryItemGroupReader.MoreItems)
			{
				NodeType = DataElementGraphNodeType.ReadFromBinary(binaryItemGroupReader.BinaryReader);
				if (binaryItemGroupReader.MoreItems)
				{
					ulong num = UInt64BinarySerializer.ReadFromBinary(binaryItemGroupReader.BinaryReader);
					Builder<DataElementGraphNodeId> val = ImmutableList.CreateBuilder<DataElementGraphNodeId>();
					for (ulong num2 = 0uL; num2 < num; num2 = checked(num2 + 1))
					{
						DataElementGraphNodeId dataElementGraphNodeId = DataElementGraphNodeId.ReadFromBinary(binaryItemGroupReader.BinaryReader);
						val.Add(dataElementGraphNodeId);
					}
					Children = (IImmutableList<DataElementGraphNodeId>)(object)val.ToImmutable();
				}
			}
			binaryItemGroupReader.EnsureFinished();
		}
		SerializationReader serializationReader;
		while ((serializationReader = nextReader.ReadNextChild()) != null)
		{
			int elementId = serializationReader.ElementId;
			if (elementId == 2)
			{
				Contents = NodeCompleteSyncContents.Deserialize((BinarySerializationReader)serializationReader);
			}
		}
	}
}
