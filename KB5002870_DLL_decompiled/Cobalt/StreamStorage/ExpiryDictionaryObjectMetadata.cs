using System;
using Cobalt.Base;
using Cobalt.Serialization;

namespace Cobalt.StreamStorage;

public class ExpiryDictionaryObjectMetadata : NodeMetadata
{
	public override uint TypeId => IdSpaceUtils.CombineWithInteger32(IdSpace.Core, 7u);

	public DataElementGraphNodeId KeyIndexNodeId { get; set; }

	public DataElementGraphNodeId ExpiryIndexNodeId { get; set; }

	public ExpiryDictionaryObjectMetadata()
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
			num += DataElementGraphNodeId.GetBinarySerializedSize(KeyIndexNodeId);
			num += DataElementGraphNodeId.GetBinarySerializedSize(ExpiryIndexNodeId);
			binarySerializationWriter.WriteBeginItemGroup(0, num);
			DataElementGraphNodeId.WriteToBinary(binarySerializationWriter.BinaryWriter, KeyIndexNodeId);
			DataElementGraphNodeId.WriteToBinary(binarySerializationWriter.BinaryWriter, ExpiryIndexNodeId);
			writer.Finish();
		}
	}

	public ExpiryDictionaryObjectMetadata(PolymorphicTypeSerializationReader polyReader)
		: base(polyReader)
	{
		SerializationReader nextReader = polyReader.GetNextReader();
		BinaryItemGroupReader binaryItemGroupReader;
		while ((binaryItemGroupReader = (BinaryItemGroupReader)nextReader.ReadNextItemGroup()) != null)
		{
			int itemGroupId = binaryItemGroupReader.ItemGroupId;
			if (itemGroupId == 0 && binaryItemGroupReader.MoreItems)
			{
				KeyIndexNodeId = DataElementGraphNodeId.ReadFromBinary(binaryItemGroupReader.BinaryReader);
				if (binaryItemGroupReader.MoreItems)
				{
					ExpiryIndexNodeId = DataElementGraphNodeId.ReadFromBinary(binaryItemGroupReader.BinaryReader);
				}
			}
			binaryItemGroupReader.EnsureFinished();
		}
	}
}
