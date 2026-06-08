using System;
using Cobalt.Base;
using Cobalt.DataElementStorage;
using Cobalt.Serialization;

namespace Cobalt.StreamStorage;

public class NewExpiryDictionaryValueNodeMetadata : NewNodeMetadata
{
	public override uint TypeId => IdSpaceUtils.CombineWithInteger32(IdSpace.Core, 9u);

	public BinaryId Key { get; set; }

	public DateTime Time { get; set; }

	public uint TimeDisambiguator { get; set; }

	public DataElementGraphNodeId ChildStorageObjectId { get; set; }

	public NewExpiryDictionaryValueNodeMetadata()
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
			num += BinaryId.GetBinarySerializedSize(Key);
			num += DateTimeBinarySerializer.GetBinarySerializedSize(Time);
			num += UInt32BinarySerializer.GetBinarySerializedSize(TimeDisambiguator);
			num += DataElementGraphNodeId.GetBinarySerializedSize(ChildStorageObjectId);
			binarySerializationWriter.WriteBeginItemGroup(0, num);
			BinaryId.WriteToBinary(binarySerializationWriter.BinaryWriter, Key);
			DateTimeBinarySerializer.WriteToBinary(binarySerializationWriter.BinaryWriter, Time);
			UInt32BinarySerializer.WriteToBinary(binarySerializationWriter.BinaryWriter, TimeDisambiguator);
			DataElementGraphNodeId.WriteToBinary(binarySerializationWriter.BinaryWriter, ChildStorageObjectId);
			writer.Finish();
		}
	}

	public NewExpiryDictionaryValueNodeMetadata(PolymorphicTypeSerializationReader polyReader)
		: base(polyReader)
	{
		SerializationReader nextReader = polyReader.GetNextReader();
		BinaryItemGroupReader binaryItemGroupReader;
		while ((binaryItemGroupReader = (BinaryItemGroupReader)nextReader.ReadNextItemGroup()) != null)
		{
			int itemGroupId = binaryItemGroupReader.ItemGroupId;
			if (itemGroupId == 0 && binaryItemGroupReader.MoreItems)
			{
				Key = BinaryId.ReadFromBinary(binaryItemGroupReader.BinaryReader);
				if (binaryItemGroupReader.MoreItems)
				{
					Time = DateTimeBinarySerializer.ReadFromBinary(binaryItemGroupReader.BinaryReader);
					if (binaryItemGroupReader.MoreItems)
					{
						TimeDisambiguator = UInt32BinarySerializer.ReadFromBinary(binaryItemGroupReader.BinaryReader);
						if (binaryItemGroupReader.MoreItems)
						{
							ChildStorageObjectId = DataElementGraphNodeId.ReadFromBinary(binaryItemGroupReader.BinaryReader);
						}
					}
				}
			}
			binaryItemGroupReader.EnsureFinished();
		}
	}
}
