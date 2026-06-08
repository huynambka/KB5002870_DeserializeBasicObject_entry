using System;
using Cobalt.Base;
using Cobalt.Serialization;

namespace Cobalt.DataElementSync;

public class IndexNodeTypeSyncFragment : IndexNodeSyncFragment
{
	public DataElementGraphNodeType NodeType { get; set; }

	public override uint TypeId => IdSpaceUtils.CombineWithInteger32(IdSpace.Core, 6u);

	public override bool Equals(SyncFragment other)
	{
		if (!base.Equals(other))
		{
			return false;
		}
		if (other is IndexNodeTypeSyncFragment indexNodeTypeSyncFragment)
		{
			return indexNodeTypeSyncFragment.NodeType == NodeType;
		}
		return false;
	}

	public override int GetHashCode()
	{
		return Hashing.CombineHashes(base.GetHashCode(), NodeType);
	}

	public IndexNodeTypeSyncFragment()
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
		num = checked(num + DataElementGraphNodeType.GetBinarySerializedSize(NodeType));
		binarySerializationWriter.WriteBeginItemGroup(0, num);
		DataElementGraphNodeType.WriteToBinary(binarySerializationWriter.BinaryWriter, NodeType);
		writer.Finish();
	}

	public IndexNodeTypeSyncFragment(PolymorphicTypeSerializationReader polyReader)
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
			}
			binaryItemGroupReader.EnsureFinished();
		}
	}
}
