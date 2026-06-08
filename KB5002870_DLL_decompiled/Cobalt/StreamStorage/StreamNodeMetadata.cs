using System;
using Cobalt.Base;
using Cobalt.Serialization;

namespace Cobalt.StreamStorage;

public class StreamNodeMetadata : NodeMetadata
{
	public override uint TypeId => IdSpaceUtils.CombineWithInteger32(IdSpace.Core, 2u);

	public DataElementId StreamTopologyChildId { get; set; }

	public StreamNodeMetadata()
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
		num = checked(num + DataElementId.GetBinarySerializedSize(StreamTopologyChildId));
		binarySerializationWriter.WriteBeginItemGroup(0, num);
		DataElementId.WriteToBinary(binarySerializationWriter.BinaryWriter, StreamTopologyChildId);
		writer.Finish();
	}

	public StreamNodeMetadata(PolymorphicTypeSerializationReader polyReader)
		: base(polyReader)
	{
		SerializationReader nextReader = polyReader.GetNextReader();
		BinaryItemGroupReader binaryItemGroupReader;
		while ((binaryItemGroupReader = (BinaryItemGroupReader)nextReader.ReadNextItemGroup()) != null)
		{
			int itemGroupId = binaryItemGroupReader.ItemGroupId;
			if (itemGroupId == 0 && binaryItemGroupReader.MoreItems)
			{
				StreamTopologyChildId = DataElementId.ReadFromBinary(binaryItemGroupReader.BinaryReader);
			}
			binaryItemGroupReader.EnsureFinished();
		}
	}
}
