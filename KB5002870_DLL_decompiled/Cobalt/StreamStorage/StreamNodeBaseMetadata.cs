using System;
using Cobalt.Base;
using Cobalt.Serialization;

namespace Cobalt.StreamStorage;

public class StreamNodeBaseMetadata : NodeMetadata
{
	public override uint TypeId => IdSpaceUtils.CombineWithInteger32(IdSpace.Core, 3u);

	public ulong Length { get; set; }

	public byte[] XorHash { get; set; }

	public StreamNodeBaseMetadata()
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
			num += UInt64BinarySerializer.GetBinarySerializedSize(Length);
			num += ByteArrayBinarySerializer.GetBinarySerializedSize(XorHash);
			binarySerializationWriter.WriteBeginItemGroup(0, num);
			UInt64BinarySerializer.WriteToBinary(binarySerializationWriter.BinaryWriter, Length);
			ByteArrayBinarySerializer.WriteToBinary(binarySerializationWriter.BinaryWriter, XorHash);
			writer.Finish();
		}
	}

	public StreamNodeBaseMetadata(PolymorphicTypeSerializationReader polyReader)
		: base(polyReader)
	{
		SerializationReader nextReader = polyReader.GetNextReader();
		BinaryItemGroupReader binaryItemGroupReader;
		while ((binaryItemGroupReader = (BinaryItemGroupReader)nextReader.ReadNextItemGroup()) != null)
		{
			int itemGroupId = binaryItemGroupReader.ItemGroupId;
			if (itemGroupId == 0 && binaryItemGroupReader.MoreItems)
			{
				Length = UInt64BinarySerializer.ReadFromBinary(binaryItemGroupReader.BinaryReader);
				if (binaryItemGroupReader.MoreItems)
				{
					XorHash = ByteArrayBinarySerializer.ReadFromBinary(binaryItemGroupReader.BinaryReader);
				}
			}
			binaryItemGroupReader.EnsureFinished();
		}
	}
}
