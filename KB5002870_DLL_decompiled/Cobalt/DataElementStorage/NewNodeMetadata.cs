using System;
using Cobalt.Serialization;

namespace Cobalt.DataElementStorage;

public abstract class NewNodeMetadata : ICobaltSerializable
{
	public abstract uint TypeId { get; }

	public DataElementGraphNodeType NodeType { get; set; }

	public ulong RefCount { get; set; }

	public ulong IntegerOfStoreAssignedSerialNumber { get; set; }

	public NewNodeMetadata()
	{
	}

	public virtual void Serialize(SerializationWriter writer, int idOfRootElement, int scope)
	{
		PolymorphicTypeSerializationWriter polymorphicTypeSerializationWriter = new PolymorphicTypeSerializationWriter((IBinarySerializationWriter)writer, idOfRootElement, TypeId);
		Serialize(polymorphicTypeSerializationWriter);
		polymorphicTypeSerializationWriter.Finish();
	}

	protected virtual void Serialize(PolymorphicTypeSerializationWriter polyWriter)
	{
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
			num += UInt64BinarySerializer.GetBinarySerializedSize(RefCount);
			num += UInt64BinarySerializer.GetBinarySerializedSize(IntegerOfStoreAssignedSerialNumber);
			binarySerializationWriter.WriteBeginItemGroup(0, num);
			DataElementGraphNodeType.WriteToBinary(binarySerializationWriter.BinaryWriter, NodeType);
			UInt64BinarySerializer.WriteToBinary(binarySerializationWriter.BinaryWriter, RefCount);
			UInt64BinarySerializer.WriteToBinary(binarySerializationWriter.BinaryWriter, IntegerOfStoreAssignedSerialNumber);
			writer.Finish();
		}
	}

	public static NewNodeMetadata Deserialize(SerializationReader reader)
	{
		PolymorphicTypeSerializationReader polymorphicTypeSerializationReader = new PolymorphicTypeSerializationReader(reader);
		return (NewNodeMetadata)TypeFactoryRegistry.CreateInstance(typeof(NewNodeMetadata), polymorphicTypeSerializationReader.TypeId, polymorphicTypeSerializationReader);
	}

	public NewNodeMetadata(PolymorphicTypeSerializationReader polyReader)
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
					RefCount = UInt64BinarySerializer.ReadFromBinary(binaryItemGroupReader.BinaryReader);
					if (binaryItemGroupReader.MoreItems)
					{
						IntegerOfStoreAssignedSerialNumber = UInt64BinarySerializer.ReadFromBinary(binaryItemGroupReader.BinaryReader);
					}
				}
			}
			binaryItemGroupReader.EnsureFinished();
		}
	}
}
